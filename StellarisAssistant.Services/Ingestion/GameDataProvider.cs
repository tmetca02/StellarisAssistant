using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.Parser.GameData;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Services.Ingestion;

/// <summary>The game's localisation and definition files, loaded once and shared.</summary>
/// <param name="Folder">The install folder they came from, or null if none was found (names stay raw keys).</param>
public sealed record GameData(LocalisationTable Localisation, GameFiles Files, string? Folder);

public interface IGameDataProvider
{
  /// <summary>Loaded on first use (a few seconds), then cached until the Stellaris folder setting changes.</summary>
  GameData Get();
}

internal sealed partial class GameDataProvider(IOptionsMonitor<IngestionOptions> options, ILogger<GameDataProvider> logger) : IGameDataProvider
{
  private readonly Lock _lock = new();
  private (string Setting, GameData Data)? _cached;

  public GameData Get()
  {
    var setting = options.CurrentValue.StellarisFolder ?? string.Empty;
    lock (_lock)
    {
      if (_cached is { } cached && cached.Setting == setting)
      {
        return cached.Data;
      }

      var folder = setting.Length > 0 ? setting : FindInSteam();
      var data = folder is null
        ? new GameData(LocalisationTable.Empty, GameFiles.Empty, null)
        : new GameData(LocalisationTable.Load(folder), GameFiles.Load(folder), folder);

      if (data.Folder is null || data.Localisation.Count == 0)
      {
        logger.LogWarning("Stellaris install folder not found (setting: '{Setting}'). Names will be stored as raw keys.", setting);
      }
      else
      {
        logger.LogInformation("Loaded {Count} localisation keys from {Folder}", data.Localisation.Count, data.Folder);
      }

      _cached = (setting, data);
      return data;
    }
  }

  /// <summary>Stellaris in the default Steam folder or any library listed in Steam's libraryfolders.vdf.</summary>
  internal static string? FindInSteam()
  {
    var steamRoots = new[]
    {
      Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam"),
      Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Steam"),
    };

    var libraries = new List<string>();
    foreach (var root in steamRoots.Where(r => r.Length > "Steam".Length))
    {
      libraries.Add(root);
      var vdf = Path.Combine(root, "steamapps", "libraryfolders.vdf");
      if (File.Exists(vdf))
      {
        libraries.AddRange(LibraryPaths(File.ReadAllText(vdf)));
      }
    }

    return libraries
      .Select(library => Path.Combine(library, "steamapps", "common", "Stellaris"))
      .FirstOrDefault(folder => Directory.Exists(Path.Combine(folder, "localisation")));
  }

  /// <summary>The "path" entries of a libraryfolders.vdf (backslashes are escaped there).</summary>
  internal static IEnumerable<string> LibraryPaths(string vdf) =>
    VdfPath().Matches(vdf).Select(m => m.Groups[1].Value.Replace(@"\\", @"\", StringComparison.Ordinal));

  [GeneratedRegex("\"path\"\\s+\"([^\"]+)\"")]
  private static partial Regex VdfPath();
}
