namespace StellarisAssistant.Board;

/// <summary>The board's Ideology tab: our ideology, if we've adopted one, and every other ideology in the galaxy.</summary>
public sealed record IdeologyBoard(OurIdeology? Ours, IReadOnlyList<OtherIdeology> Others);

/// <summary>Our adopted ideology and our progress in it.</summary>
public sealed record OurIdeology
{
  public required string Name { get; init; }

  /// <summary>The ethic it's built on, in words ("Spiritualist").</summary>
  public required string Type { get; init; }
  public required string FoundedBy { get; init; }
  public required string Authority { get; init; }

  /// <summary>We are its Ideological Authority.</summary>
  public required bool IsAuthority { get; init; }

  /// <summary>When the Authority can next change hands.</summary>
  public required string CustodyCooldown { get; init; }

  public required double Strength { get; init; }
  public required double MaxStrength { get; init; }

  /// <summary>1-based; 0 when Strength sits outside every stage band.</summary>
  public required int Stage { get; init; }
  public required double StageStart { get; init; }
  public required double StageEnd { get; init; }

  /// <summary>Strength gained (or lost) last month. Falling Strength risks penalties and an Ideological Revolt.</summary>
  public required double Momentum { get; init; }
  public required double? MonthsToNextStage { get; init; }
  public required long TenetLevelsReady { get; init; }

  /// <summary>Influence a month the ideology costs (negative).</summary>
  public required double InfluenceUpkeep { get; init; }

  /// <summary>Strength month by month, oldest first.</summary>
  public required IReadOnlyList<double> History { get; init; }

  public required IReadOnlyList<string> Adopters { get; init; }
  public required IReadOnlyList<string> Advocates { get; init; }

  /// <summary>"Sildor Commonwealth: Revelation of Sildorananity": its faction in each adopting empire.</summary>
  public required IReadOnlyList<string> Factions { get; init; }
  public required int Systems { get; init; }
  public required int SystemsOurs { get; init; }

  /// <summary>What spreads it, strongest first: planet or hall, and its Reach.</summary>
  public required IReadOnlyList<ReachSource> ReachSources { get; init; }
  public required IReadOnlyList<TenetLine> Tenets { get; init; }
  public required IReadOnlyList<HallLine> Halls { get; init; }

  /// <summary>How far through the current stage, 0 to 1.</summary>
  public double StageProgress => StageEnd > StageStart ? Math.Clamp((Strength - StageStart) / (StageEnd - StageStart), 0, 1) : 0;
}

/// <summary>Another ideology: who leads it and how far it reaches, into our systems too.</summary>
public sealed record OtherIdeology(string Name, string Type, string Authority, string FoundedBy, int Adopters, int Systems, int SystemsInOurBorders, bool WeAdoptedIt);

public sealed record ReachSource(string Source, double Reach);

/// <summary>A codified tenet: its slot, and when it can next be reformulated.</summary>
public sealed record TenetLine(string Name, string Tier, string Cooldown);

/// <summary>A Galactic Hall and its Chambers.</summary>
public sealed record HallLine(string Planet, string Tier, string Ethic, IReadOnlyList<string> Chambers, bool RecentlyRelocated);
