using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Rules.Intel;

namespace StellarisAssistant.Board;

/// <summary>
/// Builds the sector board from a stored state and the game's metrics rows. Deterministic: the same
/// state always gives the same board, and nothing here asks an AI.
/// </summary>
public static class BoardBuilder
{
  /// <summary>The resources the economy section lists, in order.</summary>
  public static IReadOnlyList<string> EconomyResources { get; } =
    ["energy", "minerals", "food", "consumer_goods", "alloys", "unity", "influence", "trade"];

  // Thresholds for planet flags.
  internal const double CriticalStability = 30;
  internal const double LowStability = 50;

  /// <summary>What the board calls the colonies outside any sector (the save's "Unsectored" group).</summary>
  public const string FrontierName = "Frontier";

  // A known empire counts as a threat at half our military power, if it's also unfriendly.
  internal const double ThreatRatio = 0.5;

  /// <param name="state">A state document (current or rebuilt for a date).</param>
  /// <param name="metrics">The game's metrics rows in date order; used for changes and the timeline.</param>
  /// <param name="technologies">Every technology in the game's reference data, for the research tab; empty leaves it out.</param>
  /// <param name="storedDates">Dates of the stored snapshots (fn_get_snapshots), so the timeline only offers years
  /// that can be rebuilt; null treats every metrics year as available.</param>
  /// <param name="bookmarkDates">Dates of the bookmark snapshots: the timeline shows their years, and single years
  /// only near the year shown (see <see cref="TimelineYears"/>). Null shows every year.</param>
  public static SectorBoard Build(
    long gameId,
    JsonObject state,
    IReadOnlyList<SnapshotMetrics> metrics,
    bool isHistorical,
    IReadOnlyList<TechCatalogEntry>? technologies = null,
    IReadOnlyList<string>? storedDates = null,
    IReadOnlyList<string>? bookmarkDates = null)
  {
    var date = (string?)state["meta"]?["date"] ?? string.Empty;
    var empire = Read<Empire>(state, "empire");
    var budget = Read<Budget>(state, "budget");
    var reserves = Read<OperationalReserves>(state, "operational_reserves");
    var research = Read<Research>(state, "research");
    var planets = ReadKeyed<Planet>(state, "planets");
    var fleets = ReadKeyed<Fleet>(state, "fleets").Values.ToList();
    var neighbors = ReadKeyed<Neighbor>(state, "neighbors").Values.ToList();
    var known = IntelFilter.Apply(neighbors);
    var deficits = Read<DeficitReport>(state, "deficits");
    var ideologies = ReadKeyed<Ideology>(state, "ideologies");
    var ideologyState = Read<IdeologyState>(state, "ideology_state");

    var previous = metrics.LastOrDefault(m => string.CompareOrdinal(m.GameDate, date) < 0);
    var trendBase = TrendBase(metrics, date);
    var ourPower = fleets.Where(f => f.IsMilitary).Sum(f => f.MilitaryPower);

    return new SectorBoard
    {
      GameId = gameId,
      EmpireName = empire?.Name ?? (string?)state["meta"]?["name"] ?? "Unknown empire",
      Government = empire is null ? null : new GovernmentSummary(empire.Government, empire.Authority, empire.Ethics, empire.Civics, empire.Origin),
      Species = ReadKeyed<SpeciesInfo>(state, "species").Values.Select(s => new SpeciesLine(s.Name, s.Class, s.Traits)).ToList(),
      GameDate = date,
      IsHistorical = isHistorical,
      ComparedWith = previous?.GameDate,
      TrendSince = trendBase?.GameDate,
      Economy = BuildEconomy(budget, previous, trendBase, reserves),
      Reserves = reserves,
      StrategicResources = BuildStrategic(budget),
      Market = BuildMarket(budget),
      DeficitCharge = deficits?.EstimatedCharge ?? 0,
      GameDeficitCharge = deficits?.GameCharge,
      Research = BuildResearch(research, previous, trendBase),
      ResearchEconomy = BuildResearchEconomy(research, previous, trendBase),
      ResearchProgress = technologies is { Count: > 0 } ? BuildResearchProgress(research, technologies) : null,
      Military = BuildMilitary(state, empire, fleets, ourPower, previous),
      Threats = BuildThreats(known, ourPower),
      Diplomacy = BuildDiplomacy(neighbors),
      Sectors = BuildSectors(state, planets, deficits),
      Ideology = BuildIdeology(ideologies, ideologyState, empire),
      Colonies = planets.Count,
      Pops = empire?.Pops ?? planets.Values.Sum(p => p.Pops),
      Timeline = BuildTimeline(metrics, date, storedDates, isHistorical, bookmarkDates),
    };
  }

  // ---------------------------------------------------------------- Sections

  /// <summary>Our ideology (when we've adopted one) and the others, those reaching into our borders first.</summary>
  private static IdeologyBoard? BuildIdeology(Dictionary<string, Ideology> ideologies, IdeologyState? progress, Empire? empire)
  {
    if (ideologies.Count == 0)
    {
      return null;
    }

    OurIdeology? ours = null;
    if (progress is not null && ideologies.TryGetValue(progress.IdeologyId, out var adopted))
    {
      ours = new OurIdeology
      {
        Name = adopted.Name,
        Type = Words(adopted.Type),
        FoundedBy = adopted.Origin,
        Authority = adopted.Authority,
        IsAuthority = empire is not null && adopted.AuthorityId == empire.Id,
        CustodyCooldown = adopted.CustodyCooldown,
        Strength = progress.Strength,
        MaxStrength = progress.MaxStrength,
        Stage = progress.Stage,
        StageStart = progress.StageStart,
        StageEnd = progress.StageEnd,
        Momentum = progress.Momentum,
        MonthsToNextStage = progress.MonthsToNextStage,
        TenetLevelsReady = progress.PendingTenetLevels,
        InfluenceUpkeep = progress.InfluenceUpkeep,
        History = progress.History,
        Adopters = adopted.Adopters,
        Advocates = adopted.Advocates,
        Factions = adopted.Factions.Select(f => $"{f.Key}: {f.Value}").ToList(),
        Systems = adopted.Systems,
        SystemsOurs = adopted.SystemsOurs,
        ReachSources = adopted.Emitters.Select(e => new ReachSource(e.Source, e.Reach)).ToList(),
        Tenets = adopted.Tenets.Select(t => new TenetLine(t.Name, t.Tier, t.Cooldown)).ToList(),
        Halls = adopted.Halls.Select(h => new HallLine(h.Planet, h.Tier, Words(h.Ethic), h.Chambers, h.RecentlyRelocated)).ToList(),
      };
    }

    var others = ideologies.Values
      .Where(i => i.Id != progress?.IdeologyId)
      .Select(i => new OtherIdeology(i.Name, Words(i.Type), i.Authority, i.Origin, i.Adopters.Count, i.Systems, i.SystemsOurs,
        empire is not null && i.AdopterIds.Contains(empire.Id)))
      .OrderByDescending(i => i.SystemsInOurBorders)
      .ThenByDescending(i => i.Systems)
      .ThenBy(i => i.Name, StringComparer.CurrentCulture)
      .ToList();

    return new IdeologyBoard(ours, others);
  }

  /// <summary>"fanatic_spiritualist" → "Fanatic spiritualist".</summary>
  private static string Words(string key)
  {
    var text = key.Replace("ethic_", string.Empty).Replace('_', ' ').Trim();
    return text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];
  }

  /// <summary>Years back the trend looks: long enough that one month's swing doesn't decide it.</summary>
  public const int TrendYears = 2;

  /// <summary>
  /// The save the trend compares with: the last one at least <see cref="TrendYears"/> in-game years before
  /// the date shown. A younger game compares with its first save, once that's a year back; before that, no trend.
  /// </summary>
  private static SnapshotMetrics? TrendBase(IReadOnlyList<SnapshotMetrics> metrics, string date)
  {
    var year = YearOf(date);
    if (year == 0)
    {
      return null;
    }

    var rest = date.Length > 4 ? date[4..] : string.Empty;
    var cutoff = $"{year - TrendYears:0000}{rest}";
    var oneYear = $"{year - 1:0000}{rest}";
    return metrics.LastOrDefault(m => string.CompareOrdinal(m.GameDate, cutoff) <= 0)
      ?? metrics.FirstOrDefault(m => string.CompareOrdinal(m.GameDate, oneYear) <= 0);
  }

  private static List<EconomyLine> BuildEconomy(Budget? budget, SnapshotMetrics? previous, SnapshotMetrics? trendBase, OperationalReserves? reserves)
  {
    var lines = EconomyResources
      .Select(resource =>
      {
        var line = Line(budget, resource, previous is null ? null : PreviousNet(previous, resource));
        return trendBase is null ? line : line with { Trend = line.Net - PreviousNet(trendBase, resource) };
      })
      .ToList();

    if (reserves is null)
    {
      return lines;
    }

    // Nomads: energy and minerals are one bottomless pool, so their own stockpiles mean nothing. One line
    // for the pool, in Energy's place: the two nets together, the pool's amount, months until it's empty.
    var energy = lines.Single(l => l.Resource == "energy");
    var minerals = lines.Single(l => l.Resource == "minerals");
    var net = energy.Net + minerals.Net;
    var pooled = new EconomyLine(
      "operational_reserves",
      "Operational Reserves",
      reserves.Amount,
      net,
      energy.NetChange is { } e && minerals.NetChange is { } m ? e + m : null,
      net < 0 && reserves.Amount > 0 ? reserves.Amount / -net : null,
      energy.Market + minerals.Market)
    {
      Trend = energy.Trend is { } et && minerals.Trend is { } mt ? et + mt : null,
    };

    lines[lines.IndexOf(energy)] = pooled;
    lines.Remove(minerals);
    return lines;
  }

  /// <summary>Strategic resources with anything to show: a stockpile, income or spending, or market orders.</summary>
  private static List<EconomyLine> BuildStrategic(Budget? budget) =>
    Resources.Strategic
      .Select(resource => Line(budget, resource, null))
      .Where(line => line.Stockpile != 0 || line.Net != 0 || line.Market != 0
        || (budget?.TotalIncome.GetValueOrDefault(line.Resource) ?? 0) != 0
        || (budget?.TotalExpenses.GetValueOrDefault(line.Resource) ?? 0) != 0)
      .ToList();

  private static EconomyLine Line(Budget? budget, string resource, double? previousNet)
  {
    var net = budget?.NetOf(resource) ?? 0;
    var stockpile = budget?.StockpileOf(resource) ?? 0;
    double? change = previousNet is { } before ? net - before : null;
    double? runway = net < 0 && stockpile > 0 ? stockpile / -net : null;
    return new EconomyLine(resource, Resources.DisplayName(resource), stockpile, net, change, runway, budget?.MarketNetOf(resource) ?? 0);
  }

  private static MarketSummary? BuildMarket(Budget? budget)
  {
    if (budget is not { HasMarketOrders: true })
    {
      return null;
    }

    // Trade is the market's currency: it's what the orders cost and earn, not an order of its own.
    var orders = budget.MarketIncome.Keys.Union(budget.MarketExpenses.Keys)
      .Where(r => r != "trade")
      .Select(r => new MarketOrder(r, Resources.DisplayName(r), budget.MarketIncome.GetValueOrDefault(r), budget.MarketExpenses.GetValueOrDefault(r)))
      .Where(o => o.Bought > 0 || o.Sold > 0)
      .OrderBy(o => EconomyResources.ToList().IndexOf(o.Resource) is var i && i >= 0 ? i : int.MaxValue)
      .ThenBy(o => o.Label, StringComparer.CurrentCulture)
      .ToList();

    return new MarketSummary(orders, budget.MarketIncome.GetValueOrDefault("trade"), budget.MarketExpenses.GetValueOrDefault("trade"));
  }

  private static ResearchLine BuildResearch(Research? research, SnapshotMetrics? previous, SnapshotMetrics? trendBase)
  {
    var monthly = research?.Monthly ?? new Dictionary<string, double>();
    var physics = monthly.GetValueOrDefault("physics");
    var society = monthly.GetValueOrDefault("society");
    var engineering = monthly.GetValueOrDefault("engineering");
    var total = physics + society + engineering;
    double? change = previous is null
      ? null
      : total - (previous.PhysicsResearch + previous.SocietyResearch + previous.EngineeringResearch);
    double? trend = trendBase is null
      ? null
      : total - (trendBase.PhysicsResearch + trendBase.SocietyResearch + trendBase.EngineeringResearch);
    return new ResearchLine(total, change, physics, society, engineering) { TotalTrend = trend };
  }

  private static List<EconomyLine> BuildResearchEconomy(Research? research, SnapshotMetrics? previous, SnapshotMetrics? trendBase) =>
    ResearchAreas
      .Select(area =>
      {
        var monthly = research?.Monthly.GetValueOrDefault(area.Area) ?? 0;
        double? change = previous is null
          ? null
          : monthly - area.Area switch
          {
            "physics" => previous.PhysicsResearch,
            "society" => previous.SocietyResearch,
            _ => previous.EngineeringResearch,
          };
        double? trend = trendBase is null ? null : monthly - ResearchOf(trendBase, area.Area);
        return new EconomyLine(area.Area + "_research", area.Label, research?.Stored.GetValueOrDefault(area.Area) ?? 0, monthly, change, null) { Trend = trend };
      })
      .ToList();

  private static readonly (string Area, string Label)[] ResearchAreas =
    [("physics", "Physics"), ("society", "Society"), ("engineering", "Engineering")];

  /// <summary>
  /// Every technology in the catalog, placed by discipline and tier and marked researched or not.
  /// Researched techs the catalog doesn't know (event or modded techs) are left out rather than guessed.
  /// </summary>
  private static ResearchProgress BuildResearchProgress(Research? research, IReadOnlyList<TechCatalogEntry> catalog)
  {
    // Starting technologies and tier 0 are the same for every empire: they'd only pad the view.
    // Repeatables have no meaningful tier and are kept.
    var technologies = catalog.Where(t => !t.IsStartTech && (t.Tier > 0 || t.IsRepeatable)).ToList();
    var researched = (research?.CompletedKeys ?? []).ToHashSet(StringComparer.Ordinal);
    var queues = research?.Queues ?? [];
    var names = technologies.GroupBy(t => t.Key).ToDictionary(g => g.Key, g => g.First().Name, StringComparer.Ordinal);

    var areas = ResearchAreas
      .Select(area =>
      {
        var inArea = technologies.Where(t => t.Area == area.Area).ToList();
        var current = queues.FirstOrDefault(q => q.Area == area.Area);

        var tiers = inArea
          .Where(t => !t.IsRepeatable)
          .GroupBy(t => t.Tier)
          .OrderBy(g => g.Key)
          .Select(g => new ResearchTier(
            g.Key,
            g.Where(t => researched.Contains(t.Key)).Select(t => Entry(t, true)).OrderBy(e => e.Name, StringComparer.CurrentCulture).ToList(),
            g.Where(t => !researched.Contains(t.Key)).Select(t => Entry(t, false)).OrderBy(e => e.Name, StringComparer.CurrentCulture).ToList()))
          .ToList();

        var repeatables = inArea
          .Where(t => t.IsRepeatable)
          .Select(t => Entry(t, researched.Contains(t.Key)))
          .OrderByDescending(e => e.IsResearched)
          .ThenBy(e => e.Name, StringComparer.CurrentCulture)
          .ToList();

        return new ResearchArea(
          area.Area,
          area.Label,
          research?.Monthly.GetValueOrDefault(area.Area) ?? 0,
          research?.Stored.GetValueOrDefault(area.Area) ?? 0,
          current is null ? null : new CurrentResearch(names.GetValueOrDefault(current.Key, current.Name), current.Progress, current.Started),
          tiers,
          repeatables);
      })
      .ToList();

    var known = technologies.Select(t => t.Key).ToHashSet(StringComparer.Ordinal);
    return new ResearchProgress(areas, researched.Count(known.Contains));

    static TechEntry Entry(TechCatalogEntry tech, bool isResearched) =>
      new(tech.Key, tech.Name, tech.IsRare, isResearched, tech.IsDangerous, tech.IsArchaeostudies, tech.Category);
  }

  private static MilitarySummary BuildMilitary(JsonObject state, Empire? empire, List<Fleet> fleets, double ourPower, SnapshotMetrics? previous)
  {
    var civilians = ReadKeyed<CivilianShip>(state, "civilian_ships").Values.ToList();
    return new MilitarySummary(
      fleets.Count(f => f.IsMilitary),
      ourPower,
      previous is null ? null : ourPower - previous.FleetPower,
      empire?.NavalCapacityUsed ?? 0,
      ReadKeyed<Starbase>(state, "starbases").Count,
      civilians.Count,
      civilians.Count(s => s.IsIdle),
      civilians.Count(s => s.IsSurveying))
    {
      CivilianGroups =
      [
        Group("Construction ships", civilians.Where(s => s.Class == "Construction")),
        Group("Science ships", civilians.Where(s => s.Class == "Science")),
        Group("Other civilian ships", civilians.Where(s => s.Class is not ("Construction" or "Science"))),
      ],
    };

    static CivilianGroup Group(string label, IEnumerable<CivilianShip> ships)
    {
      var list = ships.ToList();
      return new CivilianGroup(label, list.Count, list.Count(s => s.IsIdle));
    }
  }

  /// <summary>
  /// Unfriendly empires, fallen empires and marauders (a rival, a negative opinion of us, or a threat
  /// rating) at least half our military power, strongest first, then the unfriendly ones whose fleet
  /// our intel can't see. Space fauna, guardians, enclaves and caravaneers are left out
  /// (<see cref="KnownNeighbor.CanThreaten"/>). Powers come through the intel filter: only what the game
  /// would show us.
  /// </summary>
  private static List<ThreatLine> BuildThreats(IReadOnlyList<KnownNeighbor> neighbors, double ourPower) =>
    neighbors
      .Where(n => n.CanThreaten && n.UnfriendlyReason is not null)
      .Select(n => (Neighbor: n, Ratio: n.MilitaryPower is { } power
        ? ourPower > 0 ? power / ourPower : power > 0 ? double.PositiveInfinity : 0
        : (double?)null))
      .Where(t => t.Ratio is null || t.Ratio >= ThreatRatio)
      .OrderByDescending(t => t.Ratio.HasValue)
      .ThenByDescending(t => t.Ratio)
      .Take(5)
      .Select(t => new ThreatLine(
        t.Neighbor.Name,
        t.Neighbor.Type,
        t.Neighbor.MilitaryPower,
        t.Ratio,
        t.Neighbor.MilitaryPower is { } power ? Parser.Model.Diplomacy.CompareStrength(ourPower, power) : "Unknown",
        t.Neighbor.UnfriendlyReason!))
      .ToList();

  /// <summary>Regular and fallen empires: pacts and rivals first, then by their opinion of us.</summary>
  private static List<DiplomacyLine> BuildDiplomacy(List<Neighbor> neighbors) =>
    neighbors
      .Where(n => n.IsRegularEmpire || n.Type.Contains("fallen", StringComparison.Ordinal))
      .OrderByDescending(n => n.Agreements.Count > 0)
      .ThenByDescending(n => n.Opinion)
      .Select(n => new DiplomacyLine(n.Name, n.Type, n.Opinion, n.Agreements, IsRival(n), n.HasEmbassy, DiplomacyCategory(n.Type)))
      .ToList();

  private static string? DiplomacyCategory(string type) =>
    type.Contains("awakened", StringComparison.Ordinal) ? "Awakened Empire"
    : type.Contains("fallen", StringComparison.Ordinal) ? "Fallen Empire"
    : null;

  private static List<SectorGroup> BuildSectors(JsonObject state, Dictionary<string, Planet> planets, DeficitReport? deficits)
  {
    var shortfalls = (deficits?.Planets ?? []).ToDictionary(d => d.ColonyId);
    var sectors = ReadKeyed<Sector>(state, "sectors").Values.ToList();

    var groups = new List<SectorGroup>();
    var placed = new HashSet<string>(StringComparer.Ordinal);
    foreach (var sector in sectors)
    {
      var lines = sector.ColonyIds
        .Where(planets.ContainsKey)
        .Select(id => PlanetLineFor(planets[id], shortfalls.GetValueOrDefault(id)))
        .ToList();
      placed.UnionWith(sector.ColonyIds);
      if (lines.Count > 0)
      {
        var name = sector.IsUnsectored ? FrontierName : sector.Name;
        groups.Add(new SectorGroup(name, sector.Governor, sector.IsCore, Order(lines), sector.IsUnsectored));
      }
    }

    // Colonies no sector lists (shouldn't happen, but never hide a planet).
    var rest = planets.Values.Where(p => !placed.Contains(p.ColonyId)).Select(p => PlanetLineFor(p, shortfalls.GetValueOrDefault(p.ColonyId))).ToList();
    if (rest.Count > 0)
    {
      groups.Add(new SectorGroup(FrontierName, string.Empty, false, Order(rest), IsFrontier: true));
    }

    // The core sector first, the frontier last, the rest by name.
    return groups
      .OrderByDescending(g => g.IsCore)
      .ThenBy(g => g.IsFrontier)
      .ThenBy(g => g.Name, StringComparer.CurrentCulture)
      .ToList();

    // Capital first, then the planets needing attention, then the biggest.
    static List<PlanetLine> Order(List<PlanetLine> lines) =>
      lines
        .OrderByDescending(p => p.IsCapital)
        .ThenByDescending(p => p.Flags.Count == 0 ? -1 : (int)p.Flags.Max(f => f.Severity))
        .ThenByDescending(p => p.Pops)
        .ToList();
  }

  private static PlanetLine PlanetLineFor(Planet planet, PlanetDeficit? deficit)
  {
    var flags = new List<BoardFlag>();
    void Flag(FlagSeverity severity, string text) => flags.Add(new BoardFlag(severity, text, planet.Name));

    if (planet.IsColonizing)
    {
      Flag(FlagSeverity.Info, "Colonizing");
    }
    else if (planet.Stability < CriticalStability)
    {
      Flag(FlagSeverity.Critical, $"Stability {Whole(planet.Stability)}");
    }
    else if (planet.Stability < LowStability)
    {
      Flag(FlagSeverity.Warning, $"Stability {Whole(planet.Stability)}");
    }

    // Colonists arrive short of amenities (and stability): normal until colonization completes, so it
    // isn't a planet issue, as the alerts already treat it.
    if (planet.FreeAmenities < 0 && !planet.IsColonizing)
    {
      Flag(FlagSeverity.Warning, $"Amenities {Whole(planet.FreeAmenities)}");
    }

    if (planet.FreeHousing < 0 && !planet.IsColonizing)
    {
      Flag(FlagSeverity.Warning, $"Housing {Whole(planet.FreeHousing)}");
    }

    // Local shortfalls are normal under 4.6's deficit logistics, so they're information with their
    // cost; the economy panel shows what they cost the empire in all.
    if (deficit is { Shortfall.Count: > 0 })
    {
      var shorts = deficit.Shortfall
        .Where(s => s.Value > 0)
        .OrderByDescending(s => s.Value)
        .Select(s => $"{Resources.DisplayName(s.Key).ToLowerInvariant()} {Compact(s.Value)}");
      Flag(FlagSeverity.Info, $"Short of {string.Join(", ", shorts)} ({Signed(-deficit.Charge)} trade)");
    }

    return new PlanetLine(
      planet.ColonyId,
      planet.Name,
      planet.Class,
      planet.Size,
      planet.Pops,
      planet.Stability,
      planet.FreeHousing,
      planet.VacantJobs,
      planet.Civilians,
      planet.IdleJob.Length > 0 ? planet.IdleJob : "Idle",
      planet.IsCapital,
      flags.OrderByDescending(f => f.Severity).ToList());
  }

  /// <summary>
  /// One entry per year with a save, each going to that year's last rebuildable save. A year with
  /// metrics but no stored state (deltas deleted before they were kept) is listed as unavailable,
  /// rather than silently showing the bookmark before it.
  /// </summary>
  private static List<TimelineYear> BuildTimeline(
    IReadOnlyList<SnapshotMetrics> metrics, string shownDate, IReadOnlyList<string>? storedDates, bool isHistorical, IReadOnlyList<string>? bookmarkDates)
  {
    var shownYear = YearOf(shownDate);
    var all = AllTimelineYears(metrics, shownYear, storedDates);
    if (bookmarkDates is null || all.Count == 0)
    {
      return all;
    }

    var keep = TimelineYears(all.Select(y => y.Year).ToList(), bookmarkDates.Select(YearOf).ToHashSet(), shownYear, isHistorical);
    return all.Where(y => keep.Contains(y.Year)).ToList();
  }

  /// <summary>Years on either side of a picked year that the timeline lists one by one.</summary>
  public const int TimelineWindow = 5;

  /// <summary>
  /// Which years the timeline lists, so a long game doesn't fill a row with buttons: every bookmark year,
  /// the latest year, and the single years around the year shown. On the live board that's the years
  /// since the last bookmark (2240, 2241…2246); for a picked earlier year, the five on either side of it
  /// (2225…2235 around 2230) instead.
  /// </summary>
  public static IReadOnlySet<int> TimelineYears(IReadOnlyList<int> years, IReadOnlySet<int> bookmarkYears, int shownYear, bool isHistorical)
  {
    var latest = years.Max();
    var keep = new HashSet<int>(bookmarkYears) { latest };
    if (isHistorical)
    {
      keep.UnionWith(years.Where(y => Math.Abs(y - shownYear) <= TimelineWindow));
    }
    else
    {
      var lastBookmark = bookmarkYears.Where(y => y <= latest).DefaultIfEmpty(years.Min()).Max();
      keep.UnionWith(years.Where(y => y >= lastBookmark));
    }

    return keep;
  }

  /// <summary>Every year with a save.</summary>
  private static List<TimelineYear> AllTimelineYears(IReadOnlyList<SnapshotMetrics> metrics, int shownYear, IReadOnlyList<string>? storedDates)
  {
    var stored = storedDates?
      .GroupBy(YearOf)
      .ToDictionary(g => g.Key, g => g.Max(StringComparer.Ordinal)!);

    return metrics
      .Select(m => m.GameDate)
      .Concat(storedDates ?? [])
      .GroupBy(YearOf)
      .OrderBy(g => g.Key)
      .Select(g =>
      {
        if (stored is null)
        {
          return new TimelineYear(g.Key, g.Max(StringComparer.Ordinal)!, g.Key == shownYear);
        }

        return stored.TryGetValue(g.Key, out var last)
          ? new TimelineYear(g.Key, last, g.Key == shownYear)
          : new TimelineYear(g.Key, g.Max(StringComparer.Ordinal)!, g.Key == shownYear, IsAvailable: false);
      })
      .ToList();
  }

  // ---------------------------------------------------------------- Helpers

  /// <summary>Short, readable numbers for the board: 950, 12.5k, 1.2M.</summary>
  public static string Compact(double value)
  {
    var magnitude = Math.Abs(value);
    return magnitude switch
    {
      >= 1_000_000 => (value / 1_000_000).ToString("0.#", CultureInfo.InvariantCulture) + "M",
      >= 10_000 => (value / 1_000).ToString("0", CultureInfo.InvariantCulture) + "k",
      >= 1_000 => (value / 1_000).ToString("0.#", CultureInfo.InvariantCulture) + "k",
      >= 100 => value.ToString("0", CultureInfo.InvariantCulture),
      _ => value.ToString("0.#", CultureInfo.InvariantCulture),
    };
  }

  /// <summary><see cref="Compact"/> with a sign: +12, −3.5 (a true minus sign).</summary>
  public static string Signed(double value) =>
    value switch
    {
      > 0 => "+" + Compact(value),
      < 0 => "\u2212" + Compact(-value),
      _ => "0",
    };

  private static string Whole(double value) => value.ToString("0", CultureInfo.InvariantCulture);

  private static bool IsRival(Neighbor neighbor) =>
    neighbor.Agreements.Any(a => a.Equals("Rivalry", StringComparison.OrdinalIgnoreCase));

  private static double ResearchOf(SnapshotMetrics m, string area) => area switch
  {
    "physics" => m.PhysicsResearch,
    "society" => m.SocietyResearch,
    _ => m.EngineeringResearch,
  };

  private static double PreviousNet(SnapshotMetrics m, string resource) => resource switch
  {
    "energy" => m.EnergyNet,
    "minerals" => m.MineralsNet,
    "food" => m.FoodNet,
    "consumer_goods" => m.ConsumerGoodsNet,
    "alloys" => m.AlloysNet,
    "unity" => m.UnityNet,
    "influence" => m.InfluenceNet,
    "trade" => m.TradeNet,
    _ => 0,
  };

  private static int YearOf(string gameDate) =>
    gameDate.Length >= 4 && int.TryParse(gameDate.AsSpan(0, 4), CultureInfo.InvariantCulture, out var year) ? year : 0;

  private static T? Read<T>(JsonObject state, string section) where T : class =>
    state[section] is JsonNode node ? node.Deserialize<T>(StateJson.Options) : null;

  /// <summary>A section keyed by id. Missing (an older document) reads as empty.</summary>
  private static Dictionary<string, T> ReadKeyed<T>(JsonObject state, string section) =>
    state[section] is JsonObject node
      ? node.Deserialize<Dictionary<string, T>>(StateJson.Options) ?? new Dictionary<string, T>()
      : new Dictionary<string, T>();
}
