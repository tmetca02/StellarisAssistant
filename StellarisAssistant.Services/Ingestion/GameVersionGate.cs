using System.Reflection;

namespace StellarisAssistant.Services.Ingestion;

/// <summary>
/// Each release supports one Stellaris major.minor (Directory.Build.props: StellarisVersion). Saves from
/// any other version are skipped and flagged; a 4.7 save needs the 4.7 release.
/// </summary>
public static class GameVersionGate
{
  public static Version SupportedVersion { get; } = ReadSupportedVersion();

  /// <summary>"4.6.x", for messages and the About screen.</summary>
  public static string SupportedText => $"{SupportedVersion.Major}.{SupportedVersion.Minor}.x";

  public static bool IsSupported(Version? saveVersion) =>
    saveVersion is not null && saveVersion.Major == SupportedVersion.Major && saveVersion.Minor == SupportedVersion.Minor;

  private static Version ReadSupportedVersion()
  {
    var value = typeof(GameVersionGate).Assembly
      .GetCustomAttributes<AssemblyMetadataAttribute>()
      .FirstOrDefault(a => a.Key == "SupportedStellarisVersion")?.Value;

    return Version.TryParse(value, out var version)
      ? version
      : throw new InvalidOperationException("The assembly has no SupportedStellarisVersion metadata (Directory.Build.props).");
  }
}
