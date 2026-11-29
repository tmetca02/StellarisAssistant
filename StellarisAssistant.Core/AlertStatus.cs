namespace StellarisAssistant.Core;

/// <summary>
/// Where an alert is in its lifecycle. Mirrors the PostgreSQL enum <c>alert_status</c>
/// (StellarisAssistant.Data/Types/0006_alert_status.sql). Keep both in the same order.
/// </summary>
public enum AlertStatus
{
  /// <summary>Raised and not yet seen to.</summary>
  Open,

  /// <summary>Seen; stays listed until the condition clears. Reopens if it gets more severe.</summary>
  Acknowledged,

  /// <summary>Hidden until an in-game date, then open again if the condition still holds.</summary>
  Snoozed,

  /// <summary>The condition cleared. A later recurrence raises a new alert.</summary>
  Resolved,
}
