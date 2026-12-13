using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Model;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>
/// A resource losing stock each month: warning when the stockpile lasts two years or less, critical at
/// six months or an empty stockpile. A raised alert holds until the runway passes three years or the
/// net turns positive. A nomadic empire's energy and minerals are one pool (Operational Reserves): they're
/// watched together, against the pool, and its Struggling and Critical stages raise their own alerts.
/// </summary>
public sealed class StockpileRunwayDetector : IAlertDetector
{
  internal const double WarningMonths = 24;
  internal const double CriticalMonths = 6;
  internal const double ClearMonths = 36;

  /// <summary>Unity is left out: it's spent in lumps (traditions) and never runs a lasting deficit.</summary>
  internal static readonly string[] Watched = ["energy", "minerals", "food", "consumer_goods", "alloys", "influence", "trade"];

  public string Key => "stockpile_runway";

  public IEnumerable<AlertCandidate> Detect(DetectionContext context)
  {
    if (context.Current.Budget is not { } budget)
    {
      yield break;
    }

    var reserves = context.Current.Reserves;
    if (reserves is not null)
    {
      foreach (var candidate in Reserves(context, budget, reserves))
      {
        yield return candidate;
      }
    }

    foreach (var resource in Watched.Where(r => reserves is null || r is not ("energy" or "minerals")))
    {
      var net = budget.NetOf(resource);
      var stock = budget.StockpileOf(resource);
      if (net >= 0)
      {
        continue;
      }

      var fingerprint = $"runway:{resource}";
      var runway = stock <= 0 ? 0 : stock / -net;
      var threshold = context.IsLive(fingerprint) ? ClearMonths : WarningMonths;
      if (runway > threshold)
      {
        continue;
      }

      var name = Resources.DisplayName(resource);
      var severity = runway <= CriticalMonths ? AlertSeverity.Critical : AlertSeverity.Warning;
      var title = stock <= 0
        ? $"{name} stockpile empty"
        : $"{name} runs out in {Text.Months(runway)}";
      var market = budget.MarketNetOf(resource);
      var detail = $"{name}: {Text.Compact(stock)} stored, {Text.Compact(net)} a month"
        + (market != 0 ? $" (market orders {(market > 0 ? "+" : "")}{Text.Compact(market)})." : ".");

      yield return new AlertCandidate(Key, fingerprint, severity, title, detail, new JsonObject
      {
        ["resource"] = resource,
        ["stockpile"] = stock,
        ["net"] = net,
        ["runway_months"] = Math.Round(runway, 1),
        ["market"] = market,
      });
    }
  }

  /// <summary>Operational Reserves: running down (as a runway) and in a penalty stage.</summary>
  private IEnumerable<AlertCandidate> Reserves(DetectionContext context, Budget budget, OperationalReserves reserves)
  {
    const string Name = "Operational Reserves";
    var net = budget.NetOf("energy") + budget.NetOf("minerals");
    var stored = reserves.Amount;

    // In a penalty stage: Critical (0) is critical, Struggling (1) a warning. Holds until Stable.
    if (reserves.Stage <= 1)
    {
      var severity = reserves.Stage == 0 ? AlertSeverity.Critical : AlertSeverity.Warning;
      yield return new AlertCandidate(Key, "reserves:stage", severity,
        $"{Name}: {reserves.StageName}",
        $"{Name} at {Text.Compact(stored)} of {Text.Compact(reserves.Capacity)} ({reserves.StageName}): fleets and stability are penalised"
          + (reserves.Stage == 0 ? ", and research, unity and alloys cut by 75%." : ".")
          + $" Energy and minerals together {Text.Compact(net)} a month.",
        new JsonObject
        {
          ["stage"] = reserves.Stage,
          ["stage_name"] = reserves.StageName,
          ["reserves"] = stored,
          ["capacity"] = reserves.Capacity,
          ["net"] = net,
        });
    }

    if (net >= 0)
    {
      yield break;
    }

    // Months until the pool drops into Struggling (the Stable stage's start), or to empty when already below.
    const string Fingerprint = "runway:operational_reserves";
    var floor = reserves.StageStarts.Count > 2 && stored > reserves.StageStarts[2] ? reserves.StageStarts[2] : 0;
    var runway = stored <= floor ? 0 : (stored - floor) / -net;
    var threshold = context.IsLive(Fingerprint) ? ClearMonths : WarningMonths;
    if (runway > threshold)
    {
      yield break;
    }

    var what = floor > 0 ? "falls to Struggling" : "runs out";
    yield return new AlertCandidate(Key, Fingerprint, runway <= CriticalMonths ? AlertSeverity.Critical : AlertSeverity.Warning,
      $"{Name} {what} in {Text.Months(runway)}",
      $"{Name}: {Text.Compact(stored)} of {Text.Compact(reserves.Capacity)}, energy and minerals together {Text.Compact(net)} a month.",
      new JsonObject
      {
        ["resource"] = "operational_reserves",
        ["stockpile"] = stored,
        ["net"] = net,
        ["runway_months"] = Math.Round(runway, 1),
        ["floor"] = floor,
      });
  }
}
