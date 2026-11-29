using System.Globalization;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.GameData;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Seeder;

/// <summary>Turns the game's definitions into reference items, named and described in English.</summary>
internal sealed class ReferenceExtractor(DefinitionReader definitions, LocalisationTable localisation)
{
  // Fields that are presentation or AI tuning, not something a player or a rule looks at.
  private static readonly HashSet<string> SkippedDetails = new(StringComparer.Ordinal)
  {
    "icon", "picture", "portrait", "room", "city_graphical_culture", "gfx", "ai_weight", "random_weight", "weight",
    // Localisation keys whose text is in "effects".
    "description", "negative_description", "custom_tooltip", "custom_tooltip_with_modifiers",
  };

  public IEnumerable<ReferenceItem> Extract()
  {
    foreach (var definition in definitions.Read("traits"))
    {
      // Leader traits (Phase 4 alerts may want them later) are a different thing from species traits.
      if (!definition.Node.Has("leader_class") && !definition.Node.Has("leader_trait"))
      {
        yield return Item(RefKind.SpeciesTrait, definition, keepDefinition: true);
      }
    }

    foreach (var definition in definitions.Read("governments/civics"))
    {
      var kind = definition.Node.Str("is_origin") == "yes" ? RefKind.Origin : RefKind.Civic;
      yield return Item(kind, definition, keepDefinition: true);
    }

    foreach (var definition in definitions.Read("ethics"))
    {
      // Every ethic has a category (col, xen, spi...); anything else in the folder isn't an ethic.
      if (definition.Key.StartsWith("ethic_", StringComparison.Ordinal) && definition.Node.Has("category"))
      {
        yield return Item(RefKind.Ethic, definition, keepDefinition: true);
      }
    }

    foreach (var definition in definitions.Read("governments/authorities"))
    {
      yield return Item(RefKind.Authority, definition, keepDefinition: true);
    }

    foreach (var definition in definitions.Read("technology"))
    {
      yield return Item(RefKind.Technology, definition, keepDefinition: false);
    }
  }

  private ReferenceItem Item(RefKind kind, Definition definition, bool keepDefinition)
  {
    var details = Details(definition.Node);
    details["file"] = definition.File;

    var effects = Effects(kind, definition.Node);
    if (effects.Count > 0)
    {
      details["effects"] = new JsonArray(effects.Select(e => JsonValue.Create(e)).ToArray<JsonNode?>());
    }

    if (kind == RefKind.Technology && details["prerequisites"] is JsonArray prerequisites)
    {
      details["requires"] = new JsonArray(prerequisites.Select(p => JsonValue.Create(Name((string?)p ?? string.Empty))).ToArray<JsonNode?>());
    }
    if (kind is RefKind.Civic or RefKind.Origin)
    {
      details["playable"] = Playability(definition.Node);
    }

    // A civic's cost defaults to 1 (governments/civics/00_README.txt); origins have none.
    if (kind == RefKind.Civic && details["cost"] is null)
    {
      details["cost"] = 1.0;
    }

    return new ReferenceItem(
      kind,
      definition.Key,
      Name(definition.Key),
      Description(definition.Key),
      details,
      keepDefinition ? ClausewitzJson.ToJson(definition.Node) : null);
  }

  private string Name(string key) =>
    localisation.TryGetRaw(key, out _) ? localisation.Translate(key) : LocalisationTable.Pretty(key);

  private string Description(string key)
  {
    foreach (var candidate in (ReadOnlySpan<string>)[key + "_desc", key + "_DESC"])
    {
      var text = localisation.TranslateText(candidate);
      if (text.Length > 0)
      {
        return text;
      }
    }

    return string.Empty;
  }

  // ---------------------------------------------------------------- Effects

  // Where each kind keeps its effects text (localisation keys) and its modifiers.
  private static readonly Dictionary<RefKind, (string[] TooltipKeys, string[] ModifierBlocks)> EffectSources = new()
  {
    [RefKind.SpeciesTrait] = (["custom_tooltip", "custom_tooltip_with_modifiers"], ["modifier"]),
    [RefKind.Civic] = (["description", "custom_tooltip_with_modifiers"], ["modifier"]),
    [RefKind.Origin] = (["description", "custom_tooltip_with_modifiers"], ["modifier"]),
    [RefKind.Ethic] = (["custom_tooltip"], ["country_modifier", "pop_modifier"]),
    [RefKind.Authority] = (["custom_tooltip"], ["country_modifier"]),
    [RefKind.Technology] = (["custom_tooltip"], ["modifier"]),
  };

  /// <summary>
  /// What the item does, as the game words it: its effects tooltip (one line per effect), then its
  /// modifiers ("Researcher jobs workforce: +10%"). Conditional modifiers say so.
  /// </summary>
  private List<string> Effects(RefKind kind, ClausewitzNode node)
  {
    var (tooltipKeys, modifierBlocks) = EffectSources[kind];
    var effects = new List<string>();

    foreach (var key in tooltipKeys)
    {
      foreach (var line in localisation.TranslateText(node.Str(key)).Split('\n'))
      {
        var text = line.TrimStart('-', '•', ' ').Trim();
        if (text.Length > 0 && !effects.Contains(text))
        {
          effects.Add(text);
        }
      }
    }

    foreach (var block in modifierBlocks)
    {
      foreach (var modifier in node.All(block))
      {
        effects.AddRange(Modifiers(modifier, conditional: false));
      }
    }

    foreach (var triggered in node.Children.Where(c => c.IsBlock && c.Key.StartsWith("triggered_", StringComparison.Ordinal) && c.Key.EndsWith("_modifier", StringComparison.Ordinal)))
    {
      effects.AddRange(Modifiers(triggered, conditional: true));
    }

    return effects;
  }

  // Modifiers the game shows as percentages: multipliers, and speeds, reductions and chances
  // (research speed 0.1 is +10%). Anything ending _add is a flat amount.
  private static readonly string[] PercentKeys = ["_mult", "_percent", "_speed", "_reduction", "_chance"];

  private IEnumerable<string> Modifiers(ClausewitzNode block, bool conditional)
  {
    foreach (var entry in block.Children)
    {
      if (entry.IsBlock || entry.Key.Length == 0
          || !double.TryParse(entry.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var amount))
      {
        continue; // potential = { }, description = key, mult = ... are not modifiers
      }

      var percent = !entry.Key.EndsWith("_add", StringComparison.Ordinal) && PercentKeys.Any(k => entry.Key.Contains(k, StringComparison.Ordinal));
      var value = percent
        ? (amount * 100).ToString("+0.##;-0.##;0", CultureInfo.InvariantCulture) + "%"
        : amount.ToString("+0.##;-0.##;0", CultureInfo.InvariantCulture);
      yield return $"{ModifierName(entry.Key)}: {value}{(conditional ? " (when its condition holds)" : string.Empty)}";
    }
  }

  /// <summary>A modifier's name as the game shows it; the files use any of these keys.</summary>
  private string ModifierName(string key)
  {
    foreach (var candidate in (ReadOnlySpan<string>)["mod_" + key, "MOD_" + key.ToUpperInvariant(), key, key.ToUpperInvariant()])
    {
      if (localisation.TryGetRaw(candidate, out _))
      {
        var name = localisation.Translate(candidate);
        if (name.Length > 0)
        {
          return name;
        }
      }
    }

    var trimmed = key.EndsWith("_add", StringComparison.Ordinal) ? key[..^4] : key.EndsWith("_mult", StringComparison.Ordinal) ? key[..^5] : key;
    return LocalisationTable.Pretty(trimmed);
  }

  /// <summary>"yes", "no" or "conditional", from a civic's <c>playable</c> trigger.</summary>
  private static string Playability(ClausewitzNode node)
  {
    var playable = node.Get("playable");
    if (playable is null)
    {
      return "yes";
    }

    return playable.Children is [{ Key: "always", Value: "no" }] ? "no" : "conditional";
  }

  /// <summary>
  /// The definition's simple fields: scalars (numbers as numbers, yes/no as booleans) and plain lists
  /// of values. A key that repeats becomes an array.
  /// </summary>
  internal static JsonObject Details(ClausewitzNode node)
  {
    var details = new JsonObject();
    foreach (var child in node.Children)
    {
      if (child.Key.Length == 0 || SkippedDetails.Contains(child.Key) || child.Operator != "=")
      {
        continue;
      }

      JsonNode? value;
      if (!child.IsBlock)
      {
        value = Scalar(child.Value);
      }
      else if (child.Children.Count > 0 && child.Children.All(c => !c.IsBlock && c.Key.Length == 0))
      {
        value = new JsonArray(child.Children.Select(c => Scalar(c.Value)).ToArray());
      }
      else
      {
        continue; // triggers, modifiers and effects stay in the definition
      }

      if (details[child.Key] is { } existing)
      {
        var list = existing as JsonArray ?? new JsonArray(existing.DeepClone());
        list.Add(value);
        details[child.Key] = list;
      }
      else
      {
        details[child.Key] = value;
      }
    }

    return details;
  }

  private static JsonNode? Scalar(string value) => value switch
  {
    "yes" => JsonValue.Create(true),
    "no" => JsonValue.Create(false),
    _ when double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && !value.StartsWith('@')
      => JsonValue.Create(number),
    _ => JsonValue.Create(value),
  };
}
