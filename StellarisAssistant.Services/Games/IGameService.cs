using StellarisAssistant.Core;

namespace StellarisAssistant.Services.Games;

/// <summary>Games: one per save folder (playthrough).</summary>
public interface IGameService
{
  /// <summary>All games, most recently active first. Pass a status to filter.</summary>
  Task<IReadOnlyList<Game>> GetGamesAsync(GameStatus? status = null, CancellationToken cancellationToken = default);

  /// <summary>Every recorded game with its stored history at a glance, most recently played first.</summary>
  Task<IReadOnlyList<GameSummary>> GetSummariesAsync(CancellationToken cancellationToken = default);

  /// <summary>Registers a save folder as a game, or refreshes its name and version. Returns the game id.</summary>
  Task<long> UpsertGameAsync(string saveFolder, string empireName, string gameVersion, CancellationToken cancellationToken = default);

  /// <summary>
  /// Deletes a game with its saves, alerts, rules, chats, AI memories and plan runs. Can't be undone;
  /// a later save in the same folder records the game again from scratch.
  /// </summary>
  Task DeleteAsync(long gameId, CancellationToken cancellationToken = default);
}
