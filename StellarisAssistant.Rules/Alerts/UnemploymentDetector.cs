using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>
/// Planets with many pops in the idle fallback job (civilians, or maintenance drones for machines):
/// raised at 15% of the planet, held until under 10%.
/// </summary>
public sealed class UnemploymentDetector : IAlertDetector
{
  internal const double RaiseShare = 0.15;
  internal const double ClearShare = 0.10;

  public string Key => "unemployment";

  public IEnumerable<AlertCandidate> Detect(DetectionContext context)
  {
    foreach (var planet in context.Current.Planets.Values.Where(p => !p.IsColonizing && p.Pops > 0))
    {
      var fingerprint = $"unemployment:{planet.ColonyId}";
      var share = planet.Civilians / planet.Pops;
      if (share < (context.IsLive(fingerprint) ? ClearShare : RaiseShare))
      {
        continue;
      }

      var job = planet.IdleJob.Length > 0 ? planet.IdleJob : "idle";
      yield return new AlertCandidate(
        Key,
        fingerprint,
        AlertSeverity.Warning,
        $"{Text.Compact(planet.Civilians)} idle pops on {planet.Name}",
        $"{Text.Percent(share)} of the planet works as {job}; {Text.Compact(planet.VacantJobs)} jobs vacant, {Text.Whole(planet.FreeHousing)} free housing.",
        new JsonObject
        {
          ["colony_id"] = planet.ColonyId,
          ["planet"] = planet.Name,
          ["idle_pops"] = planet.Civilians,
          ["pops"] = planet.Pops,
          ["idle_job"] = job,
          ["vacant_jobs"] = planet.VacantJobs,
        });
    }
  }
}
