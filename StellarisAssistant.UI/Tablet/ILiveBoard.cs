using StellarisAssistant.Board;
using StellarisAssistant.Core;

namespace StellarisAssistant.UI.Tablet;

/// <summary>
/// What the tablet page shows and can do, supplied by the desktop app: the board it's showing and its
/// alerts. Board and alerts are shared with the desktop, so an alert acknowledged on the tablet clears there
/// too. The board itself is read-only from the tablet (no rebuilds, no timeline).
/// </summary>
public interface ILiveBoard
{
    SectorBoard? Board { get; }
    bool IsBuilding { get; }

    /// <summary>A short line about freshness, as the desktop shows it.</summary>
    string? StatusNote { get; }
    string? Error { get; }

    IReadOnlyList<Alert> Alerts { get; }

    /// <summary>Alerts not yet resolved: the board's Alerts tab shows while there are some.</summary>
    int AlertsToReview { get; }
    bool IncludeResolved { get; }
    string? AlertsError { get; }

    /// <summary>The colour theme chosen on the desktop (<see cref="Themes"/>).</summary>
    string Theme { get; }

    /// <summary>Raised (on any thread) when the board, the alerts or the theme change.</summary>
    event Action? Changed;

    Task ReloadAlertsAsync();
    Task AcknowledgeAsync(Alert alert);
    Task SnoozeAsync(Alert alert);
    Task ReopenAsync(Alert alert);
    Task ShowResolvedAsync(bool show);
}
