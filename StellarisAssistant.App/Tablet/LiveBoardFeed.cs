using Microsoft.Extensions.Options;
using StellarisAssistant.App.Services;
using StellarisAssistant.Board;
using StellarisAssistant.Core;
using StellarisAssistant.UI.Tablet;

namespace StellarisAssistant.App.Tablet;

/// <summary>
/// The tablet's view of the desktop's board and alerts: the same singletons the desktop renders from, so an
/// alert acknowledged on the tablet clears on the desktop, and the other way round.
/// </summary>
public sealed class LiveBoardFeed : ILiveBoard, IDisposable
{
    private readonly BoardState _board;
    private readonly AlertState _alerts;
    private readonly IOptionsMonitor<AssistantOptions> _options;
    private readonly IDisposable? _themeWatch;

    public LiveBoardFeed(BoardState board, AlertState alerts, IOptionsMonitor<AssistantOptions> options)
    {
        (_board, _alerts, _options) = (board, alerts, options);
        _board.Changed += Raise;
        _alerts.Changed += Raise;
        _themeWatch = _options.OnChange(_ => Raise());
    }

    public string Theme => UI.Themes.Normalize(_options.CurrentValue.Theme);

    public SectorBoard? Board => _board.Board;
    public bool IsBuilding => _board.IsBuilding;
    public string? StatusNote => BoardStatus.Note(_board, _options.CurrentValue);
    public string? Error => _board.Error;
    public IReadOnlyList<Alert> Alerts => _alerts.Alerts;
    public int AlertsToReview => _alerts.ToReviewCount;
    public bool IncludeResolved => _alerts.IncludeResolved;
    public string? AlertsError => _alerts.Error;

    public event Action? Changed;

    public Task ReloadAlertsAsync() => _alerts.ReloadAsync();
    public Task AcknowledgeAsync(Alert alert) => _alerts.AcknowledgeAsync(alert.AlertId);
    public Task SnoozeAsync(Alert alert) => _alerts.SnoozeAsync(alert.AlertId, 12);
    public Task ReopenAsync(Alert alert) => _alerts.ReopenAsync(alert.AlertId);
    public Task ShowResolvedAsync(bool show) => _alerts.ShowResolvedAsync(show);

    private void Raise() => Changed?.Invoke();

    public void Dispose()
    {
        _board.Changed -= Raise;
        _alerts.Changed -= Raise;
        _themeWatch?.Dispose();
    }
}
