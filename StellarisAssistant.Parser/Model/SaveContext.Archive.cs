using System.Globalization;
using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  /// <summary>The Grand Archive: megastructure, budget lines, exhibits and Vivarium creatures.</summary>
  public GrandArchive GetGrandArchive()
  {
    var me = Save.PlayerCountryId;
    var archive = (Save.Section("megastructures")?.Children ?? [])
      .FirstOrDefault(m => m.IsBlock && m.Str("type").Contains("grand_archive", StringComparison.Ordinal) && m.Str("owner") == me);

    var name = string.Empty;
    if (archive is not null)
    {
      name = Translate(archive.Str("type"));
      if (SystemOfPlanet(archive.Str("planet")) is { Length: > 0 } system)
      {
        name += $" ({SystemName(system)})";
      }
    }

    static bool IsArchiveLine(string key) =>
      key.Contains("specimen", StringComparison.OrdinalIgnoreCase) || key.Contains("archive", StringComparison.OrdinalIgnoreCase);

    var budget = GetBudget();
    return new GrandArchive(
      name,
      archive is not null,
      budget.Income.Where(kv => IsArchiveLine(kv.Key)).ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.Ordinal),
      budget.Expenses.Where(kv => IsArchiveLine(kv.Key)).ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.Ordinal),
      GetExhibits(),
      GetVivarium());
  }

  /// <summary>The player's specimens, oldest first.</summary>
  public IReadOnlyList<Exhibit> GetExhibits()
  {
    var me = Save.PlayerCountryId;
    var exhibits = new List<Exhibit>();

    foreach (var node in Save.Section("exhibits")?.Children ?? [])
    {
      if (!node.IsBlock || (node.Str("owner") is { Length: > 0 } owner && owner != me) || node.Get("specimen") is not { } specimen)
      {
        continue;
      }

      var key = specimen.Str("specimen");
      var definition = GameFiles.Specimen(key);
      exhibits.Add(new Exhibit(
        node.Key,
        key,
        First("specimen_" + key + "_name", "specimen_" + key, key + "_name", key),
        ExhibitOrigin(specimen.Str("origin")),
        node.Str("exhibit_state"),
        definition is null ? "Unknown category" : SpecimenCategory(definition.Str("type")),
        definition is null ? string.Empty : LocalisationTable.Pretty(definition.Get("inline_script")?.Str("RARITY") ?? string.Empty),
        definition is null ? [] : SpecimenEffects(definition),
        specimen.Str("date_added"),
        specimen.Str("exhibition_date"),
        node.Str("activated") == "yes"));
    }

    // Putting a stored specimen on display copies it into a display slot and can leave the storage
    // entry behind (exhibit_state=none). Drop an undisplayed entry matching one that's on display.
    var shown = exhibits.Where(e => e.OnDisplay).Select(e => (e.Key, e.Added)).ToHashSet();
    return exhibits
      .Where(e => e.OnDisplay || !shown.Contains((e.Key, e.Added)))
      .OrderBy(e => e.Added, StringComparer.Ordinal)
      .ToList();
  }

  /// <summary>Vivarium creatures grouped by species and rarity.</summary>
  public IReadOnlyList<VivariumGroup> GetVivarium()
  {
    var today = Save.Date;
    var groups = new Dictionary<(string Species, string Rarity), (List<string> Names, int Young)>();

    foreach (var critter in Save.Section("vivarium_critters")?.Children ?? [])
    {
      if (!critter.IsBlock)
      {
        continue;
      }

      var implementation = critter.Get("ship_design_implementation");
      var species = "Unknown creature";
      var stages = Save.ShipDesign(implementation?.Str("design") ?? string.Empty)?.Get("growth_stages")?.Blocks() ?? [];
      if (stages.Count > 0)
      {
        var index = (int)(implementation?.Int("growth_stage") ?? 0);
        if (index < 0 || index >= stages.Count)
        {
          index = 0;
        }

        if (stages[index].Str("ship_size") is { Length: > 0 } size)
        {
          species = Localisation.First(size, "shipsize_" + size, size);
        }
      }

      var key = (species, LocalisationTable.Pretty(critter.Str("rarity")));
      if (!groups.TryGetValue(key, out var group))
      {
        group = ([], 0);
      }

      group.Names.Add(RenderName(critter.Get("name")));
      if (critter.Str("maturation_date") is { Length: > 0 } matures && string.CompareOrdinal(matures, today) > 0)
      {
        group.Young++;
      }

      groups[key] = group;
    }

    return groups
      .OrderBy(g => g.Key.Species, StringComparer.Ordinal)
      .ThenBy(g => g.Key.Rarity, StringComparer.Ordinal)
      .Select(g => new VivariumGroup(g.Key.Species, g.Key.Rarity, g.Value.Names, g.Value.Young))
      .ToList();
  }

  private string SpecimenCategory(string type) =>
    type.Length == 0
      ? "Unknown category"
      : Localisation.First("specimen_type_" + type, "specimen_category_" + type, "SPECIMEN_TYPE_" + type.ToUpperInvariant(), type);

  private string ExhibitOrigin(string origin)
  {
    // "country.<id>.name": the empire it came from.
    if (origin.StartsWith("country.", StringComparison.Ordinal) && origin.EndsWith(".name", StringComparison.Ordinal))
    {
      var id = origin["country.".Length..^".name".Length];
      return Save.Country(id) is null ? "a former empire" : CountryName(id);
    }

    // A localisation key (snake_case or dotted, no spaces).
    if (!origin.Contains(' ') && (origin.Contains('_') || origin.Contains('.')))
    {
      if (Localisation.TryGetRaw(origin, out var raw) && raw.Length > 0)
      {
        return Localisation.Translate(origin);
      }

      return origin.Contains('.') ? origin : LocalisationTable.Pretty(origin);
    }

    return origin;
  }

  /// <summary>A specimen's modifiers and resources, rendered for this empire.</summary>
  private List<string> SpecimenEffects(ClausewitzNode definition)
  {
    var effects = new List<string>();

    foreach (var modifier in definition.All("triggered_country_modifier"))
    {
      var (holds, condition, judged) = PotentialHolds(modifier.Get("potential"));
      if (judged && !holds)
      {
        continue;
      }

      foreach (var child in modifier.Children)
      {
        if (child.IsBlock || child.Key is "" or "mult" or "potential")
        {
          continue;
        }

        var effect = FormatModifier(child.Key, child.Value);
        effects.Add(!judged && condition.Length > 0 ? $"{effect} (if {condition})" : effect);
      }
    }

    var resources = definition.Get("resources");
    foreach (var (resource, amount) in resources?.Get("produces")?.NumericValues() ?? new Dictionary<string, double>())
    {
      effects.Add($"{Resources.DisplayName(resource)} {Signed(amount)}/mo");
    }

    foreach (var (resource, amount) in resources?.Get("upkeep")?.NumericValues() ?? new Dictionary<string, double>())
    {
      effects.Add($"{Resources.DisplayName(resource)} {Signed(-amount)}/mo upkeep");
    }

    effects.Sort(StringComparer.Ordinal);
    return effects;
  }

  /// <summary>
  /// Evaluates the simple potentials specimens use. <c>Judged</c> is false when a condition can't be
  /// decided from the save, so the effect is shown with its condition instead.
  /// </summary>
  private (bool Holds, string Condition, bool Judged) PotentialHolds(ClausewitzNode? potential)
  {
    if (potential is null)
    {
      return (true, string.Empty, true);
    }

    var gestalt = IsMachine || IsHive;
    var (holds, judged) = (true, true);
    var conditions = new List<string>();

    foreach (var child in potential.Children)
    {
      if (child.IsBlock)
      {
        judged = false;
        conditions.Add(child.Key);
        continue;
      }

      var wanted = child.Value == "yes";
      if (child.Key == "is_gestalt")
      {
        holds &= gestalt == wanted;
        continue;
      }

      judged = false;
      var label = child.Key.StartsWith("is_", StringComparison.Ordinal) ? child.Key[3..] : child.Key;
      conditions.Add(wanted ? label : "not " + label);
    }

    return (holds, string.Join(", ", conditions), judged);
  }

  private string FormatModifier(string key, string value)
  {
    var name = string.Join(' ', Localisation.First("mod_" + key, key).Split(' ', StringSplitOptions.RemoveEmptyEntries));
    if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
    {
      return $"{name} {value}";
    }

    return key.EndsWith("_mult", StringComparison.Ordinal) ? $"{name} {Signed(number * 100)}%" : $"{name} {Signed(number)}";
  }

  private static string Signed(double value) =>
    (value >= 0 ? "+" : string.Empty) + value.ToString("0.##", CultureInfo.InvariantCulture);
}
