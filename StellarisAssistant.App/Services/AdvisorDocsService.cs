using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.Services.Guides;

namespace StellarisAssistant.App.Services;

/// <param name="Folder">The folder last imported (or tried).</param>
/// <param name="Result">What the last import did, or null before one finished.</param>
/// <param name="Error">Why the last import failed, or null.</param>
public sealed record AdvisorDocsStatus(string? Folder, bool Importing, GuideImportResult? Result, DateTimeOffset? At, string? Error)
{
    public static AdvisorDocsStatus None { get; } = new(null, false, null, null, null);
}

/// <summary>
/// Keeps the advisor docs in the database in step with the Advisor Docs folder in the settings: imports
/// at startup and whenever the folder setting changes, and on demand from Settings. Only new or changed
/// files are read into the database (each doc's hash is stored), so a re-import of the same folder is
/// quick. After an import, the embedding service picks up the new sections.
/// </summary>
public sealed class AdvisorDocsService(
    IServiceScopeFactory scopes,
    IOptionsMonitor<AssistantOptions> options,
    DatabaseReadiness database,
    ReferenceEmbeddingService embeddings,
    ILogger<AdvisorDocsService> logger) : IHostedService
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private CancellationTokenSource? _stopping;
    private IDisposable? _optionsChanged;
    private string? _folder;

    public AdvisorDocsStatus Status { get; private set; } = AdvisorDocsStatus.None;

    /// <summary>Raised when <see cref="Status"/> changes. May fire on any thread.</summary>
    public event Action? Changed;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _stopping = new CancellationTokenSource();
        _folder = Folder();
        _optionsChanged = options.OnChange(changed =>
        {
            // Other settings save too: re-import only when the folder itself changed.
            var folder = Folder();
            if (folder != _folder)
            {
                _folder = folder;
                _ = ImportAsync();
            }
        });
        _ = Task.Run(async () =>
        {
            try
            {
                await database.WaitAsync(_stopping.Token);
                await ImportAsync();
            }
            catch (OperationCanceledException)
            {
            }
        });
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _optionsChanged?.Dispose();
        _stopping?.Cancel();
        return Task.CompletedTask;
    }

    private string Folder() => options.CurrentValue.AdvisorDocsFolder?.Trim() ?? string.Empty;

    /// <summary>Imports the folder in the settings now (nothing when none is set).</summary>
    public async Task ImportAsync()
    {
        var folder = Folder();
        if (folder.Length == 0)
        {
            Report(AdvisorDocsStatus.None);
            return;
        }

        var stopping = _stopping?.Token ?? CancellationToken.None;
        await _gate.WaitAsync(stopping);
        try
        {
            Report(Status with { Folder = folder, Importing = true, Error = null });
            await using var scope = scopes.CreateAsyncScope();
            var result = await scope.ServiceProvider.GetRequiredService<IGuideLibraryService>().ImportFolderAsync(folder, stopping);
            Report(new AdvisorDocsStatus(folder, false, result, DateTimeOffset.Now, null));
            if (result.Imported > 0)
            {
                embeddings.RetryNow(); // embed the new sections
            }
        }
        catch (OperationCanceledException) when (stopping.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Importing the advisor docs from {Folder} failed", folder);
            Report(new AdvisorDocsStatus(folder, false, null, DateTimeOffset.Now, ex.Message));
        }
        finally
        {
            _gate.Release();
        }
    }

    private void Report(AdvisorDocsStatus status)
    {
        Status = status;
        Changed?.Invoke();
    }
}
