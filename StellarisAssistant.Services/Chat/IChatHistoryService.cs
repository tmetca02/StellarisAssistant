using StellarisAssistant.Core;

namespace StellarisAssistant.Services.Chat;

/// <summary>Saved chats: what the panel lists and reopens, and what the AI can search for past decisions.</summary>
public interface IChatHistoryService
{
  /// <summary>A game's chats, most recently used first.</summary>
  Task<IReadOnlyList<ChatConversation>> GetConversationsAsync(long gameId, CancellationToken cancellationToken = default);

  /// <returns>The new conversation's id.</returns>
  Task<long> CreateAsync(long gameId, string title, string? gameDate, CancellationToken cancellationToken = default);

  /// <summary>Stores one turn: the entries shown and the model messages behind them, in one transaction.</summary>
  Task AppendTurnAsync(
    long conversationId,
    IReadOnlyList<ChatEntry> entries,
    IReadOnlyList<StoredChatMessage> messages,
    long inputTokens,
    long outputTokens,
    CancellationToken cancellationToken = default);

  Task<IReadOnlyList<ChatEntry>> GetEntriesAsync(long conversationId, CancellationToken cancellationToken = default);

  /// <summary>The last <paramref name="limit"/> model messages, oldest first.</summary>
  Task<IReadOnlyList<StoredChatMessage>> GetMessagesAsync(long conversationId, int limit = 200, CancellationToken cancellationToken = default);

  Task DeleteAsync(long conversationId, CancellationToken cancellationToken = default);

  /// <summary>
  /// Chat tokens per calendar month (in <paramref name="timeZone"/>, an IANA id) and model, across every
  /// game, for the last <paramref name="months"/> months, with a total row per month.
  /// </summary>
  Task<IReadOnlyList<TokenUsage>> GetTokenUsageAsync(int months, string timeZone, CancellationToken cancellationToken = default);

  /// <summary>Questions and replies in a game's saved chats that match every word of the query.</summary>
  Task<IReadOnlyList<ChatSearchHit>> SearchAsync(long gameId, string query, int limit = 10, CancellationToken cancellationToken = default);
}
