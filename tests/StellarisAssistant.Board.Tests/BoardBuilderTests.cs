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
        }
      }
      3={ name={ key="Reyenne Alliance" literal=yes } type="default" military_power=1500
          relations_manager={ relation={ country=0 relation_current=-40 } } }
      4={ name={ key="Pari Systems" literal=yes } type="default" military_power=5000
          relations_manager={ relation={ country=0 relation_current=60 } } }
      5={ name={ key="Prism" literal=yes } type="crystal" military_power=9000
          relations_manager={ relation={ country=0 relation_current=-25 } } }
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
  public void Lists_only_unfriendly_empires_as_threats()
  {
    var threat = Assert.Single(Build().Threats);

    // Pari is stronger but friendly; Prism is space fauna; Reyenne is a rival, dislikes us and is stronger.
    Assert.Equal("Reyenne Alliance", threat.Name);
    Assert.Equal(1.5, threat.Ratio);
    Assert.StartsWith("Rival", threat.Reason);
  }

  [Fact]
  public void Puts_pacts_and_rivals_first_in_diplomacy()
  {
    var diplomacy = Build().Diplomacy;

    Assert.Equal(2, diplomacy.Count);
    Assert.All(diplomacy, d => Assert.NotEmpty(d.Agreements));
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
    Assert.Empty(board.Sectors.SelectMany(s => s.Planets).Single(p => p.Name == "Vex").Flags.Where(f => f.Severity > FlagSeverity.Info));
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
