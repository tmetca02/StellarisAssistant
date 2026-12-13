namespace StellarisAssistant.Parser.Model;

/// <summary>
/// One of the player's colonies with its planet. Since 4.5 the colony (pops, jobs, districts, stability)
/// and the planet (name, class, size, deposits) are separate records; this joins them.
/// </summary>
public sealed record Planet
{
  public required string ColonyId { get; init; }
  public required string PlanetId { get; init; }

  /// <summary>The colony rides an arkship (a nomadic empire); <see cref="PlanetId"/> is then "ship:&lt;id&gt;".</summary>
  public bool IsArkship { get; init; }
  public required string Name { get; init; }
  public required string Class { get; init; }
  public required string ClassKey { get; init; }
  public required long Size { get; init; }
  public required string System { get; init; }

  /// <summary>The sector the planet's system is in, or "Unsectored" on the frontier.</summary>
  public required string Sector { get; init; }
  public required string Designation { get; init; }
  public required bool IsCapital { get; init; }
  public required string Governor { get; init; }
  public required string ColonizeDate { get; init; }
  public required long AscensionTier { get; init; }

  /// <summary>Colonists are still arriving: low stability and amenities are normal until it finishes.</summary>
  public required bool IsColonizing { get; init; }

  public required double Stability { get; init; }
  public required double Crime { get; init; }
  public required double Amenities { get; init; }
  public required double AmenitiesUsage { get; init; }
  public required double FreeAmenities { get; init; }
  public required double Housing { get; init; }
  public required double HousingUsage { get; init; }
  public required double FreeHousing { get; init; }

  public required long Pops { get; init; }

  /// <summary>Pop growth last month, in total and by source (natural growth, immigration, promotion...).</summary>
  public required double Growth { get; init; }
  public required IReadOnlyList<GrowthSource> GrowthSources { get; init; }
  public required IReadOnlyList<SpeciesGrowth> GrowthBySpecies { get; init; }

  public required IReadOnlyList<District> Districts { get; init; }

  /// <summary>Jobs with at least one position, largest first. Idle jobs (civilians, servants...) aren't listed.</summary>
  public required IReadOnlyList<Job> Jobs { get; init; }
  public required double VacantJobs { get; init; }

  /// <summary>
  /// Pops in idle jobs: civilians, maintenance drones, servants, peasants. These are the fallback jobs
  /// pops take when there's no other job for them; they have no cap, so they never count as vacant.
  /// </summary>
  public required double Civilians { get; init; }

  /// <summary>
  /// The name of the idle job most of <see cref="Civilians"/> are in ("Maintenance Drone", "Civilian").
  /// Not required, so states stored before it existed still read.
  /// </summary>
  public string IdleJob { get; init; } = string.Empty;

  public required IReadOnlyList<StratumJobs> JobsByStratum { get; init; }

  /// <summary>Prioritized job per stratum (stratum label -> job name).</summary>
  public required IReadOnlyDictionary<string, string> JobPriorities { get; init; }

  public required IReadOnlyList<PopGroup> PopGroups { get; init; }

  /// <summary>Construction in the game's own queue order; the first item is the one being built. Already paid for.</summary>
  public required IReadOnlyList<BuildQueueItem> BuildQueue { get; init; }

  public required IReadOnlyList<string> Deposits { get; init; }
  public required IReadOnlyList<string> Blockers { get; init; }

  /// <summary>Timed planet modifiers (decisions and events), as display names.</summary>
  public required IReadOnlyList<string> Modifiers { get; init; }

  /// <summary>The Meditation decision (Path of the Self) is active, in any variant.</summary>
  public required bool HasMeditation { get; init; }

  /// <summary>Grand Archive Holo-Museums: their curators are counted under the Entertainer job.</summary>
  public required int HoloMuseums { get; init; }

  public required IReadOnlyDictionary<string, double> Produces { get; init; }
  public required IReadOnlyDictionary<string, double> Upkeep { get; init; }

  /// <summary>Net per resource; a negative value is a local shortfall (see <see cref="DeficitReport"/>).</summary>
  public required IReadOnlyDictionary<string, double> Profits { get; init; }

  /// <summary>Rough output per 100 workers for the main producer jobs (planet output ÷ filled jobs).</summary>
  public required IReadOnlyList<WorkerOutput> OutputPerHundredWorkers { get; init; }
}

public sealed record District(string Key, string Name, long Level, IReadOnlyList<Zone> Zones);

public sealed record Zone(string Key, string Name, IReadOnlyList<Building> Buildings);

public sealed record Building(string Key, string Name, bool IsDisabled, bool IsRuined);

public sealed record Job(string Key, string Name, double Filled, double Max)
{
  public double Vacant => Math.Max(0, Max - Filled);
}

/// <summary>Jobs of one stratum (Worker, Specialist, Elite...), filled and total.</summary>
public sealed record StratumJobs(string Stratum, double Filled, double Max)
{
  public double Vacant => Math.Max(0, Max - Filled);
}

public sealed record PopGroup(string Species, string Category, double Size, double Growth, double Habitability);

public sealed record GrowthSource(string Source, double Amount);

public sealed record SpeciesGrowth(string Species, IReadOnlyList<StratumGrowth> Strata);

public sealed record StratumGrowth(string Stratum, double MonthStartSize, double Growth);

public sealed record BuildQueueItem(string What, double Progress, double Needed, IReadOnlyDictionary<string, double> Cost);

public sealed record WorkerOutput(string Resource, string Job, double PerHundredWorkers);
