namespace StellarisAssistant.Core;

/// <summary>
/// What a chat entry is. Mirrors the PostgreSQL enum <c>chat_entry_kind</c>
/// (StellarisAssistant.Data/Types/0007_chat_entry_kind.sql). Keep both in the same order.
/// </summary>
public enum ChatEntryKind
{
  User,
  Assistant,

  /// <summary>The app's own note: a model rejected the tools, a reply was stopped, a turn wasn't saved.</summary>
  Notice,

  Error,
}

/// <summary>A tool the model called while answering, as the chat shows it.</summary>
/// <param name="Arguments">The call's arguments as JSON; empty when it had none.</param>
public sealed record ChatToolCall(string Name, string Arguments, bool Failed);

/// <summary>One line of a chat as the panel shows it, and as <c>chat_entries</c> stores it.</summary>
/// <param name="GameDate">The latest save's in-game date when the entry was written.</param>
public sealed record ChatEntry(
  ChatEntryKind Kind,
  string Text,
  IReadOnlyList<ChatToolCall> ToolCalls,
  long? InputTokens = null,
  long? OutputTokens = null,
  string? GameDate = null,
  string? Model = null);

/// <summary>
/// Chat tokens in one calendar month, for one model or (<see cref="IsTotal"/>, Model null) all of them.
/// Row of <c>fn_get_token_usage</c>.
/// </summary>
public sealed record TokenUsage(DateOnly Month, string? Model, long InputTokens, long OutputTokens, int Replies, bool IsTotal)
{
  public long Tokens => InputTokens + OutputTokens;
}

/// <summary>A saved chat. Row of <c>fn_get_chat_conversations</c>.</summary>
public sealed record ChatConversation(
  long ConversationId,
  string Title,
  string? StartedGameDate,
  string? LastGameDate,
  int EntryCount,
  long InputTokens,
  long OutputTokens,
  DateTimeOffset CreatedAt,
  DateTimeOffset UpdatedAt);

/// <summary>
/// One message of the model's history, serialized by the AI layer (a Microsoft.Extensions.AI
/// ChatMessage as JSON). Opaque here: only the AI project reads it.
/// </summary>
public sealed record StoredChatMessage(string Role, string Json);

/// <summary>
/// Something the AI chose to remember. Row of <c>fn_get_ai_memories</c>. <see cref="GameId"/> null: about
/// the player, for every game; otherwise about that game (<see cref="GameName"/>).
/// </summary>
public sealed record AiMemory(
  long MemoryId,
  long? GameId,
  string? GameName,
  string Content,
  string? CreatedGameDate,
  DateTimeOffset CreatedAt,
  DateTimeOffset UpdatedAt)
{
  public bool IsForAllGames => GameId is null;
}

/// <summary>A passage from a saved chat that matches a search. Row of <c>fn_search_chat_entries</c>.</summary>
/// <param name="Excerpt">The matching passage, hits marked [like this].</param>
public sealed record ChatSearchHit(long ConversationId, string Title, ChatEntryKind Kind, string? GameDate, DateTimeOffset CreatedAt, string Excerpt, double Rank);
