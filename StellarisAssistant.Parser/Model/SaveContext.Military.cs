using StellarisAssistant.Parser.Clausewitz;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  /// <summary>
  /// The player's fleets, with commanders and where they are. Starbases and stations (mining, research)
  /// are one-ship fleets in the save; they're left out (starbases are in <see cref="GetStarbases"/>).
  /// </summary>
  public IReadOnlyList<Fleet> GetFleets()
  {
    var commanders = FleetCommanders();
    var fleets = new List<Fleet>();

    foreach (var id in OwnedFleetIds())
    {
      var fleet = Save.Fleet(id);
      if (fleet is null || IsStationClass(fleet.Str("ship_class")))
      {
        continue;
      }

      fleets.Add(new Fleet(
        id,
        RenderName(fleet.Get("name")),
        fleet.Str("ship_class"),
        fleet.Float("military_power"),
        fleet.Get("ships")?.Values() ?? [],
        FleetLocation(fleet),
        commanders.GetValueOrDefault(id, string.Empty)));
    }

    return fleets;
  }

  /// <summary>One ship's design, size, health and fittings, or null.</summary>
  public Ship? GetShip(string id)
  {
    var ship = Save.Ship(id);
    if (ship is null)
    {
      return null;
    }

    var design = Save.ShipDesign(ship.Path("ship_design_implementation")?.Str("design") ?? string.Empty);
    var weapons = new List<string>();
    var utilities = new List<string>();
    var size = string.Empty;

    // The first growth stage holds the design's sections and components.
    if (design?.Get("growth_stages")?.Blocks() is [var stage, ..])
    {
      var shipSize = stage.Str("ship_size");
      size = Localisation.First("shipsize_" + shipSize, shipSize);

      foreach (var section in stage.All("section"))
      {
        foreach (var component in section.All("component"))
        {
          var template = component.Str("template");
          (IsWeaponSlot(component.Str("slot")) ? weapons : utilities).Add(Localisation.First(template, template));
        }
      }

      utilities.AddRange(stage.Strs("required_component").Select(r => Localisation.First(r, r)));
    }

    return new Ship(
      id,
      RenderName(ship.Get("name")),
      design is null ? string.Empty : RenderName(design.Get("name")),
      size,
      ship.Float("hitpoints"),
      ship.Float("max_hitpoints"),
      ship.Float("shield_hitpoints"),
      ship.Float("max_shield_hitpoints"),
      ship.Float("armor_hitpoints"),
      ship.Float("max_armor_hitpoints"),
      weapons,
      utilities);
  }

  /// <summary>The player's starbases and outposts, strongest first.</summary>
  public IReadOnlyList<Starbase> GetStarbases()
  {
    var ownFleets = OwnedFleetIds().ToHashSet(StringComparer.Ordinal);

    var systemOfStarbase = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var system in Save.Section("galactic_object")?.Children ?? [])
    {
      foreach (var starbaseId in system.Get("starbases")?.Values() ?? [])
      {
        systemOfStarbase[starbaseId] = system.Key;
      }
    }

    var starbases = new List<Starbase>();
    foreach (var starbase in Save.Section("starbase_mgr")?.Get("starbases")?.Children ?? [])
    {
      if (!starbase.IsBlock)
      {
        continue;
      }

      var station = Save.Ship(starbase.Str("station"));
      var fleetId = station?.Str("fleet") ?? string.Empty;
      if (!ownFleets.Contains(fleetId))
      {
        continue;
      }

      var level = starbase.Str("level");
      starbases.Add(new Starbase(
        starbase.Key,
        SystemName(systemOfStarbase.GetValueOrDefault(starbase.Key, string.Empty)),
        Translate(level),
        level,
        (starbase.Get("modules")?.Children ?? []).Select(m => Localisation.First("sm_" + m.Value, m.Value)).ToList(),
        (starbase.Get("buildings")?.Children ?? []).Select(b => Localisation.First("sm_" + b.Value, "sb_" + b.Value, b.Value)).ToList(),
        Save.Fleet(fleetId)?.Float("military_power") ?? 0));
    }

    return starbases.OrderByDescending(s => s.MilitaryPower).ToList();
  }

  public string FleetName(string fleetId) =>
    Save.Fleet(fleetId) is { } fleet ? RenderName(fleet.Get("name")) : $"fleet {fleetId}";

  /// <summary>The system a fleet is in, or "in transit to X" between systems.</summary>
  public string FleetLocation(ClausewitzNode fleet)
  {
    var movement = fleet.Get("movement_manager");
    var origin = movement?.Path("coordinate")?.Str("origin") ?? string.Empty;
    if (IsId(origin))
    {
      return SystemName(origin);
    }

    var target = movement?.Path("target_coordinate")?.Str("origin") ?? string.Empty;
    if (!IsId(target))
    {
      target = movement?.Path("target", "coordinate")?.Str("origin") ?? string.Empty;
    }

    return IsId(target) ? $"in transit to {SystemName(target)}" : "in transit";
  }

  /// <summary>Fleet id -> commander name, for commanders leading a fleet.</summary>
  private Dictionary<string, string> FleetCommanders()
  {
    var commanders = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var id in PlayerCountry?.Get("owned_leaders")?.Values() ?? [])
    {
      var leader = Save.Leader(id);
      if (leader?.Str("class") != "commander" || leader.Get("location") is not { } location)
      {
        continue;
      }

      var fleetId = LeaderFleet(location);
      if (fleetId.Length > 0)
      {
        commanders[fleetId] = RenderName(leader.Get("name"));
      }
    }

    return commanders;
  }

  /// <summary>The fleet a leader's location points at (a ship, a fleet, or an army aboard a transport), or "".</summary>
  private string LeaderFleet(ClausewitzNode location)
  {
    var id = location.Str("id");
    return location.Str("type") switch
    {
      "fleet" => id,
      "ship" => Save.Ship(id)?.Str("fleet") ?? string.Empty,
      "army" => Save.Ship(Save.Section("army")?.Get(id)?.Str("ship") ?? string.Empty)?.Str("fleet") ?? string.Empty,
      _ => string.Empty,
    };
  }

  private static bool IsStationClass(string shipClass) =>
    shipClass == "shipclass_starbase" || shipClass.EndsWith("_station", StringComparison.Ordinal);

  private static bool IsWeaponSlot(string slot) =>
    slot.Contains("GUN", StringComparison.Ordinal) || slot.Contains("TORPEDO", StringComparison.Ordinal)
    || slot.Contains("MISSILE", StringComparison.Ordinal) || slot.Contains("STRIKE", StringComparison.Ordinal)
    || slot.Contains("PD", StringComparison.Ordinal);

  /// <summary>A real id: present and not the game's "none" value.</summary>
  private static bool IsId(string? id) => !string.IsNullOrEmpty(id) && id != ClausewitzNode.NoneId;
}
