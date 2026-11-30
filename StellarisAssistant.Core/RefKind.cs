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
}
