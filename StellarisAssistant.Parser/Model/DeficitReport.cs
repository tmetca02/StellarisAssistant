namespace StellarisAssistant.Parser.Model;

/// <summary>
/// Each planet's local shortfalls and the estimated Planet Resource Deficit charge.
/// </summary>
/// <remarks>
/// Observed in play, not documented by the game: each planet pays trade for its own local shortfall;
/// the empire's Country Base income offsets only the capital's shortfalls; empire surpluses, orbital
/// deposits and market buys never offset a planet's shortfall. <see cref="GameCharge"/> is the game's
/// own figure, so drift from the estimate is visible. <see cref="CostMultiplier"/> is the galaxy's
/// "Planetary Deficit Logistics Cost" setting (<c>galaxy.logistics_planet_deficit_costs</c>), applied to every rate.
/// </remarks>
public sealed record DeficitReport(IReadOnlyList<PlanetDeficit> Planets, double? GameCharge, double CostMultiplier)
{
  public double EstimatedCharge => Planets.Sum(p => p.Charge);

  /// <summary>Trade charged per unit short at the default galaxy setting, or 0 for resources that aren't charged.</summary>
  public static double RateFor(string resource) => resource switch
  {
    "energy" or "minerals" or "food" => 0.125,
    "consumer_goods" => 0.25,
    "alloys" => 0.5,
    "volatile_motes" or "exotic_gases" or "rare_crystals" => 1.25,
    "sr_zro" or "sr_dark_matter" or "sr_living_metal" or "nanites" => 2.5,
    _ => 0,
  };
}

/// <summary>One planet's shortfalls after the capital's Country Base offset, and its estimated charge.</summary>
public sealed record PlanetDeficit(
  string ColonyId,
  string Name,
  bool IsCapital,
  IReadOnlyDictionary<string, double> Shortfall,
  IReadOnlyDictionary<string, double> Offset,
  double Charge);
