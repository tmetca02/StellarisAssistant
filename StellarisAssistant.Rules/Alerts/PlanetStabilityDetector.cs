using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>
/// Planets losing stability: critical under 30 (unrest and crime), warning under 40, or warning when it
/// fell 15 or more since the previous save and is under 60. Holds until stability is back over 50.
/// Planets still being colonized are skipped.
/// </summary>
public sealed class PlanetStabilityDetector : IAlertDetector
{
  internal const double Critical = 30;
  internal const double Low = 40;
  internal const double FallBy = 15;
  internal const double FallingBelow = 60;
  internal const double Clear = 50;

  public string Key => "planet_stability";

  public IEnumerable<AlertCandidate> Detect(DetectionContext context)
  {
    var previous = context.Previous?.Planets;
    foreach (var planet in context.Current.Planets.Values.Where(p => !p.IsColonizing))
    {
      var fingerprint = $"stability:{planet.ColonyId}";
      double? before = previous?.GetValueOrDefault(planet.ColonyId) is { IsColonizing: false } earlier ? earlier.Stability : null;
      var stability = planet.Stability;
      var falling = before is { } b && b - stability >= FallBy && stability < FallingBelow;
      var raise = stability < Low || falling || (context.IsLive(fingerprint) && stability < Clear);
      if (!raise)
      {
        continue;
      }

      var severity = stability < Critical ? AlertSeverity.Critical : AlertSeverity.Warning;
      var title = falling && stability >= Low
        ? $"Stability falling on {planet.Name}: {Text.Whole(before!.Value)} to {Text.Whole(stability)}"
        : $"Stability {Text.Whole(stability)} on {planet.Name}";
      var detail = $"Crime {Text.Whole(planet.Crime)}, free amenities {Text.Whole(planet.FreeAmenities)}, free housing {Text.Whole(planet.FreeHousing)}.";

      yield return new AlertCandidate(Key, fingerprint, severity, title, detail, new JsonObject
      {
        ["colony_id"] = planet.ColonyId,
        ["planet"] = planet.Name,
        ["stability"] = stability,
        ["previous_stability"] = before,
        ["crime"] = planet.Crime,
        ["free_amenities"] = planet.FreeAmenities,
      });
    }
  }
}
