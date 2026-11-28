using StellarisAssistant.Core;

namespace StellarisAssistant.Services.Games;

/// <summary>Games: one per save folder (playthrough).</summary>
public interface IGameService
{
  /// <summary>All games, most recently active first. Pass a status to filter.</summary>
  Task<IReadOnlyList<Game>> GetGamesAsync(GameStatus? status = null, CancellationToken cancellationToken = default);

  /// <summary>Registers a save folder as a game, or refreshes its name and version. Returns the game id.</summary>
  Task<long> UpsertGameAsync(string saveFolder, string empireName, string gameVersion, CancellationToken cancellationToken = default);
}
