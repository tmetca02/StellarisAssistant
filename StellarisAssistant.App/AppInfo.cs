using System.IO;
using System.Reflection;

namespace StellarisAssistant.App;

/// <summary>Version details shown in Settings › About.</summary>
public static class AppInfo
{
    private static readonly Assembly Assembly = typeof(AppInfo).Assembly;

    /// <summary>
    /// The Stellaris version this release supports, from StellarisVersion in Directory.Build.props,
    /// shown as major.minor.x (e.g. "4.6.x").
    /// </summary>
    public static string SupportedStellarisVersion
    {
        get
        {
            var value = Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(a => a.Key == "SupportedStellarisVersion")?.Value;

            if (string.IsNullOrWhiteSpace(value))
            {
                return "unknown";
            }

            var parts = value.Split('.');
            return parts.Length >= 2 ? $"{parts[0]}.{parts[1]}.x" : value;
        }
    }

    /// <summary>
    /// Settings the user changes in the app (database connection, AI provider, folders), layered over
    /// appsettings.json. Watched for changes, so saving it applies the new settings without a restart.
    /// </summary>
    public static string UserSettingsPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "StellarisAssistant",
        "settings.json");

    /// <summary>The Assistant's own version (stamped by build.ps1, e.g. 4.6.0.1).</summary>
    public static string AssistantVersion =>
        Assembly.GetName().Version?.ToString() ?? "unknown";
}
