using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Services.Reference;

namespace StellarisAssistant.App.Services;

/// <summary>
/// Initializes the database at startup (create it if missing, apply the Data scripts), and again
/// whenever the connection settings change, so a newly selected server or database is ready to use.
/// </summary>
/// <remarks>
/// The provider factory swaps providers on the same change notification. This service waits a moment
/// first, which both lets the swap happen and folds the two events a single file save often raises into one.
/// </remarks>
public sealed class DatabaseStartupService(
    IServiceScopeFactory scopes,
    IOptionsMonitor<DatabaseOptions> options,
    DatabaseInitializer initializer,
    DatabaseReadiness readiness,
    ILogger<DatabaseStartupService> logger) : BackgroundService
{
    private static readonly TimeSpan Debounce = TimeSpan.FromMilliseconds(500);

    // Holds at most one pending "settings changed" signal; extra signals are dropped.
    private readonly Channel<bool> _changes = Channel.CreateBounded<bool>(
        new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var subscription = options.OnChange((_, _) => _changes.Writer.TryWrite(true));

        var initializedFor = options.CurrentValue;
        await InitializeAsync(stoppingToken);
        readiness.MarkInitialized();

        try
        {
            while (await _changes.Reader.WaitToReadAsync(stoppingToken))
            {
                await Task.Delay(Debounce, stoppingToken);
                while (_changes.Reader.TryRead(out _))
                {
                }

                var current = options.CurrentValue;
                if (current.HasSameConnection(initializedFor))
                {
                    continue; // e.g. only the retry settings changed
                }

                initializedFor = current;
                logger.LogInformation("Database connection settings changed; initializing {Provider} database {Database} on {Host}",
                    current.Provider, current.DatabaseName, current.Host);
                await InitializeAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Shutting down.
        }
    }

    private async Task InitializeAsync(CancellationToken stoppingToken)
    {
        // Failures are logged and kept by the initializer; the app keeps running so the user can fix the settings.
        var result = await initializer.InitializeAsync(options.CurrentValue, stoppingToken);
        if (!result.Succeeded)
        {
            return;
        }

        // Reference data for this release's game version, imported only when the shipped file changed
        // (or into a database that doesn't have it yet, after a switch).
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var import = await scope.ServiceProvider.GetRequiredService<IReferenceService>().ImportIfChangedAsync(stoppingToken);
            if (import.Imported)
            {
                logger.LogInformation("Imported {Count} reference items for Stellaris {Version}", import.ItemCount, import.GameVersion);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Importing the reference data failed");
        }
    }
}
