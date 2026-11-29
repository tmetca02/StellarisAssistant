using System.Text;
using System.Text.Json;
using Microsoft.Extensions.AI;
using StellarisAssistant.Core;

namespace StellarisAssistant.AI;

/// <param name="NewMessages">The turn's model messages (the question, any tool calls and results, the
/// reply), serialized for storage, so a reopened chat continues with the same context.</param>
/// <param name="ToolsFailed">The provider rejected tool calling, so this reply was made without the game tools.</param>
public sealed record ChatTurn(
  string Text,
  IReadOnlyList<ChatToolCall> ToolCalls,
  long? InputTokens,
  long? OutputTokens,
  bool ToolsFailed,
  IReadOnlyList<StoredChatMessage> NewMessages);

/// <summary>
/// One conversation's model history (tool calls and results included) and token totals. The chat
/// client and tools are passed per turn, so a settings change applies from the next question. A saved
/// chat is restored from its stored messages, under a system prompt rebuilt for the current save.
/// </summary>
public sealed class ChatSession
{
  /// <summary>Oldest turns are dropped past this many messages, keeping the system prompt.</summary>
  internal const int MaxHistoryMessages = 80;

  private readonly List<ChatMessage> _history;

  public ChatSession(string systemPrompt, IEnumerable<StoredChatMessage>? stored = null)
  {
    _history = [new ChatMessage(ChatRole.System, systemPrompt)];
    foreach (var message in stored ?? [])
    {
      if (Deserialize(message.Json) is { } restored)
      {
        _history.Add(restored);
      }
    }

    Trim();
  }

  public long InputTokens { get; private set; }
  public long OutputTokens { get; private set; }

  /// <summary>Messages after the system prompt (for tests).</summary>
  internal int HistoryCount => _history.Count - 1;

  public async Task<ChatTurn> SendAsync(IChatClient client, string text, IList<AITool>? tools, CancellationToken cancellationToken = default)
  {
    var question = new ChatMessage(ChatRole.User, text);
    _history.Add(question);
    Trim();

    ChatResponse response;
    var toolsFailed = false;
    try
    {
      try
      {
        response = await client.GetResponseAsync(_history, new ChatOptions { Tools = tools }, cancellationToken);
      }
      catch (Exception) when (tools is { Count: > 0 } && !cancellationToken.IsCancellationRequested)
      {
        // Some models and servers reject tools outright. Answer without them rather than not at all;
        // a failure that isn't about tools fails again here and reaches the caller.
        toolsFailed = true;
        response = await client.GetResponseAsync(_history, new ChatOptions(), cancellationToken);
      }
    }
    catch
    {
      // No answer: leave the history as it was, so the next question doesn't follow an unanswered one.
      _history.Remove(question);
      throw;
    }

    _history.AddRange(response.Messages);
    InputTokens += response.Usage?.InputTokenCount ?? 0;
    OutputTokens += response.Usage?.OutputTokenCount ?? 0;

    var contents = response.Messages.SelectMany(m => m.Contents).ToList();
    var failed = contents
      .OfType<FunctionResultContent>()
      .GroupBy(r => r.CallId)
      .ToDictionary(g => g.Key, g => g.Any(r => r.Exception is not null));

    var calls = contents
      .OfType<FunctionCallContent>()
      .Select(c => new ChatToolCall(
        c.Name,
        c.Arguments is { Count: > 0 } arguments ? JsonSerializer.Serialize(arguments, AIJsonUtilities.DefaultOptions) : string.Empty,
        failed.GetValueOrDefault(c.CallId)))
      .ToList();

    var stored = new[] { question }.Concat(response.Messages).Select(Serialize).ToList();
    return new ChatTurn(response.Text.Trim(), calls, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount, toolsFailed, stored);
  }

  /// <summary>A message as JSON, in Microsoft.Extensions.AI's own format (typed contents with a $type).</summary>
  internal static StoredChatMessage Serialize(ChatMessage message) =>
    new(message.Role.Value, JsonSerializer.Serialize(message, AIJsonUtilities.DefaultOptions));

  /// <summary>A stored message, or null if it can't be read back (written by a different library version).</summary>
  internal static ChatMessage? Deserialize(string json)
  {
    try
    {
      return JsonSerializer.Deserialize<ChatMessage>(json, AIJsonUtilities.DefaultOptions);
    }
    catch (JsonException)
    {
      return null;
    }
    catch (NotSupportedException)
    {
      return null;
    }
  }

  /// <summary>
  /// Drops whole old turns (a user message up to the next one) so a tool call never loses its result.
  /// A restored history that starts mid-turn (its question trimmed away) loses that partial turn too.
  /// </summary>
  private void Trim()
  {
    while (_history.Count > 1 && _history[1].Role != ChatRole.User)
    {
      _history.RemoveAt(1);
    }

    while (_history.Count > MaxHistoryMessages)
    {
      var next = _history.FindIndex(2, m => m.Role == ChatRole.User);
      if (next < 0)
      {
        return;
      }

      _history.RemoveRange(1, next - 1);
    }
  }

  /// <summary>The system prompt for a chat about one game, with what the AI remembers.</summary>
  public static string SystemPromptFor(string empireName, string gameDate, IReadOnlyList<AiMemory> memories)
  {
    var prompt = new StringBuilder($"""
      You are the Stellaris Assistant, helping the player run their empire in Stellaris 4.6. They play
      {empireName}; the latest save is dated {gameDate}. They read your replies on a second monitor while
      playing, so answer briefly and lead with what to do. Format with Markdown; use a table when you
      compare options.

      Get figures from the tools: never estimate or invent a number the tools can give you, and say so
      when they can't. The tools show only what the player's empire knows: when another empire's fleet
      power is null, our intel doesn't reach it, so say it's unknown rather than guessing. For traits,
      civics, origins, ethics, authorities and technologies, check search_reference before relying on
      memory: 4.6 changed many of them. Dates are in-game (YYYY.MM.DD; every month has 30 days).

      You have a memory that lasts across chats and games. When the player states a preference, a
      playstyle, a plan or a decision, save it with remember (all_games for the player, this_game for
      this game's plans); when one changes, update_memory or forget_memory it. Don't save figures the
      tools can look up. To recall what was said in earlier chats, use search_past_chats.
      """);

    prompt.AppendLine().AppendLine();
    if (memories.Count == 0)
    {
      prompt.Append("You have no memories yet.");
    }
    else
    {
      prompt.AppendLine("What you remember (id, scope):");
      foreach (var memory in memories)
      {
        var scope = memory.IsForAllGames ? "all games" : "this game";
        var since = memory.CreatedGameDate is { } date ? $", {date}" : string.Empty;
        prompt.AppendLine($"- [{memory.MemoryId}, {scope}{since}] {memory.Content}");
      }
    }

    return prompt.ToString();
  }
}
