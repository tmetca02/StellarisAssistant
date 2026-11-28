namespace StellarisAssistant.Parser.Saves;

/// <summary>A .sav file on disk. <see cref="Campaign"/> is its folder name, one folder per playthrough.</summary>
public sealed record SaveFileInfo(string Path, DateTime LastWriteTimeUtc, long Size, string Campaign, bool IsIronman)
{
  public static SaveFileInfo FromPath(string path)
  {
    var file = new FileInfo(path);
    return new SaveFileInfo(
      file.FullName,
      file.LastWriteTimeUtc,
      file.Exists ? file.Length : 0,
      file.Directory?.Name ?? string.Empty,
      string.Equals(file.Name, "ironman.sav", StringComparison.OrdinalIgnoreCase));
  }
}

public static class SaveFiles
{
  /// <summary>Every .sav file under <paramref name="saveGamesFolder"/> (recursively), newest first.</summary>
  public static IReadOnlyList<SaveFileInfo> Find(string saveGamesFolder)
  {
    if (!Directory.Exists(saveGamesFolder))
    {
      return [];
    }

    var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, MatchCasing = MatchCasing.CaseInsensitive };
    return Directory.EnumerateFiles(saveGamesFolder, "*.sav", options)
      .Select(SaveFileInfo.FromPath)
      .OrderByDescending(s => s.LastWriteTimeUtc)
      .ToList();
  }
}
