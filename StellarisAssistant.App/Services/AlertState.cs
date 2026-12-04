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

    /// <summary>The followed game's alert rules: proposed (waiting for approval), active and off.</summary>
    public IReadOnlyList<AlertRule> Rules { get; private set; } = [];

    public int ProposedRuleCount => Rules.Count(r => r.Status == AlertRuleStatus.Proposed);

    /// <summary>Unresolved alerts (open, acknowledged, snoozed): the board shows its Alerts tab while there are any.</summary>
    public int ToReviewCount => Alerts.Count(a => a.Status != AlertStatus.Resolved);

    /// <summary>Goes up each time something asks for the Alerts tab (the top bar's badge), so the board can switch to it.</summary>
    public int ShowAlertsRequests { get; private set; }

    public void RequestShowAlerts()
    {
        ShowAlertsRequests++;
        Changed?.Invoke();
    }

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

    public async Task DeleteRuleAsync(long ruleId)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<IAlertRuleService>().DeleteAsync(ruleId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Couldn't delete alert rule {RuleId}", ruleId);
            Error = "Couldn't delete the rule. See the log for details.";
        }

        await ReloadAsync();
    }

    /// <summary>Approve, switch off, switch on or dismiss a rule. An approved rule runs from the next save.</summary>
    public async Task SetRuleStatusAsync(long ruleId, AlertRuleStatus status)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<IAlertRuleService>().SetStatusAsync(ruleId, status);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Couldn't change alert rule {RuleId}", ruleId);
            Error = "Couldn't change the rule. See the log for details.";
        }

        await ReloadAsync();
    }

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
            Rules = await scope.ServiceProvider.GetRequiredService<IAlertRuleService>().GetRulesAsync(gameId, includeDismissed: true);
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
        if (board.GameId is null && _loadedGameId is not null)
        {
            // The game was deleted: nothing to show until another one is picked.
            _loadedGameId = null;
            Alerts = [];
            Rules = [];
            Error = null;
            Changed?.Invoke();
        }
        else if (board.GameId != _loadedGameId && board.GameId is not null)
        {
            _ = ReloadAsync();
        }
    }
}
