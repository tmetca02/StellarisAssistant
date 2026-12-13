namespace StellarisAssistant.Parser.Model;

/// <summary>
/// A nomadic empire's Operational Reserves: energy and minerals share one pool (the resource converter
/// nomadic_operational_reserves makes them bottomless and pays one with the other), kept as the progress
/// of the permanent situation situation_nomad_economy. Its stages (Critical, Struggling, Stable,
/// Thriving) are slices of the capacity, and bring penalties or bonuses.
/// </summary>
public sealed record OperationalReserves
{
  public required double Amount { get; init; }

  /// <summary>The pool's capacity: the last stage's end.</summary>
  public required double Capacity { get; init; }

  public required double LastMonthChange { get; init; }

  /// <summary>The stage the pool is in (0 Critical, 1 Struggling, 2 Stable, 3 Thriving) and its name.</summary>
  public required int Stage { get; init; }
  public required string StageName { get; init; }

  /// <summary>Each stage's lower bound, in order (the first is 0).</summary>
  public required IReadOnlyList<double> StageStarts { get; init; }

  /// <summary>The spending approach (Balance, Full Spending...).</summary>
  public required string Approach { get; init; }
}
