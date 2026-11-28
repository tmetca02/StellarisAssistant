using System.Globalization;
using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  private static readonly Dictionary<string, string> CivilianClasses = new(StringComparer.Ordinal)
  {
    ["shipclass_science_ship"] = "Science",
    ["shipclass_constructor"] = "Construction",
    ["shipclass_colonizer"] = "Colony",
  };

  /// <summary>Science, construction and colony ships with their current and queued orders.</summary>
  public IReadOnlyList<CivilianShip> GetCivilianShips()
  {
    var leaders = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var id in PlayerCountry?.Get("owned_leaders")?.Values() ?? [])
    {
      if (Save.Leader(id) is { } leader && leader.Get("location") is { } location && LeaderFleet(location) is { Length: > 0 } fleetId)
      {
        leaders[fleetId] = RenderName(leader.Get("name"));
      }
    }

    var ships = new List<CivilianShip>();
    foreach (var fleetId in OwnedFleetIds())
    {
      if (Save.Fleet(fleetId) is not { } fleet || !CivilianClasses.TryGetValue(fleet.Str("ship_class"), out var shipClass))
      {
        continue;
      }

      var current = fleet.Get("current_order")?.Children.FirstOrDefault(c => c.IsBlock);
      var queue = (fleet.Get("order")?.Children ?? []).Where(c => c.IsBlock).ToList();

      ships.Add(new CivilianShip(
        fleetId,
        RenderName(fleet.Get("name")),
        shipClass,
        leaders.GetValueOrDefault(fleetId, string.Empty),
        FleetLocation(fleet),
        current is null ? string.Empty : DescribeOrder(current),
        current?.Key ?? string.Empty,
        queue.Count,
        queue.Count > 0 ? DescribeOrder(queue[0]) : string.Empty));
    }

    return ships;
  }

  /// <summary>The system a planet is in, or "".</summary>
  internal string SystemOfPlanet(string planetId) =>
    Save.Planet(planetId)?.Path("coordinate")?.Str("origin") is { } origin && IsId(origin) ? origin : string.Empty;

  /// <summary>
  /// Renders an order, e.g. <c>survey_planet_order{ deposit_holder={ id } }</c> → "Survey Xxx II (Xxx)".
  /// Unknown orders fall back to a readable key plus the planet or system they point at.
  /// </summary>
  private string DescribeOrder(ClausewitzNode order)
  {
    var verb = order.Key.EndsWith("_order", StringComparison.Ordinal) ? order.Key[..^"_order".Length] : order.Key;
    var sitePlanet = string.Empty;

    switch (verb)
    {
      case "survey_planet":
        verb = "Survey";
        break;
      case "orbit_planet":
        verb = "Orbit";
        break;
      case "move_to_system_point" or "move":
        verb = "Move to";
        break;
      case "research_anomaly" or "anomaly_research":
        verb = "Research anomaly at";
        break;
      case "excavate" or "archaeology" or "excavate_site":
        verb = "Excavate";
        break;
      case "excavate_archaeological_site_fleet":
        verb = "Excavate";
        if (Save.Section("archaeological_sites")?.Path("sites", order.Str("archaeological_site")) is { } site)
        {
          verb = $"Excavate {SiteName(site.Str("type"))} at";
          sitePlanet = site.Get("location")?.Str("id") ?? string.Empty;
        }

        break;
      case "build_starbase" or "build_outpost" or "construct_outpost":
        verb = "Build outpost at";
        break;
      case "build_orbital_station":
        var stationClass = order.Str("class");
        verb = stationClass switch
        {
          "shipclass_mining_station" => "Build mining station at",
          "shipclass_research_station" => "Build research station at",
          "shipclass_starbase" => "Build outpost at",
          "shipclass_observation_station" => "Build observation post at",
          _ => $"Build {LocalisationTable.Pretty(stationClass.Replace("shipclass_", string.Empty, StringComparison.Ordinal)).ToLowerInvariant()} at",
        };
        break;
      default:
        verb = LocalisationTable.Pretty(verb);
        break;
    }

    var (planet, system) = OrderTarget(order);
    if (sitePlanet.Length > 0)
    {
      planet = sitePlanet;
    }

    var where = string.Empty;
    if (planet.Length > 0)
    {
      where = PlanetName(planet);
      if (SystemOfPlanet(planet) is { Length: > 0 } planetSystem)
      {
        where += $" ({SystemName(planetSystem)})";
      }
    }
    else if (system.Length > 0)
    {
      where = SystemName(system);
    }

    var text = $"{verb} {where}".Trim();
    if (order.Float("progress") is var progress and > 0)
    {
      text += $" — progress {progress.ToString("0.#", CultureInfo.InvariantCulture)}";
    }

    if (order.Str("can_reach") == "no")
    {
      text += " [can't reach]";
    }

    return text;
  }

  /// <summary>The planet (failing that, the system) an order aims at, searching nested sub-orders.</summary>
  private static (string Planet, string System) OrderTarget(ClausewitzNode order)
  {
    var planet = string.Empty;
    var system = string.Empty;

    void Walk(ClausewitzNode node)
    {
      if (planet.Length > 0)
      {
        return;
      }

      foreach (var key in (ReadOnlySpan<string>)["planet", "target_planet"])
      {
        if (planet.Length == 0 && node.Str(key) is var value && IsId(value))
        {
          planet = value;
        }
      }

      if (planet.Length == 0 && node.Get("deposit_holder")?.Str("id") is { } holder && IsId(holder))
      {
        planet = holder;
      }

      if (planet.Length == 0 && node.Get("orbitable")?.Str("planet") is { } orbitable && IsId(orbitable))
      {
        planet = orbitable;
      }

      if (system.Length == 0 && node.Get("coordinate")?.Str("origin") is { } origin && IsId(origin))
      {
        system = origin;
      }

      if (system.Length == 0 && node.Str("system") is var direct && IsId(direct))
      {
        system = direct;
      }

      foreach (var child in node.Children)
      {
        if (child.IsBlock)
        {
          Walk(child);
        }
      }
    }

    Walk(order);
    return (planet, system);
  }

  private string SiteName(string type)
  {
    var name = Translate(type);
    return string.IsNullOrWhiteSpace(name) || name == type
      ? LocalisationTable.Pretty(type.StartsWith("site_", StringComparison.Ordinal) ? type[5..] : type)
      : name;
  }
}
