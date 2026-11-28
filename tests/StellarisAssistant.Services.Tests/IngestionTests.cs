using StellarisAssistant.Services.Ingestion;

namespace StellarisAssistant.Services.Tests;

public class IngestionTests
{
  [Fact]
  public void Supports_only_this_releases_major_and_minor()
  {
    var supported = GameVersionGate.SupportedVersion;

    Assert.True(GameVersionGate.IsSupported(new Version(supported.Major, supported.Minor, 9)));
    Assert.False(GameVersionGate.IsSupported(new Version(supported.Major, supported.Minor + 1, 0)));
    Assert.False(GameVersionGate.IsSupported(null));
    Assert.EndsWith(".x", GameVersionGate.SupportedText);
  }

  [Fact]
  public void Reads_steam_library_paths()
  {
    const string vdf = """
      "libraryfolders"
      {
        "0" { "path"    "C:\\Program Files (x86)\\Steam"  "label" "" }
        "1" { "path"    "D:\\SteamLibrary" }
      }
      """;

    Assert.Equal(new[] { @"C:\Program Files (x86)\Steam", @"D:\SteamLibrary" }, GameDataProvider.LibraryPaths(vdf));
  }
}
