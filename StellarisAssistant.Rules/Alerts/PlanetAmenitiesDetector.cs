using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>
/// Planets short of amenities by at least 5 and a tenth of what they use (small, passing shortfalls
/// are left to the board). Holds while the planet is short at all.
/// </summary>
public sealed class PlanetAmenitiesDetector : IAlertDetector
{
  internal const double MinShortfall = 5;
  internal const double ShortfallShare = 0.1;

  public string Key => "planet_amenities";

  public IEnumerable<AlertCandidate> Detect(DetectionContext context)
  {
    foreach (var planet in context.Current.Planets.Values.Where(p => !p.IsColonizing && p.FreeAmenities < 0))
    {
      var fingerprint = $"amenities:{planet.ColonyId}";
      var shortfall = -planet.FreeAmenities;
      var raise = context.IsLive(fingerprint)
        || (shortfall >= MinShortfall && shortfall >= planet.AmenitiesUsage * ShortfallShare);
      if (!raise)
      {
        continue;
      }

      yield return new AlertCandidate(
        Key,
        fingerprint,
        AlertSeverity.Warning,
        $"{planet.Name} is short {Text.Whole(shortfall)} amenities",
        $"Makes {Text.Whole(planet.Amenities)}, uses {Text.Whole(planet.AmenitiesUsage)}; stability {Text.Whole(planet.Stability)}.",
        new JsonObject
        {
          ["colony_id"] = planet.ColonyId,
          ["planet"] = planet.Name,
          ["amenities"] = planet.Amenities,
          ["usage"] = planet.AmenitiesUsage,
          ["free_amenities"] = planet.FreeAmenities,
          ["stability"] = planet.Stability,
        });
    }
  }
}
