using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Board;

/// <summary>Names and effects of tradition trees, traditions and ascension perks, from the game's reference data.</summary>
public sealed record TraditionCatalog(
  IReadOnlyDictionary<string, TreeEntry> Trees,
  IReadOnlyDictionary<string, CatalogEntry> Traditions,
  IReadOnlyDictionary<string, CatalogEntry> Perks)
{
  public static TraditionCatalog Empty { get; } = new(
    new Dictionary<string, TreeEntry>(), new Dictionary<string, CatalogEntry>(), new Dictionary<string, CatalogEntry>());

  public string TreeName(string key) => Trees.TryGetValue(key, out var tree) ? tree.Name : Pretty(key, "tradition_");
  public string TraditionName(string key) => Traditions.TryGetValue(key, out var item) ? item.Name : Pretty(key, "tr_");
  public string PerkName(string key) => Perks.TryGetValue(key, out var item) ? item.Name : Pretty(key, "ap_");

  private static string Pretty(string key, string prefix)
  {
    var words = (key.StartsWith(prefix, StringComparison.Ordinal) ? key[prefix.Length..] : key).Replace('_', ' ');
    return words.Length == 0 ? key : char.ToUpperInvariant(words[0]) + words[1..];
  }
}

/// <param name="Picks">The tree's traditions in the game's order (adoption and finish bonuses not included).</param>
public sealed record TreeEntry(string Key, string Name, bool IsAscension, IReadOnlyList<string> Picks, IReadOnlyList<string> AdoptEffects, IReadOnlyList<string> FinishEffects);

public sealed record CatalogEntry(string Key, string Name, IReadOnlyList<string> Effects);

/// <summary>Where a step of the plan stands against the save: done, the one to take next, or later.</summary>
public enum PlanStepStatus
{
  Taken,
  Next,
  Planned,
}

/// <summary>
/// The Plan tab: the plan a game follows, set against what the save shows taken. In each list exactly one
/// step is <see cref="PlanStepStatus.Next"/> (the first not taken, in plan order) until everything is taken.
/// </summary>
/// <param name="OffPlanTrees">Trees adopted that the plan doesn't list.</param>
/// <param name="OffPlanPerks">Perks taken that the plan doesn't list.</param>
public sealed record PlanProgress(
  long PlanId,
  string PlanName,
  int Version,
  IReadOnlyList<PlannedTree> Trees,
  IReadOnlyList<PlannedPerk> Perks,
  IReadOnlyList<string> OffPlanTrees,
  IReadOnlyList<string> OffPlanPerks,
  string Notes)
{
  /// <summary>"Adopt Expansion" or "Colonization Fever (Expansion)": the next tradition step, or null when the plan's done.</summary>
  public string? NextTradition => Trees.FirstOrDefault(t => t.Status == PlanStepStatus.Next) is { } tree
    ? tree.IsAdopted
      ? tree.Picks.FirstOrDefault(p => p.Status == PlanStepStatus.Next) is { } pick ? $"{pick.Name} ({tree.Name})" : $"Finish {tree.Name}"
      : $"Adopt {tree.Name}"
    : null;

  public string? NextPerk => Perks.FirstOrDefault(p => p.Status == PlanStepStatus.Next)?.Name;

  public int TraditionsTaken => Trees.Sum(t => t.Picks.Count(p => p.Status == PlanStepStatus.Taken));
  public int TraditionsPlanned => Trees.Sum(t => t.Picks.Count);
}

/// <param name="Status">Taken once every planned pick is; Next for the tree holding the next step.</param>
public sealed record PlannedTree(
  string Key,
  string Name,
  bool IsAscension,
  bool IsAdopted,
  bool IsFinished,
  PlanStepStatus Status,
  IReadOnlyList<PlannedPick> Picks,
  IReadOnlyList<string> AdoptEffects,
  IReadOnlyList<string> FinishEffects,
  string Note);

public sealed record PlannedPick(string Key, string Name, PlanStepStatus Status, IReadOnlyList<string> Effects);

public sealed record PlannedPerk(string Key, string Name, PlanStepStatus Status, IReadOnlyList<string> Effects, string Note);

public static class PlanProgressBuilder
{
  /// <summary>
  /// Sets <paramref name="plan"/> against the state's "traditions" (adopted trees with their picks, and
  /// ascension perks). States stored before picks carried keys are matched by the traditions' names.
  /// </summary>
  public static PlanProgress Build(EmpirePlan plan, JsonObject state, TraditionCatalog catalog)
  {
    var traditions = state["traditions"] as JsonObject;
    var adopted = new Dictionary<string, (bool Finished, HashSet<string> Picked)>(StringComparer.Ordinal);
    foreach (var tree in (traditions?["trees"] as JsonArray ?? []).OfType<JsonObject>())
    {
      var key = (string?)tree["key"] ?? string.Empty;
      var picked = new HashSet<string>(Strings(tree["picked_keys"]), StringComparer.Ordinal);
      if (picked.Count == 0)
      {
        // Older states: names only. Map them back through this tree's traditions.
        var names = new HashSet<string>(Strings(tree["picked"]), StringComparer.Ordinal);
        if (catalog.Trees.TryGetValue(key, out var entry))
        {
          picked.UnionWith(entry.Picks.Where(p => names.Contains(catalog.TraditionName(p))));
        }
      }

      adopted[key] = ((bool?)tree["is_finished"] ?? false, picked);
    }

    var perksTaken = new HashSet<string>(Strings(traditions?["ascension_perk_keys"]), StringComparer.Ordinal);

    // Trees: walk the plan in order; the first tree with something left to do holds the next step.
    var trees = new List<PlannedTree>();
    var nextFound = false;
    foreach (var planned in plan.Strategy.Traditions)
    {
      var isAdopted = adopted.TryGetValue(planned.Tree, out var have);
      var picks = new List<PlannedPick>();
      var treeNext = false;
      if (!isAdopted && !nextFound)
      {
        nextFound = treeNext = true; // adopting it is the next step
      }

      foreach (var pick in planned.Picks)
      {
        var taken = isAdopted && have.Picked.Contains(pick);
        var status = taken ? PlanStepStatus.Taken : PlanStepStatus.Planned;
        if (!taken && isAdopted && !nextFound)
        {
          status = PlanStepStatus.Next;
          nextFound = treeNext = true;
        }

        picks.Add(new PlannedPick(pick, catalog.TraditionName(pick), status,
          catalog.Traditions.TryGetValue(pick, out var item) ? item.Effects : []));
      }

      var done = isAdopted && picks.All(p => p.Status == PlanStepStatus.Taken);
      catalog.Trees.TryGetValue(planned.Tree, out var treeEntry);
      trees.Add(new PlannedTree(
        planned.Tree,
        catalog.TreeName(planned.Tree),
        treeEntry?.IsAscension ?? false,
        isAdopted,
        isAdopted && have.Finished,
        done ? PlanStepStatus.Taken : treeNext ? PlanStepStatus.Next : PlanStepStatus.Planned,
        picks,
        treeEntry?.AdoptEffects ?? [],
        treeEntry?.FinishEffects ?? [],
        planned.Note));
    }

    var perks = new List<PlannedPerk>();
    var nextPerk = false;
    foreach (var planned in plan.Strategy.AscensionPerks)
    {
      var status = perksTaken.Contains(planned.Perk) ? PlanStepStatus.Taken : nextPerk ? PlanStepStatus.Planned : PlanStepStatus.Next;
      nextPerk |= status == PlanStepStatus.Next;
      perks.Add(new PlannedPerk(planned.Perk, catalog.PerkName(planned.Perk), status,
        catalog.Perks.TryGetValue(planned.Perk, out var item) ? item.Effects : [], planned.Note));
    }

    var plannedTrees = plan.Strategy.Traditions.Select(t => t.Tree).ToHashSet(StringComparer.Ordinal);
    var plannedPerks = plan.Strategy.AscensionPerks.Select(p => p.Perk).ToHashSet(StringComparer.Ordinal);

    return new PlanProgress(
      plan.PlanId,
      plan.Name,
      plan.Version,
      trees,
      perks,
      adopted.Keys.Where(k => !plannedTrees.Contains(k)).Select(catalog.TreeName).ToList(),
      perksTaken.Where(k => !plannedPerks.Contains(k)).Select(catalog.PerkName).ToList(),
      plan.Strategy.Notes);
  }

  private static IEnumerable<string> Strings(JsonNode? node) =>
    (node as JsonArray ?? []).Select(n => (string?)n).OfType<string>();
}
