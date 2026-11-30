using System.Text;
using StellarisAssistant.Core;

namespace StellarisAssistant.Rules.Design;

/// <summary>
/// The game's custom empire list (Documents\Paradox Interactive\Stellaris\user_empire_designs_v3.4.txt):
/// renders a design as one of its entries and merges it into the file. The entry carries the gameplay
/// choices (species class and traits, homeworld class, ethics, authority, civics, origin); looks (portrait,
/// flag, city style, ruler) get the game's own defaults for the species class, to change in the empire designer.
/// The file is tab-indented with CRLF line ends, as the game writes it.
/// </summary>
public static class EmpireDesignFile
{
  public const string DefaultFileName = "user_empire_designs_v3.4.txt";
  public const string FilePattern = "user_empire_designs_v*.txt";

  /// <summary>The defaults the game's own designs use for each species class.</summary>
  private sealed record Look(string Class, string Portrait, string RulerPortrait, string NameList, string ArchetypeTrait, string Culture);

  private static readonly IReadOnlyDictionary<string, Look> Looks = new Dictionary<string, Look>(StringComparer.Ordinal)
  {
    ["BIOLOGICAL"] = new("HUM", "human", "human_female_04", "HUMAN1", "trait_organic", "mammalian_01"),
    ["LITHOID"] = new("LITHOID", "lith1", "lith1", "LITH1", "trait_lithoid", "lithoid_01"),
    ["MACHINE"] = new("MACHINE", "synth_machine_03", "synth_machine_03", "MACHINE1", "trait_machine_unit", "synthetics_01"),
  };

  /// <summary>The government the game starts an authority on; it re-picks one from the civics and ethics as the game begins.</summary>
  private static readonly IReadOnlyDictionary<string, string> Governments = new Dictionary<string, string>(StringComparer.Ordinal)
  {
    ["auth_democratic"] = "gov_representative_democracy",
    ["auth_oligarchic"] = "gov_plutocratic_oligarchy",
    ["auth_dictatorial"] = "gov_constitutional_dictatorship",
    ["auth_imperial"] = "gov_despotic_empire",
    ["auth_hive_mind"] = "gov_hive_mind",
    ["auth_machine_intelligence"] = "gov_machine_empire",
    ["auth_corporate"] = "gov_megacorporation",
  };

  private const string FallbackPlanetClass = "pc_continental";

  /// <summary>One entry for the file, named <paramref name="name"/> (the key the game lists it under).</summary>
  public static string Render(string name, EmpireDesign design, DesignRules rules)
  {
    name = Clean(name);
    var speciesName = Clean(design.Species.Name) is { Length: > 0 } s ? s : name;
    var look = LookOf(design.Species.Archetype);
    var w = new Writer();

    w.Open($"\"{name}\"");
    w.Line($"key=\"{name}\"");
    w.Open("ship_prefix");
    w.Line("key=\"\"");
    w.Close();
    Species(w, "species", design.Species, speciesName, rules);
    if (design.SecondarySpecies is { } second)
    {
      Species(w, "secondary_species", second, Clean(second.Name) is { Length: > 0 } n ? n : speciesName + " Kin", rules);
    }

    Literal(w, "name", name);
    Literal(w, "adjective", speciesName);
    w.Line($"authority=\"{design.Authority ?? "auth_democratic"}\"");
    w.Line($"government=\"{Governments.GetValueOrDefault(design.Authority ?? "", "gov_representative_democracy")}\"");
    w.Line("is_nomadic=no");
    Literal(w, "planet_name", speciesName + " Prime");
    w.Line($"planet_class=\"{HomeworldClass(design, rules)}\"");
    w.Line("ship_size=\"civilian_arkship_tier_1\"");
    Literal(w, "system_name", speciesName);
    w.Line("initializer=\"\"");
    w.Line($"graphical_culture=\"{look.Culture}\"");
    w.Line($"city_graphical_culture=\"{look.Culture}\"");
    Flag(w);
    Ruler(w, look);
    w.Line("spawn_as_fallen=no");
    w.Line("ignore_portrait_duplication=no");
    w.Line("room=\"default_room\"");
    w.Line("spawn_enabled=no");
    foreach (var ethic in design.Ethics)
    {
      w.Line($"ethic=\"{ethic}\"");
    }

    w.Open("civics");
    foreach (var civic in design.Civics)
    {
      w.Line($"\"{civic}\"");
    }

    w.Close();
    w.Line($"origin=\"{design.Origin ?? "origin_default"}\"");
    w.Close();
    return w.ToString();
  }

  /// <summary>
  /// The homeworld class: the world preference is the homeworld's climate in the file, not a trait.
  /// An origin's preference wins; a machine's Wet/Dry/Cold preference gives the first class it's bound to.
  /// </summary>
  public static string HomeworldClass(EmpireDesign design, DesignRules rules)
  {
    var preference = rules.ForcedPreference(design, secondary: false)
      ?? design.Species.Traits.FirstOrDefault(t => rules.Catalog.Traits.TryGetValue(t, out var trait) && trait.IsPreference);
    return preference is not null && rules.Catalog.Traits.TryGetValue(preference, out var def) && def.PreferredClasses.Count > 0
      ? def.PreferredClasses[0]
      : FallbackPlanetClass;
  }

  private static void Species(Writer w, string block, SpeciesDesign species, string name, DesignRules rules)
  {
    var look = LookOf(species.Archetype);
    w.Open(block);
    w.Line($"class=\"{look.Class}\"");
    w.Line($"portrait=\"{look.Portrait}\"");
    Literal(w, "species_name", name);
    Literal(w, "species_plural", name);
    Literal(w, "species_adjective", name);
    w.Line($"name_list=\"{look.NameList}\"");
    w.Line("gender=not_set");
    w.Line($"trait=\"{look.ArchetypeTrait}\"");
    foreach (var trait in species.Traits.Where(t => t != look.ArchetypeTrait && !(rules.Catalog.Traits.TryGetValue(t, out var def) && def.IsPreference)))
    {
      w.Line($"trait=\"{trait}\"");
    }

    w.Close();
  }

  private static void Flag(Writer w)
  {
    w.Open("empire_flag");
    w.Open("icon");
    w.Line("category=\"pointy\"");
    w.Line("file=\"flag_pointy_2.dds\"");
    w.Line("scenario=no");
    w.Close();
    w.Open("background");
    w.Line("category=\"backgrounds\"");
    w.Line("file=\"circle.dds\"");
    w.Line("scenario=no");
    w.Close();
    w.Open("colors");
    foreach (var color in new[] { "dark_blue", "light_blue", "black", "null", "null", "null" })
    {
      w.Line($"\"{color}\"");
    }

    w.Close();
    w.Close();
  }

  private static void Ruler(Writer w, Look look)
  {
    w.Open("ruler");
    w.Line("gender=female");
    w.Open("name");
    w.Open("full_names");
    w.Line("key=\"Founder\"");
    w.Line("literal=yes");
    w.Close();
    w.Line("use_full_regnal_name=yes");
    w.Close();
    w.Line($"portrait=\"{look.RulerPortrait}\"");
    w.Line("texture=0");
    w.Line("evolution_mask=0");
    w.Line("attachment=0");
    w.Line("clothes=0");
    w.Line("leader_class=\"official\"");
    w.Close();
  }

  private static void Literal(Writer w, string block, string text)
  {
    w.Open(block);
    w.Line($"key=\"{text}\"");
    w.Line("literal=yes");
    w.Close();
  }

  private static Look LookOf(string archetype) => Looks.GetValueOrDefault(archetype) ?? Looks["BIOLOGICAL"];

  /// <summary>A name safe inside the file's quotes: no quotes, backslashes or line breaks.</summary>
  public static string Clean(string text) =>
    new string(text.Where(c => c is not ('"' or '\\') && !char.IsControl(c)).ToArray()).Trim();

  // ---------------------------------------------------------------- The file

  /// <summary>The names of the entries in the file, in order.</summary>
  public static IReadOnlyList<string> Names(string text) => Entries(text).Select(e => e.Name).ToList();

  /// <summary>
  /// The file with <paramref name="entry"/> in it: in place of the entry with the same name if there is one,
  /// otherwise added at the end. Every other entry is kept exactly as it was.
  /// </summary>
  public static (string Text, bool Replaced) Merge(string? existing, string name, string entry)
  {
    existing ??= string.Empty;
    name = Clean(name);
    entry = entry.EndsWith("\r\n", StringComparison.Ordinal) ? entry : entry + "\r\n";
    var match = Entries(existing).FirstOrDefault(e => e.Name == name);
    if (match is not null)
    {
      var end = match.End;
      while (end < existing.Length && existing[end] is '\r' or '\n')
      {
        end++;
      }

      return (existing[..match.Start] + entry + existing[end..], true);
    }

    var head = existing.Length == 0 || existing.EndsWith('\n') ? existing : existing + "\r\n";
    return (head + entry, false);
  }

  private sealed record Span(string Name, int Start, int End);

  /// <summary>The top-level "Name"={ ... } entries, by brace depth (braces inside quotes don't count).</summary>
  private static List<Span> Entries(string text)
  {
    var entries = new List<Span>();
    var i = 0;
    while (i < text.Length)
    {
      while (i < text.Length && char.IsWhiteSpace(text[i]))
      {
        i++;
      }

      if (i >= text.Length || text[i] != '"')
      {
        break; // not the shape the game writes: stop rather than guess
      }

      var start = i;
      var close = text.IndexOf('"', i + 1);
      if (close < 0)
      {
        break;
      }

      var name = text[(i + 1)..close];
      i = text.IndexOf('{', close);
      if (i < 0)
      {
        break;
      }

      var depth = 0;
      var quoted = false;
      for (; i < text.Length; i++)
      {
        var c = text[i];
        if (c == '"')
        {
          quoted = !quoted;
        }
        else if (!quoted && c == '{')
        {
          depth++;
        }
        else if (!quoted && c == '}' && --depth == 0)
        {
          i++;
          break;
        }
      }

      if (depth != 0)
      {
        break;
      }

      entries.Add(new Span(name, start, i));
    }

    return entries;
  }

  /// <summary>Tab-indented, CRLF lines, with "key=" + "{" + "}" blocks as the game writes them.</summary>
  private sealed class Writer
  {
    private readonly StringBuilder _text = new();
    private int _depth;

    public void Line(string line) => _text.Append('\t', _depth).Append(line).Append("\r\n");

    public void Open(string key)
    {
      Line(key + "=");
      Line("{");
      _depth++;
    }

    public void Close()
    {
      _depth--;
      Line("}");
    }

    public override string ToString() => _text.ToString();
  }
}
