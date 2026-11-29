namespace StellarisAssistant.Board;

/// <summary>
/// Everything the sector board shows, for one stored state. Built by <see cref="BoardBuilder"/>; the
/// desktop window and the tablet page render the same model.
/// </summary>
public sealed record SectorBoard
{
  public required long GameId { get; init; }
  public required string EmpireName { get; init; }

  /// <summary>The in-game date of the state shown.</summary>
  public required string GameDate { get; init; }

  /// <summary>True when showing an earlier date from the timeline rather than the latest save.</summary>
  public required bool IsHistorical { get; init; }

  /// <summary>The date the change figures compare against (the previous save), if there is one.</summary>
  public required string? ComparedWith { get; init; }

  public required IReadOnlyList<EconomyLine> Economy { get; init; }

  /// <summary>Estimated trade a month the planets' local shortfalls cost (Planet Resource Deficit).</summary>
  public required double DeficitCharge { get; init; }

  /// <summary>The game's own Planet Resource Deficit line, when the budget has one.</summary>
  public required double? GameDeficitCharge { get; init; }
  public required ResearchLine Research { get; init; }

  /// <summary>Research per discipline as economy rows: monthly points, change, and stored points.</summary>
  public required IReadOnlyList<EconomyLine> ResearchEconomy { get; init; }

  /// <summary>Researched technologies by discipline and tier; null without the game's reference data.</summary>
  public required ResearchProgress? ResearchProgress { get; init; }
  public required MilitarySummary Military { get; init; }
  public required IReadOnlyList<ThreatLine> Threats { get; init; }
  public required IReadOnlyList<DiplomacyLine> Diplomacy { get; init; }
  public required IReadOnlyList<SectorGroup> Sectors { get; init; }
  public required int Colonies { get; init; }
  public required long Pops { get; init; }
  public required IReadOnlyList<TimelineYear> Timeline { get; init; }

  /// <summary>Every flag on every planet, worst first: the board's "needs attention" count.</summary>
  public IEnumerable<BoardFlag> AllFlags =>
    Sectors.SelectMany(s => s.Planets).SelectMany(p => p.Flags).OrderByDescending(f => f.Severity);
}

/// <summary>A resource's stockpile and monthly net, with the change since the previous save.</summary>
/// <param name="RunwayMonths">With a negative net: months until the stockpile runs out.</param>
public sealed record EconomyLine(string Resource, string Label, double Stockpile, double Net, double? NetChange, double? RunwayMonths);

public sealed record ResearchLine(double Total, double? TotalChange, double Physics, double Society, double Engineering);

public sealed record MilitarySummary(
  int Fleets,
  double Power,
  double? PowerChange,
  long NavalCapacityUsed,
  int Starbases,
  int CivilianShips,
  int IdleCivilianShips,
  int SurveyingShips);

/// <summary>A known empire or actor that could hurt us. <see cref="Ratio"/> is their military power over ours.</summary>
public sealed record ThreatLine(string Name, string Type, double Power, double Ratio, string Strength, string Reason);

public sealed record DiplomacyLine(string Name, string Type, double Opinion, IReadOnlyList<string> Agreements, bool IsRival, bool HasEmbassy);

/// <summary>A sector and its planets. The frontier group holds colonies outside any sector.</summary>
public sealed record SectorGroup(string Name, string Governor, bool IsCore, IReadOnlyList<PlanetLine> Planets, bool IsFrontier = false)
{
  public long Pops => Planets.Sum(p => p.Pops);

  /// <summary>Planets with a warning or worse.</summary>
  public int PlanetsNeedingAttention => Planets.Count(p => p.Flags.Any(f => f.Severity >= FlagSeverity.Warning));
}

public sealed record PlanetLine(
  string ColonyId,
  string Name,
  string Class,
  long Size,
  long Pops,
  double Stability,
  double FreeHousing,
  double VacantJobs,
  double IdlePops,
  string IdleJob,
  bool IsCapital,
  IReadOnlyList<BoardFlag> Flags)
{
  /// <summary>A tenth or more of the planet in idle jobs: worth building jobs for.</summary>
  public bool HasManyIdle => Pops > 0 && IdlePops >= Pops * 0.1;
}

public enum FlagSeverity
{
  Info,
  Warning,
  Critical,
}

public sealed record BoardFlag(FlagSeverity Severity, string Text, string? Planet = null);

/// <summary>A year on the timeline, scrubbed to its last stored save.</summary>
public sealed record TimelineYear(int Year, string LastDate, bool IsShown);
