using System.Text.Json.Nodes;

namespace StellarisAssistant.Core;

/// <summary>A stored alert. Row of <c>fn_get_alerts</c>. Dates are in-game ("YYYY.MM.DD").</summary>
/// <param name="Detector">The detector (or, later, rule) that raised it.</param>
/// <param name="Fingerprint">What the alert is about, stable across saves: one live alert per fingerprint.</param>
/// <param name="Evidence">The figures behind it, as of <paramref name="UpdatedAt"/>.</param>
public sealed record Alert(
  long AlertId,
  string Detector,
  string Fingerprint,
  AlertSeverity Severity,
  string Title,
  string Detail,
  JsonObject Evidence,
  AlertStatus Status,
  string RaisedAt,
  string UpdatedAt,
  string? ResolvedAt,
  string? SnoozedUntil)
{
  /// <summary>Open, or acknowledged and still true: what the badge counts and the panel lists first.</summary>
  public bool IsLive => Status is AlertStatus.Open or AlertStatus.Acknowledged;
}
