using System.Diagnostics;
using System.Text.Json.Nodes;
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
  StellarisAssistant.Services.Evolution.IEvolutionService evolution,
  ILogger<SaveIngester> logger) : ISaveIngester
{
  /// <summary>Games whose roll log was checked for a backfill since the app started.</summary>
  private static readonly System.Collections.Concurrent.ConcurrentDictionary<long, bool> BackfillChecked = new();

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
      SnapshotWriteOutcome.Duplicate or SnapshotWriteOutcome.Refreshed => SaveIngestOutcome.Duplicate,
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

    // Adaptive Evolution's roll log: what the founder gained since the last save. The first time a game
    // with the situation is seen in this run of the app with no log yet, rebuild it from the stored saves.
    if ((outcome == SaveIngestOutcome.Stored || write.Outcome == SnapshotWriteOutcome.Refreshed) && extracted.State["adaptive_evolution"] is JsonObject)
    {
      try
      {
        if (BackfillChecked.TryAdd(gameId, true) && (await evolution.GetGainsAsync(gameId, cancellationToken)).Count == 0)
        {
          await evolution.BackfillAsync(gameId, cancellationToken);
        }
        else
        {
          await evolution.RecordAsync(gameId, write.PreviousState, extracted.State, cancellationToken);
        }
      }
      catch (Exception ex) when (ex is not OperationCanceledException)
      {
        logger.LogError(ex, "Recording Adaptive Evolution gains failed for {Campaign} {GameDate}", file.Campaign, write.GameDate);
      }
    }

    return new SaveIngestResult(outcome, file.Campaign, write.GameDate, extracted.GameVersion, gameId, write, timer.Elapsed, alertRun);
  }
}
