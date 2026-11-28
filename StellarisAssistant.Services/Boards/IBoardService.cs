using StellarisAssistant.Board;

namespace StellarisAssistant.Services.Boards;

/// <summary>Builds the sector board from stored history.</summary>
public interface IBoardService
{
  /// <summary>
  /// The board for the latest save, or for <paramref name="atDate"/> ("YYYY.MM.DD") from the timeline.
  /// Null before the game's first save.
  /// </summary>
  Task<SectorBoard?> BuildAsync(long gameId, string? atDate = null, CancellationToken cancellationToken = default);
}
