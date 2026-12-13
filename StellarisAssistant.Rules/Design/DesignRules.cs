using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Design;

/// <summary>A choice a picker offers. Blocked ones are shown but can't be picked, with the reasons why.</summary>
/// <param name="Cost">Points it uses: ethics points, civic points or trait points (negative traits give points back).</param>
/// <param name="Unchecked">Conditions on it this design can't check (portrait class...).</param>
public sealed record DesignOption(string Key, string Name, int Cost, bool IsBlocked, IReadOnlyList<string> Reasons, IReadOnlyList<string> Unchecked);

public enum DesignIssueLevel
{
  Error,
  Warning,
  Note,
}

/// <param name="Area">Ethics, Authority, Origin, Civics, Species or Second species.</param>
public sealed record DesignIssue(DesignIssueLevel Level, string Area, string Message);

/// <summary>Trait points and picks for one species: what its archetype allows, and what its traits use.</summary>
public sealed record TraitBudget(int Used, int Available, int Picks, int MaxPicks)
{
  public int Left => Available - Used;
}

/// <summary>
/// The empire designer's rules, from the game's own definitions: ethics points and axes, authority,
/// origin and civic requirements (potential hides an option, possible blocks it), civic points, and
/// species traits (points, picks, archetype, opposites, allowed and forbidden origins/civics/ethics).
/// </summary>
public sealed class DesignRules(DesignCatalog catalog)
{
  public DesignCatalog Catalog => catalog;

  public DesignFacts Facts(EmpireDesign design, IEnumerable<string>? civics = null, string? origin = null, string? authority = null) => new(
    design.Ethics.ToHashSet(StringComparer.Ordinal),
    authority ?? design.Authority,
    (civics ?? design.Civics).ToHashSet(StringComparer.Ordinal),
    origin ?? design.Origin,
    design.Species.Archetype,
    design.Species.Traits.Concat(ForcedTraits(design, secondary: false)).ToHashSet(StringComparer.Ordinal),
    design.IsNomadic);

  // ---------------------------------------------------------------- Points

  public int EthicsSpent(EmpireDesign design) => design.Ethics.Sum(e => catalog.Ethics.TryGetValue(e, out var ethic) ? ethic.Cost : 0);

  public int CivicPointsAvailable(EmpireDesign design) =>
    DesignCatalog.BaseCivicPoints
    + (design.Origin is { } o && catalog.Origins.TryGetValue(o, out var origin) ? origin.CivicPointsAdd : 0)
    + design.Civics.Sum(c => catalog.Civics.TryGetValue(c, out var civic) ? civic.CivicPointsAdd : 0);

  public int CivicPointsUsed(EmpireDesign design) => design.Civics.Sum(c => catalog.Civics.TryGetValue(c, out var civic) ? civic.Cost : 1);

  /// <summary>
  /// A species' trait points and picks. The traits its origin and civics add are paid for like picked
  /// ones (Malleable Genes costs Evolutionary Predators 6 points; Aquatic costs Anglers 2), and their
  /// modifiers add points and picks for its archetype (Overtuned, Natural Design, Evolutionary Predators).
  /// </summary>
  public TraitBudget Budget(EmpireDesign design, bool secondary)
  {
    var species = secondary ? design.SecondarySpecies ?? SpeciesDesign.Empty : design.Species;
    var archetype = DesignCatalog.Archetype(species.Archetype);
    var traits = species.Traits.Concat(ForcedTraits(design, secondary)).Distinct(StringComparer.Ordinal)
      .Select(t => catalog.Traits.GetValueOrDefault(t)).OfType<TraitDef>().ToList();
    var sources = Sources(design).ToList();
    int Add(Func<GovernmentDef, IReadOnlyDictionary<string, int>?> adds) =>
      sources.Sum(g => adds(g) is { } byArchetype ? ModifierArchetypes(species.Archetype).Sum(a => byArchetype.GetValueOrDefault(a)) : 0);

    return new TraitBudget(
      traits.Sum(t => t.Cost),
      archetype.TraitPoints + Add(g => g.TraitPointsAdd),
      traits.Count(t => t.Cost != 0),
      archetype.MaxTraits + Add(g => g.TraitPicksAdd));
  }

  /// <summary>
  /// The modifier prefixes that reach a species class: BIOLOGICAL_ covers lithoids too ("Organic
  /// Species" in game, and lithoids take the organic traits); ROBOT_ is the machine species' own.
  /// </summary>
  private static IEnumerable<string> ModifierArchetypes(string archetype) => archetype switch
  {
    "BIOLOGICAL" or "LITHOID" => ["BIOLOGICAL"],
    "MACHINE" => ["ROBOT"],
    _ => [archetype],
  };

  /// <summary>Traits the origin and civics put on a species. They're part of it and cost points like picked ones.</summary>
  public IReadOnlyList<string> ForcedTraits(EmpireDesign design, bool secondary) =>
    Sources(design)
      .SelectMany(g => secondary ? g.SecondarySpeciesTraits ?? [] : g.ForcedTraits)
      .Distinct(StringComparer.Ordinal)
      .ToList();

  /// <summary>The origin and civics that add a second starting species.</summary>
  public IReadOnlyList<GovernmentDef> SecondarySpeciesSources(EmpireDesign design) =>
    Sources(design).Where(g => g.GrantsSecondarySpecies).ToList();

  private IEnumerable<GovernmentDef> Sources(EmpireDesign design)
  {
    if (design.Origin is { } o && catalog.Origins.TryGetValue(o, out var origin))
    {
      yield return origin;
    }

    foreach (var civic in design.Civics)
    {
      if (catalog.Civics.TryGetValue(civic, out var def))
      {
        yield return def;
      }
    }
  }

  // ---------------------------------------------------------------- Options

  /// <summary>Every ethic, blocked when its axis is taken, the points don't cover it, or Gestalt Consciousness is involved.</summary>
  public IReadOnlyList<DesignOption> EthicOptions(EmpireDesign design)
  {
    var chosen = design.Ethics.Select(e => catalog.Ethics.GetValueOrDefault(e)).OfType<EthicDef>().ToList();
    return catalog.Ethics.Values
      .Where(e => e.IsPickable && !design.Ethics.Contains(e.Key))
      .OrderBy(e => e.Category).ThenBy(e => e.Cost).ThenBy(e => e.Name)
      .Select(e =>
      {
        var reasons = new List<string>();
        var left = DesignCatalog.EthicsPoints - chosen.Sum(c => c.Cost);
        if (chosen.FirstOrDefault(c => c.Category == e.Category) is { } sameAxis)
        {
          reasons.Add(sameAxis.Name.Replace("Fanatic ", "").Replace("Absolute ", "") == e.Name.Replace("Fanatic ", "").Replace("Absolute ", "")
            ? $"replaces {sameAxis.Name}: one per axis"
            : $"opposite of {sameAxis.Name}");
        }
        else if (e.Cost > left)
        {
          reasons.Add($"costs {e.Cost} points, {Math.Max(0, left)} left");
        }

        if (IsGestalt(e.Key) ? chosen.Count > 0 : chosen.Any(c => IsGestalt(c.Key)))
        {
          reasons.Add("Gestalt Consciousness is the only ethic of a gestalt empire");
        }

        if (reasons.Count == 0)
        {
          reasons.AddRange(Conflicts(design, design with { Ethics = [.. design.Ethics, e.Key] }));
        }

        if (reasons.Count == 0 && OriginMisfit(design, design with { Ethics = [.. design.Ethics, e.Key] }) is { } misfit)
        {
          reasons.Add(misfit);
        }

        return new DesignOption(e.Key, e.Name, e.Cost, reasons.Count > 0, reasons, []);
      })
      .ToList();
  }

  /// <summary>Authorities, blocked when they break a choice made, or leave the origin's requirements unmeetable.</summary>
  public IReadOnlyList<DesignOption> AuthorityOptions(EmpireDesign design) =>
    WithConflicts(Governments(catalog.Authorities.Values, g => Facts(design, authority: g.Key), design.Authority),
      key => design with { Authority = key }, design, design.Authority)
      .Select(o => o.IsBlocked || o.Key == design.Authority || OriginMisfit(design, design with { Authority = o.Key }) is not { } misfit
        ? o
        : o with { IsBlocked = true, Reasons = [misfit] })
      .ToList();

  /// <summary>
  /// Origins, judged as for an empire that has none yet: an origin whose potential asks for an origin
  /// (the story variants of Under One Rule, given by events) is never offered at creation. The origin is
  /// picked before ethics and authority, so one that asks for ethics or an authority not picked yet is
  /// offered when some ethics and authority still open would meet it (Lost Makers before Gestalt
  /// Consciousness and Machine Intelligence); picking it then narrows those choices.
  /// </summary>
  public IReadOnlyList<DesignOption> OriginOptions(EmpireDesign design)
  {
    var open = Open(design);
    var options = Governments(catalog.Origins.Values, _ => Facts(design) with { Origin = null }, design.Origin);
    if (open)
    {
      // Origins the open choices could still satisfy: hidden or blocked only for want of ethics or an authority.
      var listed = options.Select(o => o.Key).ToHashSet(StringComparer.Ordinal);
      options = options
        .Select(o => o.IsBlocked && o.Key != design.Origin && FitsOpenChoices(design, o.Key) ? o with { IsBlocked = false, Reasons = [] } : o)
        .Concat(catalog.Origins.Values
          .Where(g => g.IsPlayable && !listed.Contains(g.Key) && FitsOpenChoices(design, g.Key))
          .Select(g => new DesignOption(g.Key, g.Name, g.Cost, false, [], [])))
        .OrderBy(o => o.Name, StringComparer.CurrentCultureIgnoreCase)
        .ToList();
    }

    return WithConflicts(options, key => design with { Origin = key }, design, design.Origin);
  }

  // ---------------------------------------------------------------- Fitting the origin

  /// <summary>Whether the ethics or the authority are still to be picked.</summary>
  private bool Open(EmpireDesign design) => design.Authority is null || EthicsSpent(design) < DesignCatalog.EthicsPoints;

  private IReadOnlyList<IReadOnlySet<string>>? _ethicSets;

  /// <summary>Every full set of ethics the designer allows: 3 points, one per axis (Gestalt Consciousness alone).</summary>
  private IReadOnlyList<IReadOnlySet<string>> EthicSets => _ethicSets ??= BuildEthicSets();

  private List<IReadOnlySet<string>> BuildEthicSets()
  {
    var ethics = catalog.Ethics.Values.Where(e => e.IsPickable).OrderBy(e => e.Key, StringComparer.Ordinal).ToList();
    var sets = new List<IReadOnlySet<string>>();
    void Add(int from, List<EthicDef> chosen, int points)
    {
      if (points == DesignCatalog.EthicsPoints)
      {
        sets.Add(chosen.Select(c => c.Key).ToHashSet(StringComparer.Ordinal));
        return;
      }

      for (var i = from; i < ethics.Count; i++)
      {
        var e = ethics[i];
        if (points + e.Cost <= DesignCatalog.EthicsPoints && chosen.All(c => c.Category != e.Category))
        {
          chosen.Add(e);
          Add(i + 1, chosen, points + e.Cost);
          chosen.RemoveAt(chosen.Count - 1);
        }
      }
    }

    Add(0, [], 0);
    return sets;
  }

  /// <summary>
  /// The ethics-and-authority pairs that could finish the design, keeping what's picked, with the facts each
  /// gives (origin left out, as origins are judged). The same for every origin, so worked out once per design.
  /// </summary>
  private readonly Dictionary<string, List<(IReadOnlySet<string> Ethics, string Authority, DesignFacts Facts)>> _finishes = new(StringComparer.Ordinal);

  private readonly Dictionary<string, bool> _fits = new(StringComparer.Ordinal);

  private static string OpenKey(EmpireDesign design) => string.Join("|",
    design.Species.Archetype,
    string.Join(",", design.Species.Traits.Order(StringComparer.Ordinal)),
    string.Join(",", design.Civics.Order(StringComparer.Ordinal)),
    string.Join(",", design.Ethics.Order(StringComparer.Ordinal)),
    design.Authority ?? "");

  private List<(IReadOnlySet<string> Ethics, string Authority, DesignFacts Facts)> Finishes(EmpireDesign design)
  {
    var key = OpenKey(design);
    if (_finishes.TryGetValue(key, out var cached))
    {
      return cached;
    }

    var authorities = design.Authority is { } picked
      ? catalog.Authorities.Values.Where(a => a.Key == picked)
      : catalog.Authorities.Values.Where(a => a.IsPlayable);
    var ethicSets = EthicSets.Where(s => design.Ethics.All(s.Contains)).ToList();
    var finishes = new List<(IReadOnlySet<string>, string, DesignFacts)>();
    foreach (var authority in authorities)
    {
      foreach (var ethics in ethicSets)
      {
        finishes.Add((ethics, authority.Key, Facts(design with { Ethics = [.. ethics], Authority = authority.Key, Origin = null })));
      }
    }

    return _finishes[key] = finishes;
  }

  /// <summary>
  /// The ways to finish the design's ethics and authority, keeping what's picked, so that the origin and
  /// the authority both have their requirements met. Lazy, so a yes/no question stops at the first.
  /// </summary>
  private IEnumerable<(IReadOnlySet<string> Ethics, string Authority)> Completions(EmpireDesign design, string origin)
  {
    if (!catalog.Origins.TryGetValue(origin, out var o))
    {
      yield break;
    }

    foreach (var (ethics, authority, facts) in Finishes(design))
    {
      if (Unmet(o, facts).Count == 0 && Unmet(catalog.Authorities[authority], facts with { Origin = origin }).Count == 0)
      {
        yield return (ethics, authority);
      }
    }
  }

  private bool FitsOpenChoices(EmpireDesign design, string origin)
  {
    var key = OpenKey(design) + "|" + origin;
    if (!_fits.TryGetValue(key, out var fits))
    {
      // Most origins that fail, fail on something ethics and authority can't change (species class,
      // nomads, civics): rule those out at once rather than trying every finish.
      var o = catalog.Origins.GetValueOrDefault(origin);
      var facts = Facts(design) with { Origin = null };
      fits = o is not null
        && Open(o.Potential, facts) != TriState.False
        && Open(o.Possible, facts) != TriState.False
        && Completions(design, origin).Any();
      _fits[key] = fits;
    }

    return fits;
  }

  /// <summary>
  /// A requirement block judged with the ethics and authority left open: False when it fails whatever they
  /// turn out to be, True when it holds whatever, otherwise Unknown. A block with a DLC limit is Unknown.
  /// </summary>
  private TriState Open(JsonArray? block, DesignFacts facts)
  {
    if (block is null || block.Count == 0)
    {
      return TriState.True;
    }

    var result = TriState.True;
    foreach (var entry in block.OfType<JsonObject>())
    {
      var state = OpenEntry(entry, facts);
      if (state == TriState.False)
      {
        return TriState.False;
      }

      if (state == TriState.Unknown)
      {
        result = TriState.Unknown;
      }
    }

    return result;
  }

  private TriState OpenEntry(JsonObject entry, DesignFacts facts)
  {
    var key = (string?)entry["k"] ?? string.Empty;
    var value = entry["v"] as JsonArray;
    switch (key)
    {
      case "text" or "":
        return TriState.True;
      case "limit" or "ethics" or "authority":
        return TriState.Unknown;
      case "AND" when value is not null:
        return Open(value, facts);
      case "OR" when value is not null:
      {
        var states = value.OfType<JsonObject>().Where(e => (string?)e["k"] is not ("text" or null)).Select(e => OpenEntry(e, facts)).ToList();
        return states.Count == 0 || states.Contains(TriState.True) ? TriState.True : states.Contains(TriState.Unknown) ? TriState.Unknown : TriState.False;
      }
      case "NOT" or "NOR" when value is not null:
      {
        var states = value.OfType<JsonObject>().Where(e => (string?)e["k"] is not ("text" or null)).Select(e => OpenEntry(e, facts)).ToList();
        return states.Contains(TriState.True) ? TriState.False : states.Contains(TriState.Unknown) ? TriState.Unknown : TriState.True;
      }
      default:
        // Anything else doesn't depend on ethics or authority: judge it as it stands.
        return Requirements.Evaluate(new JsonArray(entry.DeepClone()), facts, Wording).IsMet ? TriState.True : TriState.False;
    }
  }

  /// <summary>
  /// Why a pick leaves no way to finish the ethics and authority that suits the origin; null when there
  /// still is one, when there's no origin, or when the picks before it didn't suit the origin either (then
  /// it isn't this pick's doing, and the design check says what's wrong).
  /// </summary>
  private string? OriginMisfit(EmpireDesign before, EmpireDesign after)
  {
    if (after.Origin is not { } origin || !catalog.Origins.TryGetValue(origin, out var o)
        || FitsOpenChoices(after, origin) || !FitsOpenChoices(before, origin))
    {
      return null;
    }

    var reasons = Unmet(o, Facts(after) with { Origin = null });
    return reasons.Count > 0 ? $"{o.Name} {reasons[0]}" : $"doesn't fit {o.Name}";
  }

  /// <summary>
  /// What the origin decides for the ethics and authority still open: the ethics every way of finishing the
  /// design has (Gestalt Consciousness for Lost Makers), and the authority when only one fits. When the
  /// picks already made can't suit the origin, they're cleared down to what it decides.
  /// </summary>
  public (IReadOnlyList<string> Ethics, string? Authority) FitToOrigin(EmpireDesign design)
  {
    if (design.Origin is not { } origin || !catalog.Origins.ContainsKey(origin))
    {
      return (design.Ethics, design.Authority);
    }

    var fits = Completions(design, origin).ToList();
    var ethics = design.Ethics.ToList();
    var authority = design.Authority;
    if (fits.Count == 0)
    {
      // The picks so far don't suit the origin: start the ethics and authority over from what it allows.
      fits = Completions(design with { Ethics = [], Authority = null }, origin).ToList();
      if (fits.Count == 0)
      {
        return (design.Ethics, design.Authority); // nothing suits it: the design check says why
      }

      ethics = [];
      authority = null;
    }

    var always = fits.Skip(1).Aggregate(new HashSet<string>(fits[0].Ethics, StringComparer.Ordinal), (all, f) => { all.IntersectWith(f.Ethics); return all; });
    ethics.AddRange(always.Where(e => !ethics.Contains(e)).OrderBy(e => e, StringComparer.Ordinal));
    if (authority is null && fits.Select(f => f.Authority).Distinct().Count() == 1)
    {
      authority = fits[0].Authority;
    }

    return (ethics, authority);
  }

  /// <summary>
  /// What picking something would break among the choices already made: requirements of the authority,
  /// origin and civics that hold now and would fail after. Requirements that already fail don't count,
  /// so building a design up in any order works (a civic waiting for its ethic isn't the new pick's fault).
  /// </summary>
  public IReadOnlyList<string> Conflicts(EmpireDesign before, EmpireDesign after)
  {
    var conflicts = new List<string>();
    void Compare(string? key, IReadOnlyDictionary<string, GovernmentDef> all, Func<EmpireDesign, DesignFacts> facts)
    {
      if (key is null || !all.TryGetValue(key, out var g))
      {
        return;
      }

      var had = Unmet(g, facts(before));
      conflicts.AddRange(Unmet(g, facts(after)).Except(had).Select(reason => $"{g.Name} {reason}"));
    }

    Compare(after.Authority, catalog.Authorities, d => Facts(d));
    Compare(after.Origin, catalog.Origins, d => Facts(d) with { Origin = null });
    foreach (var civic in after.Civics)
    {
      Compare(civic, catalog.Civics, d => Facts(d, civics: d.Civics.Where(c => c != civic)));
    }

    return conflicts.Distinct().ToList();
  }

  private List<string> Unmet(GovernmentDef g, DesignFacts facts) =>
    Requirements.Evaluate(g.Potential, facts, Wording).Unmet.Concat(Requirements.Evaluate(g.Possible, facts, Wording).Unmet).ToList();

  /// <summary>Options that would break a choice already made are blocked, with the conflict as the reason.</summary>
  private IReadOnlyList<DesignOption> WithConflicts(IReadOnlyList<DesignOption> options, Func<string, EmpireDesign> pick, EmpireDesign design, string? current) =>
    options.Select(o =>
    {
      if (o.IsBlocked || o.Key == current)
      {
        return o;
      }

      var conflicts = Conflicts(design, pick(o.Key)).Where(c => !c.StartsWith(catalog.Name(o.Key) + " ", StringComparison.Ordinal)).ToList();
      return conflicts.Count == 0 ? o : o with { IsBlocked = true, Reasons = conflicts };
    }).ToList();

  public IReadOnlyList<DesignOption> CivicOptions(EmpireDesign design)
  {
    var left = CivicPointsAvailable(design) - CivicPointsUsed(design);
    var options = Governments(
        catalog.Civics.Values.Where(c => !design.Civics.Contains(c.Key)),
        g => Facts(design, civics: design.Civics.Where(c => c != g.Key)),
        current: null);
    return WithConflicts(options, key => design with { Civics = [.. design.Civics, key] }, design, current: null)
      .Select(o => !o.IsBlocked && o.Cost > left
        ? o with { IsBlocked = true, Reasons = [.. o.Reasons, left <= 0 ? "no civic points left" : $"costs {o.Cost} civic points, {left} left"] }
        : o)
      .ToList();
  }

  /// <summary>
  /// Requirement-checked options: unplayable ones, and ones whose potential fails, aren't offered; ones
  /// whose possible fails are offered blocked. <paramref name="current"/> stays listed whatever it fails,
  /// so a select can still show it.
  /// </summary>
  private List<DesignOption> Governments(IEnumerable<GovernmentDef> all, Func<GovernmentDef, DesignFacts> facts, string? current)
  {
    var options = new List<DesignOption>();
    foreach (var g in all)
    {
      var f = facts(g);
      var potential = Requirements.Evaluate(g.Potential, f, Wording);
      if ((!g.IsPlayable || !potential.IsMet) && g.Key != current)
      {
        continue;
      }

      var possible = Requirements.Evaluate(g.Possible, f, Wording);
      var reasons = (g.IsPlayable ? [] : new List<string> { "not playable" }).Concat(potential.Unmet).Concat(possible.Unmet).ToList();
      options.Add(new DesignOption(g.Key, g.Name, g.Cost, reasons.Count > 0, reasons, potential.Unchecked.Concat(possible.Unchecked).Distinct().ToList()));
    }

    return options.OrderBy(o => o.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
  }

  /// <summary>Traits a species can take at creation, for its archetype; blocked by points, picks, opposites and the design's choices.</summary>
  public IReadOnlyList<DesignOption> TraitOptions(EmpireDesign design, bool secondary)
  {
    var species = secondary ? design.SecondarySpecies ?? SpeciesDesign.Empty : design.Species;
    var forced = ForcedTraits(design, secondary).ToHashSet(StringComparer.Ordinal);
    var budget = Budget(design, secondary);
    // The origin's traits are the species' too: a pick can't be their opposite (Adaptive Mutations with Malleable Genes).
    var chosen = species.Traits.Concat(forced).Select(t => catalog.Traits.GetValueOrDefault(t)).OfType<TraitDef>().ToList();

    return catalog.Traits.Values
      .Where(t => t.IsInitial && !t.IsPreference && t.Archetypes.Contains(species.Archetype) && !forced.Contains(t.Key) && !species.Traits.Contains(t.Key))
      .Select(t =>
      {
        var reasons = Limits(t, design, chosen).ToList();
        if (t.Cost > 0 && t.Cost > budget.Left)
        {
          reasons.Add($"costs {t.Cost} points, {Math.Max(0, budget.Left)} left");
        }

        if (t.Cost != 0 && budget.Picks >= budget.MaxPicks)
        {
          reasons.Add($"at most {budget.MaxPicks} traits");
        }

        return new DesignOption(t.Key, t.Name, t.Cost, reasons.Count > 0, reasons, []);
      })
      .OrderBy(o => o.Name, StringComparer.CurrentCultureIgnoreCase)
      .ToList();
  }

  // ---------------------------------------------------------------- World preference

  /// <summary>
  /// The world preference the origin sets for the founder species (Void Dwellers: habitats; Shattered
  /// Ring: ring world...), or null: the species class's own version when it has one (a machine gets the
  /// machine Habitat Preference). A second species picks its own.
  /// </summary>
  public string? ForcedPreference(EmpireDesign design, bool secondary)
  {
    // A nomadic empire's founder species lives on arkships: the game gives it Arkship Preference.
    if (!secondary && design.IsNomadic && catalog.Traits.ContainsKey(ArkPreference))
    {
      return ArkPreference;
    }

    if (secondary || design.Origin is not { } o || !catalog.Origins.TryGetValue(o, out var origin) || origin.Preference is not { } planetClass)
    {
      return null;
    }

    var matches = catalog.Traits.Values.Where(t => t.IsPreference && t.PreferredClasses.Contains(planetClass)).ToList();
    return (matches.FirstOrDefault(t => t.Archetypes.Contains(design.Species.Archetype)) ?? matches.FirstOrDefault())?.Key;
  }

  private const string ArkPreference = "trait_pc_ark_preference";

  /// <summary>Whether a species of this archetype picks a world preference (organics and lithoids a climate; machines Wet, Dry or Cold).</summary>
  public bool HasPreference(SpeciesDesign species) =>
    catalog.Traits.Values.Any(t => t.IsPickablePreference && t.Archetypes.Contains(species.Archetype));

  /// <summary>The world preferences the designer offers this species: the climates, unless the origin sets one.</summary>
  public IReadOnlyList<DesignOption> PreferenceOptions(EmpireDesign design, bool secondary)
  {
    var species = secondary ? design.SecondarySpecies ?? SpeciesDesign.Empty : design.Species;
    if (ForcedPreference(design, secondary) is not null)
    {
      return [];
    }

    return catalog.Traits.Values
      .Where(t => t.IsPickablePreference && t.Archetypes.Contains(species.Archetype))
      .Select(t => new DesignOption(t.Key, t.Name, t.Cost, false, [], []))
      .OrderBy(o => o.Name, StringComparer.CurrentCultureIgnoreCase)
      .ToList();
  }

  /// <summary>The founder species' traits as the game would see them: picked, forced, and the preference an origin sets.</summary>
  public IReadOnlySet<string> FounderTraits(EmpireDesign design)
  {
    var traits = design.Species.Traits.Concat(ForcedTraits(design, secondary: false)).ToHashSet(StringComparer.Ordinal);
    if (ForcedPreference(design, secondary: false) is { } preference)
    {
      traits.Add(preference);
    }

    return traits;
  }

  // ---------------------------------------------------------------- Tradition trees and ascension perks

  /// <summary>
  /// Trees that fit slot <paramref name="slot"/> (0-based) of <paramref name="trees"/>: playable, not in
  /// another slot, and not ruled out by the design or the plan's perks (an ascension tree needs its path
  /// perk somewhere in the plan). Conditions only the game can settle don't rule a tree out.
  /// </summary>
  public IReadOnlyList<DesignOption> TreeOptions(EmpireDesign design, IReadOnlyList<string> trees, IReadOnlyList<string> perks, int slot)
  {
    var facts = new PlanFacts(design, Filled(perks), trees.Where((key, i) => i != slot && key.Length > 0).ToList(), Filled(trees.Take(slot)).Count, FounderTraits(design));
    return Unlocks(catalog.TraditionTrees.Values.Where(t => t.IsPlayable), facts, trees, slot);
  }

  /// <summary>
  /// Perks that fit slot <paramref name="slot"/> (0-based) of <paramref name="perks"/>: the perks in earlier
  /// slots count as taken, so a perk that needs three perks first only fits from the fourth slot on.
  /// </summary>
  public IReadOnlyList<DesignOption> PerkOptions(EmpireDesign design, IReadOnlyList<string> trees, IReadOnlyList<string> perks, int slot)
  {
    var facts = new PlanFacts(design, Filled(perks.Take(slot)), Filled(trees), TreesBeforePerks(trees), FounderTraits(design));
    return Unlocks(catalog.AscensionPerks.Values.Where(p => p.IsPlayable), facts, perks, slot);
  }

  /// <summary>
  /// How many trees count as adopted when a perk is weighed (num_tradition_categories). The plan doesn't
  /// say when each perk comes between the trees, so: the planned trees, leaving out ascension trees
  /// (they come after their path perk), and at most one fewer than the slots. A path perk needs a free
  /// slot for its tree (fewer than 7 trees adopted); counting all 7 planned trees ruled it out of every
  /// full plan, though it's normally taken early. ValidateStrategy checks the slot is really there.
  /// </summary>
  private int TreesBeforePerks(IEnumerable<string> trees) =>
    Math.Min(RegularTrees(trees), PlanStrategy.TreeSlots - 1);

  private int RegularTrees(IEnumerable<string> trees) =>
    Filled(trees).Count(t => !(catalog.TraditionTrees.TryGetValue(t, out var tree) && tree.IsAscension));

  private List<DesignOption> Unlocks(IEnumerable<UnlockDef> all, PlanFacts facts, IReadOnlyList<string> slots, int slot)
  {
    var taken = slots.Where((key, i) => i != slot && key.Length > 0).ToHashSet(StringComparer.Ordinal);
    var options = new List<DesignOption>();
    foreach (var unlock in all.Where(u => !taken.Contains(u.Key)))
    {
      var verdict = Check(unlock, facts with { Subject = unlock.Key });
      if (!verdict.IsFalse || (slot < slots.Count && slots[slot] == unlock.Key))
      {
        options.Add(new DesignOption(unlock.Key, unlock.Name, 0, verdict.IsFalse, verdict.Reasons, []));
      }
    }

    return options.OrderBy(o => o.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
  }

  private TriggerResult Check(UnlockDef unlock, PlanFacts facts)
  {
    var potential = CountryTriggers.Evaluate(unlock.Potential, facts, catalog);
    if (potential.IsFalse)
    {
      return potential;
    }

    var possible = CountryTriggers.Evaluate(unlock.Possible, facts, catalog);
    if (possible.IsFalse)
    {
      return possible;
    }

    var adopt = CountryTriggers.Evaluate(unlock.AdoptPossible, facts, catalog);
    if (adopt.IsFalse)
    {
      return adopt;
    }

    return new(new[] { potential.State, possible.State, adopt.State }.Contains(TriState.Unknown) ? TriState.Unknown : TriState.True, []);
  }

  /// <summary>The plan's trees and perks that don't fit where they are.</summary>
  public IReadOnlyList<DesignIssue> ValidateStrategy(EmpireDesign design, PlanStrategy strategy)
  {
    var issues = new List<DesignIssue>();
    var trees = strategy.Traditions.Select(t => t.Tree).ToList();
    var perks = strategy.AscensionPerks.Select(p => p.Perk).ToList();

    for (var i = 0; i < trees.Count; i++)
    {
      if (catalog.TraditionTrees.TryGetValue(trees[i], out var tree))
      {
        var facts = new PlanFacts(design, perks, trees.Where((_, j) => j != i).ToList(), i, FounderTraits(design), trees[i]);
        if (Check(tree, facts) is { IsFalse: true } verdict)
        {
          issues.Add(new(DesignIssueLevel.Error, "Traditions", $"{tree.Name}: {Reasons(verdict)}."));
        }
      }
    }

    if (trees.Count > PlanStrategy.TreeSlots)
    {
      issues.Add(new(DesignIssueLevel.Warning, "Traditions", $"{trees.Count} tradition trees planned; a game finishes {PlanStrategy.TreeSlots}."));
    }

    for (var i = 0; i < perks.Count; i++)
    {
      if (catalog.AscensionPerks.TryGetValue(perks[i], out var perk))
      {
        var facts = new PlanFacts(design, perks.Take(i).ToList(), trees, TreesBeforePerks(trees), FounderTraits(design), perks[i]);
        if (Check(perk, facts) is { IsFalse: true } verdict)
        {
          issues.Add(new(DesignIssueLevel.Error, "Ascension perks", $"{perk.Name} (perk {i + 1}): {Reasons(verdict)}."));
        }
        else if (perk.IsPath && RegularTrees(trees) >= PlanStrategy.TreeSlots)
        {
          // Its ascension tree takes one of the slots, so one of the planned trees has to go.
          issues.Add(new(DesignIssueLevel.Error, "Ascension perks",
            $"{perk.Name} (perk {i + 1}): its ascension tree needs one of the {PlanStrategy.TreeSlots} tradition slots, so plan at most {PlanStrategy.TreeSlots - 1} other trees."));
        }
      }
    }

    if (perks.Count > PlanStrategy.PerkSlots)
    {
      issues.Add(new(DesignIssueLevel.Warning, "Ascension perks", $"{perks.Count} perks planned; an empire takes {PlanStrategy.PerkSlots}."));
    }

    return issues;
  }

  private static string Reasons(TriggerResult verdict) => verdict.Reasons.Count > 0 ? string.Join("; ", verdict.Reasons) : "doesn't fit this empire";

  private static List<string> Filled(IEnumerable<string> keys) => keys.Where(k => k.Length > 0).ToList();

  /// <summary>Why a trait doesn't fit the design: opposites among the species' traits, and its origin/civic/ethic limits.</summary>
  private IEnumerable<string> Limits(TraitDef trait, EmpireDesign design, IEnumerable<TraitDef> others)
  {
    foreach (var other in others.Where(o => o.Key != trait.Key && (trait.Opposites.Contains(o.Key) || o.Opposites.Contains(trait.Key))))
    {
      yield return $"opposite of {other.Name}";
    }

    if (trait.AllowedOrigins.Count > 0 && (design.Origin is null || !trait.AllowedOrigins.Contains(design.Origin)))
    {
      yield return $"needs the origin {Names(trait.AllowedOrigins)}";
    }

    if (design.Origin is { } origin && trait.ForbiddenOrigins.Contains(origin))
    {
      yield return $"not with {catalog.Name(origin)}";
    }

    if (trait.AllowedCivics.Count > 0 && !trait.AllowedCivics.Any(design.Civics.Contains))
    {
      yield return $"needs {Names(trait.AllowedCivics)}";
    }

    foreach (var civic in trait.ForbiddenCivics.Where(design.Civics.Contains))
    {
      yield return $"not with {catalog.Name(civic)}";
    }

    if (trait.AllowedEthics.Count > 0 && !trait.AllowedEthics.Any(design.Ethics.Contains))
    {
      yield return $"needs {Names(trait.AllowedEthics)}";
    }

    foreach (var ethic in trait.ForbiddenEthics.Where(design.Ethics.Contains))
    {
      yield return $"not with {catalog.Name(ethic)}";
    }
  }

  // ---------------------------------------------------------------- Validation

  /// <summary>Everything wrong with the design (errors), missing from it (warnings), and what this check can't see (notes).</summary>
  /// <summary>The design's issues and, with a strategy, its trees' and perks' too.</summary>
  public IReadOnlyList<DesignIssue> Validate(EmpireDesign design, PlanStrategy strategy) =>
    [.. Validate(design), .. ValidateStrategy(design, strategy)];

  public IReadOnlyList<DesignIssue> Validate(EmpireDesign design)
  {
    var issues = new List<DesignIssue>();
    void Add(DesignIssueLevel level, string area, string message) => issues.Add(new(level, area, message));

    // Ethics
    var ethics = design.Ethics.Select(e => catalog.Ethics.GetValueOrDefault(e)).OfType<EthicDef>().ToList();
    foreach (var unknown in design.Ethics.Where(e => !catalog.Ethics.ContainsKey(e)))
    {
      Add(DesignIssueLevel.Warning, "Ethics", $"{unknown} isn't an ethic in this game version.");
    }

    var spent = ethics.Sum(e => e.Cost);
    if (ethics.Count == 0)
    {
      Add(DesignIssueLevel.Warning, "Ethics", $"Pick ethics: {DesignCatalog.EthicsPoints} points to spend.");
    }
    else if (spent != DesignCatalog.EthicsPoints)
    {
      Add(DesignIssueLevel.Error, "Ethics", spent > DesignCatalog.EthicsPoints
        ? $"The ethics cost {spent} points; the limit is {DesignCatalog.EthicsPoints}."
        : $"The ethics use {spent} of {DesignCatalog.EthicsPoints} points: the game needs all of them spent.");
    }

    foreach (var absolute in ethics.Where(e => !e.IsPickable))
    {
      Add(DesignIssueLevel.Error, "Ethics", $"{absolute.Name} can't be picked when creating an empire.");
    }

    foreach (var axis in ethics.GroupBy(e => e.Category).Where(g => g.Count() > 1))
    {
      Add(DesignIssueLevel.Error, "Ethics", $"{string.Join(" and ", axis.Select(e => e.Name))} are on the same axis: pick one.");
    }

    if (ethics.Any(e => IsGestalt(e.Key)) && ethics.Count > 1)
    {
      Add(DesignIssueLevel.Error, "Ethics", "Gestalt Consciousness can't be combined with other ethics.");
    }

    // Authority and origin
    Government(design.Authority, catalog.Authorities, "Authority", Facts(design), issues);
    Government(design.Origin, catalog.Origins, "Origin", Facts(design) with { Origin = null }, issues);

    // Civics
    var available = CivicPointsAvailable(design);
    var used = CivicPointsUsed(design);
    if (design.Civics.Count == 0)
    {
      Add(DesignIssueLevel.Warning, "Civics", $"Pick civics: {available} civic points.");
    }
    else if (used > available)
    {
      Add(DesignIssueLevel.Error, "Civics", $"The civics use {used} civic points; this design has {available}.");
    }
    else if (used < available)
    {
      Add(DesignIssueLevel.Warning, "Civics", $"{available - used} civic point{(available - used == 1 ? "" : "s")} unspent.");
    }

    foreach (var civic in design.Civics)
    {
      Government(civic, catalog.Civics, "Civics", Facts(design, civics: design.Civics.Where(c => c != civic)), issues);
    }

    // Species
    Species(design.Species, design, secondary: false, "Species", issues);
    var sources = SecondarySpeciesSources(design);
    if (design.SecondarySpecies is { } second)
    {
      if (sources.Count == 0)
      {
        Add(DesignIssueLevel.Error, "Second species", "No origin or civic in this design adds a second species. Remove it, or pick one that does (Syncretic Evolution, Necrophage, Machine Servitors...).");
      }
      else
      {
        Species(second, design, secondary: true, "Second species", issues);
      }
    }
    else if (sources.Count > 0)
    {
      Add(DesignIssueLevel.Warning, "Second species", $"{string.Join(" and ", sources.Select(s => s.Name))} add{(sources.Count == 1 ? "s" : "")} a second species: describe it.");
    }

    return issues;
  }

  private void Government(string? key, IReadOnlyDictionary<string, GovernmentDef> all, string area, DesignFacts facts, List<DesignIssue> issues)
  {
    if (key is null)
    {
      issues.Add(new(DesignIssueLevel.Warning, area, $"Pick {(area == "Authority" ? "an authority" : "an origin")}."));
      return;
    }

    if (!all.TryGetValue(key, out var g))
    {
      issues.Add(new(DesignIssueLevel.Warning, area, $"{key} isn't in this game version's reference data."));
      return;
    }

    if (!g.IsPlayable)
    {
      issues.Add(new(DesignIssueLevel.Error, area, $"{g.Name} can't be picked in the empire designer."));
    }

    var potential = Requirements.Evaluate(g.Potential, facts, Wording);
    var possible = Requirements.Evaluate(g.Possible, facts, Wording);
    var unmet = potential.Unmet.Concat(possible.Unmet).Distinct().ToList();
    if (unmet.Count > 0)
    {
      issues.Add(new(DesignIssueLevel.Error, area, $"{g.Name}: {string.Join("; ", unmet)}."));
    }

    var notChecked = potential.Unchecked.Concat(possible.Unchecked).Distinct().ToList();
    if (notChecked.Count > 0)
    {
      issues.Add(new(DesignIssueLevel.Note, area, $"{g.Name} also depends on the {string.Join(", ", notChecked)}: check it in game."));
    }
  }

  private void Species(SpeciesDesign species, EmpireDesign design, bool secondary, string area, List<DesignIssue> issues)
  {
    var budget = Budget(design, secondary);
    if (budget.Used > budget.Available)
    {
      issues.Add(new(DesignIssueLevel.Error, area, $"The traits cost {budget.Used} points{(ForcedTraits(design, secondary).Count > 0 ? ", the origin's or civics' included" : "")}; this {DesignCatalog.Archetype(species.Archetype).Label.ToLowerInvariant()} species has {budget.Available}."));
    }
    else if (budget.Left > 0)
    {
      issues.Add(new(DesignIssueLevel.Note, area, $"{budget.Left} trait point{(budget.Left == 1 ? "" : "s")} unspent."));
    }

    if (budget.Picks > budget.MaxPicks)
    {
      issues.Add(new(DesignIssueLevel.Error, area, $"{budget.Picks} traits; at most {budget.MaxPicks}."));
    }

    var traits = species.Traits.Select(t => catalog.Traits.GetValueOrDefault(t)).OfType<TraitDef>().ToList();
    var forcedTraits = ForcedTraits(design, secondary).Where(k => !species.Traits.Contains(k))
      .Select(k => catalog.Traits.GetValueOrDefault(k)).OfType<TraitDef>().Where(t => !t.IsPreference).ToList();
    Preference(species, traits.Where(t => t.IsPreference).ToList(), design, secondary, area, issues);
    foreach (var trait in traits.Where(t => !t.IsPreference))
    {
      if (!trait.IsInitial)
      {
        issues.Add(new(DesignIssueLevel.Error, area, $"{trait.Name} can't be picked at empire creation."));
      }

      if (!trait.Archetypes.Contains(species.Archetype))
      {
        issues.Add(new(DesignIssueLevel.Error, area, $"{trait.Name} isn't a {DesignCatalog.Archetype(species.Archetype).Label.ToLowerInvariant()} trait."));
      }

      var others = traits.Where(t => string.CompareOrdinal(t.Key, trait.Key) > 0).Concat(forcedTraits);
      var limits = Limits(trait, design, others).ToList();
      if (limits.Count > 0)
      {
        issues.Add(new(DesignIssueLevel.Error, area, $"{trait.Name}: {string.Join("; ", limits)}."));
      }
    }

    foreach (var unknown in species.Traits.Where(t => !catalog.Traits.ContainsKey(t)))
    {
      issues.Add(new(DesignIssueLevel.Warning, area, $"{unknown} isn't a trait in this game version."));
    }
  }

  /// <summary>Names for requirement messages: an absolute ethic reads as nothing, since it can't be a starting choice.</summary>
  private string Wording(string key) =>
    catalog.Ethics.TryGetValue(key, out var ethic) && !ethic.IsPickable ? string.Empty : catalog.Name(key);

  /// <summary>One world preference: the origin's if it sets one, else a climate the designer offers.</summary>
  private void Preference(SpeciesDesign species, List<TraitDef> chosen, EmpireDesign design, bool secondary, string area, List<DesignIssue> issues)
  {
    var forced = ForcedPreference(design, secondary);
    if (forced is not null)
    {
      foreach (var other in chosen.Where(t => t.Key != forced))
      {
        issues.Add(new(DesignIssueLevel.Error, area, $"{catalog.Name(design.Origin!)} sets the world preference to {catalog.Name(forced)}: {other.Name} can't be picked."));
      }

      return;
    }

    if (!HasPreference(species))
    {
      return; // machines have none to pick
    }

    if (chosen.Count == 0)
    {
      issues.Add(new(DesignIssueLevel.Error, area, "Pick a world preference."));
    }
    else if (chosen.Count > 1)
    {
      issues.Add(new(DesignIssueLevel.Error, area, $"One world preference only: {string.Join(", ", chosen.Select(t => t.Name))}."));
    }

    foreach (var unpickable in chosen.Where(t => !t.IsPickablePreference))
    {
      issues.Add(new(DesignIssueLevel.Error, area, $"{unpickable.Name} can't be picked: only an origin or an event gives it."));
    }

    foreach (var wrong in chosen.Where(t => t.IsPickablePreference && !t.Archetypes.Contains(species.Archetype)))
    {
      issues.Add(new(DesignIssueLevel.Error, area, $"{wrong.Name} isn't for {DesignCatalog.Archetype(species.Archetype).Label.ToLowerInvariant()} species."));
    }
  }

  private string Names(IEnumerable<string> keys)
  {
    var names = keys.Select(catalog.Name).ToList();
    return names.Count <= 1 ? names.FirstOrDefault() ?? string.Empty : string.Join(", ", names.Take(names.Count - 1)) + " or " + names[^1];
  }

  private static bool IsGestalt(string key) => key == "ethic_gestalt_consciousness";
}
