using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Model;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>
/// The Planet Resource Deficit charge (4.6 deficit logistics) eating a large share of trade: warning at
/// a quarter of trade income before the charge (and at least 10 a month), critical when it turns trade
/// negative. Local shortfalls on their own are normal and stay on the board as information.
/// </summary>
public sealed class DeficitChargeDetector : IAlertDetector
{
  internal const double MinCharge = 10;
  internal const double Share = 0.25;

  public string Key => "deficit_charge";

  public IEnumerable<AlertCandidate> Detect(DetectionContext context)
  {
    if (context.Current.Deficits is not { } deficits || context.Current.Budget is not { } budget)
    {
      yield break;
    }

    var charge = deficits.GameCharge ?? deficits.EstimatedCharge;
    var tradeNet = budget.NetOf("trade");
    var beforeCharge = tradeNet + charge;
    if (charge < MinCharge || (beforeCharge > 0 && charge < beforeCharge * Share && tradeNet >= 0))
    {
      yield break;
    }

    var worst = deficits.Planets.OrderByDescending(p => p.Charge).Take(3).ToList();
    var severity = tradeNet < 0 ? AlertSeverity.Critical : AlertSeverity.Warning;
    yield return new AlertCandidate(
      Key,
      "deficit_charge",
      severity,
      $"Planet deficits cost {Text.Compact(charge)} trade a month",
      worst.Count == 0
        ? $"Trade net {Text.Compact(tradeNet)} a month."
        : $"Most from {Text.List(worst.Select(p => p.Name).ToList())}. Trade net {Text.Compact(tradeNet)} a month.",
      new JsonObject
      {
        ["charge"] = charge,
        ["trade_net"] = tradeNet,
        ["planets"] = new JsonArray(worst.Select(p => (JsonNode)new JsonObject
        {
          ["colony_id"] = p.ColonyId,
          ["planet"] = p.Name,
          ["charge"] = p.Charge,
        }).ToArray()),
      });
  }
}
