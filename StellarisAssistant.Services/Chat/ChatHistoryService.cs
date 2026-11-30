using System.Data;
using System.Data.Common;
using System.Text.Json;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;

namespace StellarisAssistant.Services.Chat;

internal sealed class ChatHistoryService(IDatabaseFacade database) : IChatHistoryService
{
  public async Task<IReadOnlyList<ChatConversation>> GetConversationsAsync(long gameId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_chat_conversations");
    command.AddParameter("p_game_id", gameId);

    var conversations = new List<ChatConversation>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      conversations.Add(new ChatConversation(
        reader.Get<long>("conversation_id"),
        reader.Get<string>("title"),
        reader.GetOrNull<string>("started_game_date"),
        reader.GetOrNull<string>("last_game_date"),
        reader.Get<int>("entry_count"),
        reader.Get<long>("input_tokens"),
        reader.Get<long>("output_tokens"),
        reader.Get<DateTimeOffset>("created_at"),
        reader.Get<DateTimeOffset>("updated_at")));
    }

    return conversations;
  }

  public async Task<long> CreateAsync(long gameId, string title, string? gameDate, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_create_chat_conversation", CommandType.StoredProcedure);
    command.AddParameter("p_game_id", gameId);
    command.AddParameter("p_title", title);
    command.AddParameter("p_game_date", gameDate).DbType = DbType.String;

    // The INOUT p_conversation_id comes back as the CALL's result row.
    return Convert.ToInt64(await database.ExecuteScalarAsync(command, cancellationToken));
  }

  public async Task<IReadOnlyList<TokenUsage>> GetTokenUsageAsync(int months, string timeZone, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_token_usage");
    command.AddParameter("p_months", months);
    command.AddParameter("p_time_zone", timeZone);

    var usage = new List<TokenUsage>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      usage.Add(new TokenUsage(
        reader.Get<DateOnly>("month"),
        reader.GetOrNull<string>("model"),
        reader.Get<long>("input_tokens"),
        reader.Get<long>("output_tokens"),
        reader.Get<int>("replies"),
        reader.Get<bool>("is_total")));
    }

    return usage;
  }

  public async Task AppendTurnAsync(
    long conversationId,
    IReadOnlyList<ChatEntry> entries,
    IReadOnlyList<StoredChatMessage> messages,
    long inputTokens,
    long outputTokens,
    CancellationToken cancellationToken = default)
  {
    using var entriesJson = JsonDocument.Parse(EntriesJson(entries).ToJsonString());
    using var messagesJson = JsonDocument.Parse(MessagesJson(messages).ToJsonString());

    await using var command = database.CreateCommand("sp_append_chat_turn", CommandType.StoredProcedure);
    command.AddParameter("p_conversation_id", conversationId);
    command.AddParameter("p_entries", entriesJson);
    command.AddParameter("p_messages", messagesJson);
    command.AddParameter("p_input_tokens", inputTokens);
    command.AddParameter("p_output_tokens", outputTokens);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  public async Task<IReadOnlyList<ChatEntry>> GetEntriesAsync(long conversationId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_chat_entries");
    command.AddParameter("p_conversation_id", conversationId);

    var entries = new List<ChatEntry>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      entries.Add(new ChatEntry(
        reader.Get<ChatEntryKind>("kind"),
        reader.Get<string>("text"),
        ToolCalls(reader.Get<string>("tool_calls")),
        reader.GetNullable<long>("input_tokens"),
        reader.GetNullable<long>("output_tokens"),
        reader.GetOrNull<string>("game_date")));
    }

    return entries;
  }

  public async Task<IReadOnlyList<StoredChatMessage>> GetMessagesAsync(long conversationId, int limit = 200, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_chat_messages");
    command.AddParameter("p_conversation_id", conversationId);
    command.AddParameter("p_limit", limit);

    var messages = new List<StoredChatMessage>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      messages.Add(new StoredChatMessage(reader.Get<string>("role"), reader.Get<string>("message")));
    }

    return messages;
  }

  public async Task DeleteAsync(long conversationId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_delete_chat_conversation", CommandType.StoredProcedure);
    command.AddParameter("p_conversation_id", conversationId);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  public async Task<IReadOnlyList<ChatSearchHit>> SearchAsync(long gameId, string query, int limit = 10, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_search_chat_entries");
    command.AddParameter("p_game_id", gameId);
    command.AddParameter("p_query", query);
    command.AddParameter("p_limit", limit);

    var hits = new List<ChatSearchHit>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      hits.Add(new ChatSearchHit(
        reader.Get<long>("conversation_id"),
        reader.Get<string>("title"),
        reader.Get<ChatEntryKind>("kind"),
        reader.GetOrNull<string>("game_date"),
        reader.Get<DateTimeOffset>("created_at"),
        reader.Get<string>("excerpt"),
        reader.Get<float>("rank")));
    }

    return hits;
  }

  /// <summary>Entries as sp_append_chat_turn reads them: flat objects, the kind in the enum's spelling.</summary>
  internal static JsonArray EntriesJson(IEnumerable<ChatEntry> entries) =>
    new(entries.Select(e => (JsonNode)new JsonObject
    {
      ["kind"] = e.Kind.ToString().ToLowerInvariant(),
      ["text"] = e.Text,
      ["tool_calls"] = new JsonArray(e.ToolCalls.Select(c => (JsonNode)new JsonObject
      {
        ["name"] = c.Name,
        ["arguments"] = c.Arguments,
        ["failed"] = c.Failed,
      }).ToArray()),
      ["input_tokens"] = e.InputTokens,
      ["output_tokens"] = e.OutputTokens,
      ["model"] = e.Model,
      ["game_date"] = e.GameDate,
    }).ToArray());

  /// <summary>Messages as sp_append_chat_turn reads them: the stored JSON as a nested value, not a string.</summary>
  internal static JsonArray MessagesJson(IEnumerable<StoredChatMessage> messages) =>
    new(messages.Select(m => (JsonNode)new JsonObject
    {
      ["role"] = m.Role,
      ["message"] = JsonNode.Parse(m.Json),
    }).ToArray());

  internal static IReadOnlyList<ChatToolCall> ToolCalls(string json) =>
    JsonNode.Parse(json) is JsonArray calls
      ? calls.OfType<JsonObject>()
        .Select(c => new ChatToolCall((string?)c["name"] ?? string.Empty, (string?)c["arguments"] ?? string.Empty, (bool?)c["failed"] ?? false))
        .ToList()
      : [];

}
