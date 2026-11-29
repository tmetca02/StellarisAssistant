using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Rules.Alerts;

namespace StellarisAssistant.Rules.AlertRules;

/// <summary>
/// One active alert rule, run beside the built-in detectors. Its alerts are fingerprinted per rule
/// (and per colony for planet rules), so turning a rule off resolves them at the next save.
/// </summary>
public sealed class AlertRuleDetector(AlertRule rule) : IAlertDetector
{
  public string Key => "rule";

  public IEnumerable<AlertCandidate> Detect(DetectionContext context)
  {
    var definition = rule.Definition;
    if (RuleLogic.Validate(definition).Count > 0)
    {
      yield break; // a definition the app no longer understands (a renamed metric) raises nothing
    }

    if (definition.Subject == AlertRuleSubject.Empire)
    {
      // An empire metric, or a planet metric rolled up across the colonies.
      var fingerprint = $"rule:{rule.AlertRuleId}";
      var value = RuleMetrics.Value(definition, context.Current);
      var previous = context.Previous is { } before ? RuleMetrics.Value(definition, before) : null;
      if (RuleLogic.Fires(definition, value, previous, context.IsLive(fingerprint)))
      {
        yield return Candidate(fingerprint, value!.Value, previous, null, null);
      }

      yield break;
    }

    double? readPlanet(ColonyFacts colony) => RuleMetrics.PlanetValue(definition, colony);
    var earlier = context.Previous is { } prior ? RuleMetrics.Colonies(prior).ToDictionary(c => c.Planet.ColonyId) : null;
    foreach (var colony in RuleMetrics.Colonies(context.Current))
    {
      var planet = colony.Planet;
      var fingerprint = $"rule:{rule.AlertRuleId}:{planet.ColonyId}";
      var value = readPlanet(colony);
      var previous = earlier?.GetValueOrDefault(planet.ColonyId) is { } p ? readPlanet(p) : null;
      if (RuleLogic.Fires(definition, value, previous, context.IsLive(fingerprint)))
      {
        yield return Candidate(fingerprint, value!.Value, previous, planet.Name, planet.ColonyId);
      }
    }
  }

  private AlertCandidate Candidate(string fingerprint, double value, double? previous, string? planet, string? colonyId)
  {
    var definition = rule.Definition;
    var evidence = new JsonObject
    {
      ["rule_id"] = rule.AlertRuleId,
      ["rule"] = rule.Name,
      ["metric"] = definition.Metric,
      ["value"] = Math.Round(value, 2),
      ["previous"] = previous is { } p ? Math.Round(p, 2) : null,
      ["threshold"] = definition.Threshold,
      ["percent_of"] = definition.Of,
    };

    if (colonyId is not null)
    {
      evidence["colony_id"] = colonyId;
      evidence["planet"] = planet;
    }

    return new AlertCandidate(
      Key,
      fingerprint,
      definition.Severity,
      RuleLogic.Title(rule.Name, definition, value, planet),
      $"Rule \"{rule.Name}\": {RuleLogic.Describe(definition)}." + (previous is { } before ? $" Previous save: {RuleLogic.Number(before)}." : string.Empty),
      evidence,
      rule.AlertRuleId);
  }
}
