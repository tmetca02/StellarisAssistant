using StellarisAssistant.Parser.GameData;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Tests;

public class PlanetTests
{
  private const string Gamestate = """
    date="2208.01.01"
    player={ { name="unnamed" country=0 } }
    country={ 0={
      name={ key="Borg Collective" literal=yes }
      capital=21
      owned_planets={ 21 22 }
      budget={ current_month={
        income={ country_base={ energy=20 minerals=5 } }
        expenses={ planet_resource_deficit={ trade=1.5 } }
      } }
    } }
    colony={
      21={
        carrier={ reference=7 }
        designation="col_capital"
        stability=62.5 amenities=40 amenities_usage=35 free_amenities=5
        total_housing=300 housing_usage=280 free_housing=20
        num_sapient_pops=6100 governor=900
        districts={ 31 }
        pop_jobs={ 41 42 43 }
        pop_groups={ 51 }
        favorite_jobs={ worker="miner" }
        produces={ minerals=60 energy=10 }
        upkeep={ energy=30 }
        profits={ minerals=60 energy=-30 food=-4 }
        last_month_growth_data={
          growth_and_size={ growth=12.5 }
          current_month_growth_details={ key="GROWTH_CAT_NATURAL_GROWTH" value=10 key="GROWTH_CAT_IMMIGRATION" value=2.5 }
          species={ key=60 value={ categories={ key="worker" value={ month_start_size=4000 growth=8 } } } }
        }
      }
      22={
        carrier={ reference=8 }
        profits={ alloys=-2 }
        current_month_growth_data={ current_month_growth_details={ key="GROWTH_CAT_COLONIZATION" value=1 } }
      }
      23={
        carrier={ reference=8 }
        colonizing_species=60
        last_month_growth_data={ growth_and_size={ } current_month_growth_details={ } }
      }
      24={ carrier={ reference=9 } last_month_growth_data={ growth_and_size={ } current_month_growth_details={ } } }
      25={ carrier={ reference=10 } last_month_growth_data={ growth_and_size={ } current_month_growth_details={ } } }
    }
    planets={ planet={
      7={ name={ key="Unimatrix Prime" literal=yes } planet_class="pc_machine" planet_size=25 coordinate={ origin=3 }
          deposits={ 71 72 } build_queue=81
          timed_modifier={ items={ { modifier="planet_meditation_mind" days=100 } } } }
      8={ name={ key="Grid 7" literal=yes } planet_class="pc_habitat" planet_size=8 }
      9={ name={ key="Navi Prime" literal=yes } planet_class="pc_continental" planet_size=15 colonize_date="2209.11.01" }
      10={ name={ key="Old Colony" literal=yes } planet_class="pc_continental" planet_size=15 colonize_date="2201.03.01" }
    } }
    galactic_object={ 3={ name={ key="Kethis" literal=yes } } }
    leaders={ 900={ name={ key="Overseer" literal=yes } } }
    districts={ 31={ type="district_generator" level=4 zones={ 32 } } }
    zones={ 32={ type="zone_mining" buildings={ 33 34 } } }
    buildings={ 33={ type="building_mining_network" } 34={ type="building_holo_museum" disabled=yes } }
    pop_jobs={
      41={ type="miner" max_workforce=500 workforce=400 pop_groups={ { pop_group=51 } } }
      42={ type="technician" max_workforce=200 workforce=200 }
      43={ type="maintenance_drone" workforce=50 }
    }
    pop_groups={ 51={ key={ species=60 category="worker" } size=650 last_month_growth=8 habitability=1 } }
    species_db={ 60={ name={ key="Drone" literal=yes } } }
    deposit={ 71={ type="d_minerals_5" } 72={ type="d_toxic_kelp" } }
    construction={
      item_mgr={ items={
        91={ queue=81 progress=10 progress_needed=100 buildable_district={ district="district_generator" } resources={ minerals=300 } }
        92={ queue=81 progress=0 progress_needed=50 buildable_planet_building={ building="building_holo_museum" } }
        93={ queue=99 progress=0 progress_needed=1 buildable_zone={ zone="zone_other" } }
      } }
      queue_mgr={ queues={ 81={ items={ 92 91 } } } }
    }
    """;

  private static readonly LocalisationTable Text = LocalisationTable.FromYaml("""
    l_english:
     building_holo_museum:0 "Holo-Museum"
     job_miner:0 "Miner"
    """);

  private static readonly GameFiles Files = GameFiles.FromText(
    popJobs: "technician = {\n\tcategory = specialist\n}\n",
    deposits: "d_toxic_kelp = {\n\tcategory = deposit_cat_blockers\n}\nd_minerals_5 = {\n\tcategory = deposit_cat_minerals\n}\n");

  private static SaveContext Context() => new(SaveGame.FromText(Gamestate), Text, Files);

  [Fact]
  public void Joins_the_colony_with_its_planet()
  {
    var planet = Context().GetPlanet("21")!;

    Assert.Equal("7", planet.PlanetId);
    Assert.Equal("Unimatrix Prime", planet.Name);
    Assert.Equal("pc_machine", planet.ClassKey);
    Assert.Equal(25, planet.Size);
    Assert.Equal("Kethis", planet.System);
    Assert.True(planet.IsCapital);
    Assert.Equal("Overseer", planet.Governor);
    Assert.Equal(62.5, planet.Stability);
    Assert.Equal(6100, planet.Pops);
  }

  [Fact]
  public void Reads_districts_zones_and_buildings()
  {
    var district = Assert.Single(Context().GetPlanet("21")!.Districts);

    Assert.Equal(4, district.Level);
    var zone = Assert.Single(district.Zones);
    Assert.Equal(2, zone.Buildings.Count);
    Assert.True(zone.Buildings[1].IsDisabled);
    Assert.Equal(1, Context().GetPlanet("21")!.HoloMuseums);
  }

  [Fact]
  public void Reads_jobs_strata_and_priorities()
  {
    var planet = Context().GetPlanet("21")!;

    Assert.Equal(new[] { "miner", "technician" }, planet.Jobs.Select(j => j.Key));
    Assert.Equal(100, planet.VacantJobs);
    Assert.Equal(50, planet.Civilians);
    Assert.Equal("Maintenance Drone", planet.IdleJob); // no cap, so not counted as vacant
    // Miners from the pop group working them; technicians from the game's job definitions.
    Assert.Equal(new[] { "Specialist", "Worker" }, planet.JobsByStratum.Select(s => s.Stratum));
    Assert.Equal("Miner", planet.JobPriorities["Worker"]);
  }

  [Fact]
  public void Reads_growth_pops_and_output()
  {
    var planet = Context().GetPlanet("21")!;

    Assert.Equal(12.5, planet.Growth);
    Assert.Equal(new[] { "Natural Growth", "Immigration" }, planet.GrowthSources.Select(s => s.Source));
    Assert.Equal("Drone", Assert.Single(planet.GrowthBySpecies).Species);
    Assert.Equal("Drone", Assert.Single(planet.PopGroups).Species);
    var minerals = Assert.Single(planet.OutputPerHundredWorkers, o => o.Resource == "minerals");
    Assert.Equal(15, minerals.PerHundredWorkers);
  }

  [Fact]
  public void Splits_deposits_from_blockers_and_reads_modifiers()
  {
    var planet = Context().GetPlanet("21")!;

    Assert.Single(planet.Deposits);
    Assert.Single(planet.Blockers);
    Assert.True(planet.HasMeditation);
  }

  [Fact]
  public void Lists_the_build_queue_in_game_order()
  {
    var queue = Context().GetPlanet("21")!.BuildQueue;

    Assert.Equal(new[] { "Holo-Museum", "Generator" }, queue.Select(q => q.What));
    Assert.Equal(300, queue[1].Cost["minerals"]);
  }

  [Fact]
  public void Flags_colonies_still_being_settled()
  {
    Assert.True(Context().GetPlanet("22")!.IsColonizing);
    Assert.False(Context().GetPlanet("21")!.IsColonizing);

    // 4.6: colonizing_species is set until the colony completes, with empty growth details.
    Assert.True(Context().GetPlanet("23")!.IsColonizing);

    // 4.6: neither marker, but the planet's colonize_date (when it completes) is still ahead.
    Assert.True(Context().GetPlanet("24")!.IsColonizing);
    Assert.False(Context().GetPlanet("25")!.IsColonizing);
  }

  [Fact]
  public void Estimates_deficit_charges_with_the_capital_offset()
  {
    var report = Context().GetDeficits();

    var capital = report.Planets.Single(p => p.IsCapital);
    Assert.Equal(20, capital.Offset["energy"]);
    Assert.Equal(10, capital.Shortfall["energy"]);
    Assert.Equal(4, capital.Shortfall["food"]);
    Assert.Equal(10 * 0.125 + 4 * 0.125, capital.Charge);

    var habitat = report.Planets.Single(p => !p.IsCapital);
    Assert.Equal(1.0, habitat.Charge);
    Assert.Equal(1.5, report.GameCharge);
    Assert.Equal(1, report.CostMultiplier);
  }

  [Fact]
  public void Applies_the_galaxy_deficit_cost_setting()
  {
    var save = SaveGame.FromText(Gamestate + "\ngalaxy={ logistics_planet_deficit_costs=0.5 }");
    var report = new SaveContext(save, Text, Files).GetDeficits();

    Assert.Equal(0.5, report.CostMultiplier);
    Assert.Equal(0.5, report.Planets.Single(p => !p.IsCapital).Charge);
  }
}
