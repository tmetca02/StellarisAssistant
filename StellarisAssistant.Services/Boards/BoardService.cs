using StellarisAssistant.Board;
using StellarisAssistant.Services.Snapshots;

namespace StellarisAssistant.Services.Boards;

internal sealed class BoardService(ISnapshotService snapshots) : IBoardService
{
  public async Task<SectorBoard?> BuildAsync(long gameId, string? atDate = null, CancellationToken cancellationToken = default)
  {
    var metrics = await snapshots.GetMetricsAsync(gameId, cancellationToken: cancellationToken);

    if (atDate is null)
    {
      var current = await snapshots.GetCurrentStateAsync(gameId, cancellationToken);
      return current is null ? null : BoardBuilder.Build(gameId, current.State, metrics, isHistorical: false);
    }

    var historical = await snapshots.GetStateAtAsync(gameId, atDate, cancellationToken);
    return historical is null ? null : BoardBuilder.Build(gameId, historical.State, metrics, isHistorical: true);
  }
}
