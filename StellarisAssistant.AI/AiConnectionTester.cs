using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace StellarisAssistant.AI;

/// <summary>One step of the AI connection test.</summary>
public sealed record AiTestStep(string Name, bool Passed, string Detail, TimeSpan Elapsed, bool Skipped = false);

/// <summary>The whole test. Chat works when the endpoint and reply steps pass; agent features also need the tool call.</summary>
public sealed record AiConnectionTest(IReadOnlyList<AiTestStep> Steps)
{
  public bool Succeeded => Steps.All(s => s.Passed || s.Skipped);

  public string Summary =>
    Succeeded ? "All checks passed."
    : Steps.FirstOrDefault(s => !s.Passed && !s.Skipped) is { } failed ? $"{failed.Name} failed: {failed.Detail}"
    : "Not run.";
}

/// <summary>
/// Tests a set of AI settings before they're saved, in four steps: the server answers, the model
/// replies, a tool call makes the round trip (the agent tools need it; small local models often
/// can't), and embeddings come back. A step that can't run because an earlier one failed is skipped.
/// </summary>
public sealed class AiConnectionTester(ChatClientFactory factory)
{
  private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

  // A number the model can't guess, so a correct answer proves the tool ran.
  private const int SecretNumber = 4217;

  public async Task<AiConnectionTest> TestAsync(AiOptions options, CancellationToken cancellationToken = default)
  {
    var steps = new List<AiTestStep>();
    if (ChatClientFactory.Incomplete(options) is { } problem)
    {
      steps.Add(new AiTestStep("Settings", false, problem, TimeSpan.Zero));
      return new AiConnectionTest(steps);
    }

    steps.Add(await EndpointAsync(options, cancellationToken));
    var reachable = steps[^1].Passed || steps[^1].Skipped;

    using var chat = factory.CreateChatClient(options)!;
    steps.Add(reachable ? await ReplyAsync(chat, cancellationToken) : Skip("Model reply"));
    steps.Add(steps[^1].Passed ? await ToolCallAsync(chat, cancellationToken) : Skip("Tool call"));
    steps.Add(await EmbeddingsAsync(options, cancellationToken));
    return new AiConnectionTest(steps);
  }

  /// <summary>OpenAI-compatible servers list their models at /models: proves the address and key, and that the model exists.</summary>
  private static async Task<AiTestStep> EndpointAsync(AiOptions options, CancellationToken cancellationToken)
  {
    const string name = "Server";
    if (options.Provider != AiProvider.OpenAICompatible)
    {
      return new AiTestStep(name, true, "api.anthropic.com (checked by the reply)", TimeSpan.Zero, Skipped: true);
    }

    var timer = Stopwatch.StartNew();
    try
    {
      using var request = new HttpRequestMessage(HttpMethod.Get, options.Endpoint.Trim().TrimEnd('/') + "/models");
      if (options.ApiKey.Length > 0)
      {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);
      }

      using var response = await Http.SendAsync(request, cancellationToken);
      if (!response.IsSuccessStatusCode)
      {
        return new AiTestStep(name, false, $"{(int)response.StatusCode} {response.ReasonPhrase} from {request.RequestUri}", timer.Elapsed);
      }

      var models = ModelIds(await response.Content.ReadAsStringAsync(cancellationToken));
      var model = options.Model.Trim();
      var detail = models.Count == 0 ? "answered"
        : models.Contains(model, StringComparer.OrdinalIgnoreCase) ? $"answered; {model} is available"
        : $"answered, but doesn't list {model} (has {string.Join(", ", models.Take(5))}{(models.Count > 5 ? ", ..." : "")})";
      return new AiTestStep(name, true, detail, timer.Elapsed);
    }
    catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or UriFormatException)
    {
      return new AiTestStep(name, false, ex is TaskCanceledException ? "no answer in 15 seconds" : ex.Message, timer.Elapsed);
    }
  }

  private static async Task<AiTestStep> ReplyAsync(IChatClient chat, CancellationToken cancellationToken)
  {
    const string name = "Model reply";
    var timer = Stopwatch.StartNew();
    try
    {
      var response = await chat.GetResponseAsync(
        [new ChatMessage(ChatRole.User, "Reply with the single word: ready")],
        new ChatOptions { MaxOutputTokens = 64 },
        cancellationToken);
      var text = response.Text.Trim();
      var usage = response.Usage is { } u ? $" ({u.InputTokenCount ?? 0} in, {u.OutputTokenCount ?? 0} out tokens)" : string.Empty;
      return text.Length > 0
        ? new AiTestStep(name, true, $"\"{Shorten(text)}\" in {timer.Elapsed.TotalSeconds:0.0}s{usage}", timer.Elapsed)
        : new AiTestStep(name, false, "the model returned no text", timer.Elapsed);
    }
    catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
    {
      return new AiTestStep(name, false, ex.Message, timer.Elapsed);
    }
  }

  private static async Task<AiTestStep> ToolCallAsync(IChatClient chat, CancellationToken cancellationToken)
  {
    const string name = "Tool call";
    var timer = Stopwatch.StartNew();
    var called = false;
    var tool = AIFunctionFactory.Create(
      () =>
      {
        called = true;
        return SecretNumber;
      },
      "get_secret_number",
      "Returns the secret number.");

    try
    {
      var response = await chat.GetResponseAsync(
        [new ChatMessage(ChatRole.User, "Call the get_secret_number tool, then reply with just the number it returns.")],
        new ChatOptions { Tools = [tool], MaxOutputTokens = 256 },
        cancellationToken);
      var text = response.Text;
      return (called, text.Contains(SecretNumber.ToString(), StringComparison.Ordinal)) switch
      {
        (true, true) => new AiTestStep(name, true, $"the model called the tool and used its result ({timer.Elapsed.TotalSeconds:0.0}s)", timer.Elapsed),
        (true, false) => new AiTestStep(name, false, $"the tool ran but the reply didn't use its result: \"{Shorten(text)}\"", timer.Elapsed),
        _ => new AiTestStep(name, false, "the model answered without calling the tool; agent features need a model with tool calling", timer.Elapsed),
      };
    }
    catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
    {
      return new AiTestStep(name, false, ex.Message, timer.Elapsed);
    }
  }

  private async Task<AiTestStep> EmbeddingsAsync(AiOptions options, CancellationToken cancellationToken)
  {
    const string name = "Embeddings";
    using var generator = factory.CreateEmbeddingGenerator(options);
    if (generator is null)
    {
      return new AiTestStep(name, true, "not set up (reference search uses full-text only)", TimeSpan.Zero, Skipped: true);
    }

    var timer = Stopwatch.StartNew();
    try
    {
      var embeddings = await generator.GenerateAsync(["Rapid Breeders"], cancellationToken: cancellationToken);
      var dimensions = embeddings.Count > 0 ? embeddings[0].Vector.Length : 0;
      return dimensions > 0
        ? new AiTestStep(name, true, $"{dimensions} dimensions from {options.EmbeddingModel.Trim()}", timer.Elapsed)
        : new AiTestStep(name, false, "the server returned no vector", timer.Elapsed);
    }
    catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
    {
      return new AiTestStep(name, false, ex.Message, timer.Elapsed);
    }
  }

  private static AiTestStep Skip(string name) => new(name, false, "skipped: an earlier step failed", TimeSpan.Zero, Skipped: true);

  /// <summary>Model ids from an OpenAI /models reply ({"data":[{"id":"..."}]}); empty if it isn't one.</summary>
  internal static IReadOnlyList<string> ModelIds(string json)
  {
    try
    {
      using var document = JsonDocument.Parse(json);
      return document.RootElement.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array
        ? data.EnumerateArray()
          .Select(m => m.TryGetProperty("id", out var id) ? id.GetString() : null)
          .OfType<string>()
          .ToList()
        : [];
    }
    catch (JsonException)
    {
      return [];
    }
  }

  private static string Shorten(string text) => text.Length <= 80 ? text : text[..77] + "...";
}
