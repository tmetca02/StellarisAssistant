using Microsoft.Extensions.AI;
using StellarisAssistant.AI;
using StellarisAssistant.Core;

namespace StellarisAssistant.AI.Tests;

public class ChatSessionTests
{
  [Fact]
  public void Stored_messages_round_trip_with_their_tool_calls()
  {
    var call = new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("call-1", "get_planets", new Dictionary<string, object?> { ["sector"] = "Core" })]);
    var result = new ChatMessage(ChatRole.Tool, [new FunctionResultContent("call-1", "[]")]);

    var session = new ChatSession("prompt",
    [
      ChatSession.Serialize(new ChatMessage(ChatRole.User, "Which planets need attention?")),
      ChatSession.Serialize(call),
      ChatSession.Serialize(result),
      new StoredChatMessage("assistant", "not json"),
    ]);

    // The unreadable one is skipped; the rest come back in order.
    Assert.Equal(3, session.HistoryCount);
    var restored = ChatSession.Deserialize(ChatSession.Serialize(call).Json)!;
    Assert.Equal("get_planets", Assert.IsType<FunctionCallContent>(Assert.Single(restored.Contents)).Name);
  }

  [Fact]
  public void A_history_that_starts_mid_turn_drops_the_partial_turn()
  {
    var session = new ChatSession("prompt",
    [
      ChatSession.Serialize(new ChatMessage(ChatRole.Tool, [new FunctionResultContent("call-1", "[]")])),
      ChatSession.Serialize(new ChatMessage(ChatRole.Assistant, "Answer to a trimmed question")),
      ChatSession.Serialize(new ChatMessage(ChatRole.User, "Next question")),
    ]);

    Assert.Equal(1, session.HistoryCount);
  }

  [Fact]
  public void The_prompt_lists_memories_with_their_ids_and_scope()
  {
    var prompt = ChatSession.SystemPromptFor("Iribot Link", "2230.01.01",
    [
      new AiMemory(4, null, null, "Prefers tall play.", null, DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch),
      new AiMemory(9, 2, "Iribot Link", "Colonize Vega next.", "2229.06.01", DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch),
    ]);

    Assert.Contains("[4, all games] Prefers tall play.", prompt);
    Assert.Contains("[9, this game, 2229.06.01] Colonize Vega next.", prompt);
    Assert.Contains("You have no memories yet.", ChatSession.SystemPromptFor("X", "2200.01.01", []));
  }
}
