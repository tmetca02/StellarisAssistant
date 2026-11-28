using StellarisAssistant.Parser.Clausewitz;
using System.Text.RegularExpressions;

namespace StellarisAssistant.Parser.GameData;

/// <summary>
/// Facts read from the game's own definition files (<c>common/</c>) that the save doesn't carry:
/// the stratum of a job nobody works yet, which deposits are blockers, each technology's research
/// area, and the Grand Archive's specimen definitions. Best effort: with no game
/// folder, callers fall back to what the save shows and to key-name heuristics.
/// </summary>
public sealed partial class GameFiles
{
  private readonly Dictionary<string, string> _jobStrata;
  private readonly HashSet<string> _blockerDeposits;
  private readonly Dictionary<string, string> _techAreas;
  private readonly Dictionary<string, ClausewitzNode> _specimens;

  private GameFiles(
    Dictionary<string, string> jobStrata,
    HashSet<string> blockerDeposits,
    Dictionary<string, string> techAreas,
    Dictionary<string, ClausewitzNode> specimens)
  {
    _jobStrata = jobStrata;
    _blockerDeposits = blockerDeposits;
    _techAreas = techAreas;
    _specimens = specimens;
  }

  /// <summary>No game files: every lookup misses.</summary>
  public static GameFiles Empty { get; } = new(
    new Dictionary<string, string>(),
    new HashSet<string>(),
    new Dictionary<string, string>(),
    new Dictionary<string, ClausewitzNode>());

  public bool HasBlockerList => _blockerDeposits.Count > 0;

  /// <summary>
  /// Reads the game folder. <paramref name="path"/> may be the Stellaris install folder or its
  /// <c>localisation/english</c> folder.
  /// </summary>
  public static GameFiles Load(string? path)
  {
    var root = FindGameRoot(path);
    if (root is null)
    {
      return Empty;
    }

    return new GameFiles(ReadJobStrata(root), ReadBlockerDeposits(root), ReadTechAreas(root), ReadSpecimens(root));
  }

  /// <summary>Builds from file text. For tests and tools.</summary>
  public static GameFiles FromText(string popJobs, string deposits, string technology = "", string specimens = "")
  {
    var strata = new Dictionary<string, string>(StringComparer.Ordinal);
    AddJobStrata(strata, popJobs);
    var blockers = new HashSet<string>(StringComparer.Ordinal);
    AddBlockerDeposits(blockers, deposits);
    var areas = new Dictionary<string, string>(StringComparer.Ordinal);
    AddTechAreas(areas, technology);
    var specimenDefinitions = new Dictionary<string, ClausewitzNode>(StringComparer.Ordinal);
    AddSpecimens(specimenDefinitions, specimens);
    return new GameFiles(strata, blockers, areas, specimenDefinitions);
  }

  /// <summary>
  /// The install folder (the one holding <c>common/</c>) for a path that may also point at
  /// <c>localisation</c> or <c>localisation/english</c>. Null if it can't be found.
  /// </summary>
  public static string? FindGameRoot(string? path)
  {
    if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
    {
      return null;
    }

    var current = new DirectoryInfo(path);
    for (var i = 0; i < 4 && current is not null; i++, current = current.Parent)
    {
      if (Directory.Exists(Path.Combine(current.FullName, "common")))
      {
        return current.FullName;
      }
    }

    return null;
  }

  /// <summary>The stratum of a job type (worker, specialist, ruler, civilian...), or null if unknown.</summary>
  public string? JobStratum(string jobType) => _jobStrata.GetValueOrDefault(jobType);

  /// <summary>Whether a deposit type is in the game's blocker category. Only meaningful when <see cref="HasBlockerList"/>.</summary>
  public bool IsBlockerDeposit(string depositType) => _blockerDeposits.Contains(depositType);

  /// <summary>A technology's research area (physics, society, engineering), or null if unknown.</summary>
  public string? TechArea(string techKey) => _techAreas.GetValueOrDefault(techKey);

  /// <summary>A Grand Archive specimen's definition from <c>common/specimens</c>, or null if unknown.</summary>
  public ClausewitzNode? Specimen(string key) => _specimens.GetValueOrDefault(key);

  // ---------------------------------------------------------------- Reading

  private static Dictionary<string, ClausewitzNode> ReadSpecimens(string root)
  {
    var specimens = new Dictionary<string, ClausewitzNode>(StringComparer.Ordinal);
    foreach (var file in DefinitionFiles(root, "specimens"))
    {
      AddSpecimens(specimens, File.ReadAllText(file));
    }

    return specimens;
  }

  private static void AddSpecimens(Dictionary<string, ClausewitzNode> specimens, string text)
  {
    if (string.IsNullOrWhiteSpace(text))
    {
      return;
    }

    foreach (var node in ClausewitzParser.Parse(text).Children)
    {
      if (node.IsBlock && node.Key.Length > 0)
      {
        specimens.TryAdd(node.Key, node);
      }
    }
  }

  private static Dictionary<string, string> ReadTechAreas(string root)
  {
    var areas = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var file in DefinitionFiles(root, "technology"))
    {
      AddTechAreas(areas, File.ReadAllText(file));
    }

    return areas;
  }

  private static void AddTechAreas(Dictionary<string, string> areas, string text)
  {
    foreach (var (name, body) in TopLevelBlocks(text, TechHead()))
    {
      var area = TechAreaLine().Match(body);
      if (area.Success)
      {
        areas.TryAdd(name, area.Groups[1].Value);
      }
    }
  }

  private static Dictionary<string, string> ReadJobStrata(string root)
  {
    var strata = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var file in DefinitionFiles(root, "pop_jobs"))
    {
      AddJobStrata(strata, File.ReadAllText(file));
    }

    return strata;
  }

  private static HashSet<string> ReadBlockerDeposits(string root)
  {
    var blockers = new HashSet<string>(StringComparer.Ordinal);
    foreach (var file in DefinitionFiles(root, "deposits"))
    {
      AddBlockerDeposits(blockers, File.ReadAllText(file));
    }

    return blockers;
  }

  private static IEnumerable<string> DefinitionFiles(string root, string folder)
  {
    var directory = Path.Combine(root, "common", folder);
    return Directory.Exists(directory)
      ? Directory.EnumerateFiles(directory, "*.txt").Order(StringComparer.OrdinalIgnoreCase)
      : [];
  }

  // A job's stratum is its top-level `category` (one tab in). Jobs built from an inline script carry
  // it as `CATEGORY = worker` one level deeper instead. Other `category = planet_*` lines are resource categories.
  private static void AddJobStrata(Dictionary<string, string> strata, string text)
  {
    foreach (var (name, body) in TopLevelBlocks(text, JobHead()))
    {
      var category = JobCategory().Match(body);
      if (category.Success)
      {
        strata.TryAdd(name, category.Groups[1].Value);
        continue;
      }

      var inline = JobCategoryInline().Match(body);
      if (inline.Success && !inline.Groups[1].Value.StartsWith("planet_", StringComparison.Ordinal))
      {
        strata.TryAdd(name, inline.Groups[1].Value);
      }
    }
  }

  private static void AddBlockerDeposits(HashSet<string> blockers, string text)
  {
    foreach (var (name, body) in TopLevelBlocks(text, DepositHead()))
    {
      if (BlockerCategory().IsMatch(body))
      {
        blockers.Add(name);
      }
    }
  }

  /// <summary>Each definition's name and its text up to the next definition.</summary>
  private static IEnumerable<(string Name, string Body)> TopLevelBlocks(string text, Regex head)
  {
    var heads = head.Matches(text);
    for (var i = 0; i < heads.Count; i++)
    {
      var start = heads[i].Index + heads[i].Length;
      var end = i + 1 < heads.Count ? heads[i + 1].Index : text.Length;
      yield return (heads[i].Groups[1].Value, text[start..end]);
    }
  }

  [GeneratedRegex(@"^([A-Za-z0-9_]+)\s*=\s*\{", RegexOptions.Multiline)]
  private static partial Regex JobHead();

  [GeneratedRegex("^\\t(?:category|CATEGORY)\\s*=\\s*\"?([A-Za-z_]+)", RegexOptions.Multiline)]
  private static partial Regex JobCategory();

  [GeneratedRegex("^\\t\\t(?:CATEGORY|category)\\s*=\\s*\"?([A-Za-z_]+)", RegexOptions.Multiline)]
  private static partial Regex JobCategoryInline();

  [GeneratedRegex(@"^(tech_[A-Za-z0-9_]+)\s*=\s*\{", RegexOptions.Multiline)]
  private static partial Regex TechHead();

  [GeneratedRegex(@"^\s*area\s*=\s*(physics|society|engineering)", RegexOptions.Multiline)]
  private static partial Regex TechAreaLine();

  [GeneratedRegex(@"^(d_[A-Za-z0-9_]+)\s*=\s*\{", RegexOptions.Multiline)]
  private static partial Regex DepositHead();

  [GeneratedRegex(@"^\s*category\s*=\s*deposit_cat_blockers", RegexOptions.Multiline)]
  private static partial Regex BlockerCategory();
}
