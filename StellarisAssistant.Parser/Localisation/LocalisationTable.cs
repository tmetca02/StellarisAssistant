using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using StellarisAssistant.Parser.Clausewitz;

namespace StellarisAssistant.Parser.Localisation;

/// <summary>
/// The game's English text, loaded from <c>&lt;Stellaris&gt;/localisation/english/**/*.yml</c>.
/// Turns keys (<c>civic_path_of_the_self</c>) and save-file name blocks into display names. Anything
/// missing falls back to a readable version of the key, so an empty table still gives usable names.
/// </summary>
public sealed partial class LocalisationTable
{
  private const int MaxReferenceDepth = 6;

  private static readonly string[] KeyPrefixes =
  [
    "tech_", "building_", "district_", "zone_", "job_", "trait_", "leader_trait_", "subclass_",
    "tr_", "ap_", "civic_", "origin_", "auth_", "gov_", "ethic_", "pc_", "col_", "d_", "sm_",
    "policy_", "edict_", "shipclass_", "starbase_level_", "councilor_", "agenda_", "SPEC_", "NAME_",
  ];

  // Name-generator keys carry the readable part after a marker: HUMAN1_CHR_Jane -> "Jane".
  private static readonly string[] NameMarkers = ["_CHR_", "_RULER_", "_SHIP_", "_FLEET_"];

  private readonly Dictionary<string, string> _entries;

  private LocalisationTable(Dictionary<string, string> entries) => _entries = entries;

  /// <summary>No text loaded: every lookup falls back to a readable version of the key.</summary>
  public static LocalisationTable Empty { get; } = new(new Dictionary<string, string>(StringComparer.Ordinal));

  public int Count => _entries.Count;

  // ---------------------------------------------------------------- Loading

  /// <summary>
  /// Loads every .yml file under <paramref name="folder"/>: the English localisation folder, or the
  /// Stellaris install folder (its <c>localisation/english</c> is used). The first definition of a key wins.
  /// </summary>
  public static LocalisationTable Load(string? folder)
  {
    var english = FindEnglishFolder(folder);
    if (english is null)
    {
      return Empty;
    }

    var entries = new Dictionary<string, string>(StringComparer.Ordinal);
    var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, MatchCasing = MatchCasing.CaseInsensitive };
    foreach (var file in Directory.EnumerateFiles(english, "*.yml", options).Order(StringComparer.OrdinalIgnoreCase))
    {
      foreach (var line in File.ReadLines(file, Encoding.UTF8))
      {
        AddLine(entries, line);
      }
    }

    return new LocalisationTable(entries);
  }

  /// <summary>Builds a table from .yml text. For tests and tools.</summary>
  public static LocalisationTable FromYaml(string yaml)
  {
    var entries = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var line in yaml.Split('\n'))
    {
      AddLine(entries, line.TrimEnd('\r'));
    }

    return new LocalisationTable(entries);
  }

  /// <summary>
  /// The English localisation folder for <paramref name="path"/>, which may be the Stellaris install
  /// folder or the localisation folder itself. Null if there's nothing to load.
  /// </summary>
  public static string? FindEnglishFolder(string? path)
  {
    if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
    {
      return null;
    }

    var underGame = System.IO.Path.Combine(path, "localisation", "english");
    return Directory.Exists(underGame) ? underGame : path;
  }

  private static void AddLine(Dictionary<string, string> entries, string line)
  {
    var match = EntryLine().Match(line.TrimStart('﻿'));
    if (!match.Success)
    {
      return;
    }

    var value = match.Groups[2].Value;

    // A comment after the value can contain quotes and pull the match too far: cut back to the last quote.
    if (!match.Groups[3].Success && value.Count(c => c == '"') % 2 == 1)
    {
      value = value[..value.LastIndexOf('"')];
    }

    entries.TryAdd(match.Groups[1].Value, value);
  }

  // ---------------------------------------------------------------- Lookups

  /// <summary>The raw text for a key, without cleaning or fallback.</summary>
  public bool TryGetRaw(string key, out string value) => _entries.TryGetValue(key, out value!);

  /// <summary>Translates a key, falling back to a readable version of it.</summary>
  public string Translate(string key)
  {
    if (string.IsNullOrEmpty(key))
    {
      return string.Empty;
    }

    if (_entries.TryGetValue(key, out var raw))
    {
      var text = Clean(raw, 0);
      if (text.Length > 0 && !text.Contains('['))
      {
        return text;
      }

      if (text.Length > 0)
      {
        // Scripted text such as [This.GetName] can't be resolved here; drop it.
        var stripped = ScriptedText().Replace(text, string.Empty).Trim();
        if (stripped.Length > 0)
        {
          return stripped;
        }
      }
    }

    // Levelled keys: leader_trait_spark_of_genius_2 -> "Spark of Genius II".
    var level = LevelSuffix().Match(key);
    if (level.Success && _entries.TryGetValue(level.Groups[1].Value, out var baseText))
    {
      return $"{Clean(baseText, 0)} {RomanDigit(level.Groups[2].Value)}";
    }

    return Pretty(key);
  }

  /// <summary>The text of the first key that has plain text; otherwise <see cref="Translate"/> of the last key.</summary>
  public string First(params ReadOnlySpan<string> keys)
  {
    if (keys.IsEmpty)
    {
      return string.Empty;
    }

    foreach (var key in keys)
    {
      if (_entries.TryGetValue(key, out var raw))
      {
        var text = Clean(raw, 0);
        if (text.Length > 0 && !text.Contains('['))
        {
          return text;
        }
      }
    }

    return Translate(keys[^1]);
  }

  /// <summary>Turns an internal key into a label: <c>tech_mine_volatile_motes</c> -> "Mine Volatile Motes".</summary>
  public static string Pretty(string key)
  {
    foreach (var marker in NameMarkers)
    {
      var at = key.IndexOf(marker, StringComparison.Ordinal);
      if (at >= 0)
      {
        return key[(at + marker.Length)..].Replace('_', ' ');
      }
    }

    var trimmed = key;
    foreach (var prefix in KeyPrefixes)
    {
      if (trimmed.StartsWith(prefix, StringComparison.Ordinal) && trimmed.Length > prefix.Length)
      {
        trimmed = trimmed[prefix.Length..];
        break;
      }
    }

    var words = trimmed.Split(['_', '-'], StringSplitOptions.RemoveEmptyEntries)
      .Select(word => char.ToUpperInvariant(word[0]) + word[1..]);
    return string.Join(' ', words);
  }

  // ---------------------------------------------------------------- Save-file names

  /// <summary>
  /// Renders a name block from the save, for example
  /// <c>name={ key="%ADJECTIVE%" variables={ { key="adjective" value={ key="SPEC_Klenn" } } { key="1" value={ key="Empire" } } } }</c>.
  /// A plain value is translated as a key.
  /// </summary>
  public string RenderName(ClausewitzNode? node)
  {
    if (node is null)
    {
      return string.Empty;
    }

    if (!node.IsBlock)
    {
      return Translate(node.Value);
    }

    if (node.Get("full_names") is { } fullNames)
    {
      return RenderName(fullNames);
    }

    var key = node.Str("key");
    if (node.Str("literal") == "yes")
    {
      return key;
    }

    var variables = new Dictionary<string, string>(StringComparer.Ordinal);
    var order = new List<string>();
    foreach (var variable in node.Get("variables")?.Blocks() ?? [])
    {
      var name = variable.Str("key");
      variables[name] = RenderName(variable.Get("value"));
      order.Add(name);
    }

    // %SEQ% names keep their number separate: the format text's $ORD$ placeholder is filled by SequenceName.
    if (key != "%SEQ%")
    {
      FoldPlaceholders(variables, order);
    }

    switch (key)
    {
      case "%ADJECTIVE%":
        return $"{variables.GetValueOrDefault("adjective")} {variables.GetValueOrDefault("1")}".Trim();
      case "%ADJ%":
        // War names carry the adjective under "adjective" (%ADJ% "The Borg"); other names under "1".
        return (variables.GetValueOrDefault("adjective") ?? variables.GetValueOrDefault("1") ?? string.Empty).Trim();
      case "%SEQ%":
        return SequenceName(node, variables.GetValueOrDefault("num") ?? string.Empty);
      case "":
        return string.Empty;
    }

    if (!_entries.TryGetValue(key, out var raw))
    {
      return RenderUnknownKey(key, variables, order);
    }

    // The save's own variables go in first, so "$NAME$" isn't resolved against the global table.
    var used = false;
    foreach (var (name, value) in variables)
    {
      var placeholder = $"${name}$";
      if (raw.Contains(placeholder, StringComparison.Ordinal))
      {
        raw = raw.Replace(placeholder, value, StringComparison.Ordinal);
        used = true;
      }
    }

    var text = Clean(raw, 0);
    foreach (var (name, value) in variables)
    {
      var placeholder = $"[{name}]";
      if (text.Contains(placeholder, StringComparison.Ordinal))
      {
        text = text.Replace(placeholder, value, StringComparison.Ordinal);
        used = true;
      }
    }

    text = ScriptedText().Replace(text, string.Empty).Trim();

    if (!used)
    {
      foreach (var name in order)
      {
        var value = variables[name];
        if (value.Length > 0 && !text.Contains(value, StringComparison.Ordinal))
        {
          text = $"{text} {value}".Trim();
        }
      }
    }

    return text.Length > 0 ? text : Pretty(key);
  }

  /// <summary>
  /// Some name parts carry a placeholder for the next part: plantoid first names such as
  /// PLANT_CHR_Rhizome_of = "Rhizome of $1$" expect the surname there. Fold the following parts into it.
  /// </summary>
  private static void FoldPlaceholders(Dictionary<string, string> variables, List<string> order)
  {
    for (var i = 0; i < order.Count; i++)
    {
      var value = variables[order[i]];
      if (!DollarVariable().IsMatch(value))
      {
        continue;
      }

      var rest = new List<string>();
      foreach (var later in order.Skip(i + 1))
      {
        if (variables[later].Length > 0)
        {
          rest.Add(variables[later]);
          variables[later] = string.Empty;
        }
      }

      var filled = false;
      value = DollarVariable().Replace(value, _ =>
      {
        if (filled || rest.Count == 0)
        {
          return string.Empty;
        }

        filled = true;
        return string.Join(' ', rest);
      });

      variables[order[i]] = string.Join(' ', value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
  }

  private static string RenderUnknownKey(string key, Dictionary<string, string> variables, List<string> order)
  {
    // A template written into the save itself, e.g. key="$affix$$base$" for a renamed species.
    if (key.Contains('$'))
    {
      var template = key;
      foreach (var (name, value) in variables)
      {
        template = template.Replace($"${name}$", value, StringComparison.Ordinal);
      }

      template = DollarVariable().Replace(template, string.Empty).Trim();
      if (template.Length > 0)
      {
        return template;
      }
    }

    var text = key.StartsWith('%') ? string.Empty : Pretty(key);
    foreach (var name in order)
    {
      if (variables[name].Length > 0)
      {
        text = $"{text} {variables[name]}".Trim();
      }
    }

    return text;
  }

  /// <summary>
  /// %SEQ% names. The format key (e.g. HUMAN1_FLEET = "$ORD$ Fleet") takes the number as
  /// $ORD$ (1st, 2nd), $C$ (1, 2) or $R$ (I, II).
  /// </summary>
  private string SequenceName(ClausewitzNode node, string number)
  {
    var formatKey = string.Empty;
    foreach (var variable in node.Get("variables")?.Blocks() ?? [])
    {
      if (variable.Str("key") == "fmt")
      {
        formatKey = variable.Get("value")?.Str("key") ?? string.Empty;
      }
    }

    if (!_entries.TryGetValue(formatKey, out var raw))
    {
      return $"{Pretty(formatKey)} {number}".Trim();
    }

    if (!raw.Contains("$ORD$") && !raw.Contains("$C$") && !raw.Contains("$R$"))
    {
      return $"{Clean(raw, 0)} {number}".Trim();
    }

    raw = raw.Replace("$ORD$", Ordinal(number)).Replace("$C$", number).Replace("$R$", RomanNumeral(number));
    return Clean(raw, 0);
  }

  // ---------------------------------------------------------------- Cleaning

  /// <summary>Resolves $KEY$ references and strips colour codes (§Y), icons (£energy£) and line breaks.</summary>
  /// <summary>
  /// Like <see cref="Translate"/>, but for paragraphs: line breaks are kept ("\\n" in the files), so
  /// effect tooltips stay one effect per line. Empty when the key isn't there.
  /// </summary>
  public string TranslateText(string key)
  {
    if (string.IsNullOrEmpty(key) || !_entries.TryGetValue(key, out var raw))
    {
      return string.Empty;
    }

    var lines = Clean(raw, 0, keepLineBreaks: true)
      .Split('\n')
      .Select(line => RepeatedWhitespace().Replace(ScriptedText().Replace(line, string.Empty), " ").Trim());
    return string.Join('\n', lines).Trim('\n');
  }

  private string Clean(string value, int depth, bool keepLineBreaks = false)
  {
    if (depth > MaxReferenceDepth)
    {
      return value;
    }

    value = Reference().Replace(value, match =>
    {
      var key = match.Value.Trim('$');
      var bar = key.IndexOf('|');
      if (bar >= 0)
      {
        key = key[..bar];
      }

      return _entries.TryGetValue(key, out var referenced) ? Clean(referenced, depth + 1, keepLineBreaks) : match.Value;
    });

    // Links to game concepts and database entries: ['concept_psionic_ascension'],
    // ['concept_pops', $alt$] (shown as the second part), ['technology:tech_psionic_aura'].
    value = Link().Replace(value, match =>
    {
      if (match.Groups[2].Success)
      {
        return Clean(match.Groups[2].Value.Trim().Trim('\'', '"'), depth + 1);
      }

      var target = match.Groups[1].Value;
      var colon = target.IndexOf(':');
      if (colon >= 0)
      {
        target = target[(colon + 1)..];
      }

      return _entries.TryGetValue(target, out var linked) ? Clean(linked, depth + 1) : Pretty(target);
    });

    value = ColourCode().Replace(value, string.Empty);
    value = Icon().Replace(value, string.Empty);
    // Only the outer text is trimmed: a referenced entry can be nothing but a line break ($NEW_LINE$).
    if (keepLineBreaks)
    {
      value = value.Replace("\\n", "\n", StringComparison.Ordinal);
      return depth == 0 ? value.Trim() : value;
    }

    value = value.Replace("\\n", " ", StringComparison.Ordinal);
    value = RepeatedWhitespace().Replace(value, " ");
    return depth == 0 ? value.Trim() : value;
  }

  private static string RomanDigit(string digit) => digit switch
  {
    "1" => "I",
    "2" => "II",
    "3" => "III",
    "4" => "IV",
    "5" => "V",
    _ => digit,
  };

  internal static string Ordinal(string number)
  {
    if (!int.TryParse(number, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n))
    {
      return number;
    }

    var suffix = (n % 100) is >= 11 and <= 13 ? "th" : (n % 10) switch
    {
      1 => "st",
      2 => "nd",
      3 => "rd",
      _ => "th",
    };
    return number + suffix;
  }

  internal static string RomanNumeral(string number)
  {
    if (!int.TryParse(number, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) || n is <= 0 or >= 4000)
    {
      return number;
    }

    (int Value, string Symbol)[] numerals =
    [
      (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"), (100, "C"), (90, "XC"),
      (50, "L"), (40, "XL"), (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I"),
    ];

    var result = new StringBuilder();
    foreach (var (value, symbol) in numerals)
    {
      while (n >= value)
      {
        result.Append(symbol);
        n -= value;
      }
    }

    return result.ToString();
  }

  [GeneratedRegex("""^\s*([A-Za-z0-9_.\-]+):\d*\s*"(.*)"\s*(#.*)?$""")]
  private static partial Regex EntryLine();

  [GeneratedRegex(@"\$([A-Za-z0-9_.|]+)\$")]
  private static partial Regex Reference();

  [GeneratedRegex(@"\['([^'\]]+)'(?:\s*,\s*([^\]]*))?\]")]
  private static partial Regex Link();

  [GeneratedRegex("§[A-Za-z!]")]
  private static partial Regex ColourCode();

  [GeneratedRegex("£[^£ ]+£?")]
  private static partial Regex Icon();

  [GeneratedRegex(@"\[[^\]]*\]")]
  private static partial Regex ScriptedText();

  [GeneratedRegex(@"\s{2,}")]
  private static partial Regex RepeatedWhitespace();

  [GeneratedRegex(@"\$[A-Za-z0-9_]+\$")]
  private static partial Regex DollarVariable();

  [GeneratedRegex("^(.+)_([1-5])$")]
  private static partial Regex LevelSuffix();
}
