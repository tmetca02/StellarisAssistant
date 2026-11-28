using StellarisAssistant.Parser.Clausewitz;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  internal const string UnsectoredName = "Unsectored";

  private Dictionary<string, string>? _sectorOfSystem;

  /// <summary>
  /// The player's sectors with their colonies: the core sector first, sectors without colonies left out,
  /// and frontier colonies last under "Unsectored".
  /// </summary>
  public IReadOnlyList<Sector> GetSectors()
  {
    var owned = SectorNodes()
      .Where(s => s.Str("owner") == Save.PlayerCountryId)
      .OrderByDescending(s => s.Str("type") == "core_sector")
      .ToList();

    var groups = owned.Select(s => (Node: s, Colonies: new List<string>())).ToList();
    var groupOfSystem = new Dictionary<string, int>(StringComparer.Ordinal);
    for (var i = 0; i < groups.Count; i++)
    {
      foreach (var system in groups[i].Node.Get("systems")?.Values() ?? [])
      {
        groupOfSystem[system] = i;
      }
    }

    var unsectored = new List<string>();
    foreach (var colonyId in PlayerCountry?.Get("owned_planets")?.Values() ?? [])
    {
      if (groupOfSystem.TryGetValue(SystemOfColony(colonyId), out var group))
      {
        groups[group].Colonies.Add(colonyId);
      }
      else
      {
        unsectored.Add(colonyId);
      }
    }

    var sectors = groups
      .Where(g => g.Colonies.Count > 0)
      .Select(g => new Sector(SectorName(g.Node), SectorGovernorName(g.Node), g.Node.Str("type") == "core_sector", g.Colonies))
      .ToList();

    if (unsectored.Count > 0)
    {
      sectors.Add(new Sector(UnsectoredName, string.Empty, false, unsectored));
    }

    return sectors;
  }

  /// <summary>The sector a colony belongs to, or "Unsectored" for frontier colonies.</summary>
  public string SectorOfColony(string colonyId)
  {
    if (_sectorOfSystem is null)
    {
      var map = new Dictionary<string, string>(StringComparer.Ordinal);
      foreach (var sector in SectorNodes().Where(s => s.Str("owner") == Save.PlayerCountryId))
      {
        var name = SectorName(sector);
        foreach (var system in sector.Get("systems")?.Values() ?? [])
        {
          map[system] = name;
        }
      }

      _sectorOfSystem = map;
    }

    return _sectorOfSystem.GetValueOrDefault(SystemOfColony(colonyId), UnsectoredName);
  }

  /// <summary>The sector blocks. 4.5+ saves keep them directly under <c>sectors</c>; older ones nest a second block.</summary>
  private IEnumerable<ClausewitzNode> SectorNodes()
  {
    var root = Save.Section("sectors");
    if (root?.Get("sectors") is { IsBlock: true } inner)
    {
      root = inner;
    }

    return (root?.Children ?? []).Where(s => s.IsBlock && s.Has("systems"));
  }

  /// <summary>The in-game label: "&lt;capital system&gt; Sector".</summary>
  private string SectorName(ClausewitzNode sector)
  {
    var capital = sector.Str("local_capital");
    if (capital.Length > 0)
    {
      var system = SystemOfColony(capital);
      if (system.Length > 0)
      {
        return $"{SystemName(system)} Sector";
      }
    }

    var name = RenderName(sector.Get("name"));
    if (name.Length == 0)
    {
      name = "Unnamed";
    }

    return name.Contains("sector", StringComparison.OrdinalIgnoreCase) ? name : $"{name} Sector";
  }

  /// <summary>The sector's governor, or the local capital's governor when the sector has none of its own.</summary>
  private string SectorGovernorId(ClausewitzNode sector)
  {
    var governor = sector.Str("governor");
    return IsId(governor) ? governor : Save.Colony(sector.Str("local_capital"))?.Str("governor") ?? string.Empty;
  }

  private string SectorGovernorName(ClausewitzNode sector) =>
    Save.Leader(SectorGovernorId(sector)) is { } leader ? RenderName(leader.Get("name")) : string.Empty;

  private string SystemOfColony(string colonyId) =>
    ColonyPlanet(colonyId).Planet?.Path("coordinate")?.Str("origin") ?? string.Empty;
}
