using System.Diagnostics;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Services.Games;
using StellarisAssistant.Services.Snapshots;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Services.Ingestion;

internal sealed class SaveIngester(IGameDataProvider gameData, IGameService games, ISnapshotService snapshots) : ISaveIngester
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

    return new SaveIngestResult(outcome, file.Campaign, write.GameDate, extracted.GameVersion, gameId, write, timer.Elapsed);
  }
}
