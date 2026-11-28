namespace StellarisAssistant.Core;

/// <summary>
/// How a snapshot is stored. Mirrors the PostgreSQL enum <c>snapshot_kind</c>
/// (StellarisAssistant.Data/Types/0002_snapshot_kind.sql). Keep both in the same order.
/// </summary>
public enum SnapshotKind
{
  /// <summary>The full extracted state, written every N in-game years.</summary>
  Bookmark,

  /// <summary>A JSON Merge Patch (RFC 7386) against the previous save's state.</summary>
  Delta,
}
