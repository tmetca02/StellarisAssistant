using System.Text.Json.Nodes;
using StellarisAssistant.Board;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Services.Agent;
using StellarisAssistant.Services.Alerts;
using StellarisAssistant.Services.Boards;
using StellarisAssistant.Services.Chat;
using StellarisAssistant.Services.Reference;
using StellarisAssistant.Services.Snapshots;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Services.Tests;

public class GameToolsTests
{
  private const string Gamestate = """
    date="2261.06.01"
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Sildoran Commonwealth" literal=yes }
        capital=21
        owned_planets={ 21 }
        fleets_manager={ owned_fleets={ { fleet=100 } } }
        modules={ standard_economy_module={ resources={ energy=300 minerals=1000 } } }
        budget={ current_month={
          balance={ planet_jobs={ energy=-50 minerals=20 } }
          trade_income={ monthly_trades={ minerals=15 trade=21 } }
          trade_expenses={ monthly_trades={ energy=30 trade=20 } }
          trade_balance={ monthly_trades={ energy=-30 minerals=15 trade=1 } } } }
        relations_manager={
          relation={ country=3 communications=yes rivalry=yes }
          relation={ country=4 communications=yes }
        }
        intel_manager={ intel={ { 3 { intel=35 } } { 4 { intel=12 } } } }
        events={
          special_project={ id=6 special_project="DIG_PROJECT" coordinate={ type=2 id=7 } }
          event_chain={ event_chain="cybrex_chain" counter={ cybrex_artifacts=3 } }
        }
      }
      3={ name={ key="Reyenne Alliance" literal=yes } type="default" military_power=1500
          relations_manager={ relation={ country=0 relation_current=-40 } } }
      4={ name={ key="Kel Hegemony" literal=yes } type="default" military_power=80000
          relations_manager={ relation={ country=0 relation_current=-10 } } }
    }
    colony={ 21={ carrier={ reference=7 } stability=25 } }
    planets={ planet={ 7={ name={ key="Sildor" literal=yes } planet_class="pc_continental" planet_size=20 } } }
    fleet={ 100={ name={ key="Home Guard" literal=yes } ship_class="shipclass_military" military_power=1000 } }
    """;

  private static readonly JsonObject State =
    JsonNode.Parse(StateExtractor.Extract(new SaveContext(SaveGame.FromText(Gamestate), LocalisationTable.Empty)).State.ToJsonString())!.AsObject();

  private readonly FakeMemories _memories = new();
  private readonly FakeReferences _references = new();
  private readonly FakeRules _rules = new();

  private GameTools Tools(IReadOnlyList<SnapshotMetrics>? metrics = null)
  {
    var snapshots = new FakeSnapshots(State, metrics ?? []);
    return new GameTools(7, new FakeBoards(snapshots), snapshots, new FakeAlerts(), _references, new FakeChats(), _memories, _rules) { GameDate = "2261.06.01", ConversationId = 3 };
  }

  [Fact]
  public async Task Overview_counts_market_orders_in_the_net()
  {
    var overview = await Tools().GetEmpireOverviewAsync();

    Assert.Equal("Sildoran Commonwealth", overview.Empire);
    var energy = overview.Economy.Single(e => e.Resource == "energy");
    Assert.Equal((-80.0, -30.0), (energy.Net, energy.Market!.Value));
    Assert.Equal(2, overview.MarketOrders.Count);
    Assert.Equal(1, overview.OpenAlerts);
  }

  [Fact]
  public async Task Diplomacy_hides_fleets_our_intel_does_not_reach()
  {
    var diplomacy = await Tools().GetDiplomacyAsync();

    var reyenne = diplomacy.Empires.Single(e => e.Name == "Reyenne Alliance");
    Assert.Equal(1500, reyenne.FleetPower);
    Assert.True(reyenne.IsRival);

    var kel = diplomacy.Empires.Single(e => e.Name == "Kel Hegemony");
    Assert.Null(kel.FleetPower);
    Assert.StartsWith("unknown", kel.Strength);
  }

  [Fact]
  public async Task Planets_filter_by_sector_and_carry_flags()
  {
    var all = await Tools().GetPlanetsAsync();
    var sildor = Assert.Single(all);
    Assert.Equal("Sildor", sildor.Name);
    Assert.Contains(sildor.Flags, f => f.StartsWith("Critical: Stability 25", StringComparison.Ordinal));

    Assert.Empty(await Tools().GetPlanetsAsync("Nowhere"));
  }

  [Fact]
  public async Task Long_histories_are_thinned_to_one_point_a_year()
  {
    var monthly = Enumerable.Range(0, 120)
      .Select(i => new SnapshotMetrics { GameDate = $"{2200 + i / 12:D4}.{i % 12 + 1:D2}.01", MineralsNet = i })
      .ToList();

    var history = await Tools(monthly).GetMetricHistoryAsync("minerals_net");

    Assert.True(history.ThinnedToYearly);
    Assert.Equal(10, history.Points.Count);
    Assert.Equal(("2209.12.01", 119.0), (history.Points[^1].Date, history.Points[^1].Value));

    var error = await Assert.ThrowsAsync<ArgumentException>(() => Tools().GetMetricHistoryAsync("dark_matter"));
    Assert.Contains("Known metrics", error.Message);
  }

  [Fact]
  public async Task Reference_search_uses_meaning_when_embeddings_are_set_up()
  {
    var embedded = new GameTools(7, null!, null!, null!, _references, null!, _memories, _rules) { Embedder = new FakeEmbedder([0.5f, 0.25f]) };

    var results = await embedded.SearchReferenceAsync("which trait helps pops grow");

    Assert.Equal("Fertile", Assert.Single(results).Name);
    Assert.Equal(("which trait helps pops grow", "fake-embed", 2), _references.LastHybrid);
  }

  [Fact]
  public async Task Reference_search_falls_back_to_words_when_the_embedding_server_fails()
  {
    var embedded = new GameTools(7, null!, null!, null!, _references, null!, _memories, _rules) { Embedder = new FakeEmbedder(null, fails: true) };

    var results = await embedded.SearchReferenceAsync("which trait helps pops grow");

    Assert.Equal("Fertile", Assert.Single(results).Name);
    Assert.Equal(("which trait helps pops grow", null, 0), _references.LastHybrid); // any-word text search, no vector
  }

  [Fact]
  public async Task Reference_search_uses_prefix_search_when_hybrid_finds_nothing()
  {
    // "rapid" alone: the fake's hybrid search finds nothing, so the prefix search answers.
    Assert.Equal("Rapid Breeders", Assert.Single(await Tools().SearchReferenceAsync("rapid")).Name);
  }

  [Fact]
  public async Task Reference_search_gives_a_traits_cost_archetypes_and_species_classes()
  {
    var trait = Assert.Single(await Tools().SearchReferenceAsync("rapid"));

    Assert.Equal(2, trait.Cost);
    Assert.Equal(["Organic", "Lithoid"], trait.Archetypes);
    Assert.Equal(["Aquatic", "Arthropoid", "Reptilian"], trait.SpeciesClasses);
  }

  [Fact]
  public async Task Reference_search_rejects_unknown_kinds()
  {
    Assert.Single(await Tools().SearchReferenceAsync("rapid", "species_trait"));
    await Assert.ThrowsAsync<ArgumentException>(() => Tools().SearchReferenceAsync("rapid", "ship"));
  }

  [Fact]
  public async Task Past_chats_say_who_said_what()
  {
    var passage = Assert.Single(await Tools().SearchPastChatsAsync("colonize vega"));

    Assert.Equal(("assistant", "2230.01.01"), (passage.Said, passage.GameDate));
    Assert.StartsWith("[Colonize] [Vega]", passage.Excerpt);
  }

  [Fact]
  public void Chat_entries_go_to_sql_in_its_spelling()
  {
    var json = ChatHistoryService.EntriesJson([new ChatEntry(ChatEntryKind.Assistant, "Hi", [new ChatToolCall("get_planets", "", false)], 10, 2, "2230.01.01")]);

    Assert.Equal("assistant", (string?)json[0]!["kind"]);
    Assert.Equal("get_planets", (string?)json[0]!["tool_calls"]![0]!["name"]);
    Assert.Equal("Hi", Assert.Single(ChatHistoryService.ToolCalls("""[{"name":"Hi","arguments":"","failed":true}]""")).Name);

    var messages = ChatHistoryService.MessagesJson([new StoredChatMessage("user", """{"role":"user"}""")]);
    Assert.Equal("user", (string?)messages[0]!["message"]!["role"]); // nested JSON, not a string
  }

  [Fact]
  public async Task Memories_are_scoped_and_checked()
  {
    var player = await Tools().RememberAsync("Prefers tall play.", "all_games");
    var plan = await Tools().RememberAsync("  Colonize Vega next.  ");

    Assert.Equal(("all_games", "this_game"), (player.Scope, plan.Scope));
    Assert.Equal((null, 7L), (_memories.Saved[0].GameId, _memories.Saved[1].GameId));
    Assert.Equal(("Colonize Vega next.", "2261.06.01", 3L), (_memories.Saved[1].Content, _memories.Saved[1].GameDate!, _memories.Saved[1].ConversationId!.Value));

    await Assert.ThrowsAsync<ArgumentException>(() => Tools().RememberAsync(" "));
    await Assert.ThrowsAsync<ArgumentException>(() => Tools().RememberAsync(new string('x', 1001)));
    await Assert.ThrowsAsync<ArgumentException>(() => Tools().RememberAsync("x", "everywhere"));

    Assert.Equal("Forgot memory 1.", await Tools().ForgetMemoryAsync(1));
    Assert.Equal((1L, 7L), _memories.Deleted[0]);
  }

  [Fact]
  public async Task Rule_proposals_are_parsed_and_scoped()
  {
    var proposed = await Tools().ProposeAlertRuleAsync("Low stability", "planet", "Stability", "<", 35, clearAt: 45, sustained: true, severity: "critical", rationale: "Asked for.");

    var (gameId, forAllGames, definition) = _rules.Proposed[0];
    Assert.Equal((7L, false), (gameId, forAllGames));
    Assert.Equal(new AlertRuleDefinition(AlertRuleSubject.Planet, "stability", "<", 35, 45, true, AlertSeverity.Critical), definition);
    Assert.Equal("Any colony's stability < 35 (clears at 45; must hold two saves running) · critical", proposed.Rule);
    Assert.Equal("proposed", proposed.Status);

    var trade = await Tools().ProposeAlertRuleAsync("Trade deficit", "empire", "deficit_charge", ">", 10, aggregate: "sum");
    Assert.Equal(RuleAggregate.Sum, _rules.Proposed[1].Definition.Aggregate);
    Assert.Equal("Empire: total of colonies' deficit_charge > 10 · warning", trade.Rule);

    await Tools().ProposeAlertRuleAsync("Unrest spreading", "empire", "stability", ">=", 3, aggregate: "count", planetComparison: "<", planetThreshold: 40);
    Assert.Equal((RuleAggregate.Count, "<", 40.0), (_rules.Proposed[2].Definition.Aggregate!.Value, _rules.Proposed[2].Definition.PlanetComparison!, _rules.Proposed[2].Definition.PlanetThreshold!.Value));

    var share = await Tools().ProposeAlertRuleAsync("Deficits eat trade", "empire", "deficit_charge", ">", 25, aggregate: "sum", ofMetric: "Trade_Income");
    Assert.Equal("trade_income", _rules.Proposed[3].Definition.Of);
    Assert.Equal("Empire: total of colonies' deficit_charge as % of trade_income > 25% · warning", share.Rule);

    await Assert.ThrowsAsync<ArgumentException>(() => Tools().ProposeAlertRuleAsync("x", "empire", "stability", "<", 1, aggregate: "median"));
    await Assert.ThrowsAsync<ArgumentException>(() => Tools().ProposeAlertRuleAsync("x", "neighbor", "fleet_power", ">", 1));
    await Assert.ThrowsAsync<ArgumentException>(() => Tools().ProposeAlertRuleAsync("x", "empire", "minerals_net", "<", -1, severity: "panic"));
  }

  // ---------------------------------------------------------------- Fakes

  [Fact]
  public async Task A_story_comes_whole_from_its_key_or_any_of_its_events()
  {
    var story = (await Tools().GetEventStoryAsync("precursor.2000"))!;

    Assert.Equal("event_chain", story.Kind);
    Assert.Equal("Precursors - The Cybrex", story.Name);
    Assert.Contains("Goal: Cybrex Artifacts Recovered (counter cybrex_artifacts) up to 6", story.Goals);
    Assert.Equal(["The Cybrex", "Kuur Homeworld"], story.Events.Select(e => e.Title));
    Assert.Equal("Machines, linked.", story.Events[0].Text); // without the "Part of" lead
    Assert.Equal("cybrex_chain", (await Tools().GetEventStoryAsync("cybrex_chain"))!.Key);
    Assert.Null(await Tools().GetEventStoryAsync("nothing_here"));
  }

  [Fact]
  public async Task Event_progress_sets_the_saves_chains_and_projects_against_the_game_data()
  {
    var progress = await Tools().GetEventProgressAsync();

    var chain = Assert.Single(progress.EventChains);
    Assert.Equal(["cybrex_artifacts: 3"], chain.Counters);
    Assert.Equal(["Goal: Cybrex Artifacts Recovered (counter cybrex_artifacts) up to 6"], chain.Goals);

    var project = Assert.Single(progress.SpecialProjects);
    Assert.Equal("Sildor", project.Location);
    Assert.Contains("Takes 180 days; needs a science ship, a scientist", project.Details);
  }

  [Fact]
  public async Task Search_names_the_new_kinds_the_way_the_tools_take_them()
  {
    await Assert.ThrowsAsync<ArgumentException>(() => Tools().SearchReferenceAsync("cybrex", "precursor"));
    Assert.NotEmpty(await Tools().SearchReferenceAsync("cybrex", "event_chain")); // parses; the fake returns its one trait
  }

  private sealed class FakeRules : IAlertRuleService
  {
    public List<(long GameId, bool ForAllGames, AlertRuleDefinition Definition)> Proposed { get; } = [];

    public Task<IReadOnlyList<AlertRule>> GetRulesAsync(long gameId, AlertRuleStatus? status = null, bool includeDismissed = false, CancellationToken cancellationToken = default) =>
      Task.FromResult<IReadOnlyList<AlertRule>>([]);

    public Task<AlertRule> ProposeAsync(long gameId, bool forAllGames, string name, AlertRuleDefinition definition, string rationale, long? conversationId, CancellationToken cancellationToken = default)
    {
      Proposed.Add((gameId, forAllGames, definition));
      return Task.FromResult(new AlertRule(Proposed.Count, forAllGames ? null : gameId, AlertRuleSource.AI, name, definition, AlertRuleStatus.Proposed, rationale,
        new AlertRuleDryRun(1, 0, 0, false, "fires on no colony at the latest save", "2261.06.01", "2261.06.01"), DateTimeOffset.UnixEpoch, null));
    }

    public Task SetStatusAsync(long alertRuleId, AlertRuleStatus status, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task DeleteAsync(long alertRuleId, CancellationToken cancellationToken = default) => Task.CompletedTask;
  }

  private sealed class FakeMemories : IAiMemoryService
  {
    public List<(long? GameId, string Content, string? GameDate, long? ConversationId)> Saved { get; } = [];
    public List<(long Id, long? GameId)> Deleted { get; } = [];

    public Task<IReadOnlyList<AiMemory>> GetAsync(long? gameId, string? query = null, int limit = 200, CancellationToken cancellationToken = default) =>
      Task.FromResult<IReadOnlyList<AiMemory>>(Saved.Select((s, i) => new AiMemory(i + 1, s.GameId, null, s.Content, s.GameDate, DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch)).ToList());

    public Task<long> SaveAsync(long? gameId, string content, string? gameDate, long? conversationId, long? memoryId = null, CancellationToken cancellationToken = default)
    {
      Saved.Add((gameId, content, gameDate, conversationId));
      return Task.FromResult((long)Saved.Count);
    }

    public Task DeleteAsync(long memoryId, long? visibleToGameId = null, CancellationToken cancellationToken = default)
    {
      Deleted.Add((memoryId, visibleToGameId));
      return Task.CompletedTask;
    }
  }

  private sealed class FakeChats : IChatHistoryService
  {
    public Task<IReadOnlyList<ChatConversation>> GetConversationsAsync(long gameId, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<ChatConversation>>([]);
    public Task<long> CreateAsync(long gameId, string title, string? gameDate, CancellationToken cancellationToken = default) => Task.FromResult(1L);
    public Task AppendTurnAsync(long conversationId, IReadOnlyList<ChatEntry> entries, IReadOnlyList<StoredChatMessage> messages, long inputTokens, long outputTokens, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task<IReadOnlyList<ChatEntry>> GetEntriesAsync(long conversationId, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<ChatEntry>>([]);
    public Task<IReadOnlyList<StoredChatMessage>> GetMessagesAsync(long conversationId, int limit = 200, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<StoredChatMessage>>([]);
    public Task DeleteAsync(long conversationId, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task<IReadOnlyList<TokenUsage>> GetTokenUsageAsync(int months, string timeZone, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<TokenUsage>>([]);

    public Task<IReadOnlyList<ChatSearchHit>> SearchAsync(long gameId, string query, int limit = 10, CancellationToken cancellationToken = default) =>
      Task.FromResult<IReadOnlyList<ChatSearchHit>>(
        [new ChatSearchHit(1, "Should I colonize Vega?", ChatEntryKind.Assistant, "2230.01.01", DateTimeOffset.UnixEpoch, "[Colonize] [Vega] first", 0.1)]);
  }

  private sealed class FakeSnapshots(JsonObject state, IReadOnlyList<SnapshotMetrics> metrics) : ISnapshotService
  {
    public Task<SnapshotWriteResult> SaveAsync(long gameId, ExtractedState state, CancellationToken cancellationToken = default) => throw new NotSupportedException();

    public Task<CurrentState?> GetCurrentStateAsync(long gameId, CancellationToken cancellationToken = default) =>
      Task.FromResult<CurrentState?>(new CurrentState(1, "2261.06.01", "2261.06.01", state));

    public Task<HistoricalState?> GetStateAtAsync(long gameId, string gameDate, CancellationToken cancellationToken = default) => throw new NotSupportedException();

    public Task<IReadOnlyList<SnapshotInfo>> GetSnapshotsAsync(long gameId, CancellationToken cancellationToken = default) =>
      Task.FromResult<IReadOnlyList<SnapshotInfo>>([]);

    public Task<IReadOnlyList<SnapshotMetrics>> GetMetricsAsync(long gameId, string? fromDate = null, string? toDate = null, CancellationToken cancellationToken = default) =>
      Task.FromResult(metrics);
  }

  private sealed class FakeBoards(FakeSnapshots snapshots) : IBoardService
  {
    public async Task<SectorBoard?> BuildAsync(long gameId, string? atDate = null, CancellationToken cancellationToken = default)
    {
      var current = await snapshots.GetCurrentStateAsync(gameId, cancellationToken);
      return BoardBuilder.Build(gameId, current!.State, [], isHistorical: false);
    }
  }

  private sealed class FakeAlerts : IAlertService
  {
    public Task<AlertRunResult> DetectAsync(long gameId, JsonObject state, JsonObject? previous, CancellationToken cancellationToken = default) => throw new NotSupportedException();

    public Task<IReadOnlyList<Alert>> GetAlertsAsync(long gameId, bool includeResolved = false, int limit = 200, CancellationToken cancellationToken = default) =>
      Task.FromResult<IReadOnlyList<Alert>>(
      [
        new Alert(1, "planet_stability", "stability:21", AlertSeverity.Critical, "Stability 25 on Sildor", "", [], AlertStatus.Open, "2261.01.01", "2261.06.01", null, null),
        new Alert(2, "claims", "claims:3", AlertSeverity.Warning, "Reyenne claims Sol", "", [], AlertStatus.Acknowledged, "2260.01.01", "2261.06.01", null, null),
      ]);

    public Task AcknowledgeAsync(long alertId, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task SnoozeAsync(long alertId, string untilGameDate, CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task ReopenAsync(long alertId, CancellationToken cancellationToken = default) => Task.CompletedTask;
  }

  private sealed class FakeReferences : IReferenceService
  {
    public string GameVersion => "4.6";
    public Task<ReferenceImportResult> ImportIfChangedAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public Task<ReferenceImportInfo?> GetImportInfoAsync(CancellationToken cancellationToken = default) => Task.FromResult<ReferenceImportInfo?>(null);

    public Task<IReadOnlyList<ReferenceSearchResult>> SearchAsync(
      string? query, RefKind? kind = null, int limit = 50, bool includeUnplayable = false, CancellationToken cancellationToken = default) =>
      Task.FromResult<IReadOnlyList<ReferenceSearchResult>>(
      [
        new ReferenceSearchResult(1, RefKind.SpeciesTrait, "trait_rapid_breeders", "Rapid Breeders", "Breeds fast.",
          new JsonObject
          {
            ["effects"] = new JsonArray("+10% Pop Growth Speed"),
            ["cost"] = 2,
            ["allowed_archetypes"] = new JsonArray("BIOLOGICAL", "LITHOID"),
            ["species_class"] = new JsonArray("AQUATIC", "ART", "REP"),
          }, 1),
      ]);

    /// <summary>What GetAsync finds, by kind and key.</summary>
    public Dictionary<(RefKind, string), ReferenceItem> Items { get; } = new()
    {
      [(RefKind.EventChain, "cybrex_chain")] = new(RefKind.EventChain, "cybrex_chain", "Precursors - The Cybrex", "A machine crusade.",
        new JsonObject { ["effects"] = new JsonArray("Goal: Cybrex Artifacts Recovered (counter cybrex_artifacts) up to 6", "Event: The Cybrex"), ["events"] = new JsonArray("precursor.2000", "precursor.2001") }, null),
      [(RefKind.Event, "precursor.2000")] = new(RefKind.Event, "precursor.2000", "The Cybrex", "Part of the event chain \"Precursors - The Cybrex\". Machines, linked.",
        new JsonObject { ["story_kind"] = "EventChain", ["story_key"] = "cybrex_chain", ["effects"] = new JsonArray("Choice \"Interesting.\": leads to \"Kuur Homeworld\"") }, null),
      [(RefKind.Event, "precursor.2001")] = new(RefKind.Event, "precursor.2001", "Kuur Homeworld", "Part of the event chain \"Precursors - The Cybrex\". Strip-mined.",
        new JsonObject(), null),
      [(RefKind.SpecialProject, "DIG_PROJECT")] = new(RefKind.SpecialProject, "DIG_PROJECT", "Dig at the Crater", "Excavate it.",
        new JsonObject { ["effects"] = new JsonArray("Takes 180 days; needs a science ship, a scientist") }, null),
    };

    public Task<ReferenceItem?> GetAsync(RefKind kind, string key, CancellationToken cancellationToken = default) =>
      Task.FromResult(Items.GetValueOrDefault((kind, key)));

    /// <summary>The last hybrid search: query, model, vector length.</summary>
    public (string Query, string? Model, int Dimensions)? LastHybrid { get; private set; }

    // Questions ("which ...") find Fertile; anything else finds nothing, to exercise the fallback.
    public Task<IReadOnlyList<ReferenceSearchResult>> SearchHybridAsync(
      string query, float[]? queryEmbedding, string? model, RefKind? kind = null, int limit = 10, CancellationToken cancellationToken = default)
    {
      LastHybrid = (query, model, queryEmbedding?.Length ?? 0);
      return Task.FromResult<IReadOnlyList<ReferenceSearchResult>>(query.StartsWith("which", StringComparison.Ordinal)
        ? [new ReferenceSearchResult(2, RefKind.SpeciesTrait, "trait_fertile", "Fertile", "More pops.", new JsonObject(), 0.03, "both")]
        : []);
    }

    public Task<IReadOnlyList<ReferenceTextToEmbed>> GetItemsToEmbedAsync(string model, int limit = 64, CancellationToken cancellationToken = default) =>
      Task.FromResult<IReadOnlyList<ReferenceTextToEmbed>>([]);

    public Task SaveEmbeddingsAsync(string model, IReadOnlyList<(long Id, float[] Vector)> embeddings, CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task<IReadOnlyList<ReferenceItem>> GetDefinitionsAsync(IReadOnlyList<RefKind> kinds, CancellationToken cancellationToken = default) =>
      Task.FromResult<IReadOnlyList<ReferenceItem>>([]);

    public Task<ReferenceEmbeddingStatus> GetEmbeddingStatusAsync(string model, CancellationToken cancellationToken = default) =>
      Task.FromResult(new ReferenceEmbeddingStatus(0, 0));
  }

  private sealed class FakeEmbedder(float[]? vector, bool fails = false) : IQueryEmbedder
  {
    public string? Model => "fake-embed";

    public Task<float[]?> EmbedQueryAsync(string query, CancellationToken cancellationToken = default) =>
      fails ? throw new HttpRequestException("embedding server down") : Task.FromResult(vector);
  }
}
