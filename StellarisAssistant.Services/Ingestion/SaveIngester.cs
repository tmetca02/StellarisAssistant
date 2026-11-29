using System.Diagnostics;
using Microsoft.Extensions.Logging;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Services.Alerts;
using StellarisAssistant.Services.Games;
using StellarisAssistant.Services.Snapshots;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Services.Ingestion;

internal sealed class SaveIngester(
  IGameDataProvider gameData,
  IGameService games,
  ISnapshotService snapshots,
  IAlertService alerts,
  ILogger<SaveIngester> logger) : ISaveIngester
{
  public async Task<SaveIngestResult> IngestAsync(SaveFileInfo file, CancellationToken cancellationToken = default)
  {
    var timer = Stopwatch.StartNew();
    var save = await SaveGame.LoadAsync(file, cancellationToken);

    if (!GameVersionGate.IsSupported(save.GameVersion))
    {
      return new SaveIngestResult(SaveIngestOutcome.UnsupportedVersion, file.Campaign, save.Date, save.VersionText, null, null, timer.Elapsed);
    }

    // Parsing the sections and building the state is CPU work: keep it off the caller's thread.
    var extracted = await Task.Run(
      () =>
      {
        var data = gameData.Get();
        return StateExtractor.Extract(new SaveContext(save, data.Localisation, data.Files));
      },
      cancellationToken);

    var gameId = await games.UpsertGameAsync(file.Campaign, extracted.EmpireName, extracted.GameVersion, cancellationToken);
    var write = await snapshots.SaveAsync(gameId, extracted, cancellationToken);

    var outcome = write.Outcome switch
    {
      SnapshotWriteOutcome.Duplicate => SaveIngestOutcome.Duplicate,
      SnapshotWriteOutcome.OlderThanCurrent => SaveIngestOutcome.OlderThanCurrent,
      _ => SaveIngestOutcome.Stored,
    };

    // Alerts are derived from the stored save: a detector failing mustn't lose the save, so it's
    // logged and the next save tries again (it sees the full state, not a difference).
    AlertRunResult? alertRun = null;
    if (outcome == SaveIngestOutcome.Stored)
    {
      try
      {
        alertRun = await alerts.DetectAsync(gameId, extracted.State, write.PreviousState, cancellationToken);
      }
      catch (Exception ex) when (ex is not OperationCanceledException)
      {
        logger.LogError(ex, "Alert detection failed for {Campaign} {GameDate}", file.Campaign, write.GameDate);
      }
    }

    return new SaveIngestResult(outcome, file.Campaign, write.GameDate, extracted.GameVersion, gameId, write, timer.Elapsed, alertRun);
  }
}
