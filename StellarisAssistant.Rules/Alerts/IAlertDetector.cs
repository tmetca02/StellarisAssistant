namespace StellarisAssistant.Rules.Alerts;

/// <summary>A built-in check run after every stored save. Deterministic: same input, same candidates.</summary>
public interface IAlertDetector
{
  /// <summary>Stored with each alert (alerts.detector); also the fingerprint prefix.</summary>
  string Key { get; }

  IEnumerable<AlertCandidate> Detect(DetectionContext context);
}
