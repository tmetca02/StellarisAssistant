namespace StellarisAssistant.Rules.Alerts;

/// <summary>What a detector sees: this save, the save before it (for trends), and which alerts are live.</summary>
/// <param name="Previous">The previous stored save's state, or null for a game's first save.</param>
/// <param name="LiveFingerprints">Fingerprints of the game's unresolved alerts, for hysteresis: a condition
/// that raised an alert keeps it until it clears by a margin, so a figure hovering at a threshold
/// doesn't raise and resolve on alternate saves.</param>
public sealed class DetectionContext(StateView current, StateView? previous, IReadOnlySet<string> liveFingerprints)
{
  public StateView Current { get; } = current;
  public StateView? Previous { get; } = previous;
  public string GameDate => Current.GameDate;

  public bool IsLive(string fingerprint) => liveFingerprints.Contains(fingerprint);
}
