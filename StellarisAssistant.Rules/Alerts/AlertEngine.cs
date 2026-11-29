namespace StellarisAssistant.Rules.Alerts;

/// <summary>Runs the built-in detectors over one save.</summary>
public static class AlertEngine
{
  public static IReadOnlyList<IAlertDetector> BuiltIn { get; } =
  [
    new StockpileRunwayDetector(),
    new PlanetStabilityDetector(),
    new PlanetAmenitiesDetector(),
    new DeficitChargeDetector(),
    new UnemploymentDetector(),
    new ClaimsDetector(),
    new WarDetector(),
    new RivalFleetDetector(),
  ];

  /// <summary>Every detector's candidates; one per fingerprint (the most severe, should two detectors collide).</summary>
  public static IReadOnlyList<AlertCandidate> Detect(DetectionContext context, IEnumerable<IAlertDetector>? detectors = null) =>
    (detectors ?? BuiltIn)
      .SelectMany(d => d.Detect(context))
      .GroupBy(c => c.Fingerprint, StringComparer.Ordinal)
      .Select(g => g.MaxBy(c => c.Severity)!)
      .OrderByDescending(c => c.Severity)
      .ThenBy(c => c.Fingerprint, StringComparer.Ordinal)
      .ToList();
}
