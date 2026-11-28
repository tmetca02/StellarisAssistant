using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.GameData;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Model;

/// <summary>
/// A save read from the player's point of view, with the game's text for names and (optionally) facts
/// from the game's definition files. The extraction
/// methods (<see cref="GetEmpire"/>, <see cref="GetBudget"/>...) turn raw save nodes into typed models,
/// following the 4.5+ indirections (country -> colony -> planet, pop groups, pop jobs, districts -> zones -> buildings).
/// </summary>
public sealed partial class SaveContext(SaveGame save, LocalisationTable localisation, GameFiles? gameFiles = null)
{
  private string[]? _gestaltSuffixes;
  private bool _gestaltKnown;

  public SaveGame Save { get; } = save ?? throw new ArgumentNullException(nameof(save));
  public LocalisationTable Localisation { get; } = localisation ?? throw new ArgumentNullException(nameof(localisation));
  public GameFiles GameFiles { get; } = gameFiles ?? GameFiles.Empty;

  /// <summary>The player's country block, or null if the save has none.</summary>
  public ClausewitzNode? PlayerCountry => Save.Country(Save.PlayerCountryId);

  public bool IsMachine => AuthorityKey.Contains("machine", StringComparison.Ordinal);
  public bool IsHive => AuthorityKey.Contains("hive", StringComparison.Ordinal);

  private string AuthorityKey => PlayerCountry?.Get("government")?.Str("authority") ?? string.Empty;

  /// <summary>
  /// Translates a key the way the player sees it. Gestalt empires have their own names under suffixed keys
  /// (tech_planetary_unification_machine_intelligence = "Uniform Data Standards"), tried before the plain key.
  /// </summary>
  public string Translate(string key)
  {
    if (string.IsNullOrEmpty(key))
    {
      return string.Empty;
    }

    var suffixes = GestaltSuffixes();
    if (suffixes.Length == 0)
    {
      return Localisation.Translate(key);
    }

    var keys = new string[suffixes.Length + 1];
    for (var i = 0; i < suffixes.Length; i++)
    {
      keys[i] = key + suffixes[i];
    }

    keys[^1] = key;
    return Localisation.First(keys);
  }

  /// <summary>The gestalt-aware <see cref="LocalisationTable.First"/>: each key's machine or hive variant is tried just before it.</summary>
  public string First(params ReadOnlySpan<string> keys)
  {
    var suffixes = GestaltSuffixes();
    if (suffixes.Length == 0 || keys.IsEmpty)
    {
      return Localisation.First(keys);
    }

    var all = new List<string>(keys.Length * (suffixes.Length + 1));
    foreach (var key in keys)
    {
      foreach (var suffix in suffixes)
      {
        all.Add(key + suffix);
      }

      all.Add(key);
    }

    return Localisation.First(all.ToArray());
  }

  /// <summary>Renders a name block from the save (empires, planets, leaders, fleets).</summary>
  public string RenderName(ClausewitzNode? name) => Localisation.RenderName(name);

  /// <summary>Localisation suffixes for the player's authority, most specific first; empty if not a gestalt.</summary>
  private string[] GestaltSuffixes()
  {
    if (!_gestaltKnown)
    {
      _gestaltSuffixes = IsMachine ? ["_machine_intelligence", "_machine", "_gestalt"]
        : IsHive ? ["_hive_mind", "_hive", "_gestalt"]
        : [];
      _gestaltKnown = true;
    }

    return _gestaltSuffixes!;
  }
}
