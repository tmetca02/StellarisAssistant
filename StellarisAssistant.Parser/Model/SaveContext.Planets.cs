using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  // Jobs that hold pops without a real position: their workers count as civilians.
  private static readonly HashSet<string> IdleJobs =
    new(["civilian", "maintenance_drone", "servant", "disconnected_drone", "peasant"], StringComparer.Ordinal);

  // Main producer job per resource, for the output-per-worker estimate.
  private static readonly (string Resource, string Job)[] OutputJobs =
  [
    ("food", "farmer"), ("minerals", "miner"), ("energy", "technician"), ("consumer_goods", "artisan"),
    ("alloys", "metallurgist"), ("physics_research", "physicist"), ("society_research", "biologist"),
    ("engineering_research", "engineer"),
  ];

  // Fallback when the game's deposit definitions aren't available.
  private static readonly string[] BlockerHints =
  [
    "wasteland", "slums", "blocker", "d_sr_", "tunnels", "reactor", "d_crater", "d_toxic", "d_dangerous", "d_massive",
    "d_mountain", "d_noxious", "d_quicksand", "d_wild", "d_volcano", "d_glacier", "d_swamp", "d_fungal", "d_dense_jungle",
    "d_deep_sinkhole", "d_active_volcano", "d_toxic_kelp", "d_rubble", "d_ruins", "d_unpleasant", "d_poisonous", "d_rotten",
    "d_decrepit", "d_malfunctioning", "d_drained", "d_radioactive", "d_organic_landfill", "d_infestation", "d_psionic", "d_waste",
  ];

  // ---------------------------------------------------------------- Names

  public string PlanetName(string planetId) =>
    Save.Planet(planetId) is { } planet ? RenderName(planet.Get("name")) : $"planet {planetId}";

  public string SystemName(string systemId) =>
    Save.System(systemId) is { } system ? RenderName(system.Get("name")) : $"system {systemId}";

  /// <summary>
  /// What a colony sits on: its id and record (since 4.5, <c>colony.carrier</c>). Usually a planet; a
  /// nomadic empire's colonies ride arkships (<c>type=ship</c>), whose ship record carries the same
  /// planet fields (name, planet_class pc_ark, planet_size, coordinate, build_queue).
  /// </summary>
  public (string PlanetId, ClausewitzNode? Planet) ColonyPlanet(string colonyId)
  {
    var carrier = Save.Colony(colonyId)?.Path("carrier");
    var id = carrier?.Str("reference") ?? string.Empty;
    if (id.Length == 0)
    {
      return (string.Empty, null);
    }

    return IsShipCarrier(carrier) ? ($"ship:{id}", Save.Ship(id)) : (id, Save.Planet(id));
  }

  private static bool IsShipCarrier(ClausewitzNode? carrier) => carrier?.Str("type") == "ship";

  /// <summary>Whether a colony rides an arkship (a nomadic empire's colony).</summary>
  public bool IsArkship(string colonyId) => IsShipCarrier(Save.Colony(colonyId)?.Path("carrier"));

  /// <summary>A colony's name: its planet's, or its arkship's.</summary>
  public string ColonyName(string colonyId) =>
    ColonyPlanet(colonyId).Planet is { } carrier ? RenderName(carrier.Get("name")) : $"colony {colonyId}";

  // ---------------------------------------------------------------- Planets

  /// <summary>Every colony the player owns, in the save's order.</summary>
  public IReadOnlyList<Planet> GetPlanets() =>
    (PlayerCountry?.Get("owned_planets")?.Values() ?? [])
      .Select(GetPlanet)
      .OfType<Planet>()
      .ToList();

  /// <summary>One colony in full, or null if the id isn't a colony.</summary>
  public Planet? GetPlanet(string colonyId)
  {
    var colony = Save.Colony(colonyId);
    if (colony is null)
    {
      return null;
    }

    var (planetId, planet) = ColonyPlanet(colonyId);
    var (deposits, blockers) = ReadDeposits(planet);
    var (modifiers, meditation) = ReadModifiers(planet);
    var districts = ReadDistricts(colony);
    var (jobs, vacant, civilians, filledByJob) = ReadJobs(colony);
    var idleJob = filledByJob
      .Where(j => IdleJobs.Contains(j.Key))
      .OrderByDescending(j => j.Value)
      .Select(j => First("job_" + j.Key, j.Key))
      .FirstOrDefault() ?? string.Empty;
    var produces = colony.Get("produces")?.NumericValues() ?? new Dictionary<string, double>();
    var lastMonth = colony.Get("last_month_growth_data");
    var designation = Translate(colony.Str("designation"));

    return new Planet
    {
      ColonyId = colonyId,
      PlanetId = planetId,
      Name = planet is null ? string.Empty : RenderName(planet.Get("name")),
      ClassKey = planet?.Str("planet_class") ?? string.Empty,
      Class = Translate(planet?.Str("planet_class") ?? string.Empty),
      Size = planet?.Int("planet_size") ?? 0,
      ColonizeDate = planet?.Str("colonize_date") ?? string.Empty,
      System = planet is null ? string.Empty : SystemName(planet.Path("coordinate")?.Str("origin") ?? string.Empty),
      Sector = SectorOfColony(colonyId),
      Designation = designation.Length > 0 ? designation : "No designation",
      IsCapital = colonyId == PlayerCountry?.Str("capital"),
      IsArkship = IsArkship(colonyId),
      Governor = Save.Leader(colony.Str("governor")) is { } governor ? RenderName(governor.Get("name")) : string.Empty,
      AscensionTier = colony.Int("ascension_tier"),
      IsColonizing = IsColonizing(colony) || SettlesLater(planet?.Str("colonize_date")),
      Stability = colony.Float("stability"),
      Crime = colony.Float("crime"),
      Amenities = colony.Float("amenities"),
      AmenitiesUsage = colony.Float("amenities_usage"),
      FreeAmenities = colony.Float("free_amenities"),
      Housing = colony.Float("total_housing"),
      HousingUsage = colony.Float("housing_usage"),
      FreeHousing = colony.Float("free_housing"),
      Pops = colony.Int("num_sapient_pops"),
      Growth = lastMonth?.Path("growth_and_size")?.Float("growth") ?? 0,
      GrowthSources = ReadGrowthSources(lastMonth),
      GrowthBySpecies = ReadGrowthBySpecies(lastMonth),
      Districts = districts,
      Jobs = jobs,
      VacantJobs = vacant,
      Civilians = civilians,
      IdleJob = idleJob,
      JobsByStratum = ReadJobsByStratum(colony),
      JobPriorities = ReadJobPriorities(colony),
      PopGroups = ReadPopGroups(colony),
      BuildQueue = ReadBuildQueue(planet),
      Deposits = deposits,
      Blockers = blockers,
      Modifiers = modifiers,
      HasMeditation = meditation,
      HoloMuseums = districts.SelectMany(d => d.Zones).SelectMany(z => z.Buildings)
        .Count(b => b.Name.Contains("holo-museum", StringComparison.OrdinalIgnoreCase)),
      Produces = produces,
      Upkeep = colony.Get("upkeep")?.NumericValues() ?? new Dictionary<string, double>(),
      Profits = colony.Get("profits")?.NumericValues() ?? new Dictionary<string, double>(),
      OutputPerHundredWorkers = OutputJobs
        .Where(o => filledByJob.GetValueOrDefault(o.Job) > 0 && produces.GetValueOrDefault(o.Resource) > 0)
        .Select(o => new WorkerOutput(
          o.Resource,
          First("job_" + o.Job, o.Job),
          produces[o.Resource] / filledByJob[o.Job] * 100))
        .ToList(),
    };
  }

  // ---------------------------------------------------------------- Deficits

  /// <summary>Each colony's local shortfalls and the estimated Planet Resource Deficit charge.</summary>
  public DeficitReport GetDeficits()
  {
    var country = PlayerCountry;
    if (country is null)
    {
      return new DeficitReport([], null, 1);
    }

    var budget = GetBudget();
    var capital = country.Str("capital");

    // The galaxy setting "Planetary Deficit Logistics Cost" scales every rate (absent = default, 1).
    var galaxy = Save.Section("galaxy");
    var multiplier = galaxy?.Has("logistics_planet_deficit_costs") == true ? galaxy.Float("logistics_planet_deficit_costs") : 1;

    var baseIncome = budget.Income
      .Where(c => c.Key == "country_base")
      .SelectMany(c => c.Value)
      .GroupBy(r => r.Key)
      .ToDictionary(g => g.Key, g => g.Sum(r => r.Value));

    var deficitLines = budget.Expenses
      .Where(c => LocalisationTable.Pretty(c.Key).Contains("resource deficit", StringComparison.OrdinalIgnoreCase))
      .ToList();
    double? gameCharge = deficitLines.Count > 0 ? deficitLines.Sum(c => c.Value.GetValueOrDefault("trade")) : null;

    var planets = new List<PlanetDeficit>();
    foreach (var colonyId in country.Get("owned_planets")?.Values() ?? [])
    {
      var colony = Save.Colony(colonyId);
      if (colony is null)
      {
        continue;
      }

      var isCapital = colonyId == capital;
      var shortfall = new Dictionary<string, double>(StringComparer.Ordinal);
      var offset = new Dictionary<string, double>(StringComparer.Ordinal);
      var charge = 0.0;

      foreach (var (resource, amount) in colony.Get("profits")?.NumericValues() ?? new Dictionary<string, double>())
      {
        var rate = DeficitReport.RateFor(resource) * multiplier;
        if (amount >= 0 || rate == 0)
        {
          continue;
        }

        var short_ = -amount;
        if (isCapital)
        {
          var used = Math.Min(short_, baseIncome.GetValueOrDefault(resource));
          if (used > 0)
          {
            offset[resource] = used;
            short_ -= used;
          }
        }

        if (short_ > 0.005)
        {
          shortfall[resource] = short_;
          charge += short_ * rate;
        }
      }

      var (_, planet) = ColonyPlanet(colonyId);
      planets.Add(new PlanetDeficit(colonyId, planet is null ? string.Empty : RenderName(planet.Get("name")), isCapital, shortfall, offset, charge));
    }

    return new DeficitReport(planets.OrderByDescending(p => p.Charge).ToList(), gameCharge, multiplier);
  }

  // ---------------------------------------------------------------- Planet parts

  private (List<string> Deposits, List<string> Blockers) ReadDeposits(ClausewitzNode? planet)
  {
    var deposits = new List<string>();
    var blockers = new List<string>();

    foreach (var id in planet?.Get("deposits")?.Values() ?? [])
    {
      var deposit = Save.Deposit(id);
      if (deposit is null)
      {
        continue;
      }

      var type = deposit.Str("type");
      (deposit.Has("swap_type") || IsBlocker(type) ? blockers : deposits).Add(Translate(type));
    }

    return (deposits, blockers);
  }

  private bool IsBlocker(string depositType) =>
    GameFiles.HasBlockerList
      ? GameFiles.IsBlockerDeposit(depositType)
      : BlockerHints.Any(hint => depositType.Contains(hint, StringComparison.Ordinal));

  private (List<string> Modifiers, bool Meditation) ReadModifiers(ClausewitzNode? planet)
  {
    var modifiers = new List<string>();
    var meditation = false;

    foreach (var item in planet?.Path("timed_modifier", "items")?.Blocks() ?? [])
    {
      var key = item.Str("modifier");
      if (key.Length == 0)
      {
        continue;
      }

      // planet_meditation, planet_meditation_mind, planet_meditation_body...
      meditation |= key.StartsWith("planet_meditation", StringComparison.Ordinal);
      modifiers.Add(Translate(key));
    }

    return (modifiers, meditation);
  }

  private List<District> ReadDistricts(ClausewitzNode colony)
  {
    var districts = new List<District>();
    foreach (var districtId in colony.Get("districts")?.Values() ?? [])
    {
      var district = Save.District(districtId);
      if (district is null)
      {
        continue;
      }

      var zones = new List<Zone>();
      foreach (var zoneId in district.Get("zones")?.Values() ?? [])
      {
        var zone = Save.Zone(zoneId);
        if (zone is null)
        {
          continue;
        }

        var buildings = (zone.Get("buildings")?.Values() ?? [])
          .Select(Save.Building)
          .OfType<ClausewitzNode>()
          .Select(b => new Building(b.Str("type"), Translate(b.Str("type")), b.Str("disabled") == "yes", b.Str("ruined") == "yes"))
          .ToList();
        zones.Add(new Zone(zone.Str("type"), Translate(zone.Str("type")), buildings));
      }

      var type = district.Str("type");
      districts.Add(new District(type, Translate(type), district.Int("level"), zones));
    }

    return districts;
  }

  private (List<Job> Jobs, double Vacant, double Civilians, Dictionary<string, double> FilledByJob) ReadJobs(ClausewitzNode colony)
  {
    var jobs = new List<Job>();
    var filledByJob = new Dictionary<string, double>(StringComparer.Ordinal);
    double vacant = 0, civilians = 0;

    foreach (var jobId in colony.Get("pop_jobs")?.Values() ?? [])
    {
      var job = Save.PopJob(jobId);
      if (job is null)
      {
        continue;
      }

      var type = job.Str("type");
      var max = job.Float("max_workforce");
      var workforce = job.Float("workforce");

      if (workforce > 0)
      {
        filledByJob[type] = filledByJob.GetValueOrDefault(type) + workforce;
        if (IdleJobs.Contains(type))
        {
          civilians += workforce;
        }
      }

      if (max <= 0)
      {
        continue;
      }

      var row = new Job(type, First("job_" + type, type), workforce, max);
      vacant += row.Vacant;
      jobs.Add(row);
    }

    jobs.Sort((a, b) => b.Max.CompareTo(a.Max));
    return (jobs, vacant, civilians, filledByJob);
  }

  private List<StratumJobs> ReadJobsByStratum(ClausewitzNode colony)
  {
    var byStratum = new Dictionary<string, (double Filled, double Max)>(StringComparer.Ordinal);

    foreach (var jobId in colony.Get("pop_jobs")?.Values() ?? [])
    {
      var job = Save.PopJob(jobId);
      if (job is null)
      {
        continue;
      }

      var max = job.Float("max_workforce");
      if (max <= 0 || IdleJobs.Contains(job.Str("type")))
      {
        continue;
      }

      var stratum = StratumLabel(StratumOf(job));
      var (filled, total) = byStratum.GetValueOrDefault(stratum);
      byStratum[stratum] = (filled + job.Float("workforce"), total + max);
    }

    return byStratum
      .OrderBy(s => s.Key, StringComparer.Ordinal)
      .Select(s => new StratumJobs(s.Key, s.Value.Filled, s.Value.Max))
      .ToList();
  }

  /// <summary>A job's stratum: from the pops working it, otherwise from the game's job definitions.</summary>
  private string StratumOf(ClausewitzNode job)
  {
    foreach (var worker in job.Get("pop_groups")?.Blocks() ?? [])
    {
      var category = Save.PopGroup(worker.Str("pop_group"))?.Path("key")?.Str("category");
      if (!string.IsNullOrEmpty(category))
      {
        return category;
      }
    }

    return GameFiles.JobStratum(job.Str("type")) ?? "unknown";
  }

  /// <summary>The label the game uses for a stratum key: "ruler" shows as Elite.</summary>
  public static string StratumLabel(string stratum) => stratum switch
  {
    "ruler" => "Elite",
    "" => "Unknown",
    _ => LocalisationTable.Pretty(stratum),
  };

  private Dictionary<string, string> ReadJobPriorities(ClausewitzNode colony) =>
    (colony.Get("favorite_jobs")?.Children ?? [])
      .Where(c => c.Key.Length > 0 && !c.IsBlock)
      .GroupBy(c => StratumLabel(c.Key))
      .ToDictionary(g => g.Key, g => First("job_" + g.First().Value, g.First().Value));

  private List<PopGroup> ReadPopGroups(ClausewitzNode colony) =>
    (colony.Get("pop_groups")?.Values() ?? [])
      .Select(Save.PopGroup)
      .OfType<ClausewitzNode>()
      .Select(group =>
      {
        var key = group.Get("key");
        var category = key?.Str("category") ?? string.Empty;
        var species = Save.Species(key?.Str("species") ?? string.Empty);
        return new PopGroup(
          species is null ? string.Empty : RenderName(species.Get("name")),
          Localisation.First("pop_cat_" + category, category),
          group.Float("size"),
          group.Float("last_month_growth"),
          group.Float("habitability"));
      })
      .ToList();

  private static List<GrowthSource> ReadGrowthSources(ClausewitzNode? lastMonth) =>
    KeyValuePairs(lastMonth?.Get("current_month_growth_details"))
      .Select(p => new GrowthSource(
        LocalisationTable.Pretty(p.Key.Value.Replace("GROWTH_CAT_", string.Empty, StringComparison.Ordinal).ToLowerInvariant()),
        double.TryParse(p.Value.Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var amount) ? amount : 0))
      .ToList();

  private List<SpeciesGrowth> ReadGrowthBySpecies(ClausewitzNode? lastMonth) =>
    KeyValuePairs(lastMonth?.Get("species"))
      .Select(p =>
      {
        var species = Save.Species(p.Key.Value);
        var strata = KeyValuePairs(p.Value.Get("categories"))
          .Select(c => new StratumGrowth(StratumLabel(c.Key.Value), c.Value.Float("month_start_size"), c.Value.Float("growth")))
          .ToList();
        return new SpeciesGrowth(species is null ? p.Key.Value : RenderName(species.Get("name")), strata);
      })
      .Where(s => s.Strata.Count > 0)
      .ToList();

  /// <summary>Colonists are still arriving: the game books that growth under GROWTH_CAT_COLONIZATION.</summary>
  // A colony being settled carries colonizing_species until it completes; its growth details are often
  // empty then, so the colonization growth category alone misses it.
  private static bool IsColonizing(ClausewitzNode colony) =>
    colony.Has("colonizing_species")
    || new[] { "current_month_growth_data", "last_month_growth_data" }
      .SelectMany(key => KeyValuePairs(colony.Path(key, "current_month_growth_details")))
      .Any(p => p.Key.Value == "GROWTH_CAT_COLONIZATION");

  /// <summary>
  /// The planet's colonize_date is when colonization completes: until then it's still being settled, even
  /// when its colony carries neither colonizing_species nor colonization growth (4.6 saves, seen for colonies
  /// a couple of years out from completing).
  /// </summary>
  private bool SettlesLater(string? colonizeDate) =>
    GameDate.TryParse(colonizeDate, out var completes)
    && GameDate.TryParse(Save.Date, out var today)
    && completes > today;

  /// <summary>The save's repeated <c>key=... value=...</c> lists, as pairs.</summary>
  private static List<(ClausewitzNode Key, ClausewitzNode Value)> KeyValuePairs(ClausewitzNode? block)
  {
    var pairs = new List<(ClausewitzNode, ClausewitzNode)>();
    ClausewitzNode? key = null;

    foreach (var child in block?.Children ?? [])
    {
      if (child.Key == "key")
      {
        key = child;
      }
      else if (child.Key == "value" && key is not null)
      {
        pairs.Add((key, child));
        key = null;
      }
    }

    return pairs;
  }

  // ---------------------------------------------------------------- Build queue

  /// <summary>Construction items for this planet, in the game's own queue order.</summary>
  private List<BuildQueueItem> ReadBuildQueue(ClausewitzNode? planet)
  {
    var construction = Save.Section("construction");
    var items = construction?.Path("item_mgr", "items");
    if (items is null || planet is null)
    {
      return [];
    }

    var queueId = planet.Str("build_queue");
    var mine = new Dictionary<string, ClausewitzNode>(StringComparer.Ordinal);
    var scanOrder = new List<string>();
    foreach (var item in items.Children)
    {
      if (item.IsBlock && item.Str("queue") == queueId)
      {
        mine[item.Key] = item;
        scanOrder.Add(item.Key);
      }
    }

    // construction.queue_mgr.queues.<queue>.items lists the ids in queue order; anything it
    // misses keeps scan order at the end.
    var order = new List<string>();
    var seen = new HashSet<string>(StringComparer.Ordinal);
    foreach (var id in construction?.Path("queue_mgr", "queues", queueId, "items")?.Values() ?? [])
    {
      if (mine.ContainsKey(id) && seen.Add(id))
      {
        order.Add(id);
      }
    }

    order.AddRange(scanOrder.Where(seen.Add));

    return order
      .Select(id => mine[id])
      .Select(item => new BuildQueueItem(
        DescribeBuildItem(item),
        item.Float("progress"),
        item.Float("progress_needed"),
        item.Get("resources")?.NumericValues() ?? new Dictionary<string, double>()))
      .ToList();
  }

  private string DescribeBuildItem(ClausewitzNode item)
  {
    if (item.Get("buildable_planet_building") is { } building)
    {
      return Translate(building.Str("building"));
    }

    if (item.Get("buildable_planet_replace_building") is { } replace)
    {
      return $"{Translate(replace.Str("building"))} (replace)";
    }

    if (item.Get("buildable_planet_upgrade_building") is { } upgrade)
    {
      return $"{Translate(upgrade.Str("building"))} (upgrade)";
    }

    if (item.Get("buildable_district") is { } district)
    {
      return Translate(district.Str("district"));
    }

    if (item.Get("buildable_replace_district") is { } replaceDistrict)
    {
      return $"{Translate(replaceDistrict.Str("district"))} (replacing {Translate(replaceDistrict.Str("replace"))})";
    }

    if (item.Get("buildable_zone") is { } zone)
    {
      return Translate(zone.Str("zone"));
    }

    var blocker = item.Get("buildable_blocker") ?? item.Get("buildable_clear_blocker") ?? item.Get("buildable_clear_deposit_blocker");
    if (blocker is not null)
    {
      return $"Clear {BlockerName(blocker)}";
    }

    // Anything else: the first descriptive value of the last buildable_* block.
    var what = string.Empty;
    foreach (var child in item.Children.Where(c => c.IsBlock && c.Key.StartsWith("buildable_", StringComparison.Ordinal)))
    {
      what = child.Key["buildable_".Length..];
      var described = child.Children.FirstOrDefault(c => !c.IsBlock && c.Key is not ("planet" or "zone" or "position"));
      if (described is not null)
      {
        what = Translate(described.Value);
      }
    }

    return what;
  }

  private string BlockerName(ClausewitzNode blocker)
  {
    var depositId = blocker.Str("deposit");
    if (depositId.Length > 0 && Save.Deposit(depositId) is { } deposit)
    {
      return Translate(deposit.Str("type"));
    }

    var type = blocker.Str("type");
    return type.Length > 0 ? Translate(type) : "blocker";
  }
}
