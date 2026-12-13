using System.Text.Json.Nodes;

namespace StellarisAssistant.Rules.Design;

/// <summary>What the requirement lists can ask about: the choices in an empire design.</summary>
/// <param name="Archetype">The founder species' archetype (BIOLOGICAL, LITHOID, MACHINE).</param>
public sealed record DesignFacts(
  IReadOnlySet<string> Ethics,
  string? Authority,
  IReadOnlySet<string> Civics,
  string? Origin,
  string Archetype,
  IReadOnlySet<string> Traits,
  bool IsNomadic = false);

/// <summary>A requirement list's verdict.</summary>
/// <param name="Unmet">Why it fails, in words ("needs Materialist or Fanatic Materialist").</param>
/// <param name="Unchecked">Conditions the design doesn't record (portrait class, city art, homeworld
/// class): taken as met, and listed so the player can check them in game.</param>
public sealed record RequirementResult(bool IsMet, IReadOnlyList<string> Unmet, IReadOnlyList<string> Unchecked)
{
  public static RequirementResult Met { get; } = new(true, [], []);
}

/// <summary>
/// Evaluates authority, civic and origin <c>potential</c>/<c>possible</c> blocks: the government
/// "custom list" syntax (common/governments/99_README_GOVERNMENT.txt). The top level is AND; each
/// category (ethics, authority, civics, origin, species_archetype, traits...) holds <c>value</c>
/// (required), <c>OR</c> (one of), <c>NOT</c> (not this) and <c>NOR</c> (none of); OR/AND/NOT/NOR can
/// also wrap whole categories. Every DLC is assumed owned, and the empire is a regular, non-nomadic one.
/// </summary>
public static class Requirements
{
  private static readonly HashSet<string> Uncheckable = new(StringComparer.Ordinal)
  {
    "species_class", "graphical_culture", "preferred_planet_class", "ship_categories",
  };

  private static readonly Dictionary<string, string> UncheckableWords = new(StringComparer.Ordinal)
  {
    ["species_class"] = "species portrait class",
    ["graphical_culture"] = "city appearance",
    ["preferred_planet_class"] = "homeworld planet class",
    ["ship_categories"] = "ship set",
  };

  public static RequirementResult Evaluate(JsonArray? block, DesignFacts facts, Func<string, string> name)
  {
    if (block is null || block.Count == 0)
    {
      return RequirementResult.Met;
    }

    var notChecked = new List<string>();
    var unmet = new List<string>();
    var met = All(block, facts, name, unmet, notChecked);
    return new RequirementResult(met, unmet.Distinct().ToList(), notChecked.Distinct().ToList());
  }

  // ---------------------------------------------------------------- Top level: categories and logic

  private static bool All(JsonArray entries, DesignFacts facts, Func<string, string> name, List<string> unmet, List<string> notChecked)
  {
    // A false limit (a missing DLC) switches the whole block off: it then asks nothing.
    if (DesignCatalog.Block(entries, "limit") is { } limit && !Limit(limit))
    {
      return true;
    }

    var met = true;
    foreach (var entry in entries.OfType<JsonObject>())
    {
      met &= Entry(entry, facts, name, unmet, notChecked);
    }

    return met;
  }

  private static bool Entry(JsonObject entry, DesignFacts facts, Func<string, string> name, List<string> unmet, List<string> notChecked)
  {
    var key = (string?)entry["k"] ?? string.Empty;
    var value = entry["v"];
    switch (key)
    {
      case "text" or "limit" or "":
        return true;
      case "always":
        return Fail((string?)value != "no", "can't be picked", unmet);
      case "is_nomadic":
        return (string?)value == "no"
          ? Fail(!facts.IsNomadic, "not for nomadic empires", unmet)
          : Fail(facts.IsNomadic, "nomadic empires only", unmet);
      case "AND" when value is JsonArray inner:
        return All(inner, facts, name, unmet, notChecked);
      case "OR" when value is JsonArray inner:
      {
        var reasons = new List<string>();
        var any = inner.OfType<JsonObject>().Where(e => (string?)e["k"] is not ("text" or null)).ToList();
        foreach (var option in any)
        {
          if (Entry(option, facts, name, reasons, notChecked))
          {
            return true;
          }
        }

        return Fail(any.Count == 0, "needs one of: " + string.Join("; or ", reasons), unmet);
      }
      case "NOT" or "NOR" when value is JsonArray inner:
      {
        var options = inner.OfType<JsonObject>().Where(e => (string?)e["k"] is not ("text" or null)).ToList();
        var holding = options.Where(o => Entry(o, facts, name, [], notChecked)).ToList();
        return Fail(holding.Count == 0, "not with " + string.Join(", ", holding.Select(h => Describe(h, name))), unmet);
      }
      case "country_type":
        return Category(value, new HashSet<string>(["default"]), "empire type", name, unmet);
      case "ethics":
        return Category(value, facts.Ethics, "ethics", name, unmet);
      case "authority":
        return Category(value, Set(facts.Authority), "authority", name, unmet);
      case "civics":
        return Category(value, facts.Civics, "civics", name, unmet);
      case "origin":
        return Category(value, Set(facts.Origin), "origin", name, unmet);
      case "species_archetype":
        return Category(value, Set(facts.Archetype), "species", name, unmet);
      case "traits":
        return Category(value, facts.Traits, "traits", name, unmet);
      case var category when Uncheckable.Contains(category):
        notChecked.Add(UncheckableWords[category]);
        return true;
      default:
        notChecked.Add(key.Replace('_', ' '));
        return true;
    }
  }

  /// <summary>A DLC limit: every DLC is taken as owned (has_x_dlc = yes holds, = no doesn't).</summary>
  private static bool Limit(JsonArray limit) =>
    limit.OfType<JsonObject>().All(e => !((string?)e["k"] ?? string.Empty).EndsWith("_dlc", StringComparison.Ordinal) || (string?)e["v"] != "no");

  // ---------------------------------------------------------------- One category's list

  private static bool Category(JsonNode? body, IReadOnlySet<string> have, string what, Func<string, string> name, List<string> unmet)
  {
    if (body is not JsonArray entries)
    {
      return true;
    }

    var met = true;
    foreach (var entry in entries.OfType<JsonObject>())
    {
      var key = (string?)entry["k"] ?? string.Empty;
      var values = Values(entry["v"]);
      switch (key)
      {
        case "value":
          met &= Fail(have.Contains(values[0]), $"needs {name(values[0])}", unmet);
          break;
        case "OR":
          met &= Fail(values.Count == 0 || values.Any(have.Contains), $"needs {Join(values, name, "or")}", unmet);
          break;
        case "AND":
          met &= Fail(values.All(have.Contains), $"needs {Join(values, name, "and")}", unmet);
          break;
        case "NOT" or "NOR":
          var clash = values.Where(have.Contains).ToList();
          met &= Fail(clash.Count == 0, $"not with {Join(clash, name, "or")}", unmet);
          break;
      }
    }

    return met;
  }

  private static List<string> Values(JsonNode? node) => node switch
  {
    JsonValue single => [(string?)single ?? string.Empty],
    JsonArray list => list.OfType<JsonObject>().Where(e => (string?)e["k"] == "value").Select(e => (string?)e["v"]).OfType<string>().ToList(),
    _ => [],
  };

  private static string Describe(JsonObject entry, Func<string, string> name)
  {
    var values = entry["v"] is JsonArray list
      ? list.OfType<JsonObject>().SelectMany(e => Values(e["v"]).Count > 0 && (string?)e["k"] != "text" ? Values(e["v"]) : []).ToList()
      : Values(entry["v"]);
    return values.Count > 0 ? Join(values, name, "or") : ((string?)entry["k"] ?? "it").Replace('_', ' ');
  }

  private static string Join(IReadOnlyList<string> values, Func<string, string> name, string word)
  {
    // A name that comes back empty is left out of the wording (absolute ethics: never a starting choice).
    var names = values.Select(name).Where(n => n.Length > 0).Distinct().ToList();
    if (names.Count == 0)
    {
      names = values.Distinct().ToList();
    }

    return names.Count switch
    {
      0 => "nothing",
      1 => names[0],
      _ => string.Join(", ", names.Take(names.Count - 1)) + $" {word} " + names[^1],
    };
  }

  private static HashSet<string> Set(string? value) => value is null ? [] : [value];

  private static bool Fail(bool ok, string reason, List<string> unmet)
  {
    if (!ok)
    {
      unmet.Add(reason);
    }

    return ok;
  }
}
