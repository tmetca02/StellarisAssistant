namespace StellarisAssistant.Core;

/// <summary>
/// What an advisor doc is. Mirrors the PostgreSQL enum <c>guide_doc_kind</c>
/// (StellarisAssistant.Data/Types/0011_guide_doc_kind.sql). Keep both in the same order.
/// </summary>
public enum GuideDocKind
{
  /// <summary>A synthesis doc: mechanics, strategy, version changes.</summary>
  Guide,

  /// <summary>A ref-* library of cleaned wiki pages: exact stats, tables, event options.</summary>
  Wiki,

  /// <summary>The player's own heuristics from finished games.</summary>
  Lessons,

  /// <summary>An empire plan the player wrote for a past game.</summary>
  Plan,
}
