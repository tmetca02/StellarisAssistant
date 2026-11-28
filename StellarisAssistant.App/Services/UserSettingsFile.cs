using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace StellarisAssistant.App.Services;

/// <summary>
/// Reads and rewrites the user settings file (<see cref="AppInfo.UserSettingsPath"/>), keeping any keys
/// it doesn't change. Written to a temporary file and moved into place, so the configuration watcher
/// never reads half a file, and the reload it triggers applies the new settings.
/// </summary>
public static class UserSettingsFile
{
    private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };
    private static readonly JsonDocumentOptions ReadOptions = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    public static async Task UpdateAsync(Action<JsonObject> change, CancellationToken cancellationToken)
    {
        var path = AppInfo.UserSettingsPath;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var root = File.Exists(path)
            ? JsonNode.Parse(await File.ReadAllTextAsync(path, cancellationToken), documentOptions: ReadOptions) as JsonObject ?? new JsonObject()
            : new JsonObject();

        change(root);

        var temporary = path + ".tmp";
        await File.WriteAllTextAsync(temporary, root.ToJsonString(WriteOptions), cancellationToken);
        File.Move(temporary, path, overwrite: true);
    }

    /// <summary>The named section, created if missing.</summary>
    public static JsonObject Section(JsonObject root, string name)
    {
        if (root[name] is JsonObject section)
        {
            return section;
        }

        section = new JsonObject();
        root[name] = section;
        return section;
    }
}
