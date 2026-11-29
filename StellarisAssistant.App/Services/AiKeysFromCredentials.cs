using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.AI;

namespace StellarisAssistant.App.Services;

/// <summary>
/// Fills the AI API keys from Windows Credential Manager whenever the AI options load or reload, so a
/// key never has to sit in a settings file. Keys are stored per server (<see cref="CredentialStore.AiTarget"/>).
/// </summary>
public sealed class AiKeysFromCredentials(CredentialStore credentials, ILogger<AiKeysFromCredentials> logger)
    : IPostConfigureOptions<AiOptions>
{
    public void PostConfigure(string? name, AiOptions options)
    {
        try
        {
            if (options.Provider != AiProvider.None
                && credentials.Read(CredentialStore.AiTarget(CredentialStore.AiChatEndpoint(options.Provider, options.Endpoint))) is { } chat)
            {
                options.ApiKey = chat;
            }

            if (options.ResolvedEmbeddingEndpoint is { } embeddings && credentials.Read(CredentialStore.AiTarget(embeddings)) is { } key)
            {
                options.EmbeddingApiKey = key;
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Couldn't read the AI keys from Windows Credential Manager");
        }
    }
}
