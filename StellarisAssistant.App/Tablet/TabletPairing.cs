using StellarisAssistant.App.Services;
using StellarisAssistant.Services.Tablet;

namespace StellarisAssistant.App.Tablet;

/// <summary>
/// The pairing token a tablet must hold. Kept in Windows Credential Manager like the other secrets
/// ("StellarisAssistant/Tablet"), so it survives restarts and paired tablets stay paired. A new token
/// unpairs every tablet.
/// </summary>
public sealed class TabletPairing(CredentialStore credentials)
{
    private const string Target = "StellarisAssistant/Tablet";
    private readonly Lock _lock = new();
    private string? _token;

    public string Token
    {
        get
        {
            lock (_lock)
            {
                if (_token is null)
                {
                    _token = credentials.Read(Target);
                    if (string.IsNullOrEmpty(_token))
                    {
                        _token = TabletAccess.NewToken();
                        credentials.Write(Target, "tablet", _token);
                    }
                }

                return _token;
            }
        }
    }

    /// <summary>Replaces the token: tablets paired with the old one have to scan again.</summary>
    public string Renew()
    {
        lock (_lock)
        {
            _token = TabletAccess.NewToken();
            credentials.Write(Target, "tablet", _token);
            return _token;
        }
    }
}
