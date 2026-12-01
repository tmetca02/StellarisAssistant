namespace StellarisAssistant.Core;

/// <summary>
/// What a reference item is. Mirrors the PostgreSQL enum <c>ref_kind</c>
/// (StellarisAssistant.Data/Types/0004_ref_kind.sql). Keep both in the same order.
/// </summary>
public enum RefKind
{
  SpeciesTrait,
  Civic,
  Origin,
  Ethic,
  Authority,
  Technology,
  TraditionTree,
  Tradition,
  AscensionPerk,

  /// <summary>A named trigger from common/scripted_triggers (is_regular_empire...), kept so the rules engine can expand it.</summary>
  ScriptedTrigger,

  /// <summary>An event chain (common/event_chains): Precursors, the Horizon Signal... with its counters.</summary>
  EventChain,

  /// <summary>A special project (common/special_projects): what it takes, and the events it leads to.</summary>
  SpecialProject,

  /// <summary>An archaeology site type (common/archaeological_site_types) and its chapters.</summary>
  ArchaeologySite,

  /// <summary>An astral rift (common/astral_rifts).</summary>
  AstralRift,

  /// <summary>An event that tells one of those stories: title, text, and choices with what they lead to.</summary>
  Event,
}
