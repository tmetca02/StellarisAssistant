using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Services.Alerts;

/// <summary>Alerts: running the detectors after each save, and the player's actions on them.</summary>
public interface IAlertService
{
  /// <summary>
  /// Runs the built-in detectors over a stored save and applies the result (raise, update, resolve)
  /// with sp_apply_alerts, in one transaction.
  /// </summary>
  /// <param name="previous">The state before this save, for trends; null for a game's first save.</param>
  Task<AlertRunResult> DetectAsync(long gameId, JsonObject state, JsonObject? previous, CancellationToken cancellationToken = default);

  /// <summary>Unresolved alerts first (most severe, newest), then resolved ones when asked.</summary>
  Task<IReadOnlyList<Alert>> GetAlertsAsync(long gameId, bool includeResolved = false, int limit = 200, CancellationToken cancellationToken = default);

  Task AcknowledgeAsync(long alertId, CancellationToken cancellationToken = default);

  /// <summary>Hides an alert until an in-game date ("YYYY.MM.DD"); it comes back then if still true.</summary>
  Task SnoozeAsync(long alertId, string untilGameDate, CancellationToken cancellationToken = default);

  /// <summary>Back to open, from acknowledged or snoozed.</summary>
  Task ReopenAsync(long alertId, CancellationToken cancellationToken = default);
}

/// <param name="Candidates">Conditions the detectors found in this save.</param>
/// <param name="Raised">How many of them were new alerts.</param>
public sealed record AlertRunResult(string GameDate, int Candidates, int Raised);
