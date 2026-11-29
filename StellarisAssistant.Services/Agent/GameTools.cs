using System.ComponentModel;
using System.Globalization;
using System.Text.Json.Nodes;
using StellarisAssistant.Board;
using StellarisAssistant.Core;
using StellarisAssistant.Rules;
using StellarisAssistant.Rules.Intel;
using StellarisAssistant.Services.Alerts;
using StellarisAssistant.Services.Boards;
using StellarisAssistant.Services.Chat;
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
  IAiMemoryService memories)
{
  /// <summary>The saved chat this turn belongs to, recorded with any memory it creates.</summary>
  public long? ConversationId { get; init; }

  /// <summary>The latest save's in-game date, recorded with any memory created.</summary>
  public string? GameDate { get; init; }

  internal const int MaxMemoryLength = 1000;

  /// <summary>Most points a history returns; longer ranges are thinned to the last save of each year.</summary>
  internal const int MaxHistoryPoints = 60;

  public long GameId => gameId;

  [Description("The player's empire as of the latest save: date, colonies and pops, monthly net and stockpile of every resource (market orders included and also shown on their own), months until a shrinking stockpile runs out, research output, fleets, and how many alerts are open.")]
  public async Task<EmpireOverview> GetEmpireOverviewAsync(CancellationToken cancellationToken = default)
  {
    var board = await BoardAsync(cancellationToken);
    var live = await alerts.GetAlertsAsync(gameId, cancellationToken: cancellationToken);

    static ResourceLine Line(EconomyLine e) =>
      new(e.Resource, e.Label, Round(e.Net), e.Market == 0 ? null : Round(e.Market), Round(e.Stockpile), e.RunwayMonths is { } r ? Round(r) : null);

    return new EmpireOverview(
      board.EmpireName,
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
        board.Military.CivilianShips, board.Military.IdleCivilianShips),
      board.DeficitCharge > 0 || board.GameDeficitCharge > 0 ? Round(board.GameDeficitCharge ?? board.DeficitCharge) : null,
      live.Count(a => a.Status == AlertStatus.Open),
      live.Count(a => a.Status is AlertStatus.Open or AlertStatus.Acknowledged && a.Severity == AlertSeverity.Critical));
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

  [Description("One metric over time, from the stored saves (one row per save; thinned to the last save of each year when the range is long). Metrics: energy, minerals, food, consumer_goods, alloys, unity, influence, trade (stockpiles); the same with _net (monthly net); physics_research, society_research, engineering_research; fleet_power, colonies, pops, technologies, ideology_strength.")]
  public async Task<MetricHistory> GetMetricHistoryAsync(
    [Description("The metric's name, e.g. minerals_net.")] string metric,
    [Description("First in-game year to include; omit for the start of the game.")] int? fromYear = null,
    [Description("Last in-game year to include; omit for the latest save.")] int? toYear = null,
    CancellationToken cancellationToken = default)
  {
    var key = metric.Trim().ToLowerInvariant();
    if (!Metrics.TryGetValue(key, out var read))
    {
      throw new ArgumentException($"Unknown metric '{metric}'. Known metrics: {string.Join(", ", Metrics.Keys)}.");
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

  [Description("Searches the game's reference data (Stellaris 4.6 species traits, civics, origins, ethics, authorities and technologies) by name, description or key, and returns each match's description and in-game effects.")]
  public async Task<IReadOnlyList<ReferenceSummary>> SearchReferenceAsync(
    [Description("Words to search for, e.g. \"rapid breeders\" or \"mineral output\".")] string query,
    [Description("Only one kind: species_trait, civic, origin, ethic, authority or technology. Omit for all.")] string? kind = null,
    [Description("How many results, 1 to 15.")] int limit = 8,
    CancellationToken cancellationToken = default)
  {
    RefKind? refKind = null;
    if (!string.IsNullOrWhiteSpace(kind))
    {
      refKind = Enum.TryParse<RefKind>(kind.Replace("_", string.Empty, StringComparison.Ordinal), ignoreCase: true, out var parsed)
        ? parsed
        : throw new ArgumentException($"Unknown kind '{kind}'. Use species_trait, civic, origin, ethic, authority or technology.");
    }

    var results = await references.SearchAsync(query, refKind, Math.Clamp(limit, 1, 15), includeUnplayable: false, cancellationToken);
    return results
      .Select(r => new ReferenceSummary(
        KindName(r.Kind),
        r.Key,
        r.Name,
        r.Description.Length <= 400 ? r.Description : r.Description[..397] + "...",
        r.Details["effects"] is JsonArray effects ? effects.Select(e => (string?)e).OfType<string>().ToList() : []))
      .ToList();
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

  private async Task<SectorBoard> BoardAsync(CancellationToken cancellationToken) =>
    await boards.BuildAsync(gameId, cancellationToken: cancellationToken)
      ?? throw new InvalidOperationException("No save of this game has been stored yet.");

  private static string LabelFor(KnownNeighbor neighbor) =>
    neighbor.Type.Contains("awakened", StringComparison.Ordinal) ? "awakened empire"
    : neighbor.Type.Contains("fallen", StringComparison.Ordinal) ? "fallen empire"
    : neighbor.Type.Contains("marauder", StringComparison.Ordinal) ? "marauders"
    : "empire";

  private static string KindName(RefKind kind) => kind switch
  {
    RefKind.SpeciesTrait => "species_trait",
    _ => kind.ToString().ToLowerInvariant(),
  };

  private static double Round(double value) => Math.Round(value, Math.Abs(value) >= 100 ? 0 : 1);

  /// <summary>Metric name to its value in a metrics row.</summary>
  internal static readonly IReadOnlyDictionary<string, Func<SnapshotMetrics, double?>> Metrics =
    new Dictionary<string, Func<SnapshotMetrics, double?>>(StringComparer.Ordinal)
    {
      ["energy"] = m => m.Energy,
      ["minerals"] = m => m.Minerals,
      ["food"] = m => m.Food,
      ["consumer_goods"] = m => m.ConsumerGoods,
      ["alloys"] = m => m.Alloys,
      ["unity"] = m => m.Unity,
      ["influence"] = m => m.Influence,
      ["trade"] = m => m.Trade,
      ["energy_net"] = m => m.EnergyNet,
      ["minerals_net"] = m => m.MineralsNet,
      ["food_net"] = m => m.FoodNet,
      ["consumer_goods_net"] = m => m.ConsumerGoodsNet,
      ["alloys_net"] = m => m.AlloysNet,
      ["unity_net"] = m => m.UnityNet,
      ["influence_net"] = m => m.InfluenceNet,
      ["trade_net"] = m => m.TradeNet,
      ["physics_research"] = m => m.PhysicsResearch,
      ["society_research"] = m => m.SocietyResearch,
      ["engineering_research"] = m => m.EngineeringResearch,
      ["fleet_power"] = m => m.FleetPower,
      ["colonies"] = m => m.Colonies,
      ["pops"] = m => m.Pops,
      ["technologies"] = m => m.Technologies,
      ["ideology_strength"] = m => m.IdeologyStrength,
    };
}

// What the tools return. Short property names: every token of these goes to the model.

public sealed record EmpireOverview(
  string Empire,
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
  int CriticalAlerts);

/// <param name="Market">The monthly market orders' part of Net (null without orders).</param>
/// <param name="RunwayMonths">Months until the stockpile runs out at this net; null when it isn't shrinking.</param>
public sealed record ResourceLine(string Resource, string Name, double Net, double? Market, double Stored, double? RunwayMonths);

public sealed record MarketOrderLine(string Resource, double BoughtPerMonth, double SoldPerMonth);

public sealed record ResearchSummary(double Total, double Physics, double Society, double Engineering);

public sealed record FleetSummary(int MilitaryFleets, double Power, long NavalCapacityUsed, int Starbases, int CivilianShips, int IdleCivilianShips);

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

public sealed record ReferenceSummary(string Kind, string Key, string Name, string Description, IReadOnlyList<string> Effects);

public sealed record ResearchStatus(int Researched, IReadOnlyList<ResearchAreaSummary> Areas, TierListing? Listing);

public sealed record ResearchAreaSummary(string Area, double Monthly, string? Researching, IReadOnlyList<TierCount> Tiers, int RepeatablesResearched);

public sealed record TierCount(int Tier, int Researched, int Total);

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
