using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Services.Alerts;
using StellarisAssistant.Services.Ingestion;

namespace StellarisAssistant.App.Services;

/// <summary>
/// The followed game's alerts, shared by the badge and the panel (and later the tablet). Reloads after
/// each stored save of that game and whenever the board switches game. The detectors themselves run
/// in the ingester, so alerts are raised even while the panel isn't open.
/// </summary>
public sealed class AlertState(
    IServiceScopeFactory scopes,
    IngestionEvents events,
    BoardState board,
    ILogger<AlertState> logger) : IHostedService
{
    private readonly SemaphoreSlim _load = new(1, 1);
    private long? _loadedGameId;
    private bool _includeResolved;

    public IReadOnlyList<Alert> Alerts { get; private set; } = [];

    /// <summary>Open alerts: what the badge counts. Acknowledged ones stay listed but aren't counted.</summary>
    public int OpenCount => Alerts.Count(a => a.Status == AlertStatus.Open);

    /// <summary>The most severe open alert's severity, for the badge's colour.</summary>
    public AlertSeverity? HighestOpen => Alerts.Where(a => a.Status == AlertStatus.Open).Select(a => (AlertSeverity?)a.Severity).Max();

    public bool IncludeResolved => _includeResolved;
    public string? Error { get; private set; }

    /// <summary>Raised whenever the list changes. May fire on any thread.</summary>
    public event Action? Changed;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        events.SaveIngested += OnSaveIngested;
        board.Changed += OnBoardChanged;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        events.SaveIngested -= OnSaveIngested;
        board.Changed -= OnBoardChanged;
        return Task.CompletedTask;
    }

    public Task ShowResolvedAsync(bool show)
    {
        _includeResolved = show;
        return ReloadAsync();
    }

    public Task AcknowledgeAsync(long alertId) => ActAsync(service => service.AcknowledgeAsync(alertId));

    public Task ReopenAsync(long alertId) => ActAsync(service => service.ReopenAsync(alertId));

    /// <summary>Snoozes for a number of in-game months from the latest save.</summary>
    public Task SnoozeAsync(long alertId, int months)
    {
        var from = board.LatestSaveDate ?? board.Board?.GameDate;
        if (!GameDate.TryParse(from, out var date))
        {
            return Task.CompletedTask;
        }

        return ActAsync(service => service.SnoozeAsync(alertId, date.AddMonths(months).ToString()));
    }

    public async Task ReloadAsync()
    {
        if (board.GameId is not { } gameId)
        {
            return;
        }

        await _load.WaitAsync();
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            Alerts = await scope.ServiceProvider.GetRequiredService<IAlertService>()
                .GetAlertsAsync(gameId, _includeResolved, limit: _includeResolved ? 200 : 1000);
            _loadedGameId = gameId;
            Error = null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Couldn't load the alerts for game {GameId}", gameId);
            Error = "Couldn't load the alerts. See the log for details.";
        }
        finally
        {
            _load.Release();
        }

        Changed?.Invoke();
    }

    private async Task ActAsync(Func<IAlertService, Task> action)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await action(scope.ServiceProvider.GetRequiredService<IAlertService>());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Couldn't update an alert");
            Error = "Couldn't update the alert. See the log for details.";
        }

        await ReloadAsync();
    }

    private void OnSaveIngested(SaveIngestResult result)
    {
        if (result.Outcome == SaveIngestOutcome.Stored && result.GameId == board.GameId)
        {
            _ = ReloadAsync();
        }
    }

    private void OnBoardChanged()
    {
        if (board.GameId != _loadedGameId && board.GameId is not null)
        {
            _ = ReloadAsync();
        }
    }
}
