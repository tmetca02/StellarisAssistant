using StellarisAssistant.AI;

namespace StellarisAssistant.AI.Tests;

public class AiOptionsTests
{
  [Fact]
  public void Embeddings_use_the_chat_server_unless_another_is_set()
  {
    var local = new AiOptions { Provider = AiProvider.OpenAICompatible, Endpoint = "http://localhost:11434/v1", EmbeddingModel = "nomic-embed-text" };
    Assert.Equal("http://localhost:11434/v1", local.ResolvedEmbeddingEndpoint);

    local.EmbeddingEndpoint = "http://other:1234/v1";
    Assert.Equal("http://other:1234/v1", local.ResolvedEmbeddingEndpoint);

    // Anthropic has no embeddings: without a separate server there are none.
    var anthropic = new AiOptions { Provider = AiProvider.Anthropic, EmbeddingModel = "nomic-embed-text" };
    Assert.Null(anthropic.ResolvedEmbeddingEndpoint);

    Assert.Null(new AiOptions { Provider = AiProvider.OpenAICompatible, Endpoint = "http://localhost:11434/v1" }.ResolvedEmbeddingEndpoint);
  }

  [Fact]
  public void Says_what_is_missing_before_a_client_is_built()
  {
    Assert.Equal("AI is off.", ChatClientFactory.Incomplete(new AiOptions()));
    Assert.Equal("Enter a model.", ChatClientFactory.Incomplete(new AiOptions { Provider = AiProvider.OpenAICompatible, Endpoint = "http://localhost:11434/v1" }));
    Assert.StartsWith("Enter the server's address", ChatClientFactory.Incomplete(new AiOptions { Provider = AiProvider.OpenAICompatible, Model = "qwen3:14b" }));
    Assert.Equal("Enter an Anthropic API key.", ChatClientFactory.Incomplete(new AiOptions { Provider = AiProvider.Anthropic, Model = "claude-sonnet-5-5" }));
    Assert.Null(ChatClientFactory.Incomplete(new AiOptions { Provider = AiProvider.Anthropic, Model = "claude-sonnet-5-5", ApiKey = "key" }));
    Assert.Null(new ChatClientFactory().CreateChatClient(new AiOptions()));
  }

  [Fact]
  public void Reads_model_ids_from_an_openai_models_reply()
  {
    Assert.Equal(new[] { "qwen3:14b", "nomic-embed-text" },
      AiConnectionTester.ModelIds("""{"object":"list","data":[{"id":"qwen3:14b"},{"id":"nomic-embed-text"}]}"""));
    Assert.Empty(AiConnectionTester.ModelIds("<html>not json</html>"));
  }

  [Fact]
  public void Presets_fill_known_local_servers()
  {
    Assert.Equal("http://localhost:11434/v1", AiPresets.Find("Ollama").Endpoint);
    Assert.False(AiPresets.Find("LM Studio").NeedsKey);
    Assert.Same(AiPresets.Custom, AiPresets.Find("unknown"));
  }
}
