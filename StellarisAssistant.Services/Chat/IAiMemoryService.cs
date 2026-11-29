using StellarisAssistant.Core;

namespace StellarisAssistant.Services.Chat;

/// <summary>The AI's memory across chats and games, and the player's view of it in Settings.</summary>
public interface IAiMemoryService
{
  /// <summary>
  /// The memories a game's chats see (its own and the all-games ones), or every memory when
  /// <paramref name="gameId"/> is null. Newest first; <paramref name="query"/> filters by words.
  /// </summary>
  Task<IReadOnlyList<AiMemory>> GetAsync(long? gameId, string? query = null, int limit = 200, CancellationToken cancellationToken = default);

  /// <summary>Records a new memory (<paramref name="memoryId"/> null) or rewrites one; returns its id.</summary>
  /// <param name="gameId">The game it's about, or null for every game. Ignored when rewriting.</param>
  Task<long> SaveAsync(long? gameId, string content, string? gameDate, long? conversationId, long? memoryId = null, CancellationToken cancellationToken = default);

  /// <param name="visibleToGameId">When given, only a memory that game can see can be deleted.</param>
  Task DeleteAsync(long memoryId, long? visibleToGameId = null, CancellationToken cancellationToken = default);
}
