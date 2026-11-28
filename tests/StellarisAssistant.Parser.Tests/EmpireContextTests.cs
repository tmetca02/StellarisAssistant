using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Tests;

/// <summary>Fleets, starbases, leaders, sectors and diplomacy, from one small save.</summary>
public class EmpireContextTests
{
  private const string Gamestate = """
    date="2261.03.01"
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Borg Collective" literal=yes }
        capital=21 ruler=700
        owned_planets={ 21 22 }
        owned_leaders={ 700 701 702 703 704 }
        fleets_manager={ owned_fleets={ { fleet=100 } { fleet=101 } { fleet=102 } } }
        relations_manager={
          relation={ country=3 communications=yes relation_current=-20 threat=40 defensive_pact=yes envoy=703 }
          relation={ country=4 communications=no }
        }
      }
      3={ name={ key="Reyenne Alliance" literal=yes } type="default" military_power=60000
          government={ authority="auth_democratic" } ethos={ ethic="ethic_xenophile" }
          relations_manager={ relation={ country=0 relation_current=55 trust=30 } } }
      4={ name={ key="Hidden Empire" literal=yes } type="default" }
    }
    leaders={
      700={ name={ key="Unimatrix" literal=yes } class="official" level=5 age=40 date="2251.03.01" }
      701={ name={ key="Admiral" literal=yes } class="commander" level=3 traits="leader_trait_aggressive" location={ type="fleet" id=100 } }
      702={ name={ key="Explorer" literal=yes } class="scientist" location={ type="ship" id=500 } }
      703={ name={ key="Diplomat" literal=yes } class="envoy" }
      704={ name={ key="Idle" literal=yes } class="scientist" }
      705={ name={ key="Overseer" literal=yes } class="official" }
    }
    council_positions={ council_positions={ { country=0 leader=704 type="councilor_research" } } }
    fleet={
      100={ name={ key="Cube Fleet" literal=yes } ship_class="shipclass_military" military_power=48000 ships={ 501 }
            movement_manager={ coordinate={ origin=3 } } }
      101={ name={ key="Probe" literal=yes } ship_class="shipclass_science_ship" ships={ 500 }
            movement_manager={ coordinate={ origin=4294967295 } target_coordinate={ origin=5 } } }
      102={ name={ key="Station" literal=yes } ship_class="shipclass_starbase" military_power=9000 ships={ 502 } }
    }
    ships={
      500={ fleet=101 }
      501={ fleet=100 name={ key="Cube 1" literal=yes } hitpoints=900 max_hitpoints=1000 ship_design_implementation={ design=800 } }
      502={ fleet=102 }
    }
    ship_design={ 800={ name={ key="Assimilation Cube" literal=yes }
      growth_stages={ { ship_size="battleship" section={ component={ slot="LARGE_GUN_01" template="LARGE_LASER" } component={ slot="AUX_UTILITY_1" template="SHIELD_BOOSTER" } } required_component="REACTOR_3" } } } }
    starbase_mgr={ starbases={ 900={ station=502 level="starbase_level_citadel" modules={ "shipyard" } buildings={ "anchorage" } } } }
    galactic_object={
      3={ name={ key="Dekron" literal=yes } starbases={ 900 } }
      5={ name={ key="Kiram" literal=yes } }
      6={ name={ key="Frontier" literal=yes } }
    }
    sectors={
      0={ owner=0 type="core_sector" systems={ 3 } local_capital=21 }
    }
    colony={ 21={ carrier={ reference=7 } governor=705 } 22={ carrier={ reference=8 } } }
    planets={ planet={ 7={ name={ key="Dekron Prime" literal=yes } coordinate={ origin=3 } } 8={ name={ key="Edge" literal=yes } coordinate={ origin=6 } } } }
    first_contacts={ contacts={ 1={ owner=0 country=4 status="in_progress" stage="first_contact_stage_2" clues=12 leader=704 } } }
    trade_deal={
      1={ date="2255.01.01" length=10 first={ country=0 monthly_resources={ energy=20 } } second={ country=3 monthly_resources={ alloys=5 } } }
      2={ date="2240.01.01" length=10 first={ country=0 monthly_resources={ food=5 } } second={ country=3 } }
    }
    """;

  private static SaveContext Context() => new(SaveGame.FromText(Gamestate), LocalisationTable.Empty);

  [Fact]
  public void Lists_fleets_without_starbases()
  {
    var fleets = Context().GetFleets();

    Assert.Equal(new[] { "Cube Fleet", "Probe" }, fleets.Select(f => f.Name));
    Assert.Equal("Admiral", fleets[0].Commander);
    Assert.Equal("Dekron", fleets[0].Location);
    Assert.Equal("in transit to Kiram", fleets[1].Location);
    Assert.True(fleets[0].IsMilitary);
    Assert.False(fleets[1].IsMilitary);
  }

  [Fact]
  public void Reads_a_ship_design()
  {
    var ship = Context().GetShip("501")!;

    Assert.Equal("Assimilation Cube", ship.Design);
    Assert.Equal(900, ship.Hull);
    Assert.Single(ship.Weapons);
    Assert.Equal(2, ship.Utilities.Count);
  }

  [Fact]
  public void Reads_starbases()
  {
    var starbase = Assert.Single(Context().GetStarbases());

    Assert.Equal("Dekron", starbase.System);
    Assert.Equal("starbase_level_citadel", starbase.LevelKey);
    Assert.Equal(9000, starbase.MilitaryPower);
    Assert.False(starbase.IsOutpost);
  }

  [Fact]
  public void Resolves_leader_assignments()
  {
    var leaders = Context().GetLeaders().ToDictionary(l => l.Name);

    Assert.True(leaders["Unimatrix"].IsRuler);
    Assert.Equal(50, leaders["Unimatrix"].Age);
    Assert.Equal("Fleet: Cube Fleet", leaders["Admiral"].Assignment);
    Assert.Equal("Science ship: Probe", leaders["Explorer"].Assignment);
    Assert.Equal("Envoy to Reyenne Alliance", leaders["Diplomat"].Assignment);
    Assert.Equal("First contact in progress", leaders["Idle"].Assignment);
    Assert.Equal("Research", leaders["Idle"].Council);
    Assert.Equal("Aggressive", leaders["Admiral"].Traits[0]);
  }

  [Fact]
  public void Puts_the_ruler_then_the_council_first()
  {
    var leaders = Context().GetLeaders();

    Assert.Equal("Unimatrix", leaders[0].Name);
    Assert.Equal("Idle", leaders[1].Name);
  }

  [Fact]
  public void Groups_colonies_by_sector()
  {
    var context = Context();
    var sectors = context.GetSectors();

    Assert.Equal(new[] { "Dekron Sector", "Unsectored" }, sectors.Select(s => s.Name));
    Assert.True(sectors[0].IsCore);
    Assert.Equal("Overseer", sectors[0].Governor);
    Assert.True(sectors[1].IsUnsectored);
    Assert.Equal("Dekron Sector", context.SectorOfColony("21"));
    Assert.Equal("Unsectored", context.SectorOfColony("22"));
  }

  [Fact]
  public void Hides_empires_until_first_contact_is_complete()
  {
    var context = Context();

    Assert.Equal("Reyenne Alliance", context.CountryName("3"));
    Assert.Equal("Unknown empire", context.CountryName("4"));
    Assert.Equal("Unknown empire", Assert.Single(context.GetFirstContacts()).Country);
  }

  [Fact]
  public void Reads_neighbors_with_their_opinion_of_us()
  {
    var neighbor = Assert.Single(Context().GetNeighbors());

    Assert.Equal("Reyenne Alliance", neighbor.Name);
    Assert.Equal(55, neighbor.Opinion);
    Assert.Equal(30, neighbor.Trust);
    Assert.Equal(-20, neighbor.OurOpinion);
    Assert.Contains("Defensive Pact", neighbor.Agreements);
    Assert.Equal("Superior", Diplomacy.CompareStrength(40000, neighbor.MilitaryPower));
  }

  [Fact]
  public void Lists_only_active_trade_deals()
  {
    var deal = Assert.Single(Context().GetTradeDeals());

    Assert.Equal(20, deal.Give["energy"]);
    Assert.Equal(5, deal.Get["alloys"]);
  }

  [Theory]
  [InlineData("2251.03.01", "2261.03.01", 10)]
  [InlineData("2251.03.02", "2261.03.01", 9)]
  [InlineData("2265.01.01", "2261.03.01", 0)]
  public void Counts_whole_years_between_dates(string from, string to, int years)
  {
    Assert.True(GameDate.TryParse(from, out var start));
    Assert.True(GameDate.TryParse(to, out var end));
    Assert.Equal(years, start.YearsUntil(end));
  }
}
