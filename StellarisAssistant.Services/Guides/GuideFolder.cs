using System.IO.Compression;

namespace StellarisAssistant.Services.Guides;

/// <summary>A markdown file found in the Advisor Docs folder, loose or inside a zip.</summary>
/// <param name="Source">Where it was read from, for messages: the file's path, or "zip › entry".</param>
public sealed record GuideFile(string FileName, byte[] Content, string Source);

/// <summary>
/// Reads the advisor docs from a folder: its .md files, and the .md entries of any .zip in it (the docs
/// as downloaded from a claude.ai project). A loose file wins over a zipped one of the same name, so the
/// player can update one doc by dropping it next to the zip. Subfolders aren't read.
/// </summary>
public static class GuideFolder
{
  public static IReadOnlyList<GuideFile> Read(string folder)
  {
    if (!Directory.Exists(folder))
    {
      throw new DirectoryNotFoundException($"The Advisor Docs folder {folder} doesn't exist.");
    }

    var files = new Dictionary<string, GuideFile>(StringComparer.OrdinalIgnoreCase);
    foreach (var path in Directory.EnumerateFiles(folder, "*.md").Order(StringComparer.OrdinalIgnoreCase))
    {
      var name = Path.GetFileName(path);
      files[name] = new GuideFile(name, File.ReadAllBytes(path), path);
    }

    foreach (var zipPath in Directory.EnumerateFiles(folder, "*.zip").Order(StringComparer.OrdinalIgnoreCase))
    {
      using var zip = ZipFile.OpenRead(zipPath);
      foreach (var entry in zip.Entries.OrderBy(e => e.FullName, StringComparer.OrdinalIgnoreCase))
      {
        var name = entry.Name;
        if (!name.EndsWith(".md", StringComparison.OrdinalIgnoreCase) || entry.FullName.Contains("__MACOSX", StringComparison.Ordinal)
            || name.StartsWith('.') || files.ContainsKey(name))
        {
          continue;
        }

        using var stream = entry.Open();
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        files[name] = new GuideFile(name, buffer.ToArray(), $"{Path.GetFileName(zipPath)} › {entry.FullName}");
      }
    }

    return files.Values.OrderBy(f => f.FileName, StringComparer.OrdinalIgnoreCase).ToList();
  }
}
