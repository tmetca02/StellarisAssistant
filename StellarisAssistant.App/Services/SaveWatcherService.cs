using System.IO;
using System.IO.Compression;
using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Services.Ingestion;

namespace StellarisAssistant.App.Services;

/// <summary>
/// Watches the save games folder and hands each settled save to the ingester, one at a time.
/// </summary>
/// <remarks>
/// The game writes a save in several steps, so one save raises a burst of change events: each path
/// waits until it has been quiet for <see cref="Debounce"/>. A save that's still locked or half-written
/// (an I/O error, or a zip that won't open yet) is retried with a growing delay. On startup the newest
/// save is ingested, so a session played while the app was closed still lands; a date that's already
/// stored is skipped by the database.
/// </remarks>
public sealed class SaveWatcherService(
    IServiceScopeFactory scopes,
    IOptionsMonitor<AssistantOptions> options,
    DatabaseReadiness database,
    IngestionEvents events,
    ILogger<SaveWatcherService> logger) : BackgroundService
{
    private static readonly TimeSpan Debounce = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(2);
    private const int MaxAttempts = 5;

    private readonly Channel<string> _settled = Channel.CreateUnbounded<string>(new UnboundedChannelOptions { SingleReader = true });
    private readonly Dictionary<string, CancellationTokenSource> _pending = new(StringComparer.OrdinalIgnoreCase);
    private readonly Lock _pendingLock = new();

    /// <summary>The configured folder, or the game's default under Documents.</summary>
    public static string ResolveFolder(AssistantOptions settings) =>
        string.IsNullOrWhiteSpace(settings.SaveGamesFolder)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Paradox Interactive", "Stellaris", "save games")
            : settings.SaveGamesFolder;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await database.WaitAsync(stoppingToken);

        var ingest = ProcessSettledAsync(stoppingToken);

        // Re-created whenever the folder setting changes.
        while (!stoppingToken.IsCancellationRequested)
        {
            var folder = ResolveFolder(options.CurrentValue);
            using var changed = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            using var subscription = options.OnChange(o =>
            {
                if (!string.Equals(ResolveFolder(o), folder, StringComparison.OrdinalIgnoreCase))
                {
                    changed.Cancel();
                }
            });

            try
            {
                await WatchAsync(folder, changed.Token);
            }
            catch (OperationCanceledException) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogInformation("Save games folder setting changed");
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _settled.Writer.TryComplete();
        await ingest;
    }

    private async Task WatchAsync(string folder, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(folder))
        {
            logger.LogWarning("Save games folder {Folder} doesn't exist; checking again in 30 seconds", folder);
            await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
            return;
        }

        using var watcher = new FileSystemWatcher(folder, "*.sav")
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size,
            InternalBufferSize = 64 * 1024,
        };

        watcher.Created += (_, e) => Schedule(e.FullPath, cancellationToken);
        watcher.Changed += (_, e) => Schedule(e.FullPath, cancellationToken);
        watcher.Renamed += (_, e) => Schedule(e.FullPath, cancellationToken);
        watcher.Error += (_, e) => logger.LogWarning(e.GetException(), "Save watcher error; some saves may be missed until the next one");
        watcher.EnableRaisingEvents = true;

        logger.LogInformation("Watching {Folder} for saves", folder);

        if (SaveFiles.Find(folder).FirstOrDefault() is { } newest)
        {
            Schedule(newest.Path, cancellationToken, TimeSpan.Zero);
        }

        await Task.Delay(Timeout.Infinite, cancellationToken);
    }

    /// <summary>(Re)starts the quiet-period timer for a path; when it runs out, the path is queued.</summary>
    private void Schedule(string path, CancellationToken cancellationToken, TimeSpan? delay = null)
    {
        CancellationTokenSource timer;
        lock (_pendingLock)
        {
            if (_pending.Remove(path, out var previous))
            {
                previous.Cancel();
                previous.Dispose();
            }

            timer = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _pending[path] = timer;
        }

        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(delay ?? Debounce, timer.Token);
            }
            catch (Exception ex) when (ex is OperationCanceledException or ObjectDisposedException)
            {
                return; // another event for this path restarted (and disposed) the timer, or we're stopping
            }

            lock (_pendingLock)
            {
                if (_pending.TryGetValue(path, out var current) && current == timer)
                {
                    _pending.Remove(path);
                }
            }

            timer.Dispose();
            _settled.Writer.TryWrite(path);
        });
    }

    private async Task ProcessSettledAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var path in _settled.Reader.ReadAllAsync(stoppingToken))
            {
                await IngestWithRetryAsync(path, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Shutting down.
        }
    }

    private async Task IngestWithRetryAsync(string path, CancellationToken stoppingToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return; // a temporary file the game renamed away
                }

                await using var scope = scopes.CreateAsyncScope();
                var ingester = scope.ServiceProvider.GetRequiredService<ISaveIngester>();
                var result = await ingester.IngestAsync(SaveFileInfo.FromPath(path), stoppingToken);

                if (result.Outcome == SaveIngestOutcome.UnsupportedVersion)
                {
                    logger.LogWarning("{Summary}", result.Summary);
                }
                else
                {
                    logger.LogInformation("{Summary}", result.Summary);
                }

                events.Publish(result);
                return;
            }
            catch (Exception ex) when (IsStillBeingWritten(ex) && attempt < MaxAttempts)
            {
                logger.LogDebug(ex, "{Path} isn't readable yet (attempt {Attempt})", path, attempt);
                await Task.Delay(RetryDelay * attempt, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Couldn't ingest {Path}", path);
                return;
            }
        }
    }

    private static bool IsStillBeingWritten(Exception ex) =>
        ex is IOException or InvalidDataException or SaveFormatException;
}
