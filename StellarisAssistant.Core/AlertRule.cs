using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace StellarisAssistant.Core;

/// <summary>
/// Where an alert rule is. Mirrors the PostgreSQL enum <c>alert_rule_status</c>
/// (StellarisAssistant.Data/Types/0008_alert_rule_status.sql). Keep both in the same order.
/// </summary>
public enum AlertRuleStatus
{
  /// <summary>Drafted and waiting for the player; never evaluated.</summary>
  Proposed,

  /// <summary>Approved: evaluated after every save.</summary>
  Active,

  /// <summary>Switched off for now; its alerts resolve at the next save.</summary>
  Off,

  /// <summary>Turned down or retired.</summary>
  Dismissed,
}

/// <summary>Who wrote an alert rule. Mirrors the PostgreSQL enum <c>alert_rule_source</c>.</summary>
public enum AlertRuleSource
{
  Builtin,
  AI,
}

/// <summary>What a rule watches: one empire-wide figure, or a figure on every colony.</summary>
public enum AlertRuleSubject
{
  Empire,
  Planet,
}

/// <summary>
/// How an empire rule rolls a planet metric up across the settled colonies: the total, the average,
/// the lowest, the highest, or how many colonies meet a per-planet condition.
/// </summary>
public enum RuleAggregate
{
  Sum,
  Average,
  Min,
  Max,
  Count,
}

/// <summary>
/// A rule's definition, stored as JSON in <c>alert_rules.definition</c>: raise an alert when
/// <see cref="Metric"/> compares to <see cref="Threshold"/> as <see cref="Comparison"/> says ("&lt;",
/// "&lt;=", "&gt;", "&gt;="); keep it until the figure passes <see cref="ClearAt"/>.
/// </summary>
/// <param name="ClearAt">Hysteresis: a raised alert holds until the figure is past this (the safe side of
/// the threshold). Null: it clears as soon as the condition stops holding.</param>
/// <param name="Sustained">Only raise when the condition also held at the previous save (filters one-save blips).</param>
/// <param name="Title">The alert's title; {value}, {threshold}, {metric} and {planet} are filled in. Null: a generated one.</param>
/// <param name="Aggregate">Empire rules only: <see cref="Metric"/> is a planet metric rolled up across the
/// settled colonies this way, and the result is what's compared with <see cref="Threshold"/>.</param>
/// <param name="PlanetComparison">With <see cref="RuleAggregate.Count"/>: the per-colony condition counted
/// ("&lt;" and <see cref="PlanetThreshold"/> 40: colonies with the metric under 40).</param>
/// <param name="Of">A percentage rule: the figure is <see cref="Metric"/> (rolled up, if there's an aggregate)
/// as a percentage of this metric, and <see cref="Threshold"/> is in percent. For empire rules it's an
/// empire metric; for planet rules, a metric on the same colony. No percentage (no alert) when it's zero
/// or negative.</param>
public sealed record AlertRuleDefinition(
  AlertRuleSubject Subject,
  string Metric,
  string Comparison,
  double Threshold,
  double? ClearAt = null,
  bool Sustained = false,
  AlertSeverity Severity = AlertSeverity.Warning,
  string? Title = null,
  RuleAggregate? Aggregate = null,
  string? PlanetComparison = null,
  double? PlanetThreshold = null,
  string? Of = null)
{
  public bool IsPercent => Of is not null;

  /// <summary>An empire rule over a planet metric.</summary>
  public bool IsRollUp => Subject == AlertRuleSubject.Empire && Aggregate is not null;
}

/// <summary>A stored rule. Row of <c>fn_get_alert_rules</c>.</summary>
/// <param name="GameId">The game it's for, or null for every game.</param>
/// <param name="DryRun">What it would have done over the stored history when it was proposed.</param>
public sealed record AlertRule(
  long AlertRuleId,
  long? GameId,
  AlertRuleSource Source,
  string Name,
  AlertRuleDefinition Definition,
  AlertRuleStatus Status,
  string Rationale,
  AlertRuleDryRun? DryRun,
  DateTimeOffset CreatedAt,
  DateTimeOffset? ApprovedAt);

/// <summary>A proposed rule replayed over the stored history, so its noise can be judged before approving.</summary>
/// <param name="SavesChecked">Stored saves the rule was replayed over (just the latest when its metric has no history).</param>
/// <param name="Raises">How many separate alerts it would have raised over them.</param>
/// <param name="SavesFiring">How many of them it would have been raised on.</param>
/// <param name="FiresNow">Whether it would be raised at the latest save.</param>
/// <param name="Now">What it says about the latest save: the figure, or the planets it fires on.</param>
public sealed record AlertRuleDryRun(int SavesChecked, int Raises, int SavesFiring, bool FiresNow, string Now, string? FromDate, string? ToDate);

/// <summary>How rule definitions and dry runs are written as JSON: snake_case, enums as lowercase words.</summary>
public static class AlertRuleJson
{
  public static JsonSerializerOptions Options { get; } = new()
  {
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
  };

  public static JsonObject ToJson(AlertRuleDefinition definition) =>
    JsonSerializer.SerializeToNode(definition, Options)!.AsObject();

  public static AlertRuleDefinition? Definition(string json) => JsonSerializer.Deserialize<AlertRuleDefinition>(json, Options);
}
