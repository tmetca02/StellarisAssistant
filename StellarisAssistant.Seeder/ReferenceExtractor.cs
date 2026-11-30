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
    var planetClasses = definitions.Read("planet_classes").ToDictionary(d => d.Key, d => d.Node, StringComparer.Ordinal);
    var kept = new List<ReferenceItem>();
    foreach (var definition in definitions.Read("traits"))
    {
      // Leader traits (Phase 4 alerts may want them later) are a different thing from species traits.
      if (!definition.Node.Has("leader_class") && !definition.Node.Has("leader_trait"))
      {
        var trait = Item(RefKind.SpeciesTrait, definition, keepDefinition: true);
        MarkPreference(trait, definition.Node, planetClasses);
        kept.Add(trait);
        yield return trait;
      }
    }

    foreach (var definition in definitions.Read("governments/civics"))
    {
      var kind = definition.Node.Str("is_origin") == "yes" ? RefKind.Origin : RefKind.Civic;
      var item = Item(kind, definition, keepDefinition: true);
      kept.Add(item);
      yield return item;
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

    foreach (var item in TraditionItems())
    {
      kept.Add(item);
      yield return item;
    }

    foreach (var definition in definitions.Read("ascension_perks"))
    {
      var perk = Item(RefKind.AscensionPerk, definition, keepDefinition: true);
      // 00_ascension_paths.txt holds the perks that start an ascension path (genetic, cybernetic...).
      perk.Details["path"] = definition.File.Contains("ascension_paths", StringComparison.OrdinalIgnoreCase);
      kept.Add(perk);
      yield return perk;
    }

    foreach (var trigger in ScriptedTriggers(kept))
    {
      yield return trigger;
    }
  }

  /// <summary>
  /// The scripted triggers (common/scripted_triggers) the definitions above use, and the ones those use,
  /// so the rules engine can expand <c>is_regular_empire = yes</c> into what it checks. Of 1,600 or so,
  /// only the reachable ones are kept.
  /// </summary>
  private IEnumerable<ReferenceItem> ScriptedTriggers(IEnumerable<ReferenceItem> items)
  {
    var all = definitions.Read("scripted_triggers").GroupBy(d => d.Key).ToDictionary(g => g.Key, g => g.Last(), StringComparer.Ordinal);
    var reached = new HashSet<string>(StringComparer.Ordinal);
    var queue = new Queue<string>(items.Where(i => i.Definition is not null).SelectMany(i => Keys(i.Definition!)).Where(all.ContainsKey).Distinct());
    while (queue.TryDequeue(out var key))
    {
      if (reached.Add(key))
      {
        foreach (var used in Keys(ClausewitzJson.ToJson(all[key].Node)).Where(k => all.ContainsKey(k) && !reached.Contains(k)))
        {
          queue.Enqueue(used);
        }
      }
    }

    return reached.Order(StringComparer.Ordinal).Select(key => new ReferenceItem(
      RefKind.ScriptedTrigger, key, key, string.Empty,
      new JsonObject { ["file"] = all[key].File },
      ClausewitzJson.ToJson(all[key].Node)));
  }

  /// <summary>Every key used anywhere in a definition (the names a scripted trigger can go by).</summary>
  private static IEnumerable<string> Keys(JsonArray entries)
  {
    foreach (var entry in entries.OfType<JsonObject>())
    {
      if ((string?)entry["k"] is { Length: > 0 } key)
      {
        yield return key;
      }

      if (entry["v"] is JsonArray inner)
      {
        foreach (var nested in Keys(inner))
        {
          yield return nested;
        }
      }
    }
  }

  /// <summary>
  /// World preferences: trait_pc_X_preference is the preference for the planet class pc_X; machine ones
  /// (Wet, Dry, Cold Planet Preference) list theirs in bound_to_planet_classes. The species designer offers
  /// the ones with a class that starts empires (initial = yes, not starting_planet = no) and that aren't
  /// hidden (species_potential_add = { always = no }). A machine's preference follows its homeworld class,
  /// so its initial = no doesn't count. The rest come from origins (habitability_preference = pc_x) or events.
  /// </summary>
  private static void MarkPreference(ReferenceItem trait, ClausewitzNode node, IReadOnlyDictionary<string, ClausewitzNode> planetClasses)
  {
    if (!trait.Key.EndsWith("_preference", StringComparison.Ordinal))
    {
      return;
    }

    trait.Details["preference"] = true;
    var match = System.Text.RegularExpressions.Regex.Match(trait.Key, "^trait_pc_(.+)_preference$");
    // Hidden: never offered (always = no), or a trait the game swaps in by itself (hidden = yes: the
    // Mutagenic Habitability climates, which are bound to planet classes like the machine ones).
    var hidden = node.Get("species_potential_add")?.Children is [{ Key: "always", Value: "no" }] || node.Str("hidden") == "yes";
    bool Starts(string planetClass) =>
      planetClasses.TryGetValue(planetClass, out var pc) && pc.Str("initial") == "yes" && pc.Str("starting_planet") != "no";

    var pickable = false;
    if (match.Success)
    {
      var planetClass = "pc_" + match.Groups[1].Value;
      trait.Details["planet_class"] = planetClass;
      trait.Details["planet_classes"] = new JsonArray(planetClass);
      pickable = !hidden && node.Str("initial") != "no" && Starts(planetClass);
    }
    else if (node.Get("bound_to_planet_classes")?.Values() is { Count: > 0 } bound)
    {
      trait.Details["planet_classes"] = new JsonArray(bound.Select(b => (JsonNode)b).ToArray());
      pickable = !hidden && bound.Any(Starts);
    }

    trait.Details["pickable_preference"] = pickable;
  }

  /// <summary>
  /// Tradition trees (common/tradition_categories) and their traditions (common/traditions). A tree lists
  /// its picks in order; its adoption and finish bonuses are traditions too. Each tradition records its
  /// tree and its role (adopt, pick, finish); each tree its picks' names and what adopting and finishing give.
  /// Trees the game never offers (potential = { always = no }, the tooltip dummy) are marked unplayable.
  /// </summary>
  private IEnumerable<ReferenceItem> TraditionItems()
  {
    var traditions = definitions.Read("traditions").ToDictionary(d => d.Key, StringComparer.Ordinal);
    var placed = new Dictionary<string, (string Tree, string Role, int Order)>(StringComparer.Ordinal);

    foreach (var definition in definitions.Read("tradition_categories"))
    {
      var tree = Item(RefKind.TraditionTree, definition, keepDefinition: true);
      var picks = definition.Node.Get("traditions")?.Values() ?? [];
      var adopt = definition.Node.Str("adoption_bonus");
      var finish = definition.Node.Str("finish_bonus");
      var playable = definition.Node.Get("potential")?.Children is [{ Key: "always", Value: "no" }] ? "no" : "yes";

      tree.Details["playable"] = playable;
      // 01_*.txt are the ascension path trees (genetics, cybernetics, psionics...) unlocked by a perk.
      tree.Details["ascension"] = Path.GetFileName(definition.File).StartsWith("01_", StringComparison.Ordinal);
      tree.Details["tradition_names"] = new JsonArray(picks.Select(p => JsonValue.Create(Name(p))).ToArray<JsonNode?>());
      if (traditions.TryGetValue(adopt, out var adoptDefinition))
      {
        tree.Details["adopt_effects"] = Strings(Effects(RefKind.Tradition, adoptDefinition.Node));
      }

      if (traditions.TryGetValue(finish, out var finishDefinition))
      {
        tree.Details["finish_effects"] = Strings(Effects(RefKind.Tradition, finishDefinition.Node));
      }

      if (playable == "yes")
      {
        placed.TryAdd(adopt, (definition.Key, "adopt", 0));
        for (var i = 0; i < picks.Count; i++)
        {
          placed.TryAdd(picks[i], (definition.Key, "pick", i + 1));
        }

        placed.TryAdd(finish, (definition.Key, "finish", picks.Count + 1));
      }

      yield return tree;
    }

    foreach (var definition in traditions.Values)
    {
      var tradition = Item(RefKind.Tradition, definition, keepDefinition: true);
      if (placed.TryGetValue(definition.Key, out var where))
      {
        tradition.Details["tree"] = where.Tree;
        tradition.Details["role"] = where.Role;
        tradition.Details["order"] = where.Order;
      }

      yield return tradition;
    }
  }

  private static JsonArray Strings(IEnumerable<string> values) => new(values.Select(v => JsonValue.Create(v)).ToArray<JsonNode?>());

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
    [RefKind.TraditionTree] = ([], []),
    [RefKind.Tradition] = (["custom_tooltip", "custom_tooltip_with_modifiers"], ["modifier"]),
    [RefKind.AscensionPerk] = (["custom_tooltip", "custom_tooltip_with_modifiers"], ["modifier"]),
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
  // (research speed 0.1 is +10%). Anything ending _add is a flat amount, except habitability.
  private static readonly string[] PercentKeys = ["_mult", "_percent", "_speed", "_reduction", "_chance"];

  // Habitability is always a percentage, _add included: pc_ocean_habitability 0.8 is +80%,
  // pop_environment_tolerance 0.1 is +10%, habitability_floor_add 0.5 is +50%.
  private static readonly string[] HabitabilityKeys = ["habitability", "environment_tolerance"];

  private IEnumerable<string> Modifiers(ClausewitzNode block, bool conditional)
  {
    foreach (var entry in block.Children)
    {
      if (entry.IsBlock || entry.Key.Length == 0
          || !double.TryParse(entry.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var amount))
      {
        continue; // potential = { }, description = key, mult = ... are not modifiers
      }

      var percent = HabitabilityKeys.Any(k => entry.Key.Contains(k, StringComparison.Ordinal))
        || (!entry.Key.EndsWith("_add", StringComparison.Ordinal) && PercentKeys.Any(k => entry.Key.Contains(k, StringComparison.Ordinal)));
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
        // Text the game fills in by script ([GetCrimeDeviancy]) comes back as the key, readable: not a name.
        if (name.Length > 0 && name != LocalisationTable.Pretty(candidate) && name != name.ToUpperInvariant())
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
