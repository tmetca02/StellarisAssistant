namespace StellarisAssistant.Core;

/// <summary>
/// One narrow row per save, kept even after its delta is rolled up into a bookmark. Feeds charts,
/// the timeline and alerts without rebuilding state. Row of <c>snapshot_metrics</c>.
/// </summary>
public sealed record SnapshotMetrics
{
  public required string GameDate { get; init; }

  // Stockpiles.
  public double Energy { get; init; }
  public double Minerals { get; init; }
  public double Food { get; init; }
  public double ConsumerGoods { get; init; }
  public double Alloys { get; init; }
  public double Unity { get; init; }
  public double Influence { get; init; }
  public double Trade { get; init; }

  // Monthly net.
  public double EnergyNet { get; init; }
  public double MineralsNet { get; init; }
  public double FoodNet { get; init; }
  public double ConsumerGoodsNet { get; init; }
  public double AlloysNet { get; init; }
  public double UnityNet { get; init; }
  public double InfluenceNet { get; init; }
  public double TradeNet { get; init; }

  // Monthly research.
  public double PhysicsResearch { get; init; }
  public double SocietyResearch { get; init; }
  public double EngineeringResearch { get; init; }

  public double FleetPower { get; init; }
  public int Colonies { get; init; }
  public long Pops { get; init; }
  public int Technologies { get; init; }

  /// <summary>Willpower Ideological Strength; null without an adopted ideology.</summary>
  public double? IdeologyStrength { get; init; }
}
