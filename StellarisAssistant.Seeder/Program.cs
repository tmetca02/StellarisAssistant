using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.GameData;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Seeder;

// Seeder: reads one game version's definitions and writes the reference file the app imports.
//   StellarisAssistant.Seeder <stellaris install folder> [output file]
// The output defaults to StellarisAssistant.Data/Reference/<major.minor>/ref_items.jsonl in this repo.

if (args.Length is < 1 or > 2 || args[0] is "-h" or "--help")
{
  Console.Error.WriteLine("Usage: StellarisAssistant.Seeder <stellaris install folder> [output file]");
  return 2;
}

var gameRoot = GameFiles.FindGameRoot(args[0]);
if (gameRoot is null)
{
  Console.Error.WriteLine($"'{args[0]}' isn't a Stellaris install folder (no common/ folder found).");
  return 1;
}

var version = GameVersion(gameRoot);
if (version is null)
{
  Console.Error.WriteLine("Couldn't read the game version from launcher-settings.json.");
  return 1;
}

var output = args.Length == 2 ? args[1] : DefaultOutput(version);
Console.WriteLine($"Stellaris {version} at {gameRoot}");

var localisation = LocalisationTable.Load(gameRoot);
Console.WriteLine($"  {localisation.Count:N0} localisation keys");

var reader = new DefinitionReader(gameRoot);
var items = new ReferenceExtractor(reader, localisation).Extract().ToList();
items.AddRange(new EventExtractor(gameRoot, reader, localisation).Extract());
foreach (var group in items.GroupBy(i => i.Kind))
{
  Console.WriteLine($"  {group.Count(),5} {group.Key}");
}

// One item per line (JSON Lines), sorted, so a new game version diffs readably in git.
Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
await using (var writer = new StreamWriter(output, append: false, new System.Text.UTF8Encoding(false)) { NewLine = "\n" })
{
  foreach (var item in items.OrderBy(i => i.Kind).ThenBy(i => i.Key, StringComparer.Ordinal))
  {
    await writer.WriteLineAsync(JsonSerializer.Serialize(item, ReferenceJson.Options));
  }
}

Console.WriteLine($"Wrote {items.Count:N0} items to {Path.GetFullPath(output)}");
return 0;

// "v4.6.0" in launcher-settings.json -> "4.6".
static string? GameVersion(string root)
{
  var path = Path.Combine(root, "launcher-settings.json");
  if (!File.Exists(path))
  {
    return null;
  }

  var raw = (string?)JsonNode.Parse(File.ReadAllText(path))?["rawVersion"] ?? string.Empty;
  var match = Regex.Match(raw, @"(\d+)\.(\d+)");
  return match.Success ? $"{match.Groups[1].Value}.{match.Groups[2].Value}" : null;
}

// The Data project's Reference folder, found by walking up from the current directory to the repo root.
static string DefaultOutput(string version)
{
  for (var directory = new DirectoryInfo(Directory.GetCurrentDirectory()); directory is not null; directory = directory.Parent)
  {
    var data = Path.Combine(directory.FullName, "StellarisAssistant.Data");
    if (Directory.Exists(data))
    {
      return Path.Combine(data, "Reference", version, "ref_items.jsonl");
    }
  }

  return Path.Combine(Directory.GetCurrentDirectory(), "ref_items.jsonl");
}
