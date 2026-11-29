namespace StellarisAssistant.Core;

/// <summary>
/// How urgent an alert is. Mirrors the PostgreSQL enum <c>alert_severity</c>
/// (StellarisAssistant.Data/Types/0005_alert_severity.sql). Keep both in the same order: the enum's
/// order is what <c>severity &gt; ...</c> compares in SQL.
/// </summary>
public enum AlertSeverity
{
  Info,
  Warning,
  Critical,
}
