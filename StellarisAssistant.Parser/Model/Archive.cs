namespace StellarisAssistant.Parser.Model;

/// <summary>The Grand Archive: the megastructure, its budget lines, exhibits and Vivarium creatures.</summary>
public sealed record GrandArchive(
  string Name,
  bool IsBuilt,
  IReadOnlyDictionary<string, IReadOnlyDictionary<string, double>> Income,
  IReadOnlyDictionary<string, IReadOnlyDictionary<string, double>> Upkeep,
  IReadOnlyList<Exhibit> Exhibits,
  IReadOnlyList<VivariumGroup> Creatures);

/// <summary>
/// A specimen in the archive. <see cref="Effects"/> are base values from the game files, before the
/// archive's per-category multipliers.
/// </summary>
public sealed record Exhibit(
  string Id,
  string Key,
  string Name,
  string Origin,
  string State,
  string Category,
  string Rarity,
  IReadOnlyList<string> Effects,
  string Added,
  string Exhibited,
  bool OnDisplay);

/// <summary>Vivarium creatures of one species and rarity.</summary>
public sealed record VivariumGroup(string Species, string Rarity, IReadOnlyList<string> Names, int NotYetMature);
