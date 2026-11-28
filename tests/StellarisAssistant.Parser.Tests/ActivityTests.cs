using StellarisAssistant.Parser.GameData;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Tests;

/// <summary>Civilian ships, situations, the Galactic Community, sites, ideologies and the Grand Archive.</summary>
public class ActivityTests
{
  private const string Gamestate = """
    date="2240.06.01"
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Sildoran Commonwealth" literal=yes }
        owned_leaders={ 1 2 }
        relations_manager={ relation={ country=3 communications=yes } }
        fleets_manager={ owned_fleets={ { fleet=100 } { fleet=101 } { fleet=102 } { fleet=103 } } }
        modules={ standard_ideology_module={
          adopted_ideology=7 value=320 pending_levels=1
          stage_durations={ { start=0 end=250 } { start=250 end=500 } { start=500 end=1000 } }
          past_monthly_strength_values={ 300 310 320 }
          past_monthly_strength_momenta={ 8 10 }
        } }
        budget={ current_month={
          income={ specimen_exhibits={ unity=12 } planet_jobs={ energy=100 } }
          balance={ adopted_ideology={ influence=-1.5 } }
        } }
      }
      3={ name={ key="Reyenne" literal=yes } }
    }
    leaders={
      1={ name={ key="Sana" literal=yes } class="scientist" location={ type="ship" id=500 } }
      2={ name={ key="Oru" literal=yes } class="official" }
    }
    ships={ 500={ fleet=100 } 900={ fleet=103 } }
    fleet={
      100={ name={ key="Explorer" literal=yes } ship_class="shipclass_science_ship"
        movement_manager={ coordinate={ origin=40 } }
        current_order={ survey_planet_order={ deposit_holder={ id=7 } } }
        order={ move_order={ coordinate={ origin=41 } } survey_planet_order={ planet=8 } } }
      101={ name={ key="Builder" literal=yes } ship_class="shipclass_constructor" movement_manager={ coordinate={ origin=40 } } }
      102={ name={ key="Lancers" literal=yes } ship_class="shipclass_military" }
      103={ name={ key="Home Station" literal=yes } ship_class="shipclass_starbase" }
    }
    galactic_object={ 40={ name={ key="Sildor" literal=yes } starbases={ 60 } } 41={ name={ key="Vex" literal=yes } } }
    starbase_mgr={ starbases={ 60={ station=900 } } }
    planets={ planet={
      7={ name={ key="Sildor II" literal=yes } coordinate={ origin=40 } surveyed_by={ 0 } }
      8={ name={ key="Vex I" literal=yes } coordinate={ origin=41 } }
    } }
    situations={ situations={ 1={ country=0 type="situation_energy_deficit" stage="stage_1" progress=35 last_month_progress=-2 } 2={ country=3 type="other" } } }
    galactic_community={ members={ 0 3 } council={ 3 } emergency_fund=200 }
    archaeological_sites={ sites={
      1={ type="site_zroni_ruins" location={ type=0 id=7 } difficulty=3 clues=2 completed={ { country=0 } } excavator_fleet=4294967295 }
      2={ type="site_hidden" location={ type=0 id=8 } difficulty=1 }
    } }
    astral_rifts={ rifts={ 1={ name={ key="The Fold" literal=yes } owner=0 status="unexplored" coordinate={ origin=41 } } 2={ owner=3 } } }
    ideologies={ ideologies={ 7={
      type="spiritualist" origin=3 custodian=0
      name={ key="Sildor|||vowel_ended:ism" literal=yes }
      adopting_countries={ 0 3 } advocates={ 2 }
      affected_systems={ 40 41 }
      affected_empires={ 0={ faction=9 } }
      emitters={ { emitter={ scope=colony id=21 } reach=40 } { emitter={ scope=megastructure id=5 } reach=90 } }
      tenet_info={ { tenet=11 cooldown="2250.01.01" } }
    } } }
    tenets={ 11={ type="tenet_devotion" tier=1 } }
    pop_factions={ 9={ name={ key="Order of Sildorism" literal=yes } } }
    colony={ 21={ carrier={ reference=7 } } }
    megastructures={
      5={ type="galactic_halls_2_spiritualist" planet=7 modules={ { type="galactic_hall_module_reverence" construction_date="2235.01.01" } } }
      6={ type="grand_archive_1" owner=0 planet=7 }
    }
    exhibits={
      1={ owner=0 activated=yes specimen={ specimen="tiyanki_matriarch" origin="country.3.name" date_added="2230.01.01" } }
      2={ owner=0 exhibit_state=none specimen={ specimen="tiyanki_matriarch" origin="country.3.name" date_added="2230.01.01" } }
      3={ owner=3 specimen={ specimen="other" } }
    }
    """;

  private const string Specimens = """
    tiyanki_matriarch = {
      type = fauna
      inline_script = { script = x RARITY = rare }
      triggered_country_modifier = { potential = { is_gestalt = no } country_unity_produces_mult = 0.05 }
      triggered_country_modifier = { potential = { is_gestalt = yes } country_minerals_produces_mult = 0.05 }
      resources = { produces = { unity = 2 } }
    }
    """;

  private static readonly LocalisationTable Text = LocalisationTable.FromYaml("""
    l_english:
     situation_energy_deficit:0 "Energy Deficit"
     site_zroni_ruins:0 "Zroni Ruins"
     tenet_devotion:0 "Devotion"
     specimen_tiyanki_matriarch_name:0 "Tiyanki Matriarch"
     mod_country_unity_produces_mult:0 "Unity"
    """);

  private static SaveContext Context() =>
    new(SaveGame.FromText(Gamestate), Text, GameFiles.FromText(string.Empty, string.Empty, specimens: Specimens));

  [Fact]
  public void Lists_civilian_ships_with_orders()
  {
    var ships = Context().GetCivilianShips();

    Assert.Equal(2, ships.Count);
    var explorer = ships[0];
    Assert.Equal("Science", explorer.Class);
    Assert.Equal("Sana", explorer.Leader);
    Assert.Equal("Survey Sildor II (Sildor)", explorer.Doing);
    Assert.True(explorer.IsSurveying);
    Assert.Equal(2, explorer.Queued);
    Assert.Equal("Move to Vex", explorer.Next);
    Assert.True(ships[1].IsIdle);
  }

  [Fact]
  public void Reads_only_the_players_situations()
  {
    var situation = Assert.Single(Context().GetSituations());

    Assert.Equal("Energy Deficit", situation.Name);
    Assert.Equal(35, situation.Progress);
    Assert.Equal(-2, situation.LastMonthProgress);
  }

  [Fact]
  public void Reads_the_galactic_community()
  {
    var community = Context().GetGalacticCommunity();

    Assert.True(community.IsFormed);
    Assert.True(community.IsMember);
    Assert.False(community.IsOnCouncil);
    Assert.Equal(new[] { "us", "Reyenne" }, community.Members);
    Assert.Equal("200", community.Details["Emergency Fund"]);
  }

  [Fact]
  public void Shows_only_sites_and_rifts_the_player_knows_about()
  {
    var context = Context();

    var site = Assert.Single(context.GetArchaeologySites());
    Assert.Equal("Zroni Ruins", site.Name);
    Assert.Equal("Sildor II (Sildor)", site.Location);
    Assert.Equal(1, site.StagesDoneByUs);
    Assert.False(site.IsBeingExcavated);

    var rift = Assert.Single(context.GetAstralRifts());
    Assert.Equal("The Fold", rift.Name);
    Assert.Equal("Vex", rift.System);
  }

  [Fact]
  public void Reads_ideologies_with_halls_tenets_and_reach()
  {
    var ideology = Assert.Single(Context().GetIdeologies());

    Assert.Equal("Sildorism", ideology.Name);
    Assert.Equal("Reyenne", ideology.Origin);
    Assert.Equal(2, ideology.Systems);
    Assert.Equal(1, ideology.SystemsOurs);
    Assert.Equal("Galactic Hall (over Sildor II)", ideology.Emitters[0].Source);
    Assert.Equal("Sildor II", ideology.Emitters[1].Source);
    Assert.Equal("Devotion", Assert.Single(ideology.Tenets).Name);

    var hall = Assert.Single(ideology.Halls);
    Assert.Equal("2", hall.Tier);
    Assert.Equal("spiritualist", hall.Ethic);
    Assert.Single(hall.Chambers);
  }

  [Fact]
  public void Reads_the_players_ideology_state()
  {
    var state = Context().GetIdeologyState()!;

    Assert.Equal(2, state.Stage);
    Assert.Equal(500, state.StageEnd);
    Assert.Equal(1000, state.MaxStrength);
    Assert.Equal(10, state.Momentum);
    Assert.Equal(18, state.MonthsToNextStage);
    Assert.Equal(-1.5, state.InfluenceUpkeep);
  }

  [Fact]
  public void Gives_advocates_their_assignment()
  {
    var oru = Context().GetLeaders().Single(l => l.Name == "Oru");

    Assert.Equal("Advocate of Sildorism", oru.Assignment);
  }

  [Fact]
  public void Reads_the_grand_archive_and_drops_leftover_storage_entries()
  {
    var archive = Context().GetGrandArchive();

    Assert.True(archive.IsBuilt);
    Assert.Contains("specimen_exhibits", archive.Income.Keys);

    var exhibit = Assert.Single(archive.Exhibits);
    Assert.Equal("Tiyanki Matriarch", exhibit.Name);
    Assert.Equal("Reyenne", exhibit.Origin);
    Assert.Equal("Rare", exhibit.Rarity);
    Assert.True(exhibit.OnDisplay);
    Assert.Equal(new[] { "Unity +2/mo", "Unity +5%" }, exhibit.Effects);
  }
}
