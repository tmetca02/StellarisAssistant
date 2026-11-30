using StellarisAssistant.Core;
using StellarisAssistant.Parser.GameData;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Seeder.Tests;

public sealed class ReferenceExtractorTests : IDisposable
{
  private readonly string _root = Path.Combine(Path.GetTempPath(), "sa-seed-" + Guid.NewGuid().ToString("N"));

  public ReferenceExtractorTests()
  {
    Write("common/traits/04_species_traits.txt", """
      trait_intelligent = { cost = 2 opposites = { "trait_erudite" } allowed_archetypes = { BIOLOGICAL LITHOID } }
      leader_trait_genius = { leader_class = { scientist } }
      """);
    Write("common/governments/civics/00_civics.txt", """
      civic_technocracy = { potential = { authority = { NOT = { value = auth_corporate } } } }
      civic_old = { cost = 2 playable = { always = no } }
      """);
    Write("common/governments/civics/00_origins.txt", "origin_default = { is_origin = yes }\n");
    Write("common/ethics/00_ethics.txt", "ethic_materialist = { cost = 1 category = \"spi\" }\nethic_categories = { }\n");
    Write("common/governments/authorities/00_authorities.txt", "auth_democratic = { has_heir = no }\n");
    Write("common/technology/00_tech.txt", "tech_lasers_1 = { area = physics tier = 0 prerequisites = { } }\n");
  }

  private List<ReferenceItem> Extract()
  {
    var text = LocalisationTable.FromYaml("""
      l_english:
       trait_intelligent:0 "Intelligent"
       trait_intelligent_desc:0 "This species is §Yhighly§! intelligent."
       civic_technocracy:0 "Technocracy"
      """);
    return new ReferenceExtractor(new DefinitionReader(_root), text).Extract().ToList();
  }

  [Fact]
  public void Sorts_definitions_into_kinds()
  {
    var items = Extract();

    Assert.Equal(new[] { "trait_intelligent" }, items.Where(i => i.Kind == RefKind.SpeciesTrait).Select(i => i.Key));
    Assert.Equal(RefKind.Origin, items.Single(i => i.Key == "origin_default").Kind);
    Assert.Equal(new[] { "ethic_materialist" }, items.Where(i => i.Kind == RefKind.Ethic).Select(i => i.Key));
    Assert.Single(items, i => i.Kind == RefKind.Authority);
    Assert.Single(items, i => i.Kind == RefKind.Technology);
  }

  [Fact]
  public void Names_describes_and_details_each_item()
  {
    var trait = Extract().Single(i => i.Key == "trait_intelligent");

    Assert.Equal("Intelligent", trait.Name);
    Assert.Equal("This species is highly intelligent.", trait.Description);
    Assert.Equal(2, (double)trait.Details["cost"]!);
    Assert.Equal("BIOLOGICAL", (string?)trait.Details["allowed_archetypes"]![0]);
    Assert.NotNull(trait.Definition);
  }

  [Fact]
  public void Fills_civic_defaults_and_playability()
  {
    var items = Extract();
    var technocracy = items.Single(i => i.Key == "civic_technocracy");

    Assert.Equal(1, (double)technocracy.Details["cost"]!);
    Assert.Equal("yes", (string?)technocracy.Details["playable"]);
    Assert.Equal("no", (string?)items.Single(i => i.Key == "civic_old").Details["playable"]);
    Assert.Equal("Old", items.Single(i => i.Key == "civic_old").Name); // no localisation: the key, readable
  }

  [Fact]
  public void Shows_habitability_as_a_percentage()
  {
    Write("common/traits/05_preferences.txt", """
      trait_pc_ocean_preference = { modifier = { pc_ocean_habitability = 0.8 pc_arid_habitability = -0.2 habitability_floor_add = 0.5 pop_environment_tolerance = 0.1 planet_housing_add = 2 } }
      """);

    var effects = Extract().Single(i => i.Key == "trait_pc_ocean_preference").Details["effects"]!.AsArray().Select(e => (string)e!).ToList();

    Assert.Contains(effects, e => e.EndsWith(": +80%"));
    Assert.Contains(effects, e => e.EndsWith(": -20%"));
    Assert.Contains(effects, e => e.EndsWith(": +50%"));
    Assert.Contains(effects, e => e.EndsWith(": +10%"));
    Assert.Contains(effects, e => e.EndsWith(": +2")); // other _add modifiers stay flat
  }

  [Fact]
  public void Machine_world_preferences_are_pickable_when_a_bound_planet_class_starts_empires()
  {
    Write("common/planet_classes/00_planet_classes.txt", """
      pc_ocean = { initial = yes }
      pc_volcanic = { initial = yes starting_planet = no }
      """);
    Write("common/traits/06_machine_preferences.txt", """
      trait_wet_planet_preference = { allowed_archetypes = { MACHINE ROBOT } bound_to_planet_classes = { pc_ocean } initial = no }
      trait_volcanic_planet_preference = { allowed_archetypes = { MACHINE ROBOT } bound_to_planet_classes = { pc_volcanic } initial = no }
      trait_auto_wet_preference = { allowed_archetypes = { BIOLOGICAL } bound_to_planet_classes = { pc_ocean } initial = no hidden = yes }
      """);

    var items = Extract();
    var wet = items.Single(i => i.Key == "trait_wet_planet_preference");

    Assert.True((bool)wet.Details["preference"]!);
    Assert.True((bool)wet.Details["pickable_preference"]!);
    Assert.Equal("pc_ocean", (string?)wet.Details["planet_classes"]![0]);
    Assert.False((bool)items.Single(i => i.Key == "trait_volcanic_planet_preference").Details["pickable_preference"]!);
    Assert.False((bool)items.Single(i => i.Key == "trait_auto_wet_preference").Details["pickable_preference"]!); // the game swaps it in

  }

  [Fact]
  public void Keeps_no_definition_for_technologies()
  {
    var tech = Extract().Single(i => i.Kind == RefKind.Technology);

    Assert.Null(tech.Definition);
    Assert.Equal("physics", (string?)tech.Details["area"]);
  }

  [Fact]
  public void Reads_tradition_trees_traditions_and_ascension_perks()
  {
    Write("common/tradition_categories/00_discovery.txt", """
      tradition_discovery = {
        adoption_bonus = "tr_discovery_adopt"
        finish_bonus = "tr_discovery_finish"
        traditions = { "tr_discovery_science_division" "tr_discovery_faith_in_science" }
      }
      """);
    Write("common/tradition_categories/01_genetics.txt", """
      tradition_genetics = { adoption_bonus = "tr_genetics_adopt" finish_bonus = "tr_genetics_finish" traditions = { "tr_genetics_a" } }
      """);
    Write("common/tradition_categories/02_flexible_dummy.txt", """
      tradition_dummy = { adoption_bonus = "x" finish_bonus = "y" potential = { always = no } traditions = { "tr_discovery_science_division" } }
      """);
    Write("common/traditions/00_discovery.txt", """
      tr_discovery_adopt = { modifier = { category_research_speed_mult = 0.1 } }
      tr_discovery_science_division = { modifier = { country_science_leader_cap_add = 1 } }
      tr_discovery_faith_in_science = { }
      tr_discovery_finish = { modifier = { ascension_perks_add = 1 } }
      """);
    Write("common/ascension_perks/00_ascension_perks.txt", "ap_technological_ascendancy = { modifier = { rare_tech_draw_chance_mult = 0.5 } }\n");
    Write("common/ascension_perks/00_ascension_paths.txt", "ap_engineered_evolution = { }\n");

    var items = Extract();
    var discovery = items.Single(i => i.Key == "tradition_discovery");
    var pick = items.Single(i => i.Key == "tr_discovery_faith_in_science");

    Assert.Equal(RefKind.TraditionTree, discovery.Kind);
    Assert.Equal("yes", (string?)discovery.Details["playable"]);
    Assert.False((bool)discovery.Details["ascension"]!);
    Assert.True((bool)items.Single(i => i.Key == "tradition_genetics").Details["ascension"]!);
    Assert.Equal("no", (string?)items.Single(i => i.Key == "tradition_dummy").Details["playable"]);
    // No localisation in this fixture: the keys, readable.
    Assert.Equal(["Discovery Science Division", "Discovery Faith In Science"], discovery.Details["tradition_names"]!.AsArray().Select(n => (string?)n));
    Assert.Single(discovery.Details["adopt_effects"]!.AsArray());

    Assert.Equal(RefKind.Tradition, pick.Kind);
    Assert.Equal("tradition_discovery", (string?)pick.Details["tree"]); // the real tree, not the dummy listing it too
    Assert.Equal("pick", (string?)pick.Details["role"]);
    Assert.Equal(2, (int)pick.Details["order"]!);
    Assert.Equal("finish", (string?)items.Single(i => i.Key == "tr_discovery_finish").Details["role"]);

    var perks = items.Where(i => i.Kind == RefKind.AscensionPerk).ToList();
    Assert.Equal(2, perks.Count);
    Assert.True((bool)perks.Single(p => p.Key == "ap_engineered_evolution").Details["path"]!);
    Assert.NotEmpty(perks.Single(p => p.Key == "ap_technological_ascendancy").Details["effects"]!.AsArray());
  }

  private void Write(string relative, string text)
  {
    var path = Path.Combine(_root, relative);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, text);
  }

  public void Dispose() => Directory.Delete(_root, recursive: true);
}
