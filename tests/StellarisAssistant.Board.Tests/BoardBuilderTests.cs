using System.Text.Json;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Board.Tests;

public class BoardBuilderTests
{
  private const string Gamestate = """
    date="2261.06.01"
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Sildoran Commonwealth" literal=yes }
        government={ type="gov_representative_democracy" authority="auth_democratic" civics={ "civic_meritocracy" "civic_diplomatic_corps" } origin="origin_great_mosaic" }
        ethos={ ethic="ethic_egalitarian" ethic="ethic_fanatic_xenophile" }
        capital=21
        owned_planets={ 21 22 }
        fleets_manager={ owned_fleets={ { fleet=100 } } }
        modules={ standard_economy_module={ resources={ energy=300 minerals=1000 } } }
        budget={ current_month={ balance={ planet_jobs={ energy=-50 minerals=20 physics_research=30 } } } }
        tech_status={
          technology="tech_lasers_1" technology="tech_repeatable_weapons"
          stored_techpoints={ 120 15 0 }
          physics_queue={ { technology="tech_lasers_2" progress=50 date="2261.05.01" } }
        }
        relations_manager={
          relation={ country=3 communications=yes rivalry=yes }
          relation={ country=4 communications=yes research_agreement=yes }
          relation={ country=5 communications=yes }
          relation={ country=6 communications=yes }
        }
        intel_manager={ intel={ { 3 { intel=35 } } { 4 { intel=60 } } { 5 { intel=50 } } { 6 { intel=12 } } } }
      }
      3={ name={ key="Reyenne Alliance" literal=yes } type="default" military_power=1500
          relations_manager={ relation={ country=0 relation_current=-40 } } }
      4={ name={ key="Pari Systems" literal=yes } type="default" military_power=5000
          relations_manager={ relation={ country=0 relation_current=60 } } }
      5={ name={ key="Prism" literal=yes } type="crystal" military_power=9000
          relations_manager={ relation={ country=0 relation_current=-25 } } }
      6={ name={ key="Kel Hegemony" literal=yes } type="default" military_power=80000
          relations_manager={ relation={ country=0 relation_current=-10 } } }
    }
    colony={
      21={ carrier={ reference=7 } stability=25 free_amenities=-3 }
      22={ carrier={ reference=8 } stability=70 }
    }
    planets={ planet={
      7={ name={ key="Sildor" literal=yes } planet_class="pc_continental" planet_size=20 }
      8={ name={ key="Vex" literal=yes } planet_class="pc_arid" planet_size=12 }
    } }
    fleet={ 100={ name={ key="Home Guard" literal=yes } ship_class="shipclass_military" military_power=1000 } }
    """;

  private static readonly SnapshotMetrics[] Metrics =
  [
    new() { GameDate = "2260.06.01", EnergyNet = -10 },
    new() { GameDate = "2261.01.01", EnergyNet = -20, FleetPower = 800 },
    new() { GameDate = "2261.06.01", EnergyNet = -50, FleetPower = 1000 },
  ];

  private static SectorBoard Build()
  {
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(Gamestate), LocalisationTable.Empty)).State;

    // Through JSON text, as it comes back from the database.
    var stored = JsonNode.Parse(state.ToJsonString())!.AsObject();
    return BoardBuilder.Build(7, stored, Metrics, isHistorical: false);
  }

  [Fact]
  public void Shows_net_change_and_runway()
  {
    var board = Build();

    var energy = board.Economy.Single(e => e.Resource == "energy");
    Assert.Equal(-50, energy.Net);
    Assert.Equal(-30, energy.NetChange); // against the previous save, 2261.01.01
    Assert.Equal(6, energy.RunwayMonths);
    Assert.Null(board.Economy.Single(e => e.Resource == "minerals").RunwayMonths);
    Assert.Equal("2261.01.01", board.ComparedWith);
  }

  [Fact]
  public void Carries_the_government_ethics_civics_and_origin()
  {
    var government = Build().Government;

    Assert.NotNull(government);
    Assert.Equal(["Egalitarian", "Fanatic Xenophile"], government.Ethics);
    Assert.Equal(["Meritocracy", "Diplomatic Corps"], government.Civics);
    Assert.Equal(
      "Representative Democracy (Democratic); ethics Egalitarian, Fanatic Xenophile; civics Meritocracy, Diplomatic Corps; origin Great Mosaic",
      government.ToString());
  }

  [Fact]
  public void Trends_compare_with_the_save_two_years_back()
  {
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(Gamestate), LocalisationTable.Empty)).State;
    SnapshotMetrics[] metrics =
    [
      new() { GameDate = "2258.01.01", EnergyNet = 40, PhysicsResearch = 5 },
      new() { GameDate = "2259.06.01", EnergyNet = 10, PhysicsResearch = 10 }, // two years before 2261.06.01
      new() { GameDate = "2261.01.01", EnergyNet = -20 },
    ];

    var board = BoardBuilder.Build(7, state, metrics, isHistorical: false);

    Assert.Equal("2259.06.01", board.TrendSince);
    Assert.Equal(-60, board.Economy.Single(e => e.Resource == "energy").Trend); // -50 now, +10 then
    Assert.Equal(20, board.ResearchEconomy.Single(e => e.Resource == "physics_research").Trend); // 30 now, 10 then
    Assert.Equal(20, board.Research.TotalTrend);
  }

  [Fact]
  public void A_young_game_trends_from_its_first_save_once_it_is_a_year_back()
  {
    var board = Build(); // first save 2260.06.01, one year before 2261.06.01
    Assert.Equal("2260.06.01", board.TrendSince);
    Assert.Equal(-40, board.Economy.Single(e => e.Resource == "energy").Trend);

    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(Gamestate), LocalisationTable.Empty)).State;
    var young = BoardBuilder.Build(7, state, [new() { GameDate = "2261.01.01", EnergyNet = -20 }], isHistorical: false);
    Assert.Null(young.TrendSince);
    Assert.Null(young.Economy.Single(e => e.Resource == "energy").Trend);
  }

  [Fact]
  public void The_ideology_tab_shows_ours_and_the_others_reaching_us()
  {
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(Gamestate), LocalisationTable.Empty)).State;
    var ours = new Ideology
    {
      Id = "1", Name = "Sildorananity", Type = "spiritualist", Origin = "Sildoran Commonwealth", OriginId = "0",
      Authority = "Sildoran Commonwealth", AuthorityId = "0", Adopters = ["Sildoran Commonwealth"], AdopterIds = ["0"],
      Advocates = ["Pierce Dufresne"], AdvocateIds = ["9"], Systems = 32, SystemsOurs = 28,
      Emitters = [new IdeologyEmitter("Old Alvania", 97)], CustodyCooldown = "2245.01.11",
      Factions = new Dictionary<string, string> { ["Sildoran Commonwealth"] = "Revelation of Sildorananity" },
      Tenets = [], Halls = [],
    };
    var theirs = ours with { Id = "2", Name = "Purity Doctrine", Type = "fanatic_xenophobe", Authority = "Vex Hegemony", AuthorityId = "3",
      Adopters = ["Vex Hegemony", "Kel Union"], AdopterIds = ["3", "4"], Systems = 40, SystemsOurs = 3 };
    state["ideologies"] = JsonSerializer.SerializeToNode(new Dictionary<string, Ideology> { ["1"] = ours, ["2"] = theirs }, StateJson.Options);
    state["ideology_state"] = JsonSerializer.SerializeToNode(new IdeologyState
    {
      IdeologyId = "1", Strength = 8.6, Momentum = 2.85, Stage = 1, StageStart = 0, StageEnd = 250, MaxStrength = 1000,
      PendingTenetLevels = 1, InfluenceUpkeep = -0.71, History = [3, 5.7, 8.6],
    }, StateJson.Options);
    var stored = JsonNode.Parse(state.ToJsonString())!.AsObject();

    var ideology = BoardBuilder.Build(7, stored, Metrics, isHistorical: false).Ideology!;

    var mine = ideology.Ours!;
    Assert.Equal("Sildorananity", mine.Name);
    Assert.Equal("Spiritualist", mine.Type);
    Assert.True(mine.IsAuthority);
    Assert.Equal(1, mine.TenetLevelsReady);
    Assert.Equal(8.6 / 250, mine.StageProgress, 6);
    Assert.Equal("Revelation of Sildorananity", mine.Factions.Single().Split(": ")[1]);

    var other = Assert.Single(ideology.Others);
    Assert.Equal("Fanatic xenophobe", other.Type);
    Assert.Equal(3, other.SystemsInOurBorders);
    Assert.Equal(2, other.Adopters);
  }

  [Fact]
  public void Civilian_ships_are_counted_by_kind_with_the_idle_ones()
  {
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(Gamestate), LocalisationTable.Empty)).State;
    CivilianShip Ship(string id, string kind, string doing) => new(id, $"Ship {id}", kind, string.Empty, "Sol", doing, string.Empty, 0, string.Empty);
    state["civilian_ships"] = JsonSerializer.SerializeToNode(new Dictionary<string, CivilianShip>
    {
      ["1"] = Ship("1", "Construction", "Build outpost at Vex"),
      ["2"] = Ship("2", "Construction", string.Empty),
      ["3"] = Ship("3", "Science", "Survey Vex"),
      ["4"] = Ship("4", "Colony", string.Empty),
    }, StateJson.Options);

    var military = BoardBuilder.Build(7, JsonNode.Parse(state.ToJsonString())!.AsObject(), Metrics, isHistorical: false).Military;

    Assert.Equal(4, military.CivilianShips);
    Assert.Equal(
      [new CivilianGroup("Construction ships", 2, 1), new CivilianGroup("Science ships", 1, 0), new CivilianGroup("Other civilian ships", 1, 1)],
      military.CivilianGroups);
  }

  [Fact]
  public void A_colony_still_being_settled_raises_no_planet_issues()
  {
    var board = BuildFrom(Gamestate.Replace(
      "22={ carrier={ reference=8 } stability=70 }",
      "22={ carrier={ reference=8 } colonizing_species=60 stability=50 free_amenities=-177 free_housing=-2 }"));

    var vex = board.Sectors.SelectMany(s => s.Planets).Single(p => p.Name == "Vex");
    var flag = Assert.Single(vex.Flags);
    Assert.Equal((FlagSeverity.Info, "Colonizing"), (flag.Severity, flag.Text));
    Assert.DoesNotContain(board.AllFlags, f => f.Planet == "Vex" && f.Severity >= FlagSeverity.Warning);
  }

  [Fact]
  public void No_ideologies_no_tab() => Assert.Null(Build().Ideology);

  [Theory]
  [InlineData(100, 10, TrendDirection.Rising)]
  [InlineData(100, 4, TrendDirection.Steady)]    // under 5% of 100
  [InlineData(-50, -60, TrendDirection.Falling)]
  [InlineData(0.5, 0.8, TrendDirection.Steady)]  // under a point
  [InlineData(3, 2, TrendDirection.Rising)]      // from 1 to 3
  public void Small_moves_read_as_steady(double now, double change, TrendDirection expected) =>
    Assert.Equal(expected, Trends.Direction(now, change));

  [Fact]
  public void Shows_market_orders_in_the_economy()
  {
    var withOrders = Gamestate.Replace(
      "balance={ planet_jobs={ energy=-50 minerals=20 physics_research=30 } } }",
      """
      balance={ planet_jobs={ energy=-50 minerals=20 physics_research=30 } }
        trade_income={ monthly_trades={ minerals=15 trade=21 } }
        trade_expenses={ monthly_trades={ energy=30 trade=20 } }
        trade_balance={ monthly_trades={ energy=-30 minerals=15 trade=1 } } }
      """);
    Assert.NotEqual(Gamestate, withOrders);
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(withOrders), LocalisationTable.Empty)).State;
    var board = BoardBuilder.Build(7, JsonNode.Parse(state.ToJsonString())!.AsObject(), Metrics, isHistorical: false);

    var energy = board.Economy.Single(e => e.Resource == "energy");
    Assert.Equal(-80, energy.Net);
    Assert.Equal(-30, energy.Market);
    Assert.Equal(35, board.Economy.Single(e => e.Resource == "minerals").Net);

    var market = board?.Market;
    Assert.NotNull(market);
    Assert.Equal(new[] { "energy", "minerals" }, market.Orders.Select(o => o.Resource));
    Assert.Equal((21.0, 20.0), (market.TradeEarned, market.TradeSpent));
    Assert.Null(Build().Market);
  }

  private static SectorBoard BuildFrom(string gamestate)
  {
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(gamestate), LocalisationTable.Empty)).State;
    return BoardBuilder.Build(7, JsonNode.Parse(state.ToJsonString())!.AsObject(), Metrics, isHistorical: false);
  }

  [Fact]
  public void Lists_strategic_resources_the_empire_has_or_uses()
  {
    var board = BuildFrom(Gamestate
      .Replace("resources={ energy=300 minerals=1000 }", "resources={ energy=300 minerals=1000 volatile_motes=120 rare_crystals=0 }")
      .Replace("planet_jobs={ energy=-50 minerals=20 physics_research=30 }", "planet_jobs={ energy=-50 minerals=20 physics_research=30 volatile_motes=-4 exotic_gases=2 }"));

    // Rare crystals: none stored, none made or used, so left out.
    Assert.Equal(new[] { "volatile_motes", "exotic_gases" }, board.StrategicResources.Select(s => s.Resource));
    var motes = board.StrategicResources[0];
    Assert.Equal((120.0, -4.0, 30.0), (motes.Stockpile, motes.Net, motes.RunwayMonths!.Value));
    Assert.Null(motes.NetChange);
    Assert.Empty(Build().StrategicResources);
  }

  [Fact]
  public void Labels_fallen_empires_in_diplomacy()
  {
    var board = BuildFrom(Gamestate.Replace(
      "3={ name={ key=\"Reyenne Alliance\" literal=yes } type=\"default\"",
      "3={ name={ key=\"Reyenne Alliance\" literal=yes } type=\"fallen_empire\""));

    Assert.Equal("Fallen Empire", board.Diplomacy.Single(d => d.Name == "Reyenne Alliance").Category);
    Assert.Null(board.Diplomacy.Single(d => d.Name == "Pari Systems").Category);
  }

  [Fact]
  public void Lists_only_unfriendly_empires_as_threats()
  {
    var threats = Build().Threats;

    // Pari is stronger but friendly; Prism is space fauna; Reyenne is a rival, dislikes us and is stronger.
    var threat = threats[0];
    Assert.Equal("Reyenne Alliance", threat.Name);
    Assert.Equal(1.5, threat.Ratio);
    Assert.StartsWith("Rival", threat.Reason);
    Assert.Equal(2, threats.Count);
  }

  [Fact]
  public void Hides_fleet_power_our_intel_does_not_reach()
  {
    // Kel dislikes us, but at intel 12 the game shows nothing of its fleet: listed last, without power.
    var kel = Build().Threats[^1];

    Assert.Equal("Kel Hegemony", kel.Name);
    Assert.Null(kel.Power);
    Assert.Null(kel.Ratio);
    Assert.Equal("Unknown", kel.Strength);
  }

  [Fact]
  public void Puts_pacts_and_rivals_first_in_diplomacy()
  {
    var diplomacy = Build().Diplomacy;

    Assert.Equal(3, diplomacy.Count);
    Assert.All(diplomacy.Take(2), d => Assert.NotEmpty(d.Agreements));
    Assert.Equal("Kel Hegemony", diplomacy[2].Name);
    Assert.True(diplomacy.Single(d => d.Name == "Reyenne Alliance").IsRival);
  }

  [Fact]
  public void Flags_planets_that_need_attention()
  {
    var board = Build();
    var sildor = board.Sectors.SelectMany(s => s.Planets).Single(p => p.Name == "Sildor");

    Assert.True(sildor.IsCapital);
    Assert.Equal(FlagSeverity.Critical, sildor.Flags[0].Severity);
    Assert.Equal("Stability 25", sildor.Flags[0].Text);
    Assert.Contains(sildor.Flags, f => f.Text == "Amenities -3");
    var flags = board.Sectors.SelectMany(s => s.Planets).Single(p => p.Name == "Vex").Flags;
    Assert.DoesNotContain(flags, f => f.Severity > FlagSeverity.Info);
    Assert.Equal(2, board.Colonies);
  }

  [Fact]
  public void Reads_states_stored_before_a_field_existed()
  {
    // A state written before Planet.IdleJob existed: the board still builds, with a generic label.
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(Gamestate), LocalisationTable.Empty)).State;
    foreach (var (_, planet) in state["planets"]!.AsObject())
    {
      planet!.AsObject().Remove("idle_job");
    }

    var board = BoardBuilder.Build(7, state, Metrics, isHistorical: false);

    Assert.All(board.Sectors.SelectMany(s => s.Planets), p => Assert.Equal("Idle", p.IdleJob));
  }

  [Fact]
  public void Calls_colonies_outside_any_sector_the_frontier()
  {
    // The fixture defines no sectors, so both colonies are unsectored.
    var frontier = Assert.Single(Build().Sectors);

    Assert.Equal("Frontier", frontier.Name);
    Assert.True(frontier.IsFrontier);
    Assert.Equal(1, frontier.PlanetsNeedingAttention);
  }

  [Fact]
  public void Builds_military_and_timeline()
  {
    var board = Build();

    Assert.Equal(1, board.Military.Fleets);
    Assert.Equal(1000, board.Military.Power);
    Assert.Equal(200, board.Military.PowerChange); // against 2261.01.01
    Assert.Equal(new[] { 2260, 2261 }, board.Timeline.Select(t => t.Year));
    Assert.Equal("2261.06.01", board.Timeline[1].LastDate);
    Assert.True(board.Timeline[1].IsShown);
  }

  [Fact]
  public void Timeline_offers_only_years_with_a_stored_state()
  {
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(Gamestate), LocalisationTable.Empty)).State;
    SnapshotMetrics[] metrics =
    [
      new() { GameDate = "2250.01.01" }, new() { GameDate = "2255.06.01" }, new() { GameDate = "2260.01.01" },
      new() { GameDate = "2261.03.01" }, new() { GameDate = "2261.06.01" },
    ];

    // 2255's delta was deleted under the old roll-up; 2261 has a delta for March but not June yet.
    var board = BoardBuilder.Build(7, state, metrics, isHistorical: false, storedDates: ["2250.01.01", "2260.01.01", "2261.03.01"]);

    Assert.Equal(new[] { 2250, 2255, 2260, 2261 }, board.Timeline.Select(t => t.Year));
    Assert.False(board.Timeline[1].IsAvailable);
    Assert.True(board.Timeline[2].IsAvailable);
    Assert.Equal("2261.03.01", board.Timeline[3].LastDate);
  }


  [Fact]
  public void Places_researched_technologies_by_discipline_and_tier()
  {
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(Gamestate), LocalisationTable.Empty)).State;
    TechCatalogEntry[] catalog =
    [
      new("tech_lasers_1", "Red Lasers", "physics", 1, false, false),
      new("tech_lasers_2", "Blue Lasers", "physics", 1, false, false),
      new("tech_ion_lasers", "Ion Lasers", "physics", 2, true, false, IsDangerous: true, Category: "Particles"),
      new("tech_repeatable_weapons", "Weapon Upgrades", "physics", 5, false, true),
      new("tech_ancient_refinery", "Ancient Refinery", "society", 1, false, false, IsArchaeostudies: true),
      new("tech_hydroponics", "Hydroponics", "society", 0, false, false),
      new("tech_basic_science_lab_1", "Basic Science Lab", "physics", 0, false, false, IsStartTech: true),
    ];

    var progress = BoardBuilder.Build(7, state, Metrics, isHistorical: false, catalog).ResearchProgress!;

    var physics = progress.Areas.Single(a => a.Area == "physics");
    Assert.Equal(new[] { "Red Lasers" }, physics.Tiers[0].Researched.Select(t => t.Name));
    Assert.Equal(new[] { "Blue Lasers" }, physics.Tiers[0].NotResearched.Select(t => t.Name));
    Assert.Equal(2, physics.Tiers[1].Tier);
    Assert.True(physics.Tiers[1].NotResearched[0].IsRare);
    Assert.True(physics.Tiers[1].NotResearched[0].IsDangerous);
    Assert.Equal("Particles", physics.Tiers[1].NotResearched[0].Category);
    Assert.All(progress.Areas.SelectMany(a => a.Tiers), t => Assert.True(t.Tier > 0)); // tier 0 left out
    Assert.True(progress.Areas.Single(a => a.Area == "society").Tiers[0].NotResearched[0].IsArchaeostudies);
    Assert.DoesNotContain(physics.Tiers.SelectMany(t => t.Researched.Concat(t.NotResearched)), t => t.Key == "tech_basic_science_lab_1"); // starting tech
    Assert.True(Assert.Single(physics.Repeatables).IsResearched); // apart from tier 5
    Assert.Equal("Blue Lasers", physics.Current!.Name);
    Assert.Null(progress.Areas.Single(a => a.Area == "society").Current);
    Assert.Equal(2, progress.Researched);
    Assert.Equal(5, progress.Total);
    Assert.Equal(30, physics.Monthly);
    Assert.Equal(120, physics.Stored);
    Assert.Equal(15, progress.Areas.Single(a => a.Area == "society").Stored);
  }

  [Fact]
  public void Lists_research_with_the_economy()
  {
    var research = Build().ResearchEconomy;

    Assert.Equal(new[] { "Physics", "Society", "Engineering" }, research.Select(r => r.Label));
    Assert.Equal(30, research[0].Net);
    Assert.Equal(120, research[0].Stockpile);
    Assert.Equal(30, research[0].NetChange); // the previous save had no research
  }

  [Fact]
  public void Leaves_the_research_view_out_without_reference_data() =>
    Assert.Null(Build().ResearchProgress);

  [Theory]
  [InlineData(950, "950")]
  [InlineData(12.34, "12.3")]
  [InlineData(1250, "1.3k")]
  [InlineData(48000, "48k")]
  [InlineData(2_500_000, "2.5M")]
  public void Formats_numbers_compactly(double value, string expected) =>
    Assert.Equal(expected, BoardBuilder.Compact(value));
}
