using Microsoft.Extensions.AI;

namespace StellarisAssistant.AI;

/// <param name="ModelId">The model that answered, as the provider reports it (else the configured one).</param>
public sealed record AiCompletionResult(string Text, long InputTokens, long OutputTokens, string? ModelId);

/// <summary>
/// One request and its answer, with no chat history and no tools: what the wizard's Suggest buttons
/// use. The chat client comes from the current AI settings.
/// </summary>
public sealed class AiCompletion(ChatClientFactory factory)
{
  public async Task<AiCompletionResult> CompleteAsync(AiOptions options, string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
  {
    using var client = factory.CreateChatClient(options)
      ?? throw new InvalidOperationException(ChatClientFactory.Incomplete(options) ?? "AI isn't set up.");

    var response = await client.GetResponseAsync(
      [new ChatMessage(ChatRole.System, systemPrompt), new ChatMessage(ChatRole.User, userPrompt)],
      new ChatOptions(),
      cancellationToken);

    return new AiCompletionResult(
      response.Text,
      response.Usage?.InputTokenCount ?? 0,
      response.Usage?.OutputTokenCount ?? 0,
      response.ModelId is { Length: > 0 } model ? model : options.Model.Trim());
  }
}
