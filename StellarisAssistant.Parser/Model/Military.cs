namespace StellarisAssistant.Parser.Model;

/// <summary>One of the player's fleets (military, civilian or army transports; starbases are listed separately).</summary>
public sealed record Fleet(
  string Id,
  string Name,
  string ShipClass,
  double MilitaryPower,
  IReadOnlyList<string> ShipIds,
  string Location,
  string Commander)
{
  public bool IsMilitary => ShipClass is "" or "shipclass_military";
}

/// <summary>A ship's design, size, health and fittings.</summary>
public sealed record Ship(
  string Id,
  string Name,
  string Design,
  string Size,
  double Hull,
  double MaxHull,
  double Shield,
  double MaxShield,
  double Armor,
  double MaxArmor,
  IReadOnlyList<string> Weapons,
  IReadOnlyList<string> Utilities);

/// <summary>An upgraded starbase or outpost the player owns.</summary>
public sealed record Starbase(
  string Id,
  string System,
  string Level,
  string LevelKey,
  IReadOnlyList<string> Modules,
  IReadOnlyList<string> Buildings,
  double MilitaryPower)
{
  public bool IsOutpost => LevelKey == "starbase_level_outpost";
}
