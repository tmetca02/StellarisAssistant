namespace StellarisAssistant.AI;

/// <summary>Which kind of server answers chat.</summary>
public enum AiProvider
{
  /// <summary>No AI: chat is off; the board, alerts and rules work as before.</summary>
  None,

  /// <summary>Any server speaking the OpenAI API: Ollama, LM Studio, OpenAI, or a custom endpoint.</summary>
  OpenAICompatible,

  Anthropic,
}

/// <summary>
/// Bound from the "AI" section of the settings. The API keys never come from a settings file: the app
/// fills <see cref="ApiKey"/> and <see cref="EmbeddingApiKey"/> from Windows Credential Manager.
/// </summary>
public sealed class AiOptions
{
  public const string SectionName = "AI";

  public AiProvider Provider { get; set; } = AiProvider.None;

  /// <summary>The OpenAI-compatible preset picked in Settings (Ollama, LM Studio, OpenAI, Custom); only a UI hint.</summary>
  public string Preset { get; set; } = AiPresets.Ollama.Name;

  /// <summary>Base URL of an OpenAI-compatible server, ending in /v1 (http://localhost:11434/v1). Unused for Anthropic.</summary>
  public string Endpoint { get; set; } = string.Empty;

  /// <summary>Chat model id (qwen3:14b, gpt-5-mini, claude-sonnet-5-5).</summary>
  public string Model { get; set; } = string.Empty;

  /// <summary>Upper limit on each reply's length, in tokens. Anthropic requires one on every request.</summary>
  public int MaxOutputTokens { get; set; } = 2048;

  /// <summary>
  /// OpenAI-compatible server for embeddings (reference search). Blank: the chat endpoint, when that's
  /// OpenAI-compatible. Anthropic has no embeddings API, so with Anthropic chat this is a separate server.
  /// </summary>
  public string EmbeddingEndpoint { get; set; } = string.Empty;

  /// <summary>Embedding model id (nomic-embed-text, text-embedding-3-small). Blank: no embeddings.</summary>
  public string EmbeddingModel { get; set; } = string.Empty;

  /// <summary>Filled from Credential Manager. Local servers (Ollama, LM Studio) need none.</summary>
  public string ApiKey { get; set; } = string.Empty;

  /// <summary>Filled from Credential Manager: the key for the embedding server (the chat key when it's the same server).</summary>
  public string EmbeddingApiKey { get; set; } = string.Empty;

  /// <summary>
  /// Most chat tokens (in plus out, every game and model) to use in a calendar month; 0 for no limit.
  /// Once reached, chat stops until next month or until it's raised. A reply already under way finishes.
  /// </summary>
  public long MonthlyTokenBudget { get; set; }

  public bool IsEnabled => Provider != AiProvider.None;

  /// <summary>The server embeddings go to, or null when embeddings aren't set up.</summary>
  public string? ResolvedEmbeddingEndpoint =>
    EmbeddingModel.Trim().Length == 0 ? null
    : EmbeddingEndpoint.Trim().Length > 0 ? EmbeddingEndpoint.Trim()
    : Provider == AiProvider.OpenAICompatible && Endpoint.Trim().Length > 0 ? Endpoint.Trim()
    : null;

  public AiOptions Clone() => (AiOptions)MemberwiseClone();
}

/// <summary>An OpenAI-compatible server the Settings screen can fill in.</summary>
public sealed record AiPreset(string Name, string Endpoint, string ExampleModel, string ExampleEmbeddingModel, bool NeedsKey);

public static class AiPresets
{
  public static AiPreset Ollama { get; } = new("Ollama", "http://localhost:11434/v1", "qwen3:14b", "nomic-embed-text", false);
  public static AiPreset LMStudio { get; } = new("LM Studio", "http://localhost:1234/v1", "qwen3-14b", "text-embedding-nomic-embed-text-v1.5", false);
  public static AiPreset OpenAI { get; } = new("OpenAI", "https://api.openai.com/v1", "gpt-5-mini", "text-embedding-3-small", true);
  public static AiPreset Custom { get; } = new("Custom", string.Empty, string.Empty, string.Empty, true);

  public static IReadOnlyList<AiPreset> All { get; } = [Ollama, LMStudio, OpenAI, Custom];

  public static AiPreset Find(string name) => All.FirstOrDefault(p => p.Name == name) ?? Custom;

  /// <summary>The Anthropic API. Its model ids look like claude-sonnet-5-5.</summary>
  public const string AnthropicEndpoint = "https://api.anthropic.com";
  public const string AnthropicExampleModel = "claude-sonnet-5-5";
}
