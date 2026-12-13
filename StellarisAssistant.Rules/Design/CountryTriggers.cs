using System.Globalization;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Design;

/// <summary>A trigger's verdict when planning: holds, fails, or depends on how the game goes.</summary>
public enum TriState
{
  False,
  Unknown,
  True,
}

/// <summary>
/// What a plan knows when a tradition tree or ascension perk is weighed: the design, the perks taken
/// before this one, the trees in the plan (others than the one weighed), how many trees come before,
/// and which tree or perk is being weighed (<paramref name="Subject"/>).
/// </summary>
public sealed record PlanFacts(
  EmpireDesign Design,
  IReadOnlyList<string> PerksBefore,
  IReadOnlyCollection<string> Trees,
  int TreesBefore,
  IReadOnlySet<string> FounderTraits,
  string? Subject = null);

/// <summary>A trigger block's verdict, with why it fails when it does.</summary>
public sealed record TriggerResult(TriState State, IReadOnlyList<string> Reasons)
{
  public bool IsFalse => State == TriState.False;
}

/// <summary>
/// Evaluates country-scope triggers (tradition tree and ascension perk potential/possible) against a plan.
/// What the plan decides is answered: origin, civics, ethics, authority, gestalt/machine/hive, the
/// founder's traits and archetype, perks taken earlier (num_ascension_perks, has_ascension_perk), the
/// trees planned (has_tradition, num_tradition_categories), and scripted triggers, expanded from the
/// game's own definitions. What only the game can tell (flags, technologies, situations, diplomacy)
/// is Unknown, which never rules an option out. Every DLC is taken as owned.
/// </summary>
public static class CountryTriggers
{
  private const int MaxDepth = 12;

  private static readonly HashSet<string> Ignored = new(StringComparer.Ordinal)
  {
    "fail_text", "text", "success_text", "desc", "tooltip", "localization", "custom_tooltip_fail", "custom_tooltip_success",
  };

  private static readonly HashSet<string> CountryScopes = new(StringComparer.Ordinal)
  {
    "custom_tooltip", "hidden_trigger", "owner", "owner?", "root", "this",
  };

  private static readonly HashSet<string> SpeciesScopes = new(StringComparer.Ordinal)
  {
    "founder_species", "founder_species?", "owner_species", "owner_species?", "owner_main_species",
  };

  public static TriggerResult Evaluate(JsonArray? block, PlanFacts facts, DesignCatalog catalog)
  {
    if (block is null || block.Count == 0)
    {
      return new(TriState.True, []);
    }

    var reasons = new List<string>();
    var state = All(block, new Context(facts, catalog, reasons, Species: false), want: true, depth: 0);
    return new(state, reasons.Distinct().ToList());
  }

  private sealed record Context(PlanFacts Facts, DesignCatalog Catalog, List<string> Reasons, bool Species);

  private static TriState All(JsonArray entries, Context c, bool want, int depth)
  {
    // Ruled out (inside NOT/NOR), a group only fails its block when all of it holds: keep its reasons
    // aside until then, so a part that held while another didn't isn't reported.
    if (!want)
    {
      var held = new List<string>();
      var verdict = AllOf(entries, c with { Reasons = held }, want, depth);
      if (verdict == TriState.True)
      {
        c.Reasons.AddRange(held);
      }

      return verdict;
    }

    return AllOf(entries, c, want, depth);
  }

  private static TriState AllOf(JsonArray entries, Context c, bool want, int depth)
  {
    var list = entries.OfType<JsonObject>().ToList();
    var result = TriState.True;
    for (var i = 0; i < list.Count; i++)
    {
      var key = (string?)list[i]["k"];
      if (key == "if")
      {
        // An if with its else_if/else branches: one chain, decided by the first limit that holds.
        var chain = new List<JsonObject> { list[i] };
        while (i + 1 < list.Count && (string?)list[i + 1]["k"] is "else_if" or "else")
        {
          chain.Add(list[++i]);
        }

        result = And(result, Chain(chain, c, want, depth));
      }
      else if (key is "else_if" or "else" or "limit")
      {
        continue; // a stray branch, or the limit of the block being evaluated (handled by Chain)
      }
      else
      {
        result = And(result, Entry(list[i], c, want, depth));
      }
    }

    return result;
  }

  /// <summary>
  /// if / else_if / else. A branch whose limit holds decides; one whose limit fails is skipped. When a
  /// limit can't be settled (it asks about the game's state), every branch it might lead to counts: the
  /// chain fails only if all of them fail, and holds only if all of them hold.
  /// </summary>
  private static TriState Chain(List<JsonObject> branches, Context c, bool want, int depth)
  {
    var outcomes = new List<TriState>();
    var branchReasons = new List<List<string>>();
    var decided = false;
    foreach (var branch in branches)
    {
      if (branch["v"] is not JsonArray body)
      {
        continue;
      }

      var limit = (string?)branch["k"] == "else" || DesignCatalog.Block(body, "limit") is not { } limitBlock
        ? TriState.True
        : All(limitBlock, c with { Reasons = [] }, want: true, depth);
      if (limit == TriState.False)
      {
        continue;
      }

      var reasons = new List<string>();
      branchReasons.Add(reasons);
      outcomes.Add(All(body, c with { Reasons = reasons }, want, depth));
      if (limit == TriState.True)
      {
        decided = true;
        break;
      }
    }

    if (!decided)
    {
      outcomes.Add(TriState.True); // no branch applies: the chain asks nothing
    }

    var result = outcomes.All(o => o == TriState.False) ? TriState.False
      : outcomes.All(o => o == TriState.True) ? TriState.True
      : TriState.Unknown;
    if (result == TriState.False)
    {
      // Several branches could apply: their reasons are alternatives.
      var said = branchReasons.Where(r => r.Count > 0).Select(r => string.Join("; ", r.Distinct())).Distinct().ToList();
      if (said.Count > 0)
      {
        c.Reasons.Add(string.Join("; or, depending on the empire, ", said));
      }
    }

    return result;
  }

  private static TriState Any(JsonArray entries, Context c, bool want, int depth)
  {
    var result = TriState.False;
    var reasons = new List<string>();
    foreach (var entry in entries.OfType<JsonObject>().Where(e => !Ignored.Contains((string?)e["k"] ?? string.Empty)))
    {
      result = Or(result, Entry(entry, c with { Reasons = reasons }, want, depth));
    }

    // Wanted, an OR fails when nothing holds: say what would do. Ruled out (inside NOT/NOR), it fails
    // when something holds: say what did.
    if (reasons.Count > 0 && (want ? result == TriState.False : result == TriState.True))
    {
      var distinct = reasons.Distinct().ToList();
      c.Reasons.Add(distinct.Count == 1 || !want ? string.Join("; ", distinct) : "one of: " + string.Join("; or ", distinct));
    }

    return result;
  }

  private static TriState Entry(JsonObject entry, Context c, bool want, int depth)
  {
    var key = (string?)entry["k"] ?? string.Empty;
    var op = (string?)entry["o"] ?? "=";
    var value = entry["v"];
    var text = value is JsonValue ? (string?)value ?? string.Empty : string.Empty;
    var block = value as JsonArray;
    var f = c.Facts;
    var design = f.Design;

    if (Ignored.Contains(key) || key.Length == 0)
    {
      return TriState.True;
    }

    switch (key)
    {
      case "AND" when block is not null:
        return All(block, c, want, depth);
      case "OR" when block is not null:
        return want ? Any(block, c, want, depth) : Any(block, c, want, depth);
      case "NOT" when block is not null:
        return Not(All(block, c, !want, depth));
      case "NOR" when block is not null:
        return Not(Any(block, c, !want, depth));
      case "NAND" when block is not null:
        return Not(All(block, c, !want, depth));
      case "if" or "else" or "else_if" or "limit":
        return TriState.Unknown; // reached only as a lone entry; chains are read by All
      case var scope when CountryScopes.Contains(scope) && block is not null:
        return All(block, c with { Species = false }, want, depth);
      case var scope when SpeciesScopes.Contains(scope) && block is not null:
        return All(block, c with { Species = true }, want, depth);
      case "always":
        return Leaf(text != "no", "never available at the start", c, want);
    }

    if (block is not null)
    {
      return TriState.Unknown; // any_*, count_*, other scopes: the game's state
    }

    var yes = text != "no";
    if (key.EndsWith("_dlc", StringComparison.Ordinal) || key == "host_has_dlc")
    {
      return yes ? TriState.True : TriState.False;
    }

    var name = c.Catalog.Name;
    switch (key)
    {
      case "has_origin":
        return Leaf(design.Origin == text, $"the origin {name(text)}", c, want);
      case "has_valid_civic" or "has_civic":
        return Leaf(design.Civics.Contains(text), name(text), c, want);
      case "has_ethic":
        return Leaf(design.Ethics.Contains(text), name(text), c, want);
      case "has_authority":
        return Leaf(design.Authority == text, name(text), c, want);
      case "has_trait":
        return Leaf(f.FounderTraits.Contains(text), name(text), c, want);
      case "is_archetype" or "is_species_class" when c.Species:
        return Leaf(design.Species.Archetype == text, DesignCatalog.Archetype(text).Label.ToLowerInvariant() + " species", c, want);
      case "is_gestalt":
        return Leaf(IsGestalt(design) == yes, yes ? "a gestalt empire" : "a non-gestalt empire", c, want, yes);
      case "is_machine_empire":
        return Leaf((design.Authority == "auth_machine_intelligence") == yes, yes ? "a machine intelligence" : "not a machine intelligence", c, want, yes);
      case "is_hive_empire":
        return Leaf((design.Authority == "auth_hive_mind") == yes, yes ? "a hive mind" : "not a hive mind", c, want, yes);
      case "is_country_type":
        return Leaf(text == "default", text == "default" ? "a regular empire" : null, c, want);
      case "is_nomadic":
        return Leaf(design.IsNomadic == yes, yes ? "a nomadic empire" : "a non-nomadic empire", c, want, yes);
      case "has_ascension_perk":
        return Leaf(f.PerksBefore.Contains(text) == yes, $"{name(text)} taken earlier", c, want, yes);
      case "num_ascension_perks" when int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var perks):
        return Leaf(Compare(f.PerksBefore.Count, op, perks), $"{Needed(op, perks)} ascension perks taken before it", c, want);
      case "num_tradition_categories" when int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var trees):
        return Leaf(Compare(f.TreesBefore, op, trees), $"{Needed(op, trees)} tradition trees adopted before it", c, want);
      case "has_country_flag":
        return Flag(text, c, want);
      case "has_tradition" when TreeOf(text) is { } tree:
        return Leaf(f.Trees.Contains(tree) == yes, $"the {name(tree)} tradition tree in the plan", c, want, yes);
    }

    // A scripted trigger: evaluate what it stands for (= no negates it).
    if (c.Catalog.ScriptedTriggers.TryGetValue(key, out var body) && depth < MaxDepth && text is "yes" or "no")
    {
      var inner = All(body, c, yes ? want : !want, depth + 1);
      return yes ? inner : Not(inner);
    }

    return TriState.Unknown;
  }

  /// <summary>
  /// Country flags are set by events, so most are Unknown. A few stand for something a plan decides:
  /// Biogenesis sets X_tradition_unlocked when the genetic path (Engineered Evolution) opens the Purity,
  /// Mutation or Cloning tree, and the three are alternatives. For the tree being weighed, its own flag
  /// means Engineered Evolution is in the plan; for any other tree, that the flag's tree is planned.
  /// ratling_country comes from an exploration event, never from a plan; the Shroud-Forged flags only
  /// from that origin's situation.
  /// </summary>
  private static TriState Flag(string flag, Context c, bool want)
  {
    if (flag.EndsWith("_tradition_unlocked", StringComparison.Ordinal) && flag[..^"_tradition_unlocked".Length] is "purity" or "mutation" or "cloning")
    {
      var tree = "tradition_" + flag[..^"_tradition_unlocked".Length];
      return c.Facts.Subject == tree
        ? Leaf(c.Facts.PerksBefore.Contains("ap_engineered_evolution"), $"{c.Catalog.Name("ap_engineered_evolution")} in the plan", c, want)
        : Leaf(c.Facts.Trees.Contains(tree), $"the {c.Catalog.Name(tree)} tradition tree in the plan", c, want);
    }

    // Shroud-Forged's situation flags: only that origin ever gets them.
    if (flag.Contains("shroud_forged", StringComparison.Ordinal) && c.Facts.Design.Origin != "origin_shroud_forged")
    {
      return Leaf(false, null, c, want);
    }

    return flag == "ratling_country" ? Leaf(false, null, c, want) : TriState.Unknown;
  }

  /// <summary>A plain fact. When it makes its block fail, says what was wanted (or ruled out).</summary>
  /// <param name="what">Null for a condition no plan can meet (being a Fallen Empire): it's left unsaid.</param>
  private static TriState Leaf(bool holds, string? what, Context c, bool want, bool positive = true)
  {
    if (holds != want && what is not null)
    {
      // want and holds disagree: the block fails here.
      c.Reasons.Add(want ? $"needs {what}" : $"not with {what}");
    }

    return holds ? TriState.True : TriState.False;
  }

  private static TriState And(TriState a, TriState b) =>
    a == TriState.False || b == TriState.False ? TriState.False
    : a == TriState.Unknown || b == TriState.Unknown ? TriState.Unknown
    : TriState.True;

  private static TriState Or(TriState a, TriState b) =>
    a == TriState.True || b == TriState.True ? TriState.True
    : a == TriState.Unknown || b == TriState.Unknown ? TriState.Unknown
    : TriState.False;

  private static TriState Not(TriState a) => a switch
  {
    TriState.True => TriState.False,
    TriState.False => TriState.True,
    _ => TriState.Unknown,
  };

  private static bool Compare(int have, string op, int value) => op switch
  {
    ">" => have > value,
    ">=" => have >= value,
    "<" => have < value,
    "<=" => have <= value,
    _ => have == value,
  };

  private static string Needed(string op, int value) => op switch
  {
    ">" => $"at least {value + 1}",
    ">=" => $"at least {value}",
    "<" => $"fewer than {value}",
    "<=" => $"at most {value}",
    _ => $"exactly {value}",
  };

  /// <summary>tr_expansion_adopt / tr_expansion_finish: the tree tradition_expansion.</summary>
  private static string? TreeOf(string tradition)
  {
    foreach (var suffix in (ReadOnlySpan<string>)["_adopt", "_finish"])
    {
      if (tradition.StartsWith("tr_", StringComparison.Ordinal) && tradition.EndsWith(suffix, StringComparison.Ordinal))
      {
        return "tradition_" + tradition[3..^suffix.Length];
      }
    }

    return null;
  }

  private static bool IsGestalt(EmpireDesign design) => design.Ethics.Contains("ethic_gestalt_consciousness");
}
