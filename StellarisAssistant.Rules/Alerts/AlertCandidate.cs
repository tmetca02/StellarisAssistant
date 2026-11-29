using System.Text.Json.Nodes;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>
/// A condition a detector found in one save. The lifecycle (raise, update, resolve) happens in the
/// database: a fingerprint seen again updates the live alert; one no longer seen resolves it.
/// </summary>
/// <param name="Fingerprint">Stable identity of the condition across saves, e.g. "runway:minerals".</param>
/// <param name="Evidence">The figures behind it, for the panel and the AI.</param>
/// <param name="RuleId">The alert rule that raised it; null for the built-in detectors.</param>
public sealed record AlertCandidate(
  string Detector,
  string Fingerprint,
  AlertSeverity Severity,
  string Title,
  string Detail,
  JsonObject Evidence,
  long? RuleId = null);
