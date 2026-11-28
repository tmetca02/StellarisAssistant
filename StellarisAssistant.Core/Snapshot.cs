using System.Text.Json.Nodes;

namespace StellarisAssistant.Core;

// In-game dates are strings in the save's own form, "YYYY.MM.DD" (the PostgreSQL domain stellaris_date).
// The Stellaris calendar has twelve 30-day months, so they don't fit DateOnly; zero-padded, they sort
// in date order. StellarisAssistant.Parser.Saves.GameDate parses them when arithmetic is needed.

/// <summary>A stored snapshot, without its payload. Row of <c>fn_get_snapshots</c>.</summary>
/// <param name="BaseSnapshotId">For a delta, the bookmark its chain starts from; null for a bookmark.</param>
/// <param name="PayloadBytes">Stored (compressed) size of the payload.</param>
public sealed record SnapshotInfo(
  long SnapshotId,
  string GameDate,
  SnapshotKind Kind,
  long? BaseSnapshotId,
  int PayloadBytes,
  DateTimeOffset CreatedAt);

/// <summary>The latest state of a game: the cache the board reads, and the base for the next delta.</summary>
public sealed record CurrentState(long SnapshotId, string GameDate, string LastBookmarkDate, JsonObject State);

/// <summary>
/// A state rebuilt for a date: the nearest bookmark at or before it plus the deltas after it.
/// <see cref="GameDate"/> is the save it reflects, which can be earlier than the date asked for once
/// older deltas have been rolled up into bookmarks.
/// </summary>
public sealed record HistoricalState(long SnapshotId, string GameDate, JsonObject State);
