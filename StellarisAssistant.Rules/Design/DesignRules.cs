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
    design.Species.Traits.Concat(ForcedTraits(design, secondary: false)).ToHashSet(StringComparer.Ordinal));

  // ---------------------------------------------------------------- Points

  public int EthicsSpent(EmpireDesign design) => design.Ethics.Sum(e => catalog.Ethics.TryGetValue(e, out var ethic) ? ethic.Cost : 0);

  public int CivicPointsAvailable(EmpireDesign design) =>
    DesignCatalog.BaseCivicPoints
    + (design.Origin is { } o && catalog.Origins.TryGetValue(o, out var origin) ? origin.CivicPointsAdd : 0)
    + design.Civics.Sum(c => catalog.Civics.TryGetValue(c, out var civic) ? civic.CivicPointsAdd : 0);

  public int CivicPointsUsed(EmpireDesign design) => design.Civics.Sum(c => catalog.Civics.TryGetValue(c, out var civic) ? civic.Cost : 1);

  public TraitBudget Budget(SpeciesDesign species)
  {
    var archetype = DesignCatalog.Archetype(species.Archetype);
    var traits = species.Traits.Select(t => catalog.Traits.GetValueOrDefault(t)).OfType<TraitDef>().ToList();
    return new TraitBudget(traits.Sum(t => t.Cost), archetype.TraitPoints, traits.Count(t => t.Cost != 0), archetype.MaxTraits);
  }

  /// <summary>Traits the origin and civics put on a species: they're part of it, outside the budget.</summary>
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

        return new DesignOption(e.Key, e.Name, e.Cost, reasons.Count > 0, reasons, []);
      })
      .ToList();
  }

  public IReadOnlyList<DesignOption> AuthorityOptions(EmpireDesign design) =>
    WithConflicts(Governments(catalog.Authorities.Values, g => Facts(design, authority: g.Key), design.Authority),
      key => design with { Authority = key }, design, design.Authority);

  /// <summary>
  /// Origins, judged as for an empire that has none yet: an origin whose potential asks for an origin
  /// (the story variants of Under One Rule, given by events) is never offered at creation.
  /// </summary>
  public IReadOnlyList<DesignOption> OriginOptions(EmpireDesign design) =>
    WithConflicts(Governments(catalog.Origins.Values, _ => Facts(design) with { Origin = null }, design.Origin),
      key => design with { Origin = key }, design, design.Origin);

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
    var budget = Budget(species);
    var chosen = species.Traits.Select(t => catalog.Traits.GetValueOrDefault(t)).OfType<TraitDef>().ToList();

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
  /// Ring: ring world...), or null. A second species picks its own.
  /// </summary>
  public string? ForcedPreference(EmpireDesign design, bool secondary)
  {
    if (secondary || design.Origin is not { } o || !catalog.Origins.TryGetValue(o, out var origin) || origin.Preference is not { } planetClass)
    {
      return null;
    }

    return catalog.Traits.Values.FirstOrDefault(t => t.IsPreference && t.PlanetClass == planetClass)?.Key;
  }

  /// <summary>Whether a species of this archetype picks a world preference (machines don't).</summary>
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
    var facts = new PlanFacts(design, Filled(perks.Take(slot)), Filled(trees), Filled(trees).Count, FounderTraits(design));
    return Unlocks(catalog.AscensionPerks.Values.Where(p => p.IsPlayable), facts, perks, slot);
  }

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
        var facts = new PlanFacts(design, perks.Take(i).ToList(), trees, trees.Count, FounderTraits(design), perks[i]);
        if (Check(perk, facts) is { IsFalse: true } verdict)
        {
          issues.Add(new(DesignIssueLevel.Error, "Ascension perks", $"{perk.Name} (perk {i + 1}): {Reasons(verdict)}."));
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
    var budget = Budget(species);
    if (budget.Used > budget.Available)
    {
      issues.Add(new(DesignIssueLevel.Error, area, $"The traits cost {budget.Used} points; a {DesignCatalog.Archetype(species.Archetype).Label.ToLowerInvariant()} species has {budget.Available}."));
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

      var limits = Limits(trait, design, traits.Where(t => string.CompareOrdinal(t.Key, trait.Key) > 0)).ToList();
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
  }

  private string Names(IEnumerable<string> keys)
  {
    var names = keys.Select(catalog.Name).ToList();
    return names.Count <= 1 ? names.FirstOrDefault() ?? string.Empty : string.Join(", ", names.Take(names.Count - 1)) + " or " + names[^1];
  }

  private static bool IsGestalt(string key) => key == "ethic_gestalt_consciousness";
}
