using System.Text.Json;
using System.Text.Json.Serialization;

namespace StellarisAssistant.Core;

/// <summary>A reusable plan, or one game's copy of it. Mirrors the PostgreSQL enum <c>plan_kind</c>.</summary>
public enum PlanKind
{
  Template,
  Run,
}

/// <summary>A species in a design. <paramref name="Archetype"/> is BIOLOGICAL (organic), LITHOID or MACHINE: it sets the trait points and which traits fit.</summary>
public sealed record SpeciesDesign(string Name, string Archetype, IReadOnlyList<string> Traits)
{
  public static SpeciesDesign Empty { get; } = new(string.Empty, "BIOLOGICAL", []);
}

/// <summary>
/// The empire a plan designs (keys, as in the game files). Ethics, authority, civics and origin belong to
/// the empire; traits to a species. <see cref="SecondarySpecies"/> is the second starting species some
/// origins and civics add (Syncretic Evolution, Necrophage...), or null. <see cref="IsNomadic"/> is the
/// designer's Nomads toggle (Nomads DLC): some origins and civics are only for nomadic empires, others never.
/// </summary>
public sealed record EmpireDesign(
  SpeciesDesign Species,
  SpeciesDesign? SecondarySpecies,
  IReadOnlyList<string> Ethics,
  string? Authority,
  IReadOnlyList<string> Civics,
  string? Origin,
  bool IsNomadic = false)
{
  public static EmpireDesign Empty { get; } = new(SpeciesDesign.Empty, null, [], null, [], null);
}

/// <summary>A tradition tree in the plan, in the order to adopt it, with its picks in the order to take them.</summary>
public sealed record TraditionTreePlan(string Tree, IReadOnlyList<string> Picks, string Note = "");

/// <summary>An ascension perk in the plan, in the order to take it.</summary>
public sealed record AscensionPerkPlan(string Perk, string Note = "");

/// <summary>How the plan grows the empire. Stored as jsonb (<see cref="PlanJson"/>).</summary>
public sealed record PlanStrategy(
  IReadOnlyList<TraditionTreePlan> Traditions,
  IReadOnlyList<AscensionPerkPlan> AscensionPerks,
  string Notes = "")
{
  public static PlanStrategy Empty { get; } = new([], [], string.Empty);

  /// <summary>Tradition trees a plan lays out: a game finishes seven.</summary>
  public const int TreeSlots = 7;

  /// <summary>Ascension perks a plan lays out: an empire can take eight.</summary>
  public const int PerkSlots = 8;
}

/// <summary>A plan at one version. Row of <c>fn_get_plans</c>, <c>fn_get_plan</c> and <c>fn_get_game_plan</c>.</summary>
/// <param name="SourcePlanId">For a run: the template it was started from (null once that's deleted).</param>
/// <param name="GameId">For a run: the game it follows, if linked.</param>
/// <param name="Note">What changed in this version.</param>
public sealed record EmpirePlan(
  long PlanId,
  PlanKind Kind,
  string Name,
  string GameVersion,
  long? SourcePlanId,
  string? SourceName,
  int? SourceVersion,
  long? GameId,
  string? EmpireName,
  bool IsArchived,
  int Version,
  EmpireDesign Design,
  PlanStrategy Strategy,
  string Note,
  DateTimeOffset CreatedAt,
  DateTimeOffset UpdatedAt);

/// <summary>One entry of a plan's history. Row of <c>fn_get_plan_versions</c>.</summary>
public sealed record PlanVersionInfo(int Version, string Note, DateTimeOffset CreatedAt);

/// <summary>How a plan's strategy is written to jsonb: snake_case, nothing left out, so the CHECK always finds both lists.</summary>
public static class PlanJson
{
  public static JsonSerializerOptions Options { get; } = new()
  {
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.Never,
  };

  public static string Serialize(PlanStrategy strategy) => JsonSerializer.Serialize(strategy, Options);

  /// <summary>A stored strategy; missing lists read as empty.</summary>
  public static PlanStrategy Deserialize(string json)
  {
    var strategy = JsonSerializer.Deserialize<PlanStrategy>(json, Options) ?? PlanStrategy.Empty;
    return strategy with
    {
      Traditions = (strategy.Traditions ?? []).Select(t => t with { Picks = t.Picks ?? [], Note = t.Note ?? string.Empty }).ToList(),
      AscensionPerks = (strategy.AscensionPerks ?? []).Select(p => p with { Note = p.Note ?? string.Empty }).ToList(),
      Notes = strategy.Notes ?? string.Empty,
    };
  }
}
