using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>
/// Unfriendly empires (rival, negative opinion of us, or a threat rating) whose fleet power, as far as
/// our intel shows, matches ours: warning at 1x, critical at 2x, held until under 0.8x. Empires whose
/// fleet we can't see raise nothing: the alert would be a guess.
/// </summary>
public sealed class RivalFleetDetector : IAlertDetector
{
  internal const double Raise = 1.0;
  internal const double Critical = 2.0;
  internal const double Clear = 0.8;

  public string Key => "rival_fleet";

  public IEnumerable<AlertCandidate> Detect(DetectionContext context)
  {
    var ourPower = context.Current.FleetPower;
    foreach (var neighbor in context.Current.Neighbors)
    {
      if (!neighbor.CanThreaten || neighbor.MilitaryPower is not { } power || neighbor.UnfriendlyReason is not { } reason)
      {
        continue;
      }

      var fingerprint = $"fleet:{neighbor.Id}";
      var ratio = ourPower > 0 ? power / ourPower : double.PositiveInfinity;
      if (ratio < (context.IsLive(fingerprint) ? Clear : Raise))
      {
        continue;
      }

      var times = double.IsInfinity(ratio) ? "more than" : $"{ratio.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)}x";
      yield return new AlertCandidate(
        Key,
        fingerprint,
        ratio >= Critical ? AlertSeverity.Critical : AlertSeverity.Warning,
        double.IsInfinity(ratio) ? $"{neighbor.Name} has a fleet and we don't" : $"{neighbor.Name}'s fleet is {times} ours",
        $"{Text.Compact(power)} against our {Text.Compact(ourPower)}. {reason}.",
        new JsonObject
        {
          ["country_id"] = neighbor.Id,
          ["name"] = neighbor.Name,
          ["their_power"] = power,
          ["our_power"] = ourPower,
          ["ratio"] = double.IsInfinity(ratio) ? null : Math.Round(ratio, 2),
          ["intel"] = neighbor.Intel,
        });
    }
  }
}
