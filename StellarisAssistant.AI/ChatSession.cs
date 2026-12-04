using System.Text;
using System.Text.Json;
using Microsoft.Extensions.AI;
using StellarisAssistant.Core;

namespace StellarisAssistant.AI;

/// <param name="NewMessages">The turn's model messages (the question, any tool calls and results, the
/// reply), serialized for storage, so a reopened chat continues with the same context.</param>
/// <param name="ToolsFailed">The provider rejected tool calling, so this reply was made without the game tools.</param>
/// <param name="ModelId">The model that answered, as the provider reports it (null if it doesn't).</param>
public sealed record ChatTurn(
  string Text,
  IReadOnlyList<ChatToolCall> ToolCalls,
  long? InputTokens,
  long? OutputTokens,
  bool ToolsFailed,
  IReadOnlyList<StoredChatMessage> NewMessages,
  string? ModelId = null);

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

  /// <summary>
  /// The provider rejected the game tools once in this chat, so later questions go without them (chat
  /// only) instead of failing and retrying every turn. A new chat or a reopened one tries tools again.
  /// </summary>
  public bool ToolsUnavailable { get; private set; }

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
    if (ToolsUnavailable)
    {
      tools = null;
    }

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
        ToolsUnavailable = true;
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
    return new ChatTurn(response.Text.Trim(), calls, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount, toolsFailed, stored, response.ModelId);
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
  /// <param name="government">The empire's government, ethics, civics and origin in a line; null when not known.</param>
  public static string SystemPromptFor(string empireName, string gameDate, IReadOnlyList<AiMemory> memories, string? government = null)
  {
    var identity = government is { Length: > 0 }
      ? $" Their empire: {government}. Fit your advice to these (what the civics and ethics allow, favour and forbid)."
      : string.Empty;
    var prompt = new StringBuilder($"""
      You are the Stellaris Assistant, helping the player run their empire in Stellaris 4.6. They play
      {empireName}; the latest save is dated {gameDate}.{identity} They read your replies on a second monitor while
      playing, so answer briefly and lead with what to do. Format with Markdown; use a table when you
      compare options.

      Get figures from the tools: never estimate or invent a number the tools can give you, and say so
      when they can't. The tools show only what the player's empire knows: when another empire's fleet
      power is null, our intel doesn't reach it, so say it's unknown rather than guessing. For traits,
      civics, origins, ethics, authorities and technologies, check search_reference before relying on
      memory: 4.6 changed many of them. Dates are in-game (YYYY.MM.DD; every month has 30 days).

      For mechanics, strategy and what the game files don't spell out (trait pools, event options, how a
      system plays), search_guides searches the player's advisor docs: guides, wiki pages, and the
      player's own lessons and past empire plans. The wiki pages predate 4.6 in places: say so when a
      figure comes from a page marked outdated or older than 4.6, and prefer search_reference for an
      item's current definition. Lessons are the player's heuristics from play, not game facts.

      For Evolutionary Predators' Adaptive Evolution choices, get_adaptive_evolution lists every pool
      with the traits it can still roll and what the species already has; weigh the pools on offer by
      those, and check what a trait does with search_reference.

      You have a memory that lasts across chats and games. When the player states a preference, a
      playstyle, a plan or a decision, save it with remember (all_games for the player, this_game for
      this game's plans); when one changes, update_memory or forget_memory it. Don't save figures the
      tools can look up. To recall what was said in earlier chats, use search_past_chats.

      When the player wants to be warned about something the built-in alerts don't cover, draft a rule
      with propose_alert_rule. It is tried on the game's history and then waits for the player to
      approve it in the Rules list beside the alerts: say what the dry run found, and never claim a
      rule is active until they approve it.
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
