using StellarisAssistant.Core;
using StellarisAssistant.Parser.Model;

namespace StellarisAssistant.Rules.AlertRules;

/// <summary>A settled colony as a planet rule reads it: the planet and its line in the deficit report.</summary>
public sealed record ColonyFacts(Planet Planet, PlanetDeficit? Deficit);

/// <summary>
/// The figures an alert rule can watch, by name. Empire metrics are the stored metrics' names (what
/// the AI's history tool uses) plus every strategic resource and each resource's runway; planet
/// metrics are read from every settled colony, and an empire rule can roll one up (sum, average,
/// min, max, count). Only the player's own empire: nothing here reads another country, so no rule
/// can get round the intel filter.
/// </summary>
public static class RuleMetrics
{
  /// <summary>Empire metric name to its value in a stored state. Null: no value (a runway that isn't shrinking).</summary>
  public static IReadOnlyDictionary<string, Func<StateView, double?>> EmpireMetrics { get; } = BuildEmpire();

  /// <summary>Planet metric name to its value on one colony.</summary>
  public static IReadOnlyDictionary<string, Func<ColonyFacts, double?>> PlanetMetrics { get; } = BuildPlanet();

  /// <summary>Empire metric name to its value in a metrics row, for the ones stored for every save (the dry run's history).</summary>
  public static IReadOnlyDictionary<string, Func<SnapshotMetrics, double?>> HistoryMetrics { get; } =
    new Dictionary<string, Func<SnapshotMetrics, double?>>(StringComparer.Ordinal)
    {
      ["energy"] = m => m.Energy,
      ["minerals"] = m => m.Minerals,
      ["food"] = m => m.Food,
      ["consumer_goods"] = m => m.ConsumerGoods,
      ["alloys"] = m => m.Alloys,
      ["unity"] = m => m.Unity,
      ["influence"] = m => m.Influence,
      ["trade"] = m => m.Trade,
      ["energy_net"] = m => m.EnergyNet,
      ["minerals_net"] = m => m.MineralsNet,
      ["food_net"] = m => m.FoodNet,
      ["consumer_goods_net"] = m => m.ConsumerGoodsNet,
      ["alloys_net"] = m => m.AlloysNet,
      ["unity_net"] = m => m.UnityNet,
      ["influence_net"] = m => m.InfluenceNet,
      ["trade_net"] = m => m.TradeNet,
      ["physics_research"] = m => m.PhysicsResearch,
      ["society_research"] = m => m.SocietyResearch,
      ["engineering_research"] = m => m.EngineeringResearch,
      ["research_total"] = m => m.PhysicsResearch + m.SocietyResearch + m.EngineeringResearch,
      ["fleet_power"] = m => m.FleetPower,
      ["colonies"] = m => m.Colonies,
      ["pops"] = m => m.Pops,
      ["technologies"] = m => m.Technologies,
      ["ideology_strength"] = m => m.IdeologyStrength,
    };

  /// <summary>The metric names a rule's <see cref="AlertRuleDefinition.Metric"/> can take: planet metrics for planet rules and roll-ups.</summary>
  public static IReadOnlyCollection<string> Names(AlertRuleDefinition rule) =>
    (rule.Subject == AlertRuleSubject.Planet || rule.Aggregate is not null ? PlanetMetrics.Keys : EmpireMetrics.Keys).ToList();

  /// <summary>Settled colonies (not being colonized) with their deficit lines.</summary>
  public static IReadOnlyList<ColonyFacts> Colonies(StateView view)
  {
    var deficits = (view.Deficits?.Planets ?? []).GroupBy(d => d.ColonyId).ToDictionary(g => g.Key, g => g.First());
    return view.Planets.Values
      .Where(p => !p.IsColonizing)
      .Select(p => new ColonyFacts(p, deficits.GetValueOrDefault(p.ColonyId)))
      .ToList();
  }

  /// <summary>
  /// An empire rule's value in a state: the empire metric or the planet metric rolled up, as a
  /// percentage of <see cref="AlertRuleDefinition.Of"/> when it has one. Null when there's nothing to
  /// compare (no colonies to average, a runway that isn't shrinking, a percentage of zero).
  /// </summary>
  public static double? Value(AlertRuleDefinition rule, StateView view) =>
    Percent(Raw(rule, view), rule.Of is { } of ? EmpireMetrics[of](view) : null, rule.IsPercent);

  /// <summary>A planet rule's value on one colony, as a percentage of <see cref="AlertRuleDefinition.Of"/> on that colony when it has one.</summary>
  public static double? PlanetValue(AlertRuleDefinition rule, ColonyFacts colony) =>
    Percent(PlanetMetrics[rule.Metric](colony), rule.Of is { } of ? PlanetMetrics[of](colony) : null, rule.IsPercent);

  /// <summary>An empire rule's value in a metrics row, or null when its metrics aren't stored per save (roll-ups among them).</summary>
  public static double? HistoryValue(AlertRuleDefinition rule, SnapshotMetrics row) =>
    HistoryMetrics.TryGetValue(rule.Metric, out var read)
      ? Percent(read(row), rule.Of is { } of && HistoryMetrics.TryGetValue(of, out var readOf) ? readOf(row) : null, rule.IsPercent)
      : null;

  /// <summary>Whether an empire rule can be replayed over the metrics rows: no roll-up, and every metric it reads stored per save.</summary>
  public static bool HasHistory(AlertRuleDefinition rule) =>
    !rule.IsRollUp && HistoryMetrics.ContainsKey(rule.Metric) && (rule.Of is null || HistoryMetrics.ContainsKey(rule.Of));

  private static double? Percent(double? value, double? of, bool isPercent) =>
    !isPercent ? value
    : value is { } v && of is { } total && total > 0 ? v / total * 100
    : null;

  private static double? Raw(AlertRuleDefinition rule, StateView view)
  {
    if (rule.Aggregate is not { } aggregate)
    {
      return EmpireMetrics[rule.Metric](view);
    }

    var read = PlanetMetrics[rule.Metric];
    var values = Colonies(view).Select(read).OfType<double>().ToList();
    return aggregate switch
    {
      RuleAggregate.Sum => values.Sum(),
      RuleAggregate.Count => values.Count(v => RuleLogic.Holds(rule.PlanetComparison ?? ">", v, rule.PlanetThreshold ?? 0)),
      _ when values.Count == 0 => null,
      RuleAggregate.Average => values.Average(),
      RuleAggregate.Min => values.Min(),
      RuleAggregate.Max => values.Max(),
      _ => null,
    };
  }

  private static Dictionary<string, Func<StateView, double?>> BuildEmpire()
  {
    var metrics = new Dictionary<string, Func<StateView, double?>>(StringComparer.Ordinal);
    foreach (var resource in Resources.Basic.Concat(Resources.Strategic))
    {
      metrics[resource] = v => v.Budget?.StockpileOf(resource) ?? 0;
      metrics[resource + "_net"] = v => v.Budget?.NetOf(resource) ?? 0;
      // Gross monthly figures from the budget's categories (market orders are booked apart, in the net).
      metrics[resource + "_income"] = v => v.Budget?.TotalIncome.GetValueOrDefault(resource) ?? 0;
      metrics[resource + "_expenses"] = v => v.Budget?.TotalExpenses.GetValueOrDefault(resource) ?? 0;
      metrics[resource + "_runway_months"] = v =>
        v.Budget is { } b && b.NetOf(resource) < 0 ? Math.Max(0, b.StockpileOf(resource)) / -b.NetOf(resource) : null;
    }

    foreach (var area in Research.Areas)
    {
      metrics[area + "_research"] = v => v.Research?.Monthly.GetValueOrDefault(area) ?? 0;
    }

    metrics["research_total"] = v => v.Research?.Monthly.Values.Sum() ?? 0;
    metrics["fleet_power"] = v => v.FleetPower;
    metrics["colonies"] = v => v.Planets.Count;
    metrics["pops"] = v => v.Empire?.Pops ?? v.Planets.Values.Sum(p => p.Pops);
    metrics["technologies"] = v => v.Research?.CompletedKeys.Count ?? 0;
    metrics["ideology_strength"] = v => v.IdeologyStrength;
    return metrics;
  }

  private static Dictionary<string, Func<ColonyFacts, double?>> BuildPlanet()
  {
    var metrics = new Dictionary<string, Func<ColonyFacts, double?>>(StringComparer.Ordinal)
    {
      ["stability"] = c => c.Planet.Stability,
      ["crime"] = c => c.Planet.Crime,
      ["free_amenities"] = c => c.Planet.FreeAmenities,
      ["free_housing"] = c => c.Planet.FreeHousing,
      ["vacant_jobs"] = c => c.Planet.VacantJobs,
      ["idle_pops"] = c => c.Planet.Civilians,
      ["idle_share"] = c => c.Planet.Pops > 0 ? c.Planet.Civilians / c.Planet.Pops : 0,
      ["pops"] = c => c.Planet.Pops,

      // 4.6 deficit logistics: the trade a colony pays each month for its local shortfalls (estimated
      // per planet, as the board shows it), and the shortfall itself per resource.
      ["deficit_charge"] = c => c.Deficit?.Charge ?? 0,
    };

    foreach (var resource in Resources.Basic.Concat(Resources.Strategic).Where(r => DeficitReport.RateFor(r) > 0))
    {
      metrics["shortfall_" + resource] = c => c.Deficit?.Shortfall.GetValueOrDefault(resource) ?? 0;
    }

    return metrics;
  }
}
