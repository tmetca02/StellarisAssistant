using System.ComponentModel;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using StellarisAssistant.Board;
using StellarisAssistant.Core;
using StellarisAssistant.Rules;
using StellarisAssistant.Rules.AlertRules;
using StellarisAssistant.Rules.Intel;
using StellarisAssistant.Services.Alerts;
using StellarisAssistant.Services.Boards;
using StellarisAssistant.Services.Chat;
using StellarisAssistant.Services.Guides;
using StellarisAssistant.Services.Reference;
using StellarisAssistant.Services.Snapshots;

namespace StellarisAssistant.Services.Agent;

/// <summary>
/// The tools the AI calls during a chat, for one game. Each returns a small record the AI gets as JSON.
/// The game tools only read what the board, the alerts and the reference screen already show, and
/// other empires only through the intel filter, so a chat can't learn what the player couldn't see in
/// game. The memory tools are the one thing the AI writes: its own notes (ai_memories), which the
/// player can review and delete in Settings. Plain C#: the AI project wraps them as tools (the descriptions below are what the
/// model reads), and tests call them directly.
/// </summary>
public sealed class GameTools(
  long gameId,
  IBoardService boards,
  ISnapshotService snapshots,
  IAlertService alerts,
  IReferenceService references,
  IChatHistoryService chats,
  IAiMemoryService memories,
  IAlertRuleService rules)
{
  /// <summary>Embeds search_reference queries for hybrid search; null searches by words only.</summary>
  public IQueryEmbedder? Embedder { get; init; }

  /// <summary>The player's advisor docs (guides, wiki libraries, lessons) for search_guides; null when not available.</summary>
  public IGuideLibraryService? Guides { get; init; }

  /// <summary>The saved chat this turn belongs to, recorded with any memory it creates.</summary>
  public long? ConversationId { get; init; }

  /// <summary>The latest save's in-game date, recorded with any memory created.</summary>
  public string? GameDate { get; init; }

  internal const int MaxMemoryLength = 1000;

  /// <summary>Most points a history returns; longer ranges are thinned to the last save of each year.</summary>
  internal const int MaxHistoryPoints = 60;

  public long GameId => gameId;

  [Description("The player's empire as of the latest save: its government and authority, ethics, civics and origin; its species with their species class and traits; date, colonies and pops, monthly net and stockpile of every resource (market orders included and also shown on their own), months until a shrinking stockpile runs out, research output, fleets, and how many alerts are open.")]
  public async Task<EmpireOverview> GetEmpireOverviewAsync(CancellationToken cancellationToken = default)
  {
    var board = await BoardAsync(cancellationToken);
    var live = await alerts.GetAlertsAsync(gameId, cancellationToken: cancellationToken);

    static ResourceLine Line(EconomyLine e) =>
      new(e.Resource, e.Label, Round(e.Net), e.Market == 0 ? null : Round(e.Market), Round(e.Stockpile), e.RunwayMonths is { } r ? Round(r) : null);

    return new EmpireOverview(
      board.EmpireName,
      board.Government is { } g ? new GovernmentLine(g.Government, g.Authority, g.Ethics, g.Civics, g.Origin) : null,
      board.Species.Select(s => new SpeciesSummary(s.Name, s.Class.Length > 0 ? s.Class : null, s.Traits)).ToList(),
      board.GameDate,
      board.Colonies,
      board.Pops,
      board.Economy.Select(Line).ToList(),
      board.StrategicResources.Select(Line).ToList(),
      board.Market is { } market
        ? market.Orders.Select(o => new MarketOrderLine(o.Label, Round(o.Bought), Round(o.Sold))).ToList()
        : [],
      new ResearchSummary(Round(board.Research.Total), Round(board.Research.Physics), Round(board.Research.Society), Round(board.Research.Engineering)),
      new FleetSummary(board.Military.Fleets, Round(board.Military.Power), board.Military.NavalCapacityUsed, board.Military.Starbases,
        board.Military.CivilianShips, board.Military.IdleCivilianShips)
      {
        CivilianByKind = board.Military.CivilianGroups.Where(g => g.Ships > 0).Select(g => $"{g.Label}: {g.Ships}{(g.Idle > 0 ? $" ({g.Idle} idle)" : "")}").ToList(),
      },
      board.DeficitCharge > 0 || board.GameDeficitCharge > 0 ? Round(board.GameDeficitCharge ?? board.DeficitCharge) : null,
      live.Count(a => a.Status == AlertStatus.Open),
      live.Count(a => a.Status is AlertStatus.Open or AlertStatus.Acknowledged && a.Severity == AlertSeverity.Critical))
    {
      OperationalReserves = board.Reserves is { } r
        ? $"{r.StageName}: {Round(r.Amount)} of {Round(r.Capacity)}"
          + (r.StageStarts.Count > r.Stage + 1 ? $", next stage at {Round(r.StageStarts[r.Stage + 1])}" : "")
          + (r.Stage > 0 && r.Stage < r.StageStarts.Count ? $", drops a stage below {Round(r.StageStarts[r.Stage])}" : "")
        : null,
    };
  }

  [Description("The player's colonies with stability, pops, free housing, vacant jobs, idle pops (and their fallback job) and the board's flags. Optionally only one sector; the colonies outside any sector are the sector \"Frontier\".")]
  public async Task<IReadOnlyList<PlanetSummary>> GetPlanetsAsync(
    [Description("A sector name to list only its colonies; omit for all.")] string? sector = null,
    CancellationToken cancellationToken = default)
  {
    var board = await BoardAsync(cancellationToken);
    return board.Sectors
      .Where(s => string.IsNullOrWhiteSpace(sector) || s.Name.Equals(sector.Trim(), StringComparison.OrdinalIgnoreCase))
      .SelectMany(s => s.Planets.Select(p => new PlanetSummary(
        p.Name,
        s.Name,
        p.Class,
        p.Size,
        p.Pops,
        Round(p.Stability),
        Round(p.FreeHousing),
        Round(p.VacantJobs),
        Round(p.IdlePops),
        p.IdleJob,
        p.IsCapital,
        p.Flags.Select(f => $"{f.Severity}: {f.Text}").ToList())))
      .ToList();
  }

  [Description("Empires the player has met: their opinion of us, agreements, rivalry, our intel on them, and their fleet power where our intel shows it (null where it doesn't: never guess it). Also the wars we're in and other empires' claims on our systems.")]
  public async Task<DiplomacySummary> GetDiplomacyAsync(CancellationToken cancellationToken = default)
  {
    var current = await snapshots.GetCurrentStateAsync(gameId, cancellationToken)
      ?? throw new InvalidOperationException("No save of this game has been stored yet.");
    var view = new StateView(current.State);
    var ourPower = view.FleetPower;

    var empires = view.Neighbors
      .Where(n => n.CanThreaten || n.Type.Contains("fallen", StringComparison.Ordinal))
      .OrderByDescending(n => n.IsRival)
      .ThenBy(n => n.Opinion)
      .Select(n => new EmpireContact(
        n.Name,
        LabelFor(n),
        Round(n.Opinion),
        n.Agreements,
        n.IsRival,
        Round(n.Intel),
        n.MilitaryPower is { } power ? Round(power) : null,
        n.MilitaryPower is { } p ? Parser.Model.Diplomacy.CompareStrength(ourPower, p) : "unknown (not enough intel)"))
      .ToList();

    var wars = view.Wars
      .Select(w => new WarSummary(
        w.Name,
        w.StartDate,
        w.WeAreAttacker ? "attacker" : "defender",
        w.Enemies.Select(e => e.Name).Distinct().ToList(),
        Round(w.OurExhaustion * 100),
        Round(w.EnemyExhaustion * 100)))
      .ToList();

    var claims = view.Claims
      .GroupBy(c => c.Claimant)
      .Select(g => new ClaimSummary(g.Key, g.Select(c => c.System).OrderBy(s => s, StringComparer.CurrentCulture).ToList()))
      .ToList();

    return new DiplomacySummary(Round(ourPower), empires, wars, claims);
  }

  [Description("One metric over time, from the stored saves (one row per save; thinned to the last save of each year when the range is long). Metrics: energy, minerals, food, consumer_goods, alloys, unity, influence, trade (stockpiles); the same with _net (monthly net); physics_research, society_research, engineering_research, research_total; fleet_power, colonies, pops, technologies, ideology_strength.")]
  public async Task<MetricHistory> GetMetricHistoryAsync(
    [Description("The metric's name, e.g. minerals_net.")] string metric,
    [Description("First in-game year to include; omit for the start of the game.")] int? fromYear = null,
    [Description("Last in-game year to include; omit for the latest save.")] int? toYear = null,
    CancellationToken cancellationToken = default)
  {
    var key = metric.Trim().ToLowerInvariant();
    if (!RuleMetrics.HistoryMetrics.TryGetValue(key, out var read))
    {
      throw new ArgumentException($"Unknown metric '{metric}'. Known metrics: {string.Join(", ", RuleMetrics.HistoryMetrics.Keys)}.");
    }

    var rows = await snapshots.GetMetricsAsync(
      gameId,
      fromYear is { } from ? $"{from:D4}.01.01" : null,
      toYear is { } to ? $"{to:D4}.12.30" : null,
      cancellationToken);

    var points = rows
      .Select(r => (r.GameDate, Value: read(r)))
      .Where(p => p.Value is not null)
      .Select(p => new MetricPoint(p.GameDate, Round(p.Value!.Value)))
      .ToList();

    var thinned = points.Count > MaxHistoryPoints;
    if (thinned)
    {
      points = points.GroupBy(p => p.Date[..4]).Select(g => g.Last()).ToList();
      if (points.Count > MaxHistoryPoints)
      {
        var step = (int)Math.Ceiling(points.Count / (double)MaxHistoryPoints);
        points = points.Where((_, i) => i % step == 0 || i == points.Count - 1).ToList();
      }
    }

    return new MetricHistory(key, points, thinned);
  }

  [Description("The game's alerts: open, acknowledged and snoozed ones, most severe first; resolved ones too when asked.")]
  public async Task<IReadOnlyList<AlertSummary>> GetAlertsAsync(
    [Description("Also list alerts that have resolved.")] bool includeResolved = false,
    CancellationToken cancellationToken = default)
  {
    var list = await alerts.GetAlertsAsync(gameId, includeResolved, limit: 100, cancellationToken);
    return list
      .Select(a => new AlertSummary(
        a.Severity.ToString().ToLowerInvariant(),
        a.Status.ToString().ToLowerInvariant(),
        a.Title,
        a.Detail,
        a.RaisedAt,
        a.ResolvedAt))
      .ToList();
  }

  [Description("Searches the game's reference data (Stellaris 4.6 species traits, civics, origins, ethics, authorities, technologies, traditions and ascension perks, and the game's stories: event chains such as the Precursors, special projects, archaeology sites, astral rifts and their events) by name, description or key, and returns each match's description and in-game effects; for a species trait also its cost, archetypes and, for phenotype traits, the species classes it belongs to (compare with the species classes in get_empire_overview). For an event or story, the effects list its goals, steps and choices with what each leads to; use get_event_story for the whole story in order.")]
  public async Task<IReadOnlyList<ReferenceSummary>> SearchReferenceAsync(
    [Description("Words to search for, e.g. \"rapid breeders\" or \"mineral output\".")] string query,
    [Description("Only one kind: species_trait, civic, origin, ethic, authority, technology, tradition_tree, tradition, ascension_perk, event_chain, special_project, archaeology_site, astral_rift or event. Omit for all.")] string? kind = null,
    [Description("How many results, 1 to 15.")] int limit = 8,
    CancellationToken cancellationToken = default)
  {
    RefKind? refKind = null;
    if (!string.IsNullOrWhiteSpace(kind))
    {
      refKind = Enum.TryParse<RefKind>(kind.Replace("_", string.Empty, StringComparison.Ordinal), ignoreCase: true, out var parsed)
        ? parsed
        : throw new ArgumentException($"Unknown kind '{kind}'. Use species_trait, civic, origin, ethic, authority, technology, tradition_tree, tradition, ascension_perk, event_chain, special_project, archaeology_site, astral_rift or event.");
    }

    var count = Math.Clamp(limit, 1, 15);
    var results = await SearchReferenceDataAsync(query, refKind, count, cancellationToken);
    return results
      .Select(r => new ReferenceSummary(
        KindName(r.Kind),
        r.Key,
        r.Name,
        Shorten(r.Description, IsStory(r.Kind) ? 900 : 400),
        r.Details["effects"] is JsonArray effects ? effects.Select(e => (string?)e).OfType<string>().ToList() : [])
      {
        Cost = r.Kind == RefKind.SpeciesTrait && r.Details["cost"] is JsonValue cost
          && double.TryParse(cost.ToJsonString().Trim('"'), NumberStyles.Float, CultureInfo.InvariantCulture, out var points) ? (int)points : null,
        SpeciesClasses = Texts(r.Details["species_class"]) is { Count: > 0 } classes ? classes.Select(Parser.Model.SpeciesClasses.Name).ToList() : null,
        Archetypes = r.Kind == RefKind.SpeciesTrait && Texts(r.Details["allowed_archetypes"]) is { Count: > 0 } archetypes
          ? archetypes.Select(a => DesignArchetype(a)).ToList()
          : null,
      })
      .ToList();
  }

  private static List<string> Texts(JsonNode? node) => node switch
  {
    JsonArray list => list.Select(n => (string?)n).OfType<string>().ToList(),
    JsonValue single when single.TryGetValue(out string? text) => [text],
    _ => [],
  };

  /// <summary>BIOLOGICAL reads as Organic, as the game's species creator calls it.</summary>
  private static string DesignArchetype(string key) => Rules.Design.DesignCatalog.Archetypes.FirstOrDefault(a => a.Key == key)?.Label
    ?? Parser.Model.SpeciesClasses.Name(key);

  [Description("Searches the player's advisor docs: guides on mechanics and strategy, the Stellaris wiki's pages (exact stats, tables, event options, and what the game files don't spell out, such as the Adaptive Evolution trait pools), the player's lessons from past games, and their past empire plans. Returns the best-matching sections with where they're from. The wiki pages were scraped for 4.5 and may predate 4.6: each result says its wiki version and whether the wiki flags it as outdated, and the version-change guides override older pages. For a game item's own definition and effects, search_reference is authoritative; for the live game, use the game tools.")]
  public async Task<IReadOnlyList<GuideSummary>> SearchGuidesAsync(
    [Description("Words to search for, e.g. \"adaptive evolution trait pool\" or \"early game alloys\".")] string query,
    [Description("Only one kind: guide, wiki, lessons (the player's own heuristics from finished games) or plan (their past empire plans). Omit for all.")] string? kind = null,
    [Description("How many sections, 1 to 8.")] int limit = 4,
    CancellationToken cancellationToken = default)
  {
    GuideDocKind? docKind = null;
    if (!string.IsNullOrWhiteSpace(kind))
    {
      docKind = Enum.TryParse<GuideDocKind>(kind.Trim(), ignoreCase: true, out var parsed)
        ? parsed
        : throw new ArgumentException($"Unknown kind '{kind}'. Use guide, wiki, lessons or plan.");
    }

    if (Guides is null || string.IsNullOrWhiteSpace(query))
    {
      return [];
    }

    float[]? embedding = null;
    string? model = null;
    if (Embedder?.Model is { } embeddingModel)
    {
      try
      {
        embedding = await Embedder.EmbedQueryAsync(query, cancellationToken);
        model = embedding is null ? null : embeddingModel;
      }
      catch (Exception ex) when (ex is not OperationCanceledException)
      {
        embedding = null; // words alone still search
      }
    }

    var results = await Guides.SearchAsync(query, embedding, model, docKind, Math.Clamp(limit, 1, 8), cancellationToken);
    return results
      .Select(r => new GuideSummary(
        r.Title,
        r.FileName,
        r.Kind.ToString().ToLowerInvariant(),
        r.Page.Length > 0 ? r.Page : null,
        r.Heading.Length > 0 ? r.Heading : null,
        r.WikiVersion,
        r.PotentiallyOutdated,
        r.Body))
      .ToList();
  }

  /// <summary>
  /// Hybrid search (meaning and any word) when embeddings are set up, so a question finds what it's
  /// about; otherwise, or when that finds nothing, the every-word prefix search the Reference page uses.
  /// </summary>
  private async Task<IReadOnlyList<ReferenceSearchResult>> SearchReferenceDataAsync(string query, RefKind? kind, int limit, CancellationToken cancellationToken)
  {
    if (!string.IsNullOrWhiteSpace(query))
    {
      float[]? embedding = null;
      string? model = null;
      if (Embedder?.Model is { } embeddingModel)
      {
        try
        {
          embedding = await Embedder.EmbedQueryAsync(query, cancellationToken);
          model = embedding is null ? null : embeddingModel;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
          embedding = null; // the embedding server is down: words alone still search
        }
      }

      var hybrid = await references.SearchHybridAsync(query, embedding, model, kind, limit, cancellationToken);
      if (hybrid.Count > 0)
      {
        return hybrid;
      }
    }

    return await references.SearchAsync(query, kind, limit, includeUnplayable: false, cancellationToken);
  }

  [Description("The player's research: what each discipline is researching now, and how many technologies of each tier are researched. Give a discipline and tier to list the technologies researched and still open there.")]
  public async Task<ResearchStatus> GetResearchAsync(
    [Description("physics, society or engineering, to list one discipline's technologies.")] string? area = null,
    [Description("With area: the tier to list (1 to 5).")] int? tier = null,
    CancellationToken cancellationToken = default)
  {
    var board = await BoardAsync(cancellationToken);
    var progress = board.ResearchProgress
      ?? throw new InvalidOperationException("The reference data isn't loaded, so research can't be placed by tier.");

    var areas = progress.Areas
      .Select(a => new ResearchAreaSummary(
        a.Area,
        Round(a.Monthly),
        a.Current is { } c ? $"{c.Name} ({Round(c.Progress)} points in)" : null,
        a.Tiers.Select(t => new TierCount(t.Tier, t.Researched.Count, t.Total)).ToList(),
        a.Repeatables.Count(r => r.IsResearched)))
      .ToList();

    TierListing? listing = null;
    if (area is not null && tier is { } wanted
        && progress.Areas.FirstOrDefault(a => a.Area.Equals(area.Trim(), StringComparison.OrdinalIgnoreCase)) is { } found
        && found.Tiers.FirstOrDefault(t => t.Tier == wanted) is { } listed)
    {
      listing = new TierListing(found.Area, wanted, listed.Researched.Select(t => t.Name).ToList(), listed.NotResearched.Select(t => t.Name).ToList());
    }

    return new ResearchStatus(progress.Researched, areas, listing);
  }

  [Description("Searches this game's earlier chats with the player for questions and answers matching the words given, best matches first. Use it to recall what was decided or planned before (\"what did we decide about the federation?\"); quote what was said and when.")]
  public async Task<IReadOnlyList<PastChatPassage>> SearchPastChatsAsync(
    [Description("Words to look for, e.g. \"colonize Vega\".")] string query,
    [Description("How many passages, 1 to 10.")] int limit = 6,
    CancellationToken cancellationToken = default)
  {
    var hits = await chats.SearchAsync(gameId, query, Math.Clamp(limit, 1, 10), cancellationToken);
    return hits
      .Select(h => new PastChatPassage(h.Title, h.Kind == ChatEntryKind.User ? "player" : "assistant", h.GameDate, h.Excerpt))
      .ToList();
  }

  [Description("Saves something worth remembering in later chats: the player's preferences and playstyle (scope all_games), or this game's plans and decisions (scope this_game). One fact or decision per memory, in a sentence or two. Check the memories you were given first and use update_memory instead of saving a duplicate.")]
  public async Task<MemoryNote> RememberAsync(
    [Description("What to remember, written so it makes sense on its own later.")] string content,
    [Description("all_games for the player's preferences and playstyle; this_game for this game's plans and decisions.")] string scope = "this_game",
    CancellationToken cancellationToken = default)
  {
    var text = CheckedMemory(content);
    var forAllGames = scope.Trim().ToLowerInvariant() switch
    {
      "all_games" or "all" or "player" => true,
      "this_game" or "game" => false,
      _ => throw new ArgumentException("Use scope all_games or this_game."),
    };

    var id = await memories.SaveAsync(forAllGames ? null : gameId, text, GameDate, ConversationId, cancellationToken: cancellationToken);
    return new MemoryNote(id, forAllGames ? "all_games" : "this_game", text, GameDate);
  }

  [Description("Rewrites one of your memories (by id), when what you remembered has changed or was wrong.")]
  public async Task<MemoryNote> UpdateMemoryAsync(
    [Description("The memory's id.")] long id,
    [Description("The new text.")] string content,
    CancellationToken cancellationToken = default)
  {
    var text = CheckedMemory(content);
    await memories.SaveAsync(gameId, text, GameDate, ConversationId, id, cancellationToken);
    var saved = (await memories.GetAsync(gameId, cancellationToken: cancellationToken)).FirstOrDefault(m => m.MemoryId == id);
    return new MemoryNote(id, saved?.IsForAllGames == true ? "all_games" : "this_game", text, saved?.CreatedGameDate);
  }

  [Description("Deletes one of your memories (by id) that no longer holds, or when the player asks you to forget it.")]
  public async Task<string> ForgetMemoryAsync(
    [Description("The memory's id.")] long id,
    CancellationToken cancellationToken = default)
  {
    await memories.DeleteAsync(id, gameId, cancellationToken);
    return $"Forgot memory {id}.";
  }

  [Description("Lists your memories for this game and the player (newest first), optionally only those matching some words.")]
  public async Task<IReadOnlyList<MemoryNote>> RecallMemoriesAsync(
    [Description("Words to filter by; omit for all.")] string? query = null,
    CancellationToken cancellationToken = default)
  {
    var found = await memories.GetAsync(gameId, query, limit: 50, cancellationToken);
    return found.Select(MemoryNote.From).ToList();
  }

  [Description("Drafts an alert rule for the player to approve: an alert raised after a save when one figure crosses a threshold. Empire metrics: every resource's stockpile (energy, minerals, food, consumer_goods, alloys, trade, unity, influence, volatile_motes, exotic_gases, rare_crystals, sr_zro, sr_dark_matter, sr_living_metal, nanites, minor_artifacts, astral_threads, biomass), its monthly net (name_net), gross monthly income and expenses (name_income, name_expenses), months until it runs out (name_runway_months); physics_research, society_research, engineering_research, research_total, fleet_power, colonies, pops, technologies, ideology_strength. Planet metrics (checked on every settled colony): stability, crime, free_amenities, free_housing, vacant_jobs, idle_pops, idle_share (0 to 1), pops, deficit_charge (trade the colony pays each month for its local shortfalls), shortfall_<resource> (e.g. shortfall_minerals). An empire rule can roll a planet metric up with aggregate sum, average, min, max, or count (colonies meeting planet_comparison planet_threshold): e.g. a trade deficit rule is subject empire, aggregate sum, metric deficit_charge, comparison >, threshold 10. For a percentage, set of to the base metric and give the threshold in percent: deficits over a quarter of trade income is aggregate sum, metric deficit_charge, of trade_income, comparison >, threshold 25 (for planet rules, of is a metric on the same colony: idle_pops of pops). Rules can't watch other empires. The built-in alerts already cover stockpile runway, low stability, amenities, idle pops, claims, wars and rival fleets: propose a rule for what they don't, or a stricter version the player asked for. The rule is tried on the game's history first; tell the player what the dry run found and that it waits for their approval.")]
  public async Task<ProposedRule> ProposeAlertRuleAsync(
    [Description("A short name, e.g. \"Alloys dropping\".")] string name,
    [Description("empire or planet.")] string subject,
    [Description("The metric to watch, from the lists above.")] string metric,
    [Description("<, <=, > or >=: the alert is raised when the metric compares to the threshold this way.")] string comparison,
    [Description("The value the metric is compared with.")] double threshold,
    [Description("Optional: a raised alert holds until the metric is past this value on the safe side (stops it flickering near the threshold).")] double? clearAt = null,
    [Description("Only raise it when the condition also held at the previous save.")] bool sustained = false,
    [Description("info, warning or critical.")] string severity = "warning",
    [Description("Optional alert title; {value}, {threshold}, {metric} and {planet} are filled in.")] string? title = null,
    [Description("Why this rule, in a sentence, for the player reviewing it.")] string rationale = "",
    [Description("this_game, or all_games for a rule about the player's general preferences.")] string scope = "this_game",
    [Description("Empire rules over a planet metric: sum, average, min, max or count. Omit otherwise.")] string? aggregate = null,
    [Description("With aggregate count: the per-colony comparison (<, <=, >, >=).")] string? planetComparison = null,
    [Description("With aggregate count: the per-colony threshold.")] double? planetThreshold = null,
    [Description("For a percentage rule: the base metric (the figure becomes metric as a % of this, and the threshold is in percent). Omit otherwise.")] string? ofMetric = null,
    CancellationToken cancellationToken = default)
  {
    RuleAggregate? rollUp = string.IsNullOrWhiteSpace(aggregate) ? null : aggregate.Trim().ToLowerInvariant() switch
    {
      "sum" or "total" => RuleAggregate.Sum,
      "average" or "avg" or "mean" => RuleAggregate.Average,
      "min" or "lowest" => RuleAggregate.Min,
      "max" or "highest" => RuleAggregate.Max,
      "count" => RuleAggregate.Count,
      _ => throw new ArgumentException("aggregate must be sum, average, min, max or count."),
    };

    var definition = new AlertRuleDefinition(
      subject.Trim().ToLowerInvariant() switch
      {
        "empire" => AlertRuleSubject.Empire,
        "planet" or "planets" or "colony" => AlertRuleSubject.Planet,
        _ => throw new ArgumentException("subject must be empire or planet."),
      },
      metric.Trim().ToLowerInvariant(),
      comparison.Trim(),
      threshold,
      clearAt,
      sustained,
      Enum.TryParse<AlertSeverity>(severity.Trim(), ignoreCase: true, out var parsed) ? parsed : throw new ArgumentException("severity must be info, warning or critical."),
      string.IsNullOrWhiteSpace(title) ? null : title.Trim(),
      rollUp,
      string.IsNullOrWhiteSpace(planetComparison) ? null : planetComparison.Trim(),
      planetThreshold,
      string.IsNullOrWhiteSpace(ofMetric) ? null : ofMetric.Trim().ToLowerInvariant());

    var forAllGames = scope.Trim().ToLowerInvariant() is "all_games" or "all";
    var rule = await rules.ProposeAsync(gameId, forAllGames, name, definition, rationale, ConversationId, cancellationToken);
    return ProposedRule.From(rule);
  }

  [Description("The alert rules for this game: proposed ones waiting for the player, active ones, and ones switched off.")]
  public async Task<IReadOnlyList<ProposedRule>> ListAlertRulesAsync(CancellationToken cancellationToken = default)
  {
    var list = await rules.GetRulesAsync(gameId, cancellationToken: cancellationToken);
    return list.Select(ProposedRule.From).ToList();
  }

  private static string CheckedMemory(string content)
  {
    var text = content.Trim();
    return text.Length switch
    {
      0 => throw new ArgumentException("A memory needs some text."),
      > MaxMemoryLength => throw new ArgumentException($"Keep a memory under {MaxMemoryLength} characters: one fact or decision each."),
      _ => text,
    };
  }

  // ---------------------------------------------------------------- Helpers

  [Description("The Evolutionary Predators origin's Adaptive Evolution situation: progress, monthly gain and months to the next roll, rolls so far, the approach, any trait choice waiting, every pool (the choices a completed roll offers) with the traits it can still give and the ones the founder species already has, which species-class pools have their DNA, and the log of traits the founder gained with the pools each could have come from. The save doesn't record which pool a roll used. A roll adds a random trait from the chosen pool, ignoring the usual trait conflicts; traits tagged for genetic ascension only roll after it. Null outside Evolutionary Predators games.")]
  public async Task<EvolutionSummary?> GetAdaptiveEvolutionAsync(CancellationToken cancellationToken = default)
  {
    if ((await BoardAsync(cancellationToken)).Evolution is not { } evolution)
    {
      return null;
    }

    return new EvolutionSummary(
      evolution.FounderSpecies,
      evolution.Approach,
      Round(evolution.Progress),
      Round(evolution.Target),
      Round(evolution.LastMonthProgress),
      evolution.MonthsToRoll,
      evolution.RollsDone,
      evolution.PendingChoices,
      evolution.Pools
        .Select(p => new EvolutionPoolSummary(
          p.Label,
          p.Tag,
          p.IsSpeciesPool ? p.HasDna : null,
          p.OfferedNow,
          p.Traits.Where(t => !t.Owned && !t.NeedsGeneticAscension).Select(t => t.Name).ToList(),
          p.Traits.Where(t => t.Owned).Select(t => t.Name).ToList(),
          p.Traits.Where(t => !t.Owned && t.NeedsGeneticAscension).Select(t => t.Name).ToList()))
        .ToList(),
      evolution.Log.Select(l => new EvolutionGainSummary(l.GameDate, l.Trait, l.ByRoll, l.Pools)).ToList());
  }

  private async Task<SectorBoard> BoardAsync(CancellationToken cancellationToken) =>
    await boards.BuildAsync(gameId, cancellationToken: cancellationToken)
      ?? throw new InvalidOperationException("No save of this game has been stored yet.");

  private static string LabelFor(KnownNeighbor neighbor) =>
    neighbor.Type.Contains("awakened", StringComparison.Ordinal) ? "awakened empire"
    : neighbor.Type.Contains("fallen", StringComparison.Ordinal) ? "fallen empire"
    : neighbor.Type.Contains("marauder", StringComparison.Ordinal) ? "marauders"
    : "empire";

  /// <summary>"SpeciesTrait" → "species_trait", the names the tools take.</summary>
  private static string KindName(RefKind kind) =>
    string.Concat(kind.ToString().Select((c, i) => i > 0 && char.IsUpper(c) ? "_" + char.ToLowerInvariant(c) : char.ToLowerInvariant(c).ToString()));

  private static readonly RefKind[] StoryKinds = [RefKind.EventChain, RefKind.SpecialProject, RefKind.ArchaeologySite, RefKind.AstralRift];

  private static bool IsStory(RefKind kind) => kind == RefKind.Event || StoryKinds.Contains(kind);

  private static string Shorten(string text, int max) => text.Length <= max ? text : text[..(max - 3)] + "...";

  private const int MaxStoryEvents = 40;

  [Description("One of the game's stories in full: an event chain (e.g. cybrex_chain), special project, archaeology site or astral rift, with its goals and every event in order (title, text, and each choice with what it leads to). Give the key from search_reference, or an event's key to get the story it belongs to.")]
  public async Task<EventStory?> GetEventStoryAsync(
    [Description("The story's or an event's key, e.g. \"cybrex_chain\", \"zroni_digsite_1\" or \"precursor.5\".")] string key,
    CancellationToken cancellationToken = default)
  {
    key = key.Trim();
    ReferenceItem? story = null;
    if (await references.GetAsync(RefKind.Event, key, cancellationToken) is { } asked
        && (string?)asked.Details["story_key"] is { } storyKey
        && Enum.TryParse<RefKind>((string?)asked.Details["story_kind"], out var storyKind))
    {
      story = await references.GetAsync(storyKind, storyKey, cancellationToken);
    }

    foreach (var kind in StoryKinds)
    {
      story ??= await references.GetAsync(kind, key, cancellationToken);
    }

    if (story is null)
    {
      return null;
    }

    var steps = new List<EventStep>();
    var ids = story.Details["events"] is JsonArray events ? events.Select(e => (string?)e).OfType<string>().ToList() : [];
    foreach (var id in ids.Take(MaxStoryEvents))
    {
      if (await references.GetAsync(RefKind.Event, id, cancellationToken) is { } step)
      {
        steps.Add(new EventStep(id, step.Name, Shorten(StoryText(step.Description), 1200), Effects(step)));
      }
    }

    return new EventStory(KindName(story.Kind), story.Key, story.Name, story.Description, Effects(story), steps, ids.Count > MaxStoryEvents ? ids.Count - MaxStoryEvents : 0);
  }

  [Description("What the player is in the middle of, from the latest save: event chains under way with their counters against each chain's goal, special projects (where, what they need, how long, what finishing leads to), archaeology sites surveyed or being dug (chapter, clues, who's digging), astral rifts, and situations. Use get_event_story with a key for the whole story.")]
  public async Task<EventProgress> GetEventProgressAsync(CancellationToken cancellationToken = default)
  {
    var current = await snapshots.GetCurrentStateAsync(gameId, cancellationToken)
      ?? throw new InvalidOperationException("No save of this game has been stored yet.");
    var state = current.State;
    var projects = state["projects"]?.Deserialize<Parser.Model.Projects>(StateJson.Options);
    var sites = Keyed<Parser.Model.ArchaeologySite>(state, "archaeology_sites");
    var rifts = Keyed<Parser.Model.AstralRift>(state, "astral_rifts");
    var situations = Keyed<Parser.Model.Situation>(state, "situations");

    var chains = new List<ChainProgress>();
    foreach (var chain in projects?.EventChains ?? [])
    {
      var known = await references.GetAsync(RefKind.EventChain, chain.Key, cancellationToken);
      var counters = (chain.CounterKeys.Count > 0 ? chain.CounterKeys : chain.Counters).Select(c => $"{c.Key}: {c.Value}").ToList();
      chains.Add(new ChainProgress(chain.Key, chain.Name, counters, known is null ? [] : Effects(known).Where(e => e.StartsWith("Goal:", StringComparison.Ordinal)).ToList(),
        known is null ? null : Shorten(known.Description, 400)));
    }

    var specialProjects = new List<ProjectProgress>();
    foreach (var project in projects?.SpecialProjects ?? [])
    {
      var known = project.Key.Length > 0 ? await references.GetAsync(RefKind.SpecialProject, project.Key, cancellationToken) : null;
      specialProjects.Add(new ProjectProgress(project.Key, project.Name, project.Status, project.DaysLeft, project.Location,
        known is null ? [] : Effects(known), known is null ? null : Shorten(known.Description, 300)));
    }

    var digs = new List<SiteProgress>();
    foreach (var site in sites)
    {
      var known = await references.GetAsync(RefKind.ArchaeologySite, site.Type, cancellationToken);
      var chapters = known?.Details["chapters"] is JsonValue value && value.TryGetValue<int>(out var total) ? total : (int?)null;
      var status = site.StagesDoneByUs > 0 ? "finished by us"
        : site.DugBy.Length > 0 ? $"being dug by {site.DugBy}"
        : site.IsBeingExcavated ? "we're digging"
        : site.Chapter > 1 ? "paused" : "not started";
      digs.Add(new SiteProgress(site.Type, site.Name, site.Location, status, site.Chapter, chapters, site.Clues, site.DaysLeft, site.Difficulty,
        known is null ? null : Shorten(known.Description, 300)));
    }

    return new EventProgress(
      chains,
      specialProjects,
      digs.OrderBy(d => d.Status == "finished by us").ThenBy(d => d.Name, StringComparer.CurrentCulture).ToList(),
      rifts.Select(r => $"{r.Name} in {r.System}: {r.Status}{(r.DaysLeft.Length > 0 ? $", {r.DaysLeft} days left" : "")}").ToList(),
      situations.Select(s => $"{s.Name}: {s.Stage}, {Math.Round(s.Progress, 1)} progress ({(s.LastMonthProgress >= 0 ? "+" : "")}{Math.Round(s.LastMonthProgress, 1)} last month){(s.Approach.Length > 0 ? $", approach {s.Approach}" : "")}").ToList());
  }

  private static List<T> Keyed<T>(JsonObject state, string section) =>
    state[section] is JsonObject node
      ? (node.Deserialize<Dictionary<string, T>>(StateJson.Options) ?? []).Values.ToList()
      : [];

  /// <summary>An event's text without the "Part of ..." lead the search index carries.</summary>
  private static string StoryText(string description)
  {
    var end = description.StartsWith("Part of ", StringComparison.Ordinal) ? description.IndexOf("\". ", StringComparison.Ordinal) : -1;
    return end > 0 ? description[(end + 3)..] : description;
  }

  private static IReadOnlyList<string> Effects(ReferenceItem item) =>
    item.Details["effects"] is JsonArray effects ? effects.Select(e => (string?)e).OfType<string>().ToList() : [];

  private static double Round(double value) => Math.Round(value, Math.Abs(value) >= 100 ? 0 : 1);
}

// What the tools return. Short property names: every token of these goes to the model.

public sealed record EmpireOverview(
  string Empire,
  GovernmentLine? Government,
  IReadOnlyList<SpeciesSummary> Species,
  string Date,
  int Colonies,
  long Pops,
  IReadOnlyList<ResourceLine> Economy,
  IReadOnlyList<ResourceLine> StrategicResources,
  IReadOnlyList<MarketOrderLine> MarketOrders,
  ResearchSummary Research,
  FleetSummary Fleets,
  double? PlanetDeficitTradeCost,
  int OpenAlerts,
  int CriticalAlerts)
{
  /// <summary>
  /// Nomadic empires: energy and minerals are one pool, Operational Reserves (the economy's
  /// "operational_reserves" line), with stages Critical, Struggling, Stable and Thriving. Null otherwise.
  /// </summary>
  public string? OperationalReserves { get; init; }
}

/// <param name="Market">The monthly market orders' part of Net (null without orders).</param>
/// <param name="RunwayMonths">Months until the stockpile runs out at this net; null when it isn't shrinking.</param>
/// <summary>The empire's government type, authority, ethics, civics and origin, by their in-game names (look them up with search_reference).</summary>
public sealed record GovernmentLine(string Type, string Authority, IReadOnlyList<string> Ethics, IReadOnlyList<string> Civics, string Origin);

/// <summary>One of the empire's species: its species class (null until the next save is read) and traits.</summary>
public sealed record SpeciesSummary(string Name, string? SpeciesClass, IReadOnlyList<string> Traits);

public sealed record ResourceLine(string Resource, string Name, double Net, double? Market, double Stored, double? RunwayMonths);

public sealed record MarketOrderLine(string Resource, double BoughtPerMonth, double SoldPerMonth);

public sealed record ResearchSummary(double Total, double Physics, double Society, double Engineering);

public sealed record FleetSummary(int MilitaryFleets, double Power, long NavalCapacityUsed, int Starbases, int CivilianShips, int IdleCivilianShips)
{
  /// <summary>"Construction ships: 3 (1 idle)", "Science ships: 2"...</summary>
  public IReadOnlyList<string> CivilianByKind { get; init; } = [];
}

public sealed record PlanetSummary(
  string Name,
  string Sector,
  string Class,
  long Size,
  long Pops,
  double Stability,
  double FreeHousing,
  double VacantJobs,
  double IdlePops,
  string IdleJob,
  bool IsCapital,
  IReadOnlyList<string> Flags);

public sealed record DiplomacySummary(double OurFleetPower, IReadOnlyList<EmpireContact> Empires, IReadOnlyList<WarSummary> Wars, IReadOnlyList<ClaimSummary> ClaimsOnUs);

/// <param name="FleetPower">Null where our intel doesn't show it.</param>
/// <param name="Strength">Their fleet against ours, in the game's words (Pathetic to Overwhelming), or unknown.</param>
public sealed record EmpireContact(
  string Name,
  string Kind,
  double OpinionOfUs,
  IReadOnlyList<string> Agreements,
  bool IsRival,
  double Intel,
  double? FleetPower,
  string Strength);

public sealed record WarSummary(string Name, string Since, string OurSide, IReadOnlyList<string> Enemies, double OurExhaustionPercent, double EnemyExhaustionPercent);

public sealed record ClaimSummary(string Claimant, IReadOnlyList<string> Systems);

public sealed record MetricHistory(string Metric, IReadOnlyList<MetricPoint> Points, bool ThinnedToYearly);

public sealed record MetricPoint(string Date, double Value);

public sealed record AlertSummary(string Severity, string Status, string Title, string Detail, string Since, string? ResolvedAt);

/// <param name="MonthsToNextRoll">At last month's gain; null when progress isn't moving.</param>
/// <param name="PendingChoices">Pools a waiting trait choice offers; empty when none is waiting.</param>
public sealed record EvolutionSummary(
  string FounderSpecies,
  string Approach,
  double Progress,
  double NextRollAt,
  double GainPerMonth,
  double? MonthsToNextRoll,
  int RollsSoFar,
  IReadOnlyList<string> PendingChoices,
  IReadOnlyList<EvolutionPoolSummary> Pools,
  IReadOnlyList<EvolutionGainSummary> Gained);

/// <param name="HasDna">For a species-class pool: the empire holds its DNA, so it can be offered. Null for the others.</param>
/// <param name="CanStillRoll">Traits the founder doesn't have yet.</param>
/// <param name="AlreadyHave">Traits of the pool the founder has: a roll can't give them again.</param>
/// <param name="AfterGeneticAscension">Traits that only roll once advanced gene modding is unlocked.</param>
public sealed record EvolutionPoolSummary(
  string Pool,
  string Tag,
  bool? HasDna,
  bool OfferedNow,
  IReadOnlyList<string> CanStillRoll,
  IReadOnlyList<string> AlreadyHave,
  IReadOnlyList<string> AfterGeneticAscension);

/// <param name="ByRoll">The run count rose since the previous stored save; false means another source or before the log.</param>
/// <param name="PossiblePools">The pools the trait is in: the roll used one of them.</param>
public sealed record EvolutionGainSummary(string Date, string Trait, bool ByRoll, IReadOnlyList<string> PossiblePools);

/// <summary>A section of the player's advisor docs.</summary>
/// <param name="Kind">guide, wiki, lessons (the player's own heuristics) or plan (a past empire plan).</param>
/// <param name="Page">The wiki page, for a wiki library's section.</param>
/// <param name="Section">The headings above the text.</param>
/// <param name="WikiVersion">The game version the wiki page was last checked for.</param>
/// <param name="PotentiallyOutdated">The wiki itself flags the page as possibly out of date.</param>
public sealed record GuideSummary(string Doc, string File, string Kind, string? Page, string? Section, string? WikiVersion, bool PotentiallyOutdated, string Text);

public sealed record ReferenceSummary(string Kind, string Key, string Name, string Description, IReadOnlyList<string> Effects)
{
  /// <summary>A species trait's cost in trait points.</summary>
  public int? Cost { get; init; }

  /// <summary>
  /// The species classes a trait belongs to (phenotype traits: Camouflage is Aquatic, Arthropoid and
  /// Reptilian); null for a trait any class can take. Evolutionary Predators can gain traits of other classes.
  /// </summary>
  public IReadOnlyList<string>? SpeciesClasses { get; init; }

  /// <summary>The species archetypes a trait is for (Organic, Lithoid, Machine...).</summary>
  public IReadOnlyList<string>? Archetypes { get; init; }
}

/// <summary>What the player is in the middle of: chains, projects, digs, rifts and situations.</summary>
public sealed record EventProgress(
  IReadOnlyList<ChainProgress> EventChains,
  IReadOnlyList<ProjectProgress> SpecialProjects,
  IReadOnlyList<SiteProgress> ArchaeologySites,
  IReadOnlyList<string> AstralRifts,
  IReadOnlyList<string> Situations);

/// <summary>An event chain under way: its counters now ("cybrex_artifacts: 3") and its goals ("... up to 6").</summary>
public sealed record ChainProgress(string Key, string Name, IReadOnlyList<string> Counters, IReadOnlyList<string> Goals, string? About);

/// <summary>A special project: where, its status, and what the game data says it takes and leads to.</summary>
public sealed record ProjectProgress(string Key, string Name, string Status, long? DaysLeft, string Location, IReadOnlyList<string> Details, string? About);

/// <summary>An archaeology site: which chapter of how many, clues, and who's digging.</summary>
public sealed record SiteProgress(string Key, string Name, string Location, string Status, int Chapter, int? Chapters, string Clues, string DaysLeft, string Difficulty, string? About);

/// <summary>A story and its events in order. <paramref name="MoreEvents"/> counts events left out for length.</summary>
public sealed record EventStory(string Kind, string Key, string Name, string Description, IReadOnlyList<string> Goals, IReadOnlyList<EventStep> Events, int MoreEvents);

public sealed record EventStep(string Key, string Title, string Text, IReadOnlyList<string> Choices);

public sealed record ResearchStatus(int Researched, IReadOnlyList<ResearchAreaSummary> Areas, TierListing? Listing);

public sealed record ResearchAreaSummary(string Area, double Monthly, string? Researching, IReadOnlyList<TierCount> Tiers, int RepeatablesResearched);

public sealed record TierCount(int Tier, int Researched, int Total);

/// <param name="DryRun">What the rule would have done over the stored history.</param>
public sealed record ProposedRule(long Id, string Name, string Status, string Scope, string Rule, string Rationale, string DryRun)
{
  public static ProposedRule From(AlertRule rule) => new(
    rule.AlertRuleId,
    rule.Name,
    rule.Status.ToString().ToLowerInvariant(),
    rule.GameId is null ? "all_games" : "this_game",
    RuleLogic.Describe(rule.Definition),
    rule.Rationale,
    rule.DryRun is { } run ? DryRunText(run) : "not run");

  public static string DryRunText(AlertRuleDryRun run) =>
    run.SavesChecked > 1
      ? $"over {run.SavesChecked} saves ({run.FromDate} to {run.ToDate}) it would have raised {run.Raises} alert{(run.Raises == 1 ? "" : "s")}, live on {run.SavesFiring} saves; {(run.FiresNow ? "it fires now" : "it doesn't fire now")}. {run.Now}."
      : $"{run.Now}.";
}

/// <param name="Scope">all_games (about the player) or this_game.</param>
public sealed record MemoryNote(long Id, string Scope, string Content, string? Since)
{
  public static MemoryNote From(AiMemory memory) =>
    new(memory.MemoryId, memory.IsForAllGames ? "all_games" : "this_game", memory.Content, memory.CreatedGameDate);
}

/// <param name="Said">Who said it: player or assistant.</param>
/// <param name="Excerpt">The matching passage, hits marked [like this].</param>
public sealed record PastChatPassage(string Chat, string Said, string? GameDate, string Excerpt);

public sealed record TierListing(string Area, int Tier, IReadOnlyList<string> Researched, IReadOnlyList<string> NotResearched);
