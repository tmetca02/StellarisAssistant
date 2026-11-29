using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>
/// Other countries' claims on our systems, one alert per claimant listing the systems. Critical when
/// the claimant is unfriendly and its fleet (as far as our intel shows) is at least ours.
/// </summary>
public sealed class ClaimsDetector : IAlertDetector
{
  public string Key => "claims";

  public IEnumerable<AlertCandidate> Detect(DetectionContext context)
  {
    var neighbors = context.Current.Neighbors.ToDictionary(n => n.Id, StringComparer.Ordinal);
    var ourPower = context.Current.FleetPower;

    foreach (var claimant in context.Current.Claims.GroupBy(c => c.ClaimantId, StringComparer.Ordinal))
    {
      var systems = claimant.OrderBy(c => c.System, StringComparer.CurrentCulture).ToList();
      var name = systems[0].Claimant;
      var known = neighbors.GetValueOrDefault(claimant.Key);
      var dangerous = known is { UnfriendlyReason: not null, MilitaryPower: { } power } && power >= ourPower;

      var names = systems.Select(s => s.System).ToList();
      yield return new AlertCandidate(
        Key,
        $"claims:{claimant.Key}",
        dangerous ? AlertSeverity.Critical : AlertSeverity.Warning,
        systems.Count == 1 ? $"{name} claims {names[0]}" : $"{name} claims {systems.Count} of our systems",
        $"{Text.List(names)}." + (known?.UnfriendlyReason is { } reason ? $" {reason}." : string.Empty),
        new JsonObject
        {
          ["claimant_id"] = claimant.Key,
          ["claimant"] = name,
          ["systems"] = new JsonArray(systems.Select(s => (JsonNode)new JsonObject
          {
            ["system_id"] = s.SystemId,
            ["system"] = s.System,
            ["claims"] = s.Strength,
            ["date"] = s.Date,
          }).ToArray()),
        });
    }
  }
}
