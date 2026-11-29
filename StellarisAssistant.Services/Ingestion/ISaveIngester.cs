using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Services.Alerts;
using StellarisAssistant.Services.Snapshots;

namespace StellarisAssistant.Services.Ingestion;

/// <summary>Reads one save file and stores it: version gate, parse, extract, game row, snapshot.</summary>
public interface ISaveIngester
{
  /// <summary>
  /// Ingests a settled save. An I/O error (the game still writing it) is left to the caller to retry;
  /// an unsupported version comes back as a result, not an exception.
  /// </summary>
  Task<SaveIngestResult> IngestAsync(SaveFileInfo file, CancellationToken cancellationToken = default);
}

public enum SaveIngestOutcome
{
  Stored,
  Duplicate,
  OlderThanCurrent,
  UnsupportedVersion,
}

/// <param name="Snapshot">The write's details when the save got as far as the database.</param>
/// <param name="Alerts">The detectors' run for a stored save; null if it wasn't stored or detection failed.</param>
public sealed record SaveIngestResult(
  SaveIngestOutcome Outcome,
  string Campaign,
  string GameDate,
  string GameVersion,
  long? GameId,
  SnapshotWriteResult? Snapshot,
  TimeSpan Elapsed,
  AlertRunResult? Alerts = null)
{
  public string Summary => Outcome switch
  {
    SaveIngestOutcome.Stored => $"{Campaign} {GameDate}: stored as {Snapshot!.Outcome.ToString().ToLowerInvariant()} ({Snapshot.PayloadLength:N0} chars) in {Elapsed.TotalSeconds:0.0}s"
      + (Alerts is { Raised: > 0 } run ? $", {run.Raised} new alert{(run.Raised == 1 ? "" : "s")}" : string.Empty),
    SaveIngestOutcome.Duplicate => $"{Campaign} {GameDate}: already stored",
    SaveIngestOutcome.OlderThanCurrent => $"{Campaign} {GameDate}: older than the stored history (an earlier save was loaded); skipped",
    _ => $"{Campaign} {GameDate}: {GameVersion} isn't supported by this release ({GameVersionGate.SupportedText}); skipped",
  };
}
