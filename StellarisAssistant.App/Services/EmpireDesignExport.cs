using System.IO;
using System.Text;
using Microsoft.Extensions.Options;
using StellarisAssistant.Rules.Design;

namespace StellarisAssistant.App.Services;

/// <summary>What an export did: written (new or replacing an entry of the same name), or held back because the name is taken.</summary>
/// <param name="Path">The game's custom empire file.</param>
/// <param name="Replaced">An entry with the same name was replaced.</param>
/// <param name="NameTaken">The name is already in the file and replacing wasn't asked for: nothing was written.</param>
public sealed record EmpireExportResult(string Path, bool Replaced, bool NameTaken);

/// <summary>
/// Writes empire designs into the game's custom empire list, next to the save games folder. The file
/// before each write is kept as &lt;file&gt;.assistant-backup, and the new file replaces the old in one step,
/// so a failed write never leaves it half written.
/// </summary>
public sealed class EmpireDesignExport(IOptionsMonitor<AssistantOptions> settings)
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    /// <summary>Documents\Paradox Interactive\Stellaris: the save games folder's parent.</summary>
    public string Folder => Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(SaveWatcherService.ResolveFolder(settings.CurrentValue)))
        ?? throw new InvalidOperationException("Couldn't tell the game's documents folder from the save games folder.");

    /// <summary>The newest user_empire_designs_vX.Y.txt there, or the current release's name when there's none yet.</summary>
    public string FilePath
    {
        get
        {
            var folder = Folder;
            var newest = Directory.Exists(folder)
                ? Directory.EnumerateFiles(folder, EmpireDesignFile.FilePattern)
                    .Select(path => (Path: path, Version: VersionOf(path)))
                    .Where(f => f.Version is not null)
                    .OrderByDescending(f => f.Version)
                    .Select(f => f.Path)
                    .FirstOrDefault()
                : null;
            return newest ?? Path.Combine(folder, EmpireDesignFile.DefaultFileName);
        }
    }

    private static Version? VersionOf(string path)
    {
        var name = Path.GetFileNameWithoutExtension(path);
        var at = name.LastIndexOf("_v", StringComparison.Ordinal);
        return at >= 0 && Version.TryParse(name[(at + 2)..], out var version) ? version : null;
    }

    /// <summary>Whether the game's list already has an empire with this name.</summary>
    public async Task<bool> HasNameAsync(string name)
    {
        var path = FilePath;
        return File.Exists(path) && EmpireDesignFile.Names(await File.ReadAllTextAsync(path, Utf8NoBom)).Contains(EmpireDesignFile.Clean(name));
    }

    /// <summary>Adds the entry, or replaces the one with the same name when <paramref name="replace"/> is set.</summary>
    public async Task<EmpireExportResult> ExportAsync(string name, string entry, bool replace)
    {
        var path = FilePath;
        if (!Directory.Exists(Path.GetDirectoryName(path)))
        {
            throw new DirectoryNotFoundException($"The game's documents folder isn't there: {Path.GetDirectoryName(path)}. Check the save games folder in Settings.");
        }

        var existing = File.Exists(path) ? await File.ReadAllTextAsync(path, Utf8NoBom) : null;
        if (!replace && existing is not null && EmpireDesignFile.Names(existing).Contains(EmpireDesignFile.Clean(name)))
        {
            return new EmpireExportResult(path, Replaced: false, NameTaken: true);
        }

        var (text, replaced) = EmpireDesignFile.Merge(existing, name, entry);
        var temp = path + ".assistant-new";
        await File.WriteAllTextAsync(temp, text, Utf8NoBom);
        if (existing is null)
        {
            File.Move(temp, path);
        }
        else
        {
            File.Replace(temp, path, path + ".assistant-backup");
        }

        return new EmpireExportResult(path, replaced, NameTaken: false);
    }
}
