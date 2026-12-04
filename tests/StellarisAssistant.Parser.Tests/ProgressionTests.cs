using StellarisAssistant.Parser.GameData;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Tests;

/// <summary>Research, traditions, species, galaxy settings, projects and espionage.</summary>
public class ProgressionTests
{
  private const string Gamestate = """
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Sildoran Commonwealth" literal=yes }
        tech_status={
          physics_queue={ { technology="tech_lasers_2" progress=120 date="2210.01.01" } }
          society_queue={ { special_project=55 progress=10 } }
          engineering_queue={ }
          alternatives={ physics={ "tech_shields_1" } society={ } engineering={ "tech_robotic_workers" } }
          technology="tech_lasers_1" technology="tech_mining_1"
          stored_techpoints={ 100 250 75 }
        }
        budget={ current_month={ balance={ planet_jobs={ physics_research=40 society_research=30 engineering_research=20 } } } }
        tradition_categories={ "tradition_discovery" "tradition_expansion" }
        traditions={ "tr_discovery_adopt" "tr_discovery_to_boldly_go" "tr_discovery_science_division" "tr_discovery_finish" "tr_expansion_adopt" "tr_expansion_colonization_fever" }
        ascension_perks={ "ap_technological_ascendancy" }
        owned_species_refs={ 10 11 }
        modules={ standard_species_rights_module={
          default={ citizenship="citizenship_residence" living_standard="living_standard_normal" }
          primary={ species_index=10 citizenship="citizenship_full" living_standard="living_standard_good" }
          species_rights={ { species_index=11 citizenship="citizenship_limited" } }
        } }
        events={
          special_project={ id=55 special_project="SURVEY_RUINS_PROJECT" status="in_progress" days_left=42 }
          special_project={ id=56 convert_to=11 species={ { planet=21 } } }
          event_chain={ event_chain="zroni_chain" counter={ clues=3 } }
        }
        government={ council_agenda="agenda_unity" council_agenda_progress=0.4 }
      }
      3={ name={ key="Reyenne" literal=yes } }
    }
    species_db={
      10={ name={ key="Sildoran" literal=yes } class="MAM" traits={ trait="trait_rapid_breeders" trait="trait_docile" } }
      11={ name={ key="Servitor" literal=yes } class="ROBOT" traits={ trait="trait_robotic" } }
    }
    colony={ 21={ carrier={ reference=7 } } }
    planets={ planet={ 7={ name={ key="Old Alvania" literal=yes } } } }
    galaxy={ template="huge" shape="spiral_2" difficulty="ensign" num_empires=9 habitability=1.5 logistics_planet_deficit_costs=0.5 ironman=yes mid_game_start=200 end_game_start=250 }
    spy_networks={ 1={ owner=0 target=3 power=12 formed="2215.01.01" } 2={ owner=3 target=0 } }
    """;

  private static readonly LocalisationTable Text = LocalisationTable.FromYaml("""
    l_english:
     tech_lasers_2:0 "Blue Lasers"
     SURVEY_RUINS_PROJECT:0 "Survey the Ruins"
     tr_discovery_adopt:0 "Discovery"
     zroni_chain_title:0 "The Zroni Mystery"
    """);

  private static SaveContext Context() =>
    new(SaveGame.FromText(Gamestate), Text, GameFiles.FromText(string.Empty, string.Empty, "tech_lasers_2 = {\n\tarea = physics\n}\n"));

  [Fact]
  public void Reads_research_queues_options_and_points()
  {
    var research = Context().GetResearch();

    Assert.Equal("Blue Lasers", research.Queues[0].Name);
    Assert.Equal(120, research.Queues[0].Progress);
    Assert.True(research.Queues[1].IsSpecialProject);
    Assert.Equal("Survey the Ruins", research.Queues[1].Name);
    Assert.Single(research.Options["physics"]);
    Assert.Equal(new[] { "tech_lasers_1", "tech_mining_1" }, research.CompletedKeys);
    Assert.Equal(250, research.Stored["society"]);
    Assert.Equal(40, research.Monthly["physics"]);
  }

  [Fact]
  public void Looks_up_tech_areas_from_the_game_files()
  {
    var context = Context();

    Assert.Equal("physics", context.TechArea("tech_lasers_2"));
    Assert.Equal("other", context.TechArea("tech_unknown"));
  }

  [Fact]
  public void Groups_traditions_by_tree()
  {
    var traditions = Context().GetTraditions();

    var discovery = traditions.Trees[0];
    Assert.Equal("Discovery", discovery.Name);
    Assert.Equal(2, discovery.Picked.Count);
    Assert.Equal(2, discovery.PickedKeys!.Count);
    Assert.All(discovery.PickedKeys, key => Assert.StartsWith("tr_discovery_", key));
    Assert.True(discovery.IsFinished);
    Assert.Single(traditions.Trees[1].Picked);
    Assert.False(traditions.Trees[1].IsFinished);
    Assert.Equal(new[] { "ap_technological_ascendancy" }, traditions.AscensionPerkKeys);
  }

  [Fact]
  public void Reads_species_with_their_own_rights()
  {
    var species = Context().GetSpecies();

    Assert.Equal(new[] { "Sildoran", "Servitor" }, species.Select(s => s.Name));
    Assert.Equal("Citizenship Full", species[0].Rights["citizenship"]);
    Assert.Equal("Citizenship Limited", species[1].Rights["citizenship"]);
    Assert.Equal("Mammalian", species[0].Class);
    Assert.Equal("Robot", species[1].Class);
    Assert.Equal(new[] { "trait_rapid_breeders", "trait_docile" }, species[0].TraitKeys);
    Assert.Equal("Citizenship Residence", Context().DefaultRights()["citizenship"]);
  }

  [Fact]
  public void Reads_galaxy_settings()
  {
    var galaxy = Context().GetGalaxySettings();

    Assert.Equal("Huge", galaxy.Size);
    Assert.Equal(9, galaxy.Empires);
    Assert.Equal(1.5, galaxy.Habitability);
    Assert.Equal(0.5, galaxy.PlanetDeficitCosts);
    Assert.Equal(1, galaxy.Technology);
    Assert.True(galaxy.IsIronman);
    Assert.Equal(2400, galaxy.MidGameYear);
  }

  [Fact]
  public void Reads_projects_event_chains_and_the_council_agenda()
  {
    var projects = Context().GetProjects();

    Assert.Equal("Survey the Ruins", projects.SpecialProjects[0].Name);
    Assert.Equal(42, projects.SpecialProjects[0].DaysLeft);
    Assert.Equal("Species conversion → Servitor on Old Alvania", projects.SpecialProjects[1].Name);
    Assert.Equal("available", projects.SpecialProjects[1].Status);
    Assert.Equal("The Zroni Mystery", projects.EventChains[0].Name);
    Assert.Equal("3", projects.EventChains[0].Counters["Clues"]);
    Assert.Equal("3", projects.EventChains[0].CounterKeys["clues"]);
    Assert.Equal(0.4, projects.CouncilAgendaProgress);
  }

  [Fact]
  public void Lists_only_the_players_spy_networks()
  {
    var network = Assert.Single(Context().GetSpyNetworks());

    Assert.Equal(12, network.Level);
    Assert.True(network.IsActive);
  }
}
