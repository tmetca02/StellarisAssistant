using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Services.Snapshots;

/// <summary>Snapshot history: storing each save, and reading the state back for any date.</summary>
public interface ISnapshotService
{
  /// <summary>
  /// Stores a save as a bookmark (first save, or N years after the last bookmark) or as a delta against
  /// the current state, with its metrics row, in one transaction.
  /// </summary>
  Task<SnapshotWriteResult> SaveAsync(long gameId, ExtractedState state, CancellationToken cancellationToken = default);

  /// <summary>The latest state, or null before the first save.</summary>
  Task<CurrentState?> GetCurrentStateAsync(long gameId, CancellationToken cancellationToken = default);

  /// <summary>The state as of <paramref name="gameDate"/> ("YYYY.MM.DD"), rebuilt in the database; null before the first save.</summary>
  Task<HistoricalState?> GetStateAtAsync(long gameId, string gameDate, CancellationToken cancellationToken = default);

  /// <summary>The stored snapshots in date order, without payloads.</summary>
  Task<IReadOnlyList<SnapshotInfo>> GetSnapshotsAsync(long gameId, CancellationToken cancellationToken = default);

  /// <summary>Metrics rows in date order, optionally between two dates (inclusive).</summary>
  Task<IReadOnlyList<SnapshotMetrics>> GetMetricsAsync(long gameId, string? fromDate = null, string? toDate = null, CancellationToken cancellationToken = default);
}

public enum SnapshotWriteOutcome
{
  Bookmark,
  Delta,

  /// <summary>This date is already stored (the game saved the same day twice). Nothing changed.</summary>
  Duplicate,

  /// <summary>
  /// This date is already stored, but the stored state lacked sections this version extracts: they were
  /// added to it (and to that snapshot). Otherwise like <see cref="Duplicate"/>.
  /// </summary>
  Refreshed,

  /// <summary>
  /// Older than the current state: an earlier save was loaded. Not stored; branched timelines aren't
  /// handled yet.
  /// </summary>
  OlderThanCurrent,
}

/// <param name="PayloadLength">Length of the JSON sent, in characters (0 when nothing was written).</param>
/// <param name="PreviousState">The state this save replaced as current (null for a game's first save, or
/// when nothing was written): what the alert detectors compare against for trends.</param>
public sealed record SnapshotWriteResult(
  SnapshotWriteOutcome Outcome,
  string GameDate,
  long? SnapshotId,
  int PayloadLength,
  [property: System.Text.Json.Serialization.JsonIgnore] JsonObject? PreviousState = null);
