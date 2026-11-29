using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.AlertRules;

/// <summary>
/// Replays a proposed rule before it's approved. Empire metrics kept for every save (the metrics rows)
/// are replayed over the whole history, with the same hysteresis and sustained logic the evaluator
/// uses, to count how many alerts it would have raised; other metrics, and planet rules, are checked
/// against the latest save only.
/// </summary>
public static class RuleDryRun
{
  public static AlertRuleDryRun Run(AlertRuleDefinition rule, IReadOnlyList<SnapshotMetrics> history, StateView current, StateView? previous)
  {
    if (rule.Subject == AlertRuleSubject.Planet)
    {
      double? read(ColonyFacts colony) => RuleMetrics.PlanetValue(rule, colony);
      var earlier = previous is null ? null : RuleMetrics.Colonies(previous).ToDictionary(c => c.Planet.ColonyId);
      var firing = RuleMetrics.Colonies(current)
        .Select(c => (c.Planet, Value: read(c), Previous: earlier?.GetValueOrDefault(c.Planet.ColonyId) is { } before ? read(before) : null))
        .Where(x => RuleLogic.Fires(rule, x.Value, x.Previous, isLive: false))
        .OrderBy(x => x.Value)
        .ToList();

      var now = firing.Count == 0
        ? "fires on no colony at the latest save"
        : $"fires on {firing.Count} {(firing.Count == 1 ? "colony" : "colonies")} at the latest save: "
          + string.Join(", ", firing.Take(5).Select(x => $"{x.Planet.Name} ({RuleLogic.Number(x.Value!.Value)}{(rule.IsPercent ? "%" : "")})"))
          + (firing.Count > 5 ? ", ..." : string.Empty);
      return new AlertRuleDryRun(1, firing.Count, firing.Count > 0 ? 1 : 0, firing.Count > 0, now, current.GameDate, current.GameDate);
    }

    var latest = RuleMetrics.Value(rule, current);
    var unit = rule.IsPercent ? "%" : string.Empty;
    var latestText = latest is { } v ? $"the figure is {RuleLogic.Number(v)}{unit} at the latest save" : "the figure has no value at the latest save";

    // Roll-ups read every colony, which only the stored states have: checked on the latest saves.
    if (!RuleMetrics.HasHistory(rule) || history.Count == 0)
    {
      var fires = RuleLogic.Fires(rule, latest, previous is { } p ? RuleMetrics.Value(rule, p) : null, isLive: false);
      var why = rule.IsRollUp ? " (roll-ups are checked on the latest save)" : " (no stored history for this metric)";
      return new AlertRuleDryRun(1, fires ? 1 : 0, fires ? 1 : 0, fires, latestText + why, current.GameDate, current.GameDate);
    }

    var live = false;
    double? before = null;
    int raises = 0, savesFiring = 0;
    foreach (var row in history)
    {
      var value = RuleMetrics.HistoryValue(rule, row);
      var firesHere = RuleLogic.Fires(rule, value, before, live);
      if (firesHere && !live)
      {
        raises++;
      }

      if (firesHere)
      {
        savesFiring++;
      }

      live = firesHere;
      before = value;
    }

    return new AlertRuleDryRun(history.Count, raises, savesFiring, live, latestText, history[0].GameDate, history[^1].GameDate);
  }
}
