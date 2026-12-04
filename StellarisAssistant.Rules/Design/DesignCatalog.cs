using System.Globalization;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Design;

/// <summary>A species archetype the empire designer offers, with its trait budget (common/species_archetypes).</summary>
public sealed record ArchetypeDef(string Key, string Label, int TraitPoints, int MaxTraits);

/// <summary>An ethic: its cost in ethics points and its axis (category). One ethic per axis.</summary>
/// <param name="IsPickable">False for the absolute ethics: an empire can reach them, but never starts with one.</param>
public sealed record EthicDef(string Key, string Name, int Cost, string Category, bool IsPickable = true);

/// <summary>What an item does, to show before picking it: its description and its effects, as the game words them.</summary>
public sealed record ItemInfo(string Description, IReadOnlyList<string> Effects);

/// <summary>An authority, civic or origin with its requirement lists (the government "custom list" syntax).</summary>
/// <param name="CivicPointsAdd">country_government_civic_points_add in its own modifier (Great Mosaic gives one).</param>
/// <param name="ForcedTraits">Traits it puts on the founder species (traits = { trait = x }).</param>
/// <param name="SecondarySpeciesTraits">Null unless it adds a second starting species; then that species' forced traits.</param>
/// <param name="Preference">The founder's world preference it sets (habitability_preference = pc_x), or null.</param>
/// <param name="TraitPointsAdd">Extra trait points by modifier archetype (BIOLOGICAL_species_trait_points_add = 2 → BIOLOGICAL: 2).</param>
/// <param name="TraitPicksAdd">Extra trait picks, the same way (Evolutionary Predators: BIOLOGICAL +1).</param>
public sealed record GovernmentDef(
  string Key,
  string Name,
  RefKind Kind,
  int Cost,
  bool IsPlayable,
  JsonArray? Potential,
  JsonArray? Possible,
  int CivicPointsAdd,
  IReadOnlyList<string> ForcedTraits,
  IReadOnlyList<string>? SecondarySpeciesTraits,
  string? Preference = null,
  IReadOnlyDictionary<string, int>? TraitPointsAdd = null,
  IReadOnlyDictionary<string, int>? TraitPicksAdd = null)
{
  public bool GrantsSecondarySpecies => SecondarySpeciesTraits is not null;
}

/// <summary>A species trait and what limits it in the empire designer.</summary>
/// <param name="IsInitial">False for traits the designer never offers (initial = no): gene-modding, events, ascension.</param>
/// <param name="IsPreference">A world (habitability) preference: a species has exactly one.</param>
/// <param name="IsPickablePreference">A preference the species designer offers (the nine climates); the rest come from origins or events.</param>
public sealed record TraitDef(
  string Key,
  string Name,
  int Cost,
  bool IsInitial,
  IReadOnlySet<string> Archetypes,
  IReadOnlySet<string> Opposites,
  IReadOnlyList<string> AllowedOrigins,
  IReadOnlyList<string> ForbiddenOrigins,
  IReadOnlyList<string> AllowedCivics,
  IReadOnlyList<string> ForbiddenCivics,
  IReadOnlyList<string> AllowedEthics,
  IReadOnlyList<string> ForbiddenEthics,
  bool IsPreference = false,
  bool IsPickablePreference = false,
  string? PlanetClass = null,
  IReadOnlyList<string>? PlanetClasses = null)
{
  /// <summary>The planet classes a world preference is for: its own (trait_pc_X) or the ones it's bound to (machines).</summary>
  public IReadOnlyList<string> PreferredClasses => PlanetClasses is { Count: > 0 } classes ? classes : PlanetClass is { } one ? [one] : [];
}

/// <summary>A tradition tree or ascension perk, with its potential (offered at all) and possible (can be taken) triggers.</summary>
/// <param name="IsAscension">A tradition tree an ascension path unlocks (genetics, cybernetics...).</param>
/// <param name="AdoptPossible">For a tree: what adopting it needs (its adoption tradition's possible), e.g. an ascension tree's path perk.</param>
public sealed record UnlockDef(string Key, string Name, bool IsPlayable, JsonArray? Potential, JsonArray? Possible, bool IsAscension = false, JsonArray? AdoptPossible = null, bool IsPath = false);

/// <summary>Everything the design rules need from the game's reference data, keyed by game key.</summary>
public sealed class DesignCatalog
{
  /// <summary>NGameplay.ETHOS_MAX_POINTS.</summary>
  public const int EthicsPoints = 3;

  /// <summary>NGameplay.GOVERNMENT_CIVIC_POINTS_BASE.</summary>
  public const int BaseCivicPoints = 2;

  /// <summary>The archetypes a founder species can be, as the plan editor offers them (common/species_archetypes).</summary>
  public static IReadOnlyList<ArchetypeDef> Archetypes { get; } =
  [
    new("BIOLOGICAL", "Organic", 2, 5),
    new("LITHOID", "Lithoid", 2, 5),
    new("MACHINE", "Machine", 1, 5),
  ];

  public static ArchetypeDef Archetype(string? key) =>
    Archetypes.FirstOrDefault(a => a.Key == key) ?? Archetypes[0];

  public required IReadOnlyDictionary<string, EthicDef> Ethics { get; init; }
  public required IReadOnlyDictionary<string, GovernmentDef> Authorities { get; init; }
  public required IReadOnlyDictionary<string, GovernmentDef> Civics { get; init; }
  public required IReadOnlyDictionary<string, GovernmentDef> Origins { get; init; }
  public required IReadOnlyDictionary<string, TraitDef> Traits { get; init; }

  public required IReadOnlyDictionary<string, UnlockDef> TraditionTrees { get; init; }
  public required IReadOnlyDictionary<string, UnlockDef> AscensionPerks { get; init; }

  /// <summary>Scripted triggers by name: what each stands for, as ClausewitzJson entries.</summary>
  public required IReadOnlyDictionary<string, JsonArray> ScriptedTriggers { get; init; }

  /// <summary>Descriptions and effects of everything above, by key.</summary>
  public required IReadOnlyDictionary<string, ItemInfo> Info { get; init; }

  public ItemInfo? InfoOf(string key) => Info.GetValueOrDefault(key);

  public static DesignCatalog Empty { get; } = From([]);

  /// <summary>A key's name: whichever kind has it, else the key.</summary>
  public string Name(string key) =>
    Ethics.TryGetValue(key, out var e) ? e.Name
    : Civics.TryGetValue(key, out var c) ? c.Name
    : Origins.TryGetValue(key, out var o) ? o.Name
    : Authorities.TryGetValue(key, out var a) ? a.Name
    : Traits.TryGetValue(key, out var t) ? t.Name
    : TraditionTrees.TryGetValue(key, out var tree) ? tree.Name
    : AscensionPerks.TryGetValue(key, out var perk) ? perk.Name
    : Archetypes.FirstOrDefault(x => x.Key == key)?.Label
    ?? key;

  public static DesignCatalog From(IEnumerable<ReferenceItem> items)
  {
    var list = items.ToList();
    return new DesignCatalog
    {
      Ethics = list.Where(i => i.Kind == RefKind.Ethic).ToDictionary(i => i.Key, i => new EthicDef(
        i.Key, i.Name, Int(i.Details["cost"], 1), (string?)i.Details["category"] ?? i.Key,
        !i.Key.StartsWith("ethic_absolute_", StringComparison.Ordinal))),
      Authorities = Governments(list, RefKind.Authority),
      Civics = Governments(list, RefKind.Civic),
      Origins = Governments(list, RefKind.Origin),
      Traits = list.Where(i => i.Kind == RefKind.SpeciesTrait).ToDictionary(i => i.Key, Trait),
      TraditionTrees = list.Where(i => i.Kind == RefKind.TraditionTree).ToDictionary(i => i.Key, i => Unlock(i, (bool?)i.Details["ascension"] ?? false) with
      {
        AdoptPossible = list.FirstOrDefault(t => t.Kind == RefKind.Tradition && t.Key == (string?)i.Details["adoption_bonus"])?.Definition is { } adopt
          ? Block(adopt, "possible")
          : null,
      }),
      AscensionPerks = list.Where(i => i.Kind == RefKind.AscensionPerk).ToDictionary(i => i.Key, i => Unlock(i, false)),
      ScriptedTriggers = list.Where(i => i.Kind == RefKind.ScriptedTrigger && i.Definition is not null).ToDictionary(i => i.Key, i => i.Definition!),
      Info = list
        .GroupBy(i => i.Key)
        .ToDictionary(g => g.Key, g => new ItemInfo(g.First().Description, Strings(g.First().Details["effects"]).ToList())),
    };
  }

  private static Dictionary<string, GovernmentDef> Governments(List<ReferenceItem> items, RefKind kind) =>
    items.Where(i => i.Kind == kind).ToDictionary(i => i.Key, i =>
    {
      var definition = i.Definition ?? [];
      var secondary = Block(definition, "has_secondary_species");
      var modifierBlock = Block(definition, "modifier");
      return new GovernmentDef(
        i.Key,
        i.Name,
        kind,
        Int(i.Details["cost"], kind == RefKind.Civic ? 1 : 0),
        (string?)i.Details["playable"] != "no",
        Block(definition, "potential"),
        Block(definition, "possible"),
        Block(definition, "modifier") is { } modifier ? Int(Scalar(modifier, "country_government_civic_points_add"), 0) : 0,
        TraitKeys(Block(definition, "traits")),
        secondary is null ? null : TraitKeys(Block(secondary, "traits")),
        (string?)Scalar(definition, "habitability_preference"),
        ArchetypeAdds(modifierBlock, "_species_trait_points_add"),
        ArchetypeAdds(modifierBlock, "_species_trait_picks_add"));
    });

  /// <summary>BIOLOGICAL_species_trait_points_add = 2 and the like, by the archetype the key starts with.</summary>
  private static Dictionary<string, int> ArchetypeAdds(JsonArray? modifier, string suffix) =>
    (modifier ?? []).OfType<JsonObject>()
      .Select(e => ((string?)e["k"] ?? string.Empty, e["v"]))
      .Where(e => e.Item1.EndsWith(suffix, StringComparison.Ordinal) && e.Item1.Length > suffix.Length)
      .GroupBy(e => e.Item1[..^suffix.Length], StringComparer.Ordinal)
      .ToDictionary(g => g.Key, g => g.Sum(e => Int(e.Item2, 0)), StringComparer.Ordinal);

  private static UnlockDef Unlock(ReferenceItem item, bool ascension)
  {
    var definition = item.Definition ?? [];
    return new UnlockDef(item.Key, item.Name, (string?)item.Details["playable"] != "no", Block(definition, "potential"), Block(definition, "possible"), ascension,
      IsPath: (bool?)item.Details["path"] ?? false);
  }

  private static TraitDef Trait(ReferenceItem item)
  {
    var definition = item.Definition ?? [];
    // cost = 2, or cost = { base = 2 modifier = { ... } }: the designer uses the base.
    var cost = Block(definition, "cost") is { } costBlock ? Int(Scalar(costBlock, "base"), 0) : Int(item.Details["cost"], 0);
    return new TraitDef(
      item.Key,
      item.Name,
      cost,
      (string?)Scalar(definition, "initial") != "no",
      Strings(item.Details["allowed_archetypes"]).ToHashSet(StringComparer.Ordinal),
      Strings(item.Details["opposites"]).ToHashSet(StringComparer.Ordinal),
      Strings(item.Details["allowed_origins"]).ToList(),
      Strings(item.Details["forbidden_origins"]).ToList(),
      Strings(item.Details["allowed_civics"]).ToList(),
      Strings(item.Details["forbidden_civics"]).ToList(),
      Strings(item.Details["allowed_ethics"]).ToList(),
      Strings(item.Details["forbidden_ethics"]).ToList(),
      Bool(item.Details["preference"]),
      Bool(item.Details["pickable_preference"]),
      (string?)item.Details["planet_class"],
      Strings(item.Details["planet_classes"]).ToList());
  }

  /// <summary>The first entry named <paramref name="key"/> that is a block, as ClausewitzJson entries.</summary>
  internal static JsonArray? Block(JsonArray entries, string key) =>
    entries.OfType<JsonObject>().FirstOrDefault(e => (string?)e["k"] == key && e["v"] is JsonArray)?["v"] as JsonArray;

  internal static JsonNode? Scalar(JsonArray entries, string key) =>
    entries.OfType<JsonObject>().FirstOrDefault(e => (string?)e["k"] == key && e["v"] is JsonValue)?["v"];

  private static IReadOnlyList<string> TraitKeys(JsonArray? block) =>
    block is null ? [] : block.OfType<JsonObject>().Where(e => (string?)e["k"] == "trait").Select(e => (string?)e["v"]).OfType<string>().ToList();

  /// <summary>A list's text values. A key the definition repeats makes a list of lists: flattened.</summary>
  private static IEnumerable<string> Strings(JsonNode? node) => node switch
  {
    JsonArray list => list.SelectMany(Strings),
    JsonValue single when single.TryGetValue(out string? text) => [text],
    _ => [],
  };

  private static bool Bool(JsonNode? node) => node is JsonValue v && v.TryGetValue(out bool b) && b;

  private static int Int(JsonNode? node, int fallback) => node switch
  {
    JsonValue v when v.TryGetValue(out int i) => i,
    JsonValue v when v.TryGetValue(out long l) => (int)l,
    JsonValue v when v.TryGetValue(out double d) => (int)Math.Round(d),
    JsonValue v when v.TryGetValue(out string? s) && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) => (int)Math.Round(d),
    _ => fallback,
  };
}
