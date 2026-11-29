using System.Globalization;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.AlertRules;

/// <summary>Validation, comparison and wording shared by the evaluator and the dry run.</summary>
public static class RuleLogic
{
  public static IReadOnlyList<string> Comparisons { get; } = ["<", "<=", ">", ">="];

  /// <summary>What's wrong with a definition, one line each; empty when it can be stored.</summary>
  public static IReadOnlyList<string> Validate(AlertRuleDefinition definition)
  {
    var problems = new List<string>();
    var names = RuleMetrics.Names(definition);
    if (!names.Contains(definition.Metric))
    {
      var kind = definition.Subject == AlertRuleSubject.Planet || definition.Aggregate is not null ? "planet" : "empire";
      problems.Add($"Unknown {kind} metric '{definition.Metric}'. Known: {string.Join(", ", names.Order(StringComparer.Ordinal))}.");
    }

    if (definition.Of is { } of)
    {
      // A planet rule's percentage is of a figure on the same colony; an empire rule's (roll-ups too) of an empire figure.
      var ofNames = definition.Subject == AlertRuleSubject.Planet ? RuleMetrics.PlanetMetrics.Keys : RuleMetrics.EmpireMetrics.Keys;
      if (!ofNames.Contains(of))
      {
        var kind = definition.Subject == AlertRuleSubject.Planet ? "planet" : "empire";
        problems.Add($"Unknown {kind} metric '{of}' for 'of' (the percentage's base). Known: {string.Join(", ", ofNames.Order(StringComparer.Ordinal))}.");
      }
    }

    if (definition.Aggregate is not null && definition.Subject == AlertRuleSubject.Planet)
    {
      problems.Add("A planet rule already checks every colony; to roll a planet metric up, use subject empire with an aggregate.");
    }

    if (definition.Aggregate == RuleAggregate.Count)
    {
      if (definition.PlanetComparison is not { } planetComparison || !Comparisons.Contains(planetComparison) || definition.PlanetThreshold is not { } t || !double.IsFinite(t))
      {
        problems.Add("A count needs the per-colony condition: planet_comparison (< <= > >=) and planet_threshold.");
      }
    }
    else if (definition.PlanetComparison is not null || definition.PlanetThreshold is not null)
    {
      problems.Add("planet_comparison and planet_threshold only go with the count aggregate.");
    }

    if (!Comparisons.Contains(definition.Comparison))
    {
      problems.Add($"Comparison must be one of {string.Join(" ", Comparisons)}.");
    }

    if (!double.IsFinite(definition.Threshold))
    {
      problems.Add("The threshold must be a number.");
    }

    if (definition.ClearAt is { } clear && Comparisons.Contains(definition.Comparison) && Holds(definition.Comparison, clear, definition.Threshold) && clear != definition.Threshold)
    {
      // For "<": clear_at has to be above the threshold (the safe side), and the reverse for ">".
      problems.Add($"clear_at {Number(clear)} is on the alert side of the threshold; for '{definition.Comparison}' it has to be {(definition.Comparison.StartsWith('<') ? "above" : "below")} {Number(definition.Threshold)}.");
    }

    if (definition.Title is { Length: > 120 })
    {
      problems.Add("Keep the title under 120 characters.");
    }

    return problems;
  }

  /// <summary>Whether a value meets the rule's condition.</summary>
  public static bool Holds(string comparison, double value, double threshold) => comparison switch
  {
    "<" => value < threshold,
    "<=" => value <= threshold,
    ">" => value > threshold,
    ">=" => value >= threshold,
    _ => false,
  };

  /// <summary>
  /// Whether the rule fires on a value: the condition, or, for an alert that's already live, not yet past
  /// clear_at. <paramref name="previous"/> is the value at the save before (for sustained rules).
  /// </summary>
  public static bool Fires(AlertRuleDefinition rule, double? value, double? previous, bool isLive)
  {
    if (value is not { } v)
    {
      return false;
    }

    if (isLive)
    {
      return rule.ClearAt is { } clear ? !PastClear(rule.Comparison, v, clear) : Holds(rule.Comparison, v, rule.Threshold);
    }

    return Holds(rule.Comparison, v, rule.Threshold)
      && (!rule.Sustained || previous is { } p && Holds(rule.Comparison, p, rule.Threshold));
  }

  // Past clear_at on the safe side: for "<" (alert when low), the value has risen to clear_at or above.
  private static bool PastClear(string comparison, double value, double clear) =>
    comparison.StartsWith('<') ? value >= clear : value <= clear;

  /// <summary>"Any colony's stability < 35 (clears at 45; must hold two saves running) · warning".</summary>
  public static string Describe(AlertRuleDefinition rule)
  {
    var subject = rule.Subject == AlertRuleSubject.Planet ? "Any colony's " : "Empire ";
    var figure = rule.Aggregate switch
    {
      RuleAggregate.Sum => $"total of colonies' {rule.Metric}",
      RuleAggregate.Average => $"average colony {rule.Metric}",
      RuleAggregate.Min => $"lowest colony {rule.Metric}",
      RuleAggregate.Max => $"highest colony {rule.Metric}",
      RuleAggregate.Count => $"number of colonies with {rule.Metric} {rule.PlanetComparison} {Number(rule.PlanetThreshold ?? 0)}",
      _ => rule.Metric,
    };
    var extras = new List<string>();
    if (rule.ClearAt is { } clear)
    {
      extras.Add($"clears at {Number(clear)}");
    }

    if (rule.Sustained)
    {
      extras.Add("must hold two saves running");
    }

    var percent = rule.Of is { } of ? $" as % of {of}" : string.Empty;
    var unit = rule.IsPercent ? "%" : string.Empty;
    return $"{(rule.Aggregate is null ? subject : "Empire: ")}{figure}{percent} {rule.Comparison} {Number(rule.Threshold)}{unit}"
      + (extras.Count > 0 ? $" ({string.Join("; ", extras)})" : string.Empty)
      + $" · {rule.Severity.ToString().ToLowerInvariant()}";
  }

  /// <summary>The alert title: the rule's template filled in, or a generated one.</summary>
  public static string Title(string ruleName, AlertRuleDefinition rule, double value, string? planet = null)
  {
    var template = rule.Title is { Length: > 0 } custom
      ? custom
      : planet is null ? $"{ruleName}: {{metric}} {{value}}" : $"{ruleName} on {{planet}}: {{metric}} {{value}}";

    var unit = rule.IsPercent ? "%" : string.Empty;
    return template
      .Replace("{value}", Number(value) + unit, StringComparison.Ordinal)
      .Replace("{threshold}", Number(rule.Threshold) + unit, StringComparison.Ordinal)
      .Replace("{metric}", MetricLabel(rule), StringComparison.Ordinal)
      .Replace("{planet}", planet ?? "the empire", StringComparison.Ordinal);
  }

  private static string MetricLabel(AlertRuleDefinition rule)
  {
    var metric = rule.Metric.Replace('_', ' ');
    return rule.Aggregate switch
    {
      RuleAggregate.Sum => $"total {metric}",
      RuleAggregate.Average => $"average {metric}",
      RuleAggregate.Min => $"lowest {metric}",
      RuleAggregate.Max => $"highest {metric}",
      RuleAggregate.Count => $"colonies with {metric} {rule.PlanetComparison} {Number(rule.PlanetThreshold ?? 0)}",
      _ => metric,
    } + (rule.Of is { } of ? $" as share of {of.Replace('_', ' ')}" : string.Empty);
  }

  public static string Number(double value) =>
    Math.Abs(value) >= 100 ? value.ToString("0", CultureInfo.InvariantCulture) : value.ToString("0.##", CultureInfo.InvariantCulture);
}
