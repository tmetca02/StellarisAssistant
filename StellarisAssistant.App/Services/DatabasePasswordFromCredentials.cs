using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.Database.Configuration;

namespace StellarisAssistant.App.Services;

/// <summary>
/// Takes <see cref="DatabaseOptions.Password"/> from Windows Credential Manager. Runs again whenever the
/// options reload, so a server or user change picks up that login's password. Credential Manager wins
/// over a password left in a settings file, so a password changed in Settings always applies; a file
/// password is only used while Credential Manager has none for that login.
/// </summary>
public sealed class DatabasePasswordFromCredentials(CredentialStore credentials, ILogger<DatabasePasswordFromCredentials> logger)
    : IPostConfigureOptions<DatabaseOptions>
{
    public void PostConfigure(string? name, DatabaseOptions options)
    {
        try
        {
            if (credentials.Read(CredentialStore.DatabaseTarget(options)) is { } saved)
            {
                options.Password = saved;
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Couldn't read the database password from Windows Credential Manager");
        }
    }
}
