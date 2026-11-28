using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  private static readonly Dictionary<string, int> LeaderClassOrder =
    new(StringComparer.Ordinal) { ["official"] = 1, ["envoy"] = 2, ["commander"] = 3, ["scientist"] = 4 };

  /// <summary>The player's leaders (advocates of an ideology show as "Advocate of X"): ruler first, then the council, then by class.</summary>
  public IReadOnlyList<Leader> GetLeaders()
  {
    var country = PlayerCountry;
    if (country is null)
    {
      return [];
    }

    var council = CouncilSeats();
    var governors = GovernorAssignments(country);
    var tasks = TaskAssignments(country);
    var ruler = country.Str("ruler");
    GameDate.TryParse(Save.Date, out var today);

    var leaders = new List<Leader>();
    foreach (var id in country.Get("owned_leaders")?.Values() ?? [])
    {
      var leader = Save.Leader(id);
      if (leader is null)
      {
        continue;
      }

      var traitKeys = leader.Strs("traits");
      var councilSeat = council.TryGetValue(id, out var seat) ? Translate(seat) : string.Empty;
      var isRuler = id == ruler;

      var assignment = governors.GetValueOrDefault(id)
        ?? tasks.GetValueOrDefault(id)
        ?? DescribeLocation(leader.Get("location"))
        ?? string.Empty;

      if (assignment.Length == 0 && councilSeat.Length == 0 && !isRuler)
      {
        assignment = "Unassigned";
      }

      leaders.Add(new Leader(
        id,
        RenderName(leader.Get("name")),
        leader.Str("class"),
        leader.Int("level"),
        LeaderAge(leader, today),
        traitKeys.Select(Translate).ToList(),
        traitKeys,
        assignment,
        councilSeat,
        isRuler));
    }

    return leaders
      .OrderByDescending(l => l.IsRuler)
      .ThenByDescending(l => l.Council.Length > 0)
      .ThenBy(l => LeaderClassOrder.GetValueOrDefault(l.Class))
      .ToList();
  }

  /// <summary>
  /// The save keeps a leader's age as of its <c>date</c> field and doesn't update it, so add the years
  /// since then (recent leaders have age 0 and their birth date there).
  /// </summary>
  private static long LeaderAge(ClausewitzNode leader, GameDate today)
  {
    var age = leader.Int("age");
    return GameDate.TryParse(leader.Str("date"), out var since) && today != default
      ? age + since.YearsUntil(today)
      : age;
  }

  /// <summary>Leader id -> council position type, for the player's council.</summary>
  private Dictionary<string, string> CouncilSeats()
  {
    var seats = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var position in Save.Section("council_positions")?.Get("council_positions")?.Children ?? [])
    {
      var leader = position.Str("leader");
      if (position.Str("country") == Save.PlayerCountryId && IsId(leader))
      {
        seats[leader] = position.Str("type");
      }
    }

    return seats;
  }

  /// <summary>Leader id -> "Governor of X", for planet and sector governors.</summary>
  private Dictionary<string, string> GovernorAssignments(ClausewitzNode country)
  {
    var governors = new Dictionary<string, string>(StringComparer.Ordinal);

    foreach (var colonyId in country.Get("owned_planets")?.Values() ?? [])
    {
      var governor = Save.Colony(colonyId)?.Str("governor");
      if (IsId(governor))
      {
        governors[governor!] = $"Governor of {PlanetName(ColonyPlanet(colonyId).PlanetId)}";
      }
    }

    foreach (var sector in SectorNodes().Where(s => s.Str("owner") == Save.PlayerCountryId))
    {
      var governor = SectorGovernorId(sector);
      if (IsId(governor))
      {
        governors[governor] = $"Governor of {SectorName(sector)}";
      }
    }

    return governors;
  }

  /// <summary>Leader id -> task: first contacts, spy networks and envoy relations.</summary>
  private Dictionary<string, string> TaskAssignments(ClausewitzNode country)
  {
    var tasks = new Dictionary<string, string>(StringComparer.Ordinal);

    foreach (var contact in Save.Section("first_contacts")?.Get("contacts")?.Children ?? [])
    {
      if (contact.Str("owner") == Save.PlayerCountryId && contact.Str("status") == "in_progress")
      {
        // The other empire's name stays hidden until contact completes.
        tasks[contact.Str("leader")] = "First contact in progress";
      }
    }

    foreach (var network in Save.Section("spy_networks")?.Children ?? [])
    {
      var leader = network.Str("leader");
      if (network.Str("owner") == Save.PlayerCountryId && IsId(leader))
      {
        tasks[leader] = $"Spymaster in {CountryName(network.Str("target"))}";
      }
    }

    foreach (var relation in country.Get("relations_manager")?.All("relation") ?? [])
    {
      var envoy = relation.Str("envoy");
      if (IsId(envoy))
      {
        tasks[envoy] = $"Envoy to {CountryName(relation.Str("country"))}";
      }
    }

    // Willpower: an ideology's advocate, unless the leader already has another task.
    foreach (var (leaderId, ideology) in AdvocateOf())
    {
      tasks.TryAdd(leaderId, $"Advocate of {ideology}");
    }

    return tasks;
  }

  /// <summary>An assignment read from the leader's location block, or null if there's none.</summary>
  private string? DescribeLocation(ClausewitzNode? location)
  {
    if (location is null)
    {
      return null;
    }

    var type = location.Str("type");
    var assignment = location.Str("assignment");
    var id = location.Str("id");

    if (type is "ship" or "fleet" or "army")
    {
      var fleetId = LeaderFleet(location);
      if (fleetId.Length > 0)
      {
        var what = Save.Fleet(fleetId)?.Str("ship_class") switch
        {
          "shipclass_science_ship" => "Science ship",
          "shipclass_constructor" => "Construction ship",
          "shipclass_transport" or "shipclass_army" => "Army fleet",
          _ => "Fleet",
        };
        return $"{what}: {FleetName(fleetId)}";
      }

      if (type == "army" && Save.Section("army")?.Get(id) is { } army)
      {
        var planet = army.Str("planet");
        return IsId(planet) ? $"Army on {PlanetName(planet)}" : $"Army: {RenderName(army.Get("name"))}";
      }
    }

    if (type == "federation")
    {
      var federation = FederationName(id);
      return federation.Length > 0 ? $"Federation official: {federation}" : "Federation official";
    }

    if (type == "galactic_community" || assignment == "galactic_community")
    {
      return "Galactic Community official";
    }

    var hasAssignment = assignment.Length > 0 && assignment != "none";

    // Envoy tasks: improve_relations, harm_relations...
    if (type == "empire" && hasAssignment)
    {
      var task = LocalisationTable.Pretty(assignment);
      return IsId(id) && id != Save.PlayerCountryId ? $"{task}: {CountryName(id)}" : task;
    }

    if (type == "planet" && hasAssignment)
    {
      return $"{LocalisationTable.Pretty(assignment)} on {PlanetName(id)}";
    }

    // Any assignment this reader doesn't know yet: show it rather than call the leader idle.
    return hasAssignment ? LocalisationTable.Pretty(assignment) : null;
  }
}
