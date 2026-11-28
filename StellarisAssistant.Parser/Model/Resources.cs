using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Parser.Model;

/// <summary>Resource keys as the save writes them, grouped the way the game shows them.</summary>
public static class Resources
{
  public static IReadOnlyList<string> Basic { get; } =
    ["energy", "minerals", "food", "consumer_goods", "alloys", "trade", "unity", "influence"];

  public static IReadOnlyList<string> Strategic { get; } =
    ["volatile_motes", "exotic_gases", "rare_crystals", "sr_living_metal", "sr_zro", "sr_dark_matter", "nanites", "minor_artifacts", "astral_threads", "biomass"];

  public static IReadOnlyList<string> Research { get; } =
    ["physics_research", "society_research", "engineering_research"];

  /// <summary>The name the game shows for a resource key.</summary>
  public static string DisplayName(string resource) => resource switch
  {
    "energy" => "Energy",
    "minerals" => "Minerals",
    "food" => "Food",
    "consumer_goods" => "Consumer goods",
    "alloys" => "Alloys",
    "trade" => "Trade",
    "unity" => "Unity",
    "influence" => "Influence",
    "volatile_motes" => "Volatile Motes",
    "exotic_gases" => "Exotic Gas",
    "rare_crystals" => "Rare Crystals",
    "sr_living_metal" => "Living Metal",
    "sr_zro" => "Zro",
    "sr_dark_matter" => "Dark Matter",
    "nanites" => "Nanites",
    "minor_artifacts" => "Minor Artifacts",
    "astral_threads" => "Astral Threads",
    "physics_research" => "Physics",
    "society_research" => "Society",
    "engineering_research" => "Engineering",
    _ => LocalisationTable.Pretty(resource),
  };
}
