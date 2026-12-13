using StellarisAssistant.Parser.Clausewitz;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  private const string EvolutionSituation = "evolutionary_predators_situation";

  /// <summary>The Adaptive Evolution situation and its flags, or null when the player doesn't have it.</summary>
  public AdaptiveEvolution? GetAdaptiveEvolution()
  {
    var country = PlayerCountry;
    var situation = PlayerSituationNode(EvolutionSituation);
    if (country is null || situation is null)
    {
      return null;
    }

    var flags = (country.Get("flags")?.Children ?? []).Select(f => f.Key).ToList();
    static IReadOnlyList<string> Tags(IEnumerable<string> keys, string prefix, string suffix) =>
      keys.Where(k => k.StartsWith(prefix, StringComparison.Ordinal) && k.EndsWith(suffix, StringComparison.Ordinal) && k.Length > prefix.Length + suffix.Length)
        .Select(k => k[prefix.Length..^suffix.Length])
        .Distinct(StringComparer.Ordinal)
        .Order(StringComparer.Ordinal)
        .ToList();

    // The choice's flags are <tag>_evopred; Leviathan's is leviathan_evo_pred. evopred_first_absorb_flag isn't one.
    var pending = Tags(flags.Where(f => !f.StartsWith("evopred_", StringComparison.Ordinal)), string.Empty, "_evopred")
      .Concat(flags.Contains("leviathan_evo_pred") ? ["leviathan"] : [])
      .ToList();

    var founderId = country.Str("founder_species_ref");
    var founder = Save.Species(founderId);
    var approachKey = situation.Str("approach");
    var stages = situation.Get("stage_durations")?.Blocks() ?? [];
    var stage = (int)situation.Int("stage");

    return new AdaptiveEvolution
    {
      Progress = situation.Float("progress"),
      LastMonthProgress = situation.Float("last_month_progress"),
      Target = stage < stages.Count ? stages[stage].Float("end") : stages.LastOrDefault()?.Float("end") ?? 0,
      Approach = approachKey.Length > 0 ? First(approachKey, approachKey + "_name") : string.Empty,
      ApproachKey = approachKey,
      RunCount = (int)(country.Get("variables")?.Float("num_evopred_situations_ran") ?? 1),
      DnaPools = Tags(flags, "consumed_", "_dna"),
      RolledSpeciesPools = Tags(flags, "smorgasblorg_", string.Empty),
      PendingChoices = pending,
      FounderSpeciesId = founderId,
      FounderSpecies = founder is null ? string.Empty : RenderName(founder.Get("name")),
      FounderTraitKeys = founder?.Get("traits")?.Strs("trait") ?? [],
    };
  }

  private const string ReservesSituation = "situation_nomad_economy";

  /// <summary>A nomadic empire's Operational Reserves, or null for any other empire.</summary>
  public OperationalReserves? GetOperationalReserves()
  {
    if (PlayerSituationNode(ReservesSituation) is not { } situation)
    {
      return null;
    }

    var stages = situation.Get("stage_durations")?.Blocks() ?? [];
    var stage = (int)situation.Int("stage");
    // The stage keys, in order, from the game files; their names come from the localisation.
    string[] keys =
    [
      "situation_nomad_economy_stage_critical", "situation_nomad_economy_stage_1_struggle",
      "situation_nomad_economy_stage_2_stable", "situation_nomad_economy_stage_3_thriving",
    ];
    string[] fallback = ["Critical", "Struggling", "Stable", "Thriving"];
    var approach = situation.Str("approach");

    return new OperationalReserves
    {
      Amount = situation.Float("progress"),
      Capacity = stages.Count > 0 ? stages[^1].Float("end") : 0,
      LastMonthChange = situation.Float("last_month_progress"),
      Stage = stage,
      StageName = stage >= 0 && stage < keys.Length ? First(keys[stage], keys[stage] + "_name") is var name && !name.StartsWith("Situation Nomad", StringComparison.Ordinal) ? name : fallback[stage] : $"stage {stage}",
      StageStarts = stages.Select(s => s.Float("start")).ToList(),
      Approach = approach.Length > 0 ? First(approach, approach + "_name") : string.Empty,
    };
  }

  /// <summary>The player's situation of one type, as the save's block.</summary>
  private ClausewitzNode? PlayerSituationNode(string type)
  {
    var root = Save.Section("situations");
    if (root?.Get("situations") is { IsBlock: true } inner)
    {
      root = inner;
    }

    return (root?.Children ?? []).FirstOrDefault(s => s.IsBlock && s.Str("country") == Save.PlayerCountryId && s.Str("type") == type);
  }
}
