namespace StellarisAssistant.Services.Chat;

/// <summary>AI requests made outside a chat (the wizard), recorded so the token budget counts them.</summary>
public interface IAiUsageService
{
  /// <param name="source">What asked, e.g. "wizard:traits".</param>
  Task RecordAsync(string source, string? model, long inputTokens, long outputTokens, CancellationToken cancellationToken = default);
}
