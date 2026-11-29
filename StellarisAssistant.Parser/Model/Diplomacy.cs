namespace StellarisAssistant.Parser.Model;

/// <summary>
/// An empire or actor the player has finished first contact with. <see cref="Opinion"/> and
/// <see cref="Trust"/> are theirs towards us (what the game shows); <see cref="OurOpinion"/> is ours of them.
/// <see cref="Intel"/> is our intel on them (0 to 100). The powers are the save's true values: what the
/// player may see of them depends on <see cref="Intel"/>, so readers go through the rules project's intel filter.
/// </summary>
public sealed record Neighbor(
  string Id,
  string Name,
  string Type,
  IReadOnlyList<string> Ethics,
  string Authority,
  double Opinion,
  double Trust,
  double OurOpinion,
  double Threat,
  double MilitaryPower,
  double EconomyPower,
  double TechPower,
  bool HasEmbassy,
  IReadOnlyList<string> Agreements,
  double Intel = 0)
{
  /// <summary>A regular empire, as opposed to fallen empires, marauders, caravaneers and other actors.</summary>
  public bool IsRegularEmpire => Type == "default";

  public bool IsSpaceFauna => Diplomacy.IsSpaceFauna(Type);
}

/// <summary>A first contact in progress or finished. The empire stays "Unknown empire" until it completes.</summary>
public sealed record FirstContact(string Country, string Stage, string Status, long Clues, double DaysLeft, string Leader);

/// <summary>An active trade deal: what we give and get each month.</summary>
public sealed record TradeDeal(
  string With,
  IReadOnlyDictionary<string, double> Give,
  IReadOnlyDictionary<string, double> Get,
  string Start,
  long Years);

public static class Diplomacy
{
  private static readonly string[] FaunaHints =
  [
    "amoeba", "tiyanki", "voidworm", "cutholoid", "drone", "crystal", "cloud", "space_critter", "fauna", "leviathan",
    "dragon", "guardian", "horror", "spectral", "dimensional", "jellyfish", "whale", "dreadnought", "stellarite",
    "sphere", "hive_asteroid", "infinity_machine", "scavenger_bot", "automated_dreadnought", "space_monster",
    "creature", "worm",
  ];

  /// <summary>Country types that are space creatures rather than empires or civilian actors.</summary>
  public static bool IsSpaceFauna(string countryType) =>
    FaunaHints.Any(hint => countryType.Contains(hint, StringComparison.Ordinal));

  /// <summary>The game's power comparison label for their rating against ours.</summary>
  public static string CompareStrength(double ours, double theirs)
  {
    if (ours <= 0)
    {
      return theirs <= 0 ? "Equivalent" : "Overwhelming";
    }

    return (theirs / ours) switch
    {
      >= 3 => "Overwhelming",
      >= 1.5 => "Superior",
      > 0.67 => "Equivalent",
      > 0.33 => "Inferior",
      _ => "Pathetic",
    };
  }
}
