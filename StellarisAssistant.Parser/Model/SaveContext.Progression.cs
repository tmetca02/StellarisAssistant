using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  private static readonly string[] RightKeys =
  [
    "citizenship", "living_standard", "military_service", "slavery", "purge", "population_control",
    "colonization_control", "migration_control",
  ];

  // ---------------------------------------------------------------- Research

  /// <summary>Research queues and options per area, completed technologies, stored and monthly research.</summary>
  public Research GetResearch()
  {
    var status = PlayerCountry?.Get("tech_status");
    var queues = new List<ResearchItem>();
    var options = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

    foreach (var area in Research.Areas)
    {
      foreach (var entry in status?.Get(area + "_queue")?.Blocks() ?? [])
      {
        var tech = entry.Str("technology");
        var projectId = entry.Str("special_project");
        var isProject = tech.Length == 0 && projectId.Length > 0;
        queues.Add(new ResearchItem(
          area,
          tech,
          isProject ? SpecialProjectName(projectId) : Translate(tech),
          entry.Float("progress"),
          entry.Str("date"),
          isProject));
      }

      options[area] = (status?.Path("alternatives", area)?.Values() ?? []).Select(Translate).ToList();
    }

    var completedKeys = status?.Strs("technology") ?? [];

    // stored_techpoints is a bare list in area order: physics, society, engineering.
    var storedValues = status?.Get("stored_techpoints")?.Values() ?? [];
    var stored = new Dictionary<string, double>(StringComparer.Ordinal);
    for (var i = 0; i < Research.Areas.Count && i < storedValues.Count; i++)
    {
      stored[Research.Areas[i]] = double.TryParse(storedValues[i], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var points) ? points : 0;
    }

    var net = GetBudget().Net;
    var monthly = Research.Areas.ToDictionary(a => a, a => net.GetValueOrDefault(a + "_research"), StringComparer.Ordinal);

    return new Research(queues, options, completedKeys.Select(Translate).ToList(), completedKeys, stored, monthly);
  }

  /// <summary>A technology's research area from the game files, or "other".</summary>
  public string TechArea(string techKey) => GameFiles.TechArea(techKey) ?? "other";

  // ---------------------------------------------------------------- Traditions

  /// <summary>Adopted tradition trees with their picks, and ascension perks.</summary>
  public Traditions GetTraditions()
  {
    var country = PlayerCountry;
    var trees = new List<(string Key, string Short, string Name, List<string> Picked, List<string> PickedKeys, bool Finished)>();

    foreach (var category in country?.Get("tradition_categories")?.Values() ?? [])
    {
      var shortName = category.StartsWith("tradition_", StringComparison.Ordinal) ? category["tradition_".Length..] : category;
      trees.Add((category, shortName, Translate($"tr_{shortName}_adopt"), new List<string>(), new List<string>(), false));
    }

    foreach (var tradition in country?.Get("traditions")?.Values() ?? [])
    {
      var rest = tradition.StartsWith("tr_", StringComparison.Ordinal) ? tradition[3..] : tradition;

      // The longest tree name that prefixes the tradition (tr_<tree>_<pick>).
      var index = -1;
      for (var i = 0; i < trees.Count; i++)
      {
        if (rest.StartsWith(trees[i].Short + "_", StringComparison.Ordinal) && (index < 0 || trees[i].Short.Length > trees[index].Short.Length))
        {
          index = i;
        }
      }

      if (index < 0 || tradition.EndsWith("_adopt", StringComparison.Ordinal))
      {
        continue;
      }

      if (tradition.EndsWith("_finish", StringComparison.Ordinal))
      {
        var tree = trees[index];
        tree.Finished = true;
        trees[index] = tree;
      }
      else
      {
        trees[index].Picked.Add(Translate(tradition));
        trees[index].PickedKeys.Add(tradition);
      }
    }

    var perkKeys = country?.Get("ascension_perks")?.Values() ?? [];
    return new Traditions(
      trees.Select(t => new TraditionTree(t.Key, t.Name, t.Picked, t.Finished, t.PickedKeys)).ToList(),
      perkKeys.Select(Translate).ToList(),
      perkKeys);
  }

  // ---------------------------------------------------------------- Species

  /// <summary>The player's species with traits and rights.</summary>
  public IReadOnlyList<SpeciesInfo> GetSpecies() =>
    (PlayerCountry?.Get("owned_species_refs")?.Values() ?? [])
      .Select(id => (Id: id, Node: Save.Species(id)))
      .Where(s => s.Node is not null)
      .Select(s =>
      {
        var speciesClass = s.Node!.Str("class");
        var traitKeys = s.Node.Get("traits")?.Strs("trait") ?? [];
        return new SpeciesInfo(
          s.Id,
          RenderName(s.Node.Get("name")),
          speciesClass is "MACHINE" or "ROBOT" ? LocalisationTable.Pretty(speciesClass.ToLowerInvariant()) : string.Empty,
          traitKeys.Select(Translate).ToList(),
          traitKeys,
          SpeciesRights(s.Id));
      })
      .ToList();

  /// <summary>
  /// The rights applied to a species: its own block in the rights module, or the "default" template used
  /// for newly met species. A species' own block is a keyed block such as "primary" (the founder species)
  /// or an entry in the "species_rights" list (everything else, and founder templates created later).
  /// </summary>
  public IReadOnlyDictionary<string, string> SpeciesRights(string speciesId)
  {
    var module = PlayerCountry?.Path("modules", "standard_species_rights_module");
    ClausewitzNode? own = null;

    foreach (var child in module?.Children ?? [])
    {
      if (!child.IsBlock || child.Key is "default" or "built_species")
      {
        continue;
      }

      own = child.Key == "species_rights"
        ? child.Blocks().FirstOrDefault(e => e.Str("species_index") == speciesId)
        : child.Str("species_index") == speciesId ? child : null;

      if (own is not null)
      {
        break;
      }
    }

    return ReadRights(own ?? module?.Get("default"));
  }

  /// <summary>The rights template applied to newly met species (not any species' own rights).</summary>
  public IReadOnlyDictionary<string, string> DefaultRights() =>
    ReadRights(PlayerCountry?.Path("modules", "standard_species_rights_module", "default"));

  private Dictionary<string, string> ReadRights(ClausewitzNode? block) =>
    RightKeys
      .Select(k => (Key: k, Value: block?.Str(k) ?? string.Empty))
      .Where(r => r.Value.Length > 0)
      .ToDictionary(r => r.Key, r => Translate(r.Value), StringComparer.Ordinal);

  // ---------------------------------------------------------------- Galaxy

  /// <summary>The galaxy settings chosen at game start.</summary>
  public GalaxySettings GetGalaxySettings()
  {
    var galaxy = Save.Section("galaxy");
    double Number(string key, double fallback) => galaxy?.Has(key) == true ? galaxy.Float(key) : fallback;

    return new GalaxySettings
    {
      Size = LocalisationTable.Pretty(galaxy?.Str("template") ?? string.Empty),
      Shape = LocalisationTable.Pretty(galaxy?.Str("shape") ?? string.Empty),
      Difficulty = LocalisationTable.Pretty(galaxy?.Str("difficulty") ?? string.Empty),
      Empires = galaxy?.Int("num_empires") ?? 0,
      FallenEmpires = galaxy?.Int("num_fallen_empires") ?? 0,
      MarauderEmpires = galaxy?.Int("num_marauder_empires") ?? 0,
      NomadEmpires = galaxy?.Int("num_nomad_empires") ?? 0,
      Habitability = Number("habitability", 1),
      Crises = Number("crises", 1),
      Technology = Number("technology", 1),
      GrowthScale = Number("growth_scale", 1),
      PlanetDeficitCosts = Number("logistics_planet_deficit_costs", 1),
      IsIronman = galaxy?.Str("ironman") == "yes",
      MidGameYear = 2200 + (galaxy?.Int("mid_game_start") ?? 0),
      EndGameYear = 2200 + (galaxy?.Int("end_game_start") ?? 0),
      VictoryYear = 2200 + (galaxy?.Int("victory_year") ?? 0),
    };
  }

  /// <summary>DLCs the save requires, from its meta entry.</summary>
  public IReadOnlyList<string> GetDlcs() => Save.Meta?.Get("required_dlcs")?.Values() ?? [];

  // ---------------------------------------------------------------- Projects and espionage

  /// <summary>Where a project is: its coordinate (type 2 is a planet) or its scope's planet or system.</summary>
  private string ProjectLocation(ClausewitzNode project)
  {
    var coordinate = project.Get("coordinate");
    var id = coordinate?.Str("id") ?? string.Empty;
    var planetId = coordinate?.Str("type") == "2" && IsId(id) ? id
      : project.Get("scope")?.Str("type") == "planet" ? project.Get("scope")!.Str("id")
      : string.Empty;
    if (planetId.Length > 0 && Save.Planet(planetId) is not null)
    {
      var where = PlanetName(planetId);
      return SystemOfPlanet(planetId) is { Length: > 0 } system ? $"{where} ({SystemName(system)})" : where;
    }

    return IsId(id) && Save.System(id) is not null ? SystemName(id) : string.Empty;
  }

  /// <summary>Special projects, event chains and the council agenda.</summary>
  public Projects GetProjects()
  {
    var country = PlayerCountry;
    var events = country?.Get("events");

    var projects = (events?.All("special_project") ?? [])
      .Select(project =>
      {
        var status = project.Str("status");
        if (status.Length == 0)
        {
          status = "available";
        }

        var key = project.Str("special_project");
        var name = key.Length > 0 ? Translate(key).Trim() : string.Empty;
        if (name.Length == 0 && project.Has("convert_to"))
        {
          name = SpeciesConversionName(project);
        }

        if (name.Length == 0)
        {
          name = $"Unnamed project #{project.Str("id")}";
        }

        var daysLeft = project.Int("days_left");
        return new SpecialProject(project.Str("id"), key, name, status, status == "in_progress" && daysLeft > 0 ? daysLeft : null, ProjectLocation(project));
      })
      .ToList();

    var chains = (events?.All("event_chain") ?? [])
      .Select(chain =>
      {
        var key = chain.Str("event_chain");
        var counters = (chain.Get("counter")?.Children ?? [])
          .Where(c => !c.IsBlock)
          .GroupBy(c => LocalisationTable.Pretty(c.Key))
          .ToDictionary(g => g.Key, g => g.First().Value);
        return new EventChain(key, Localisation.First(key + "_title", key), counters)
        {
          CounterKeys = (chain.Get("counter")?.Children ?? []).Where(c => !c.IsBlock).GroupBy(c => c.Key).ToDictionary(g => g.Key, g => g.First().Value),
        };
      })
      .ToList();

    var government = country?.Get("government");
    var agenda = government?.Str("council_agenda") ?? string.Empty;
    return new Projects(
      projects,
      chains,
      agenda.Length > 0 ? Localisation.First($"council_agenda_{agenda}_name", agenda) : string.Empty,
      government?.Float("council_agenda_progress") ?? 0);
  }

  /// <summary>The player's spy networks, active or not.</summary>
  public IReadOnlyList<SpyNetwork> GetSpyNetworks() =>
    (Save.Section("spy_networks")?.Children ?? [])
      .Where(n => n.Str("owner") == Save.PlayerCountryId)
      .Select(n => new SpyNetwork(
        CountryName(n.Str("target")),
        n.Float("power"),
        Save.Leader(n.Str("leader")) is { } leader ? RenderName(leader.Get("name")) : string.Empty,
        n.Str("formed")))
      .ToList();

  /// <summary>A research-queue entry's project name, from <c>country.events.special_project{ id=... }</c>.</summary>
  private string SpecialProjectName(string id)
  {
    var project = PlayerCountry?.Get("events")?.All("special_project").FirstOrDefault(p => p.Str("id") == id);
    var key = project?.Str("special_project") ?? string.Empty;
    if (key.Length == 0)
    {
      return $"special project #{id}";
    }

    var name = Translate(key).Trim();
    return name.Length > 0 ? name : LocalisationTable.Pretty(key);
  }

  /// <summary>A keyless species-conversion job (uplift, genetic modification): "Species conversion → X on A, B".</summary>
  private string SpeciesConversionName(ClausewitzNode project)
  {
    var name = "Species conversion";
    if (Save.Species(project.Str("convert_to")) is { } target)
    {
      name += $" → {RenderName(target.Get("name"))}";
    }

    var where = (project.Get("species")?.Blocks() ?? [])
      .Select(e => ColonyPlanet(e.Str("planet")).PlanetId)
      .Where(id => id.Length > 0)
      .Select(PlanetName)
      .Distinct()
      .ToList();

    return where.Count > 0 ? $"{name} on {string.Join(", ", where)}" : name;
  }
}
