using System.ClientModel;
using Anthropic;
using Microsoft.Extensions.AI;
using OpenAI;

namespace StellarisAssistant.AI;

/// <summary>
/// Builds the chat and embedding clients for a set of <see cref="AiOptions"/>. Every caller gets the
/// same pipeline: function invocation (so the agent tools run), and a reply-length limit on every
/// request. Clients are cheap to create and are disposed by the caller.
/// </summary>
public sealed class ChatClientFactory
{
  /// <summary>A chat client, or null when the provider is None or the settings are incomplete.</summary>
  public IChatClient? CreateChatClient(AiOptions options)
  {
    var inner = CreateInner(options);
    if (inner is null)
    {
      return null;
    }

    var maxTokens = Math.Max(16, options.MaxOutputTokens);
    return inner
      .AsBuilder()
      .ConfigureOptions(o => o.MaxOutputTokens ??= maxTokens)
      .UseFunctionInvocation()
      .Build();
  }

  /// <summary>An embedding generator, or null when embeddings aren't set up.</summary>
  public IEmbeddingGenerator<string, Embedding<float>>? CreateEmbeddingGenerator(AiOptions options)
  {
    if (options.ResolvedEmbeddingEndpoint is not { } endpoint)
    {
      return null;
    }

    return OpenAIClientFor(endpoint, options.EmbeddingApiKey)
      .GetEmbeddingClient(options.EmbeddingModel.Trim())
      .AsIEmbeddingGenerator();
  }

  /// <summary>Why <see cref="CreateChatClient"/> would return null, or null when it wouldn't.</summary>
  public static string? Incomplete(AiOptions options) => options.Provider switch
  {
    AiProvider.None => "AI is off.",
    _ when options.Model.Trim().Length == 0 => "Enter a model.",
    AiProvider.OpenAICompatible when !Uri.TryCreate(options.Endpoint.Trim(), UriKind.Absolute, out _) =>
      "Enter the server's address, such as http://localhost:11434/v1.",
    AiProvider.Anthropic when options.ApiKey.Length == 0 => "Enter an Anthropic API key.",
    _ => null,
  };

  private static IChatClient? CreateInner(AiOptions options)
  {
    if (Incomplete(options) is not null)
    {
      return null;
    }

    var model = options.Model.Trim();
    return options.Provider switch
    {
      AiProvider.OpenAICompatible => OpenAIClientFor(options.Endpoint.Trim(), options.ApiKey).GetChatClient(model).AsIChatClient(),
      AiProvider.Anthropic => new AnthropicClient { ApiKey = options.ApiKey }.AsIChatClient(model),
      _ => null,
    };
  }

  // Local servers ignore the key, but the OpenAI client insists on one.
  private static OpenAIClient OpenAIClientFor(string endpoint, string apiKey) =>
    new(new ApiKeyCredential(apiKey.Length > 0 ? apiKey : "not-needed"), new OpenAIClientOptions { Endpoint = new Uri(endpoint) });
}
