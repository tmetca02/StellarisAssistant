namespace StellarisAssistant.Parser.Model;

/// <summary>Research queues, current options, completed technologies, stored and monthly research.</summary>
public sealed record Research(
  IReadOnlyList<ResearchItem> Queues,
  IReadOnlyDictionary<string, IReadOnlyList<string>> Options,
  IReadOnlyList<string> Completed,
  IReadOnlyList<string> CompletedKeys,
  IReadOnlyDictionary<string, double> Stored,
  IReadOnlyDictionary<string, double> Monthly)
{
  public static IReadOnlyList<string> Areas { get; } = ["physics", "society", "engineering"];
}

/// <summary>A research queue entry: a technology, or a special project researched like one.</summary>
public sealed record ResearchItem(string Area, string Key, string Name, double Progress, string Started, bool IsSpecialProject);

/// <summary>Adopted tradition trees and ascension perks.</summary>
public sealed record Traditions(IReadOnlyList<TraditionTree> Trees, IReadOnlyList<string> AscensionPerks, IReadOnlyList<string> AscensionPerkKeys);

/// <summary>An adopted tradition tree: the traditions picked so far (names, and their keys in the same order), and whether it's finished.</summary>
public sealed record TraditionTree(string Key, string Name, IReadOnlyList<string> Picked, bool IsFinished, IReadOnlyList<string>? PickedKeys = null);

/// <summary>A species the player owns, with its traits and the rights applied to it.</summary>
public sealed record SpeciesInfo(
  string Id,
  string Name,
  string Class,
  IReadOnlyList<string> Traits,
  IReadOnlyList<string> TraitKeys,
  IReadOnlyDictionary<string, string> Rights);

/// <summary>The galaxy settings chosen at game start.</summary>
public sealed record GalaxySettings
{
  public required string Size { get; init; }
  public required string Shape { get; init; }
  public required string Difficulty { get; init; }
  public required long Empires { get; init; }
  public required long FallenEmpires { get; init; }
  public required long MarauderEmpires { get; init; }
  public required long NomadEmpires { get; init; }
  public required double Habitability { get; init; }
  public required double Crises { get; init; }
  public required double Technology { get; init; }
  public required double GrowthScale { get; init; }

  /// <summary>"Planetary Deficit Logistics Cost": scales every planet-deficit trade charge.</summary>
  public required double PlanetDeficitCosts { get; init; }

  public required bool IsIronman { get; init; }
  public required long MidGameYear { get; init; }
  public required long EndGameYear { get; init; }
  public required long VictoryYear { get; init; }
}

/// <summary>Special projects, event chains and the council agenda.</summary>
public sealed record Projects(
  IReadOnlyList<SpecialProject> SpecialProjects,
  IReadOnlyList<EventChain> EventChains,
  string CouncilAgenda,
  double CouncilAgendaProgress);

/// <summary>A special project. <see cref="DaysLeft"/> is set while it's in progress; <see cref="Location"/> is where it is.</summary>
public sealed record SpecialProject(string Id, string Key, string Name, string Status, long? DaysLeft, string Location = "");

/// <summary>An event chain with its counters (e.g. clues found), by name; <see cref="CounterKeys"/> by the game's key.</summary>
public sealed record EventChain(string Key, string Name, IReadOnlyDictionary<string, string> Counters)
{
  public IReadOnlyDictionary<string, string> CounterKeys { get; init; } = new Dictionary<string, string>();
}

/// <summary>One of the player's spy networks.</summary>
public sealed record SpyNetwork(string Target, double Level, string Spymaster, string Formed)
{
  public bool IsActive => Spymaster.Length > 0 || Level > 0 || Formed.Length > 0;
}
