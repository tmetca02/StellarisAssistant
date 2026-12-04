using StellarisAssistant.Parser.Model;

namespace StellarisAssistant.Board;

/// <summary>A species trait as the Adaptive Evolution pools see it: its tags decide the pools it's in.</summary>
public sealed record EvolutionTrait(string Key, string Name, int Cost, IReadOnlyList<string> Tags);

/// <summary>A trait the founder gained, from the roll log (Services' evolution_gains).</summary>
public sealed record EvolutionGainInput(string TraitKey, string GameDate, bool ByRoll);

/// <summary>The Adaptive Evolution tab: where the situation stands, every pool's traits, and the roll log.</summary>
public sealed record EvolutionBoard
{
  public required string FounderSpecies { get; init; }
  public required string Approach { get; init; }
  public required double Progress { get; init; }
  public required double Target { get; init; }
  public required double LastMonthProgress { get; init; }

  /// <summary>Months until the next roll at last month's pace; null when progress isn't moving.</summary>
  public required double? MonthsToRoll { get; init; }

  public required int RollsDone { get; init; }

  /// <summary>The pools a pending choice offers (labels), empty when none is waiting.</summary>
  public required IReadOnlyList<string> PendingChoices { get; init; }

  public required IReadOnlyList<EvolutionPool> Pools { get; init; }
  public required IReadOnlyList<EvolutionLogLine> Log { get; init; }
}

/// <summary>One of the choices a completed situation offers, with the traits it can roll.</summary>
/// <param name="Tag">The game's pool tag: pop_growth, leader, mammalian, random (Chaos), plasmic...</param>
/// <param name="IsSpeciesPool">A species-class pool: only offered while the empire holds that class's DNA.</param>
/// <param name="HasDna">For a species pool, the DNA is held now; always true for the others.</param>
/// <param name="EverRolled">For a species pool, the game's own flag that it was rolled from; null for the others (not saved).</param>
/// <param name="OfferedNow">A pending choice offers this pool.</param>
public sealed record EvolutionPool(
  string Tag,
  string Label,
  string Prompt,
  bool IsSpeciesPool,
  bool HasDna,
  bool? EverRolled,
  bool OfferedNow,
  IReadOnlyList<PoolTrait> Traits)
{
  /// <summary>Traits the founder doesn't have yet: what a roll from this pool can still give.</summary>
  public int Remaining => Traits.Count(t => !t.Owned && !t.NeedsGeneticAscension);
}

/// <param name="Owned">The founder species has it.</param>
/// <param name="NeedsGeneticAscension">Tagged genetic_ascension: rollable only once the empire can do advanced gene modding.</param>
/// <param name="GainedAt">When the log saw the founder gain it, if it did.</param>
public sealed record PoolTrait(string Key, string Name, int Cost, bool Owned, bool NeedsGeneticAscension, string? GainedAt);

/// <param name="Pools">The pools (labels) the trait is in: the roll that gave it used one of them.</param>
public sealed record EvolutionLogLine(string GameDate, string TraitKey, string Trait, bool ByRoll, IReadOnlyList<string> Pools);

/// <summary>
/// Builds the Adaptive Evolution tab from the save's situation and flags, the traits' tags and the roll log.
/// The pools follow event bio.1005 and the scripted effect add_random_trait_evopred: a pool is every trait
/// tagged with its tag plus organic and positive, minus special, cybernetic, presapient and drawbacks
/// traits; the general pools (and Chaos, which takes any tag) also leave out phenotype traits (tag
/// species); leader-only traits (individual) are left out for gestalts. Plasmic and Leviathan give fixed traits.
/// </summary>
public static class EvolutionBuilder
{
  private static readonly (string Tag, string Label, string Prompt)[] GeneralPools =
  [
    ("pop_growth", "Pop growth", "Our species needs to grow faster!"),
    ("pop_output", "Pop output", "Can we be made more productive?"),
    ("leader", "Leaders", "Our leaders need every advantage."),
    ("habitability", "Habitability", "We need to adapt to shifting climates."),
    ("upkeep", "Upkeep", "Reduce the upkeep required to sustain our people."),
  ];

  /// <summary>The species-class pools and the class codes whose DNA unlocks them (psionic: psionic portraits).</summary>
  private static readonly (string Tag, string Label)[] SpeciesPools =
  [
    ("humanoid", "Humanoid"), ("mammalian", "Mammalian"), ("reptilian", "Reptilian"), ("avian", "Avian"),
    ("arthropoid", "Arthropoid"), ("molluscoid", "Molluscoid"), ("fungoid", "Fungoid"), ("plantoid", "Plantoid"),
    ("lithoid", "Lithoid"), ("necroid", "Necroid"), ("aquatic", "Aquatic"), ("toxoid", "Toxoid"),
    ("psionic", "Psionic"), ("infernal", "Infernal"),
  ];

  /// <summary>Plasmic and Leviathan: fixed traits from special DNA (Leviathan's depends on which titan was harvested).</summary>
  private static readonly (string Tag, string Label, string Prompt, string[] Traits)[] SpecialPools =
  [
    ("plasmic", "Plasmic", "Stabilizing Plasmic DNA would be an impressive feat.", ["trait_plasmic"]),
    ("leviathan", "Leviathan", "What can the Titans of the galaxy teach us?", ["trait_drake_scaled", "trait_voidling", "trait_tiyanki"]),
  ];

  private static readonly string[] Excluded = ["special", "cybernetic", "presapient", "drawbacks"];

  public static string LabelOf(string tag) =>
    GeneralPools.FirstOrDefault(p => p.Tag == tag).Label
    ?? SpeciesPools.FirstOrDefault(p => p.Tag == tag).Label
    ?? SpecialPools.FirstOrDefault(p => p.Tag == tag).Label
    ?? (tag == "random" ? "Chaos" : tag);

  public static EvolutionBoard Build(AdaptiveEvolution evolution, IReadOnlyList<EvolutionTrait> traits, IReadOnlyList<EvolutionGainInput> gains, bool isGestalt)
  {
    var owned = evolution.FounderTraitKeys.ToHashSet(StringComparer.Ordinal);
    var gainedAt = gains.GroupBy(g => g.TraitKey).ToDictionary(g => g.Key, g => g.Min(x => x.GameDate)!, StringComparer.Ordinal);
    var pending = evolution.PendingChoices.ToHashSet(StringComparer.Ordinal);
    var dna = evolution.DnaPools.ToHashSet(StringComparer.Ordinal);
    var rolled = evolution.RolledSpeciesPools.ToHashSet(StringComparer.Ordinal);

    bool Base(EvolutionTrait t) =>
      t.Tags.Contains("organic") && t.Tags.Contains("positive") && !t.Tags.Any(Excluded.Contains) && !(isGestalt && t.Tags.Contains("individual"));

    // Plasmic and Leviathan add their trait outright, so genetic ascension doesn't hold them back.
    IReadOnlyList<PoolTrait> Members(IEnumerable<EvolutionTrait> members, bool special = false) => members
      .Select(t => new PoolTrait(t.Key, t.Name, t.Cost, owned.Contains(t.Key), !special && t.Tags.Contains("genetic_ascension"), gainedAt.GetValueOrDefault(t.Key)))
      .OrderBy(t => t.Owned)
      .ThenBy(t => t.Name, StringComparer.CurrentCultureIgnoreCase)
      .ToList();

    var pools = new List<EvolutionPool>();
    foreach (var (tag, label, prompt) in GeneralPools)
    {
      pools.Add(new EvolutionPool(tag, label, prompt, false, true, null, pending.Contains(tag),
        Members(traits.Where(t => Base(t) && t.Tags.Contains(tag) && !t.Tags.Contains("species")))));
    }

    foreach (var (tag, label) in SpeciesPools)
    {
      pools.Add(new EvolutionPool(tag, label, $"{label} DNA", true, dna.Contains(tag), rolled.Contains(tag), pending.Contains(tag),
        Members(traits.Where(t => Base(t) && t.Tags.Contains(tag)))));
    }

    var byKey = traits.ToDictionary(t => t.Key, StringComparer.Ordinal);
    foreach (var (tag, label, prompt, keys) in SpecialPools)
    {
      var members = keys.Select(k => byKey.GetValueOrDefault(k) ?? new EvolutionTrait(k, k, 0, [])).ToList();
      pools.Add(new EvolutionPool(tag, label, prompt, false, true, null, pending.Contains(tag), Members(members, special: true)));
    }

    // Chaos last: it can roll almost any trait, so it's by far the longest list.
    pools.Add(new EvolutionPool("random", "Chaos", "Embrace the chaos - let our instincts guide us!", false, true, null, pending.Contains("random"),
      Members(traits.Where(t => Base(t) && !t.Tags.Contains("species")))));

    // Each logged trait with the pools it could have come from (Chaos only when no named pool has it).
    var log = gains
      .OrderBy(g => g.GameDate, StringComparer.Ordinal)
      .Select(g =>
      {
        var from = pools.Where(p => p.Tag != "random" && p.Traits.Any(t => t.Key == g.TraitKey)).Select(p => p.Label).ToList();
        if (from.Count == 0 && pools.Single(p => p.Tag == "random").Traits.Any(t => t.Key == g.TraitKey))
        {
          from.Add("Chaos");
        }

        return new EvolutionLogLine(g.GameDate, g.TraitKey, byKey.GetValueOrDefault(g.TraitKey)?.Name ?? g.TraitKey, g.ByRoll, from);
      })
      .ToList();

    var remaining = evolution.Target - evolution.Progress;
    return new EvolutionBoard
    {
      FounderSpecies = evolution.FounderSpecies,
      Approach = evolution.Approach,
      Progress = evolution.Progress,
      Target = evolution.Target,
      LastMonthProgress = evolution.LastMonthProgress,
      MonthsToRoll = evolution.LastMonthProgress > 0 && remaining > 0 ? Math.Ceiling(remaining / evolution.LastMonthProgress) : remaining <= 0 ? 0 : null,
      RollsDone = evolution.RollsDone,
      PendingChoices = evolution.PendingChoices.Select(LabelOf).ToList(),
      Pools = pools,
      Log = log,
    };
  }
}
