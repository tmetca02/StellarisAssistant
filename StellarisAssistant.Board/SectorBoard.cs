namespace StellarisAssistant.Board;

/// <summary>
/// Everything the sector board shows, for one stored state. Built by <see cref="BoardBuilder"/>; the
/// desktop window and the tablet page render the same model.
/// </summary>
public sealed record SectorBoard
{
  public required long GameId { get; init; }
  public required string EmpireName { get; init; }

  /// <summary>The empire's government, ethics, civics and origin (null for a state stored without them).</summary>
  public GovernmentSummary? Government { get; init; }

  /// <summary>The empire's species: name, species class and traits (by name), as the save lists them.</summary>
  public IReadOnlyList<SpeciesLine> Species { get; init; } = [];

  /// <summary>The in-game date of the state shown.</summary>
  public required string GameDate { get; init; }

  /// <summary>True when showing an earlier date from the timeline rather than the latest save.</summary>
  public required bool IsHistorical { get; init; }

  /// <summary>The date the change figures compare against (the previous save), if there is one.</summary>
  public required string? ComparedWith { get; init; }

  /// <summary>The date the trend figures compare against (about two in-game years back), if there's a save that old.</summary>
  public string? TrendSince { get; init; }

  public required IReadOnlyList<EconomyLine> Economy { get; init; }

  /// <summary>
  /// A nomadic empire's Operational Reserves (energy and minerals pooled), or null. The economy then shows
  /// one "Operational Reserves" line in place of Energy and Minerals.
  /// </summary>
  public StellarisAssistant.Parser.Model.OperationalReserves? Reserves { get; init; }

  /// <summary>
  /// Strategic resources (motes, gases, crystals, Zro, Dark Matter...) the empire has, makes, spends or
  /// trades. Their change column is empty: the metrics rows only keep the basic resources.
  /// </summary>
  public required IReadOnlyList<EconomyLine> StrategicResources { get; init; }

  /// <summary>Recurring monthly market orders; null when there are none.</summary>
  public MarketSummary? Market { get; init; }

  /// <summary>Estimated trade a month the planets' local shortfalls cost (Planet Resource Deficit).</summary>
  public required double DeficitCharge { get; init; }

  /// <summary>The game's own Planet Resource Deficit line, when the budget has one.</summary>
  public required double? GameDeficitCharge { get; init; }
  public required ResearchLine Research { get; init; }

  /// <summary>Research per discipline as economy rows: monthly points, change, and stored points.</summary>
  public required IReadOnlyList<EconomyLine> ResearchEconomy { get; init; }

  /// <summary>Researched technologies by discipline and tier; null without the game's reference data.</summary>
  public required ResearchProgress? ResearchProgress { get; init; }

  /// <summary>The plan this game follows, set against the save's traditions and perks; null when no plan is linked.</summary>
  public PlanProgress? Plan { get; init; }
  public required MilitarySummary Military { get; init; }
  public required IReadOnlyList<ThreatLine> Threats { get; init; }
  public required IReadOnlyList<DiplomacyLine> Diplomacy { get; init; }
  public required IReadOnlyList<SectorGroup> Sectors { get; init; }

  /// <summary>Willpower ideologies; null when the galaxy has none (or Ideologies are off).</summary>
  public IdeologyBoard? Ideology { get; init; }

  /// <summary>The Adaptive Evolution tab (Evolutionary Predators games), or null.</summary>
  public EvolutionBoard? Evolution { get; init; }
  public required int Colonies { get; init; }
  public required long Pops { get; init; }
  public required IReadOnlyList<TimelineYear> Timeline { get; init; }

  /// <summary>Every flag on every planet, worst first: the board's "needs attention" count.</summary>
  public IEnumerable<BoardFlag> AllFlags =>
    Sectors.SelectMany(s => s.Planets).SelectMany(p => p.Flags).OrderByDescending(f => f.Severity);
}

/// <summary>A resource's stockpile and monthly net, with the change since the previous save.</summary>
/// <param name="RunwayMonths">With a negative net: months until the stockpile runs out.</param>
/// <param name="Net">Monthly net, market orders included (as the game's resource tooltip shows it).</param>
/// <param name="Market">The monthly market orders' part of <paramref name="Net"/> (0 without orders).</param>
public sealed record EconomyLine(string Resource, string Label, double Stockpile, double Net, double? NetChange, double? RunwayMonths, double Market = 0)
{
  /// <summary>The monthly net now less the net at <see cref="SectorBoard.TrendSince"/>; null without a save that old.</summary>
  public double? Trend { get; init; }
}

/// <summary>The recurring market orders, by resource: what's bought and sold each month, and the trade it costs or earns.</summary>
public sealed record MarketSummary(IReadOnlyList<MarketOrder> Orders, double TradeEarned, double TradeSpent);

public sealed record MarketOrder(string Resource, string Label, double Bought, double Sold);

public sealed record ResearchLine(double Total, double? TotalChange, double Physics, double Society, double Engineering)
{
  /// <summary>Total research now less the total at <see cref="SectorBoard.TrendSince"/>.</summary>
  public double? TotalTrend { get; init; }
}

/// <summary>Which way a figure has moved over the trend period.</summary>
public enum TrendDirection
{
  Falling,
  Steady,
  Rising,
}

public static class Trends
{
  /// <summary>
  /// Rising or falling when the change is more than 5% of the larger of the two monthly figures (and at least
  /// one point), so noise around zero or a big income's small wobble reads as steady.
  /// </summary>
  public static TrendDirection Direction(double now, double change)
  {
    var then = now - change;
    var threshold = Math.Max(1, 0.05 * Math.Max(Math.Abs(now), Math.Abs(then)));
    return change > threshold ? TrendDirection.Rising : change < -threshold ? TrendDirection.Falling : TrendDirection.Steady;
  }
}

public sealed record MilitarySummary(
  int Fleets,
  double Power,
  double? PowerChange,
  long NavalCapacityUsed,
  int Starbases,
  int CivilianShips,
  int IdleCivilianShips,
  int SurveyingShips)
{
  /// <summary>Civilian ships by kind: construction, science, then the rest (colony ships...), each with how many are idle.</summary>
  public IReadOnlyList<CivilianGroup> CivilianGroups { get; init; } = [];
}

/// <summary>One kind of civilian ship: how many, and how many have no orders.</summary>
public sealed record CivilianGroup(string Label, int Ships, int Idle);

/// <summary>A known empire or actor that could hurt us. <see cref="Ratio"/> is their military power over ours.</summary>
/// <summary>An unfriendly known empire. <see cref="Power"/> and <see cref="Ratio"/> are null when our intel doesn't show its fleet.</summary>
public sealed record ThreatLine(string Name, string Type, double? Power, double? Ratio, string Strength, string Reason);

/// <param name="Category">"Fallen Empire" or "Awakened Empire"; null for a regular empire.</param>
public sealed record DiplomacyLine(string Name, string Type, double Opinion, IReadOnlyList<string> Agreements, bool IsRival, bool HasEmbassy, string? Category = null);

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
/// <param name="LastDate">The year's last save that can be rebuilt (or its last metrics row when not <paramref name="IsAvailable"/>).</param>
/// <param name="IsAvailable">False when the year has metrics but no stored state to rebuild (history kept
/// at bookmark resolution before deltas were kept).</param>
public sealed record TimelineYear(int Year, string LastDate, bool IsShown, bool IsAvailable = true);

/// <summary>Who the empire is: its government type and authority, ethics, civics and origin, by their in-game names.</summary>
public sealed record GovernmentSummary(string Government, string Authority, IReadOnlyList<string> Ethics, IReadOnlyList<string> Civics, string Origin)
{
  /// <summary>One line for a prompt: "Representative Democracy (Democratic); ethics Egalitarian, Fanatic Xenophile; civics ...; origin Great Mosaic".</summary>
  public override string ToString()
  {
    var government = Government.Length == 0 ? Authority : Authority.Length == 0 || Authority == Government ? Government : $"{Government} ({Authority})";
    static string List(IReadOnlyList<string> items) => items.Count == 0 ? "none" : string.Join(", ", items);
    return $"{government}; ethics {List(Ethics)}; civics {List(Civics)}; origin {(Origin.Length == 0 ? "unknown" : Origin)}";
  }
}

/// <summary>One of the empire's species. Class is the species class (Mammalian, Lithoid...); empty in a state stored before it was read.</summary>
public sealed record SpeciesLine(string Name, string Class, IReadOnlyList<string> Traits);
