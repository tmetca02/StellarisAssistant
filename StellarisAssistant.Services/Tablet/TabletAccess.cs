using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

namespace StellarisAssistant.Services.Tablet;

/// <summary>
/// Who may use the tablet server, and what it serves. Three gates, in order: the caller is on the local
/// network; the path is one of the tablet's own (its page, its assets, Blazor's connection); and the caller
/// holds the pairing token, as a cookie set by opening the pairing link from the QR code.
/// </summary>
public static class TabletAccess
{
    public const string CookieName = "sa_tablet";
    public const string PairPath = "/pair";

    /// <summary>The paths the tablet needs, exactly or as a prefix: nothing else on the server is reachable.</summary>
    private static readonly string[] ExactPaths = ["/", PairPath, "/css/app.css", "/favicon.ico"];
    private static readonly string[] PathPrefixes = ["/_blazor", "/_framework/", "/_content/StellarisAssistant.UI/"];

    public static bool IsTabletPath(string? path)
    {
        path = string.IsNullOrEmpty(path) ? "/" : path;
        return ExactPaths.Contains(path, StringComparer.OrdinalIgnoreCase)
            || PathPrefixes.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// A private address: this PC, or the home network (10/8, 172.16/12, 192.168/16, link-local; IPv6
    /// link-local and unique-local). A request from anywhere else is refused, even with the token.
    /// </summary>
    public static bool IsLocalNetwork(IPAddress? address)
    {
        if (address is null)
        {
            return false;
        }

        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (IPAddress.IsLoopback(address))
        {
            return true;
        }

        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            var b = address.GetAddressBytes();
            return b[0] == 10
                || (b[0] == 172 && b[1] is >= 16 and <= 31)
                || (b[0] == 192 && b[1] == 168)
                || (b[0] == 169 && b[1] == 254);
        }

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            var b = address.GetAddressBytes();
            return address.IsIPv6LinkLocal || (b[0] & 0xFE) == 0xFC; // fc00::/7
        }

        return false;
    }

    /// <summary>A new pairing token: 24 random bytes, URL-safe.</summary>
    public static string NewToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(24)).Replace('+', '-').Replace('/', '_').TrimEnd('=');

    /// <summary>Compares in constant time, so the response time says nothing about how close a guess was.</summary>
    public static bool TokensMatch(string? presented, string? expected)
    {
        if (string.IsNullOrEmpty(presented) || string.IsNullOrEmpty(expected))
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(presented), Encoding.UTF8.GetBytes(expected));
    }

    /// <summary>The link the QR code carries: opening it pairs the device.</summary>
    public static string PairingUrl(string host, int port, string token) =>
        $"http://{(host.Contains(':') ? $"[{host}]" : host)}:{port}{PairPath}?code={Uri.EscapeDataString(token)}";
}
