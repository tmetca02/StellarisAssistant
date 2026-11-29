using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>
/// Wars we're part of: critical when declared on us, or when our war exhaustion reaches 75% (forced
/// status quo at 100%); warning for a war we started.
/// </summary>
public sealed class WarDetector : IAlertDetector
{
  internal const double HighExhaustion = 0.75;

  public string Key => "war";

  public IEnumerable<AlertCandidate> Detect(DetectionContext context)
  {
    foreach (var war in context.Current.Wars)
    {
      var enemies = war.Enemies.Select(e => e.Name).Distinct().ToList();
      var leader = war.Enemies.FirstOrDefault(e => e.IsPrimary)?.Name ?? enemies.FirstOrDefault() ?? "an unknown empire";
      var critical = !war.WeAreAttacker || war.OurExhaustion >= HighExhaustion;
      var goal = war.WeAreAttacker ? war.AttackerWarGoal : war.DefenderWarGoal;
      var theirGoal = war.WeAreAttacker ? war.DefenderWarGoal : war.AttackerWarGoal;

      yield return new AlertCandidate(
        Key,
        $"war:{war.Id}",
        critical ? AlertSeverity.Critical : AlertSeverity.Warning,
        war.WeAreAttacker ? $"At war with {leader}" : $"{leader} declared war on us",
        $"{war.Name} since {war.StartDate}. Exhaustion: ours {Text.Percent(war.OurExhaustion)}, theirs {Text.Percent(war.EnemyExhaustion)}."
          + (theirGoal.Length > 0 ? $" Their goal: {theirGoal}." : string.Empty),
        new JsonObject
        {
          ["war_id"] = war.Id,
          ["name"] = war.Name,
          ["start_date"] = war.StartDate,
          ["we_are_attacker"] = war.WeAreAttacker,
          ["enemies"] = new JsonArray(enemies.Select(e => (JsonNode)JsonValue.Create(e)!).ToArray()),
          ["our_goal"] = goal,
          ["their_goal"] = theirGoal,
          ["our_exhaustion"] = war.OurExhaustion,
          ["their_exhaustion"] = war.EnemyExhaustion,
        });
    }
  }
}
