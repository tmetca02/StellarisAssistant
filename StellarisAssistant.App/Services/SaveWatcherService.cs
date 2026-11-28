using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace StellarisAssistant.App.Services;

/// <summary>
/// Watches the save games folder and hands settled saves to the ingester.
/// Stub: Phase 1 adds the FileSystemWatcher, debounce, lock retry and version gate.
/// </summary>
public sealed class SaveWatcherService(ILogger<SaveWatcherService> logger, IOptions<AssistantOptions> options) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var folder = string.IsNullOrWhiteSpace(options.Value.SaveGamesFolder) ? "(auto-detect)" : options.Value.SaveGamesFolder;
        logger.LogInformation("Save watcher started (not yet implemented). Folder: {Folder}", folder);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown.
        }
    }
}
