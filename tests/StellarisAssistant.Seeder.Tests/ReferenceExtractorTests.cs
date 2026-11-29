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
  public void Keeps_no_definition_for_technologies()
  {
    var tech = Extract().Single(i => i.Kind == RefKind.Technology);

    Assert.Null(tech.Definition);
    Assert.Equal("physics", (string?)tech.Details["area"]);
  }

  private void Write(string relative, string text)
  {
    var path = Path.Combine(_root, relative);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, text);
  }

  public void Dispose() => Directory.Delete(_root, recursive: true);
}
