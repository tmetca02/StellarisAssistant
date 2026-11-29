using System.Text;
using System.Text.RegularExpressions;
using StellarisAssistant.Parser.Clausewitz;

namespace StellarisAssistant.Parser.GameData;

/// <summary>One top-level definition from a game file (a trait, civic, technology...), fully expanded.</summary>
/// <param name="File">Its file, relative to <c>common/</c>.</param>
public sealed record Definition(string Key, ClausewitzNode Node, string File);

/// <summary>
/// Reads the game's definition databases (<c>common/&lt;folder&gt;</c>) the way the game does:
/// <list type="bullet">
///   <item><c>@variables</c> resolve from the file itself, then <c>common/scripted_variables</c>.</item>
///   <item><c>inline_script = "path"</c> and <c>inline_script = { script = path PARAM = value }</c> are
///   replaced by <c>common/inline_scripts/path.txt</c>, with <c>$PARAM$</c>, <c>$PARAM|default$</c>,
///   <c>[[PARAM] ... ]</c> and <c>[[!PARAM] ... ]</c> applied.</item>
/// </list>
/// The first definition of a key wins, as files are read in name order.
/// </summary>
public sealed partial class DefinitionReader
{
  private const int MaxInlineDepth = 8;

  private readonly string _common;
  private readonly Dictionary<string, string> _globalVariables;
  private readonly Dictionary<string, string?> _scripts = new(StringComparer.OrdinalIgnoreCase);

  /// <param name="gameRoot">The Stellaris install folder (holding <c>common/</c>).</param>
  public DefinitionReader(string gameRoot)
  {
    _common = Path.Combine(gameRoot, "common");
    _globalVariables = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var file in Files("scripted_variables", recursive: false))
    {
      AddVariables(_globalVariables, ClausewitzParser.Parse(File.ReadAllText(file)));
    }
  }

  /// <summary>Every definition in <c>common/&lt;folder&gt;</c> (sub-folders too when <paramref name="recursive"/>).</summary>
  public IReadOnlyList<Definition> Read(string folder, bool recursive = false)
  {
    var definitions = new List<Definition>();
    var seen = new HashSet<string>(StringComparer.Ordinal);

    foreach (var file in Files(folder, recursive))
    {
      var root = ClausewitzParser.Parse(File.ReadAllText(file));
      var variables = new Dictionary<string, string>(_globalVariables, StringComparer.Ordinal);
      AddVariables(variables, root);

      var relative = Path.GetRelativePath(_common, file).Replace('\\', '/');
      foreach (var node in TopLevel(root, 0))
      {
        if (!node.IsBlock || node.Key.Length == 0 || node.Key.StartsWith('@') || !seen.Add(node.Key))
        {
          continue;
        }

        definitions.Add(new Definition(node.Key, Expand(node, variables, 0), relative));
      }
    }

    return definitions;
  }

  /// <summary>A file's top-level entries, with top-level inline scripts (which define whole entries) spliced in.</summary>
  private IEnumerable<ClausewitzNode> TopLevel(ClausewitzNode root, int depth)
  {
    foreach (var node in root.Children)
    {
      if (node.Key == "inline_script" && depth < MaxInlineDepth)
      {
        if (InlineScript(node) is { } script)
        {
          foreach (var expanded in TopLevel(script, depth + 1))
          {
            yield return expanded;
          }
        }

        continue;
      }

      yield return node;
    }
  }

  private IEnumerable<string> Files(string folder, bool recursive)
  {
    var directory = Path.Combine(_common, folder);
    if (!Directory.Exists(directory))
    {
      return [];
    }

    var option = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
    return Directory.EnumerateFiles(directory, "*.txt", option)
      .Where(f => !Path.GetFileName(f).Contains("readme", StringComparison.OrdinalIgnoreCase))
      .Order(StringComparer.OrdinalIgnoreCase);
  }

  private static void AddVariables(Dictionary<string, string> variables, ClausewitzNode root)
  {
    foreach (var node in root.Children)
    {
      if (!node.IsBlock && node.Key.StartsWith('@'))
      {
        variables[node.Key] = node.Value;
      }
    }
  }

  /// <summary>A copy of <paramref name="node"/> with inline scripts spliced in and variables resolved.</summary>
  private ClausewitzNode Expand(ClausewitzNode node, Dictionary<string, string> variables, int depth)
  {
    var children = new List<ClausewitzNode>(node.Children.Count);
    foreach (var child in node.Children)
    {
      if (child.Key == "inline_script" && depth < MaxInlineDepth && InlineScript(child) is { } script)
      {
        foreach (var expanded in script.Children)
        {
          children.Add(Expand(expanded, variables, depth + 1));
        }

        continue;
      }

      if (child.IsBlock)
      {
        children.Add(Expand(child, variables, depth));
      }
      else if (child.Value.StartsWith('@') && variables.TryGetValue(child.Value, out var resolved))
      {
        children.Add(new ClausewitzNode(child.Key, resolved, isBlock: false, op: child.Operator));
      }
      else
      {
        children.Add(child);
      }
    }

    return new ClausewitzNode(node.Key, node.Value, node.IsBlock, children, node.Operator);
  }

  /// <summary>The parsed contents of an inline script with its parameters applied, or null if it can't be found.</summary>
  private ClausewitzNode? InlineScript(ClausewitzNode reference)
  {
    string name;
    var parameters = new Dictionary<string, string>(StringComparer.Ordinal);
    if (reference.IsBlock)
    {
      name = reference.Str("script");
      foreach (var parameter in reference.Children.Where(c => !c.IsBlock && c.Key.Length > 0 && c.Key != "script"))
      {
        parameters[parameter.Key] = parameter.Value;
      }
    }
    else
    {
      name = reference.Value;
    }

    if (name.Length == 0 || ScriptText(name) is not { } text)
    {
      return null;
    }

    return ClausewitzParser.Parse(ApplyParameters(text, parameters));
  }

  private string? ScriptText(string name)
  {
    if (!_scripts.TryGetValue(name, out var text))
    {
      var path = Path.Combine(_common, "inline_scripts", name.Replace('/', Path.DirectorySeparatorChar) + ".txt");
      text = File.Exists(path) ? File.ReadAllText(path) : null;
      _scripts[name] = text;
    }

    return text;
  }

  /// <summary>Applies <c>[[PARAM] ... ]</c>, <c>[[!PARAM] ... ]</c>, <c>$PARAM$</c> and <c>$PARAM|default$</c>.</summary>
  internal static string ApplyParameters(string text, IReadOnlyDictionary<string, string> parameters)
  {
    var output = new StringBuilder(text.Length);
    var i = 0;
    while (i < text.Length)
    {
      if (text[i] == '[' && i + 1 < text.Length && text[i + 1] == '[')
      {
        var nameEnd = text.IndexOf(']', i + 2);
        if (nameEnd > 0)
        {
          var condition = text[(i + 2)..nameEnd];
          var negate = condition.StartsWith('!');
          var parameter = negate ? condition[1..] : condition;

          // The body runs to the matching ']' (bodies can hold [ ] of their own, e.g. @[ math ]).
          var depth = 1;
          var j = nameEnd + 1;
          for (; j < text.Length && depth > 0; j++)
          {
            depth += text[j] switch { '[' => 1, ']' => -1, _ => 0 };
          }

          var body = text[(nameEnd + 1)..Math.Max(nameEnd + 1, j - 1)];
          if (parameters.ContainsKey(parameter) != negate)
          {
            output.Append(ApplyParameters(body, parameters));
          }

          i = j;
          continue;
        }
      }

      output.Append(text[i]);
      i++;
    }

    return Parameter().Replace(output.ToString(), m =>
      parameters.TryGetValue(m.Groups[1].Value, out var value) ? value
      : m.Groups[2].Success ? m.Groups[2].Value
      : m.Value);
  }

  [GeneratedRegex(@"\$([A-Za-z0-9_]+)(?:\|([^$]*))?\$")]
  private static partial Regex Parameter();
}
