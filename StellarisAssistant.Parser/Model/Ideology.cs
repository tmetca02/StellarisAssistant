namespace StellarisAssistant.Parser.Model;

/// <summary>A Willpower ideology in the galaxy. Country names stay hidden until the empire is met.</summary>
public sealed record Ideology
{
  public required string Id { get; init; }
  public required string Name { get; init; }
  public required string Type { get; init; }
  public required string Origin { get; init; }
  public required string OriginId { get; init; }

  /// <summary>The Ideological Authority (the save's <c>custodian</c>).</summary>
  public required string Authority { get; init; }

  public required string AuthorityId { get; init; }
  public required IReadOnlyList<string> Adopters { get; init; }
  public required IReadOnlyList<string> AdopterIds { get; init; }
  public required IReadOnlyList<string> Advocates { get; init; }
  public required IReadOnlyList<string> AdvocateIds { get; init; }
  public required int Systems { get; init; }
  public required int SystemsOurs { get; init; }

  /// <summary>Reach sources, strongest first.</summary>
  public required IReadOnlyList<IdeologyEmitter> Emitters { get; init; }

  public required string CustodyCooldown { get; init; }

  /// <summary>Country name → the ideology's faction in that country.</summary>
  public required IReadOnlyDictionary<string, string> Factions { get; init; }

  public required IReadOnlyList<Tenet> Tenets { get; init; }
  public required IReadOnlyList<GalacticHall> Halls { get; init; }

  public int SystemsOutside => Systems - SystemsOurs;
}

public sealed record IdeologyEmitter(string Source, double Reach);

/// <summary>A codified tenet. <see cref="Cooldown"/> is when it can next be reformulated.</summary>
public sealed record Tenet(string Id, string Key, string Name, string Tier, string Cooldown);

/// <summary>A Galactic Hall megastructure and its Chambers.</summary>
public sealed record GalacticHall(string Id, string Type, string Ethic, string Tier, string Planet, IReadOnlyList<string> Chambers, bool RecentlyRelocated);

/// <summary>The player's own ideology progress (country.modules.standard_ideology_module).</summary>
public sealed record IdeologyState
{
  public required string IdeologyId { get; init; }
  public required double Strength { get; init; }

  /// <summary>The latest monthly change in Strength. Negative risks penalties or an Ideological Revolt.</summary>
  public required double Momentum { get; init; }

  /// <summary>1-based; 0 if Strength sits outside every stage band.</summary>
  public required int Stage { get; init; }

  public required double StageStart { get; init; }
  public required double StageEnd { get; init; }
  public required double MaxStrength { get; init; }
  public required long PendingTenetLevels { get; init; }
  public required double InfluenceUpkeep { get; init; }
  public required IReadOnlyList<double> History { get; init; }

  /// <summary>Months to the next stage at the current momentum, or null if not rising.</summary>
  public double? MonthsToNextStage =>
    Momentum > 0 && Stage > 0 && StageEnd > Strength ? (StageEnd - Strength) / Momentum : null;
}
