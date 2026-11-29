using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Model;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>
/// A resource losing stock each month: warning when the stockpile lasts two years or less, critical at
/// six months or an empty stockpile. A raised alert holds until the runway passes three years or the
/// net turns positive.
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

    foreach (var resource in Watched)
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
}
