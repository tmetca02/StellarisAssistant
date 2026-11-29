using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Parser.Tests;

public class LocalisationTableTests
{
  private static readonly LocalisationTable Table = LocalisationTable.FromYaml("""
    l_english:
     civic_path_of_the_self:0 "Path of the Self"
     energy:0 "Energy"
     building_reactor:0 "§YFusion§! Reactor £energy£ for $energy$"
     leader_trait_spark_of_genius:0 "Spark of Genius"
     scripted:0 "[This.GetName] Collective"
     SPEC_Dekron:0 "Dekron"
     empire_suffix:0 "Empire"
     named_after:0 "$NAME$ Prime"
     HUMAN1_FLEET:0 "$ORD$ Fleet"
     PLANT_CHR_Rhizome_of:0 "Rhizome of $1$"
     quoted_comment:0 "Value" # a "quoted" comment
     war_vs_adjectives:0 "$1$ - $2$ $3$"
     War:0 "War"
    """);

  [Fact]
  public void Translates_keys_and_cleans_formatting()
  {
    Assert.Equal("Path of the Self", Table.Translate("civic_path_of_the_self"));
    Assert.Equal("Fusion Reactor for Energy", Table.Translate("building_reactor"));
    Assert.Equal("Collective", Table.Translate("scripted"));
    Assert.Equal("Value", Table.Translate("quoted_comment"));
  }

  [Fact]
  public void Levelled_keys_get_roman_numerals()
  {
    Assert.Equal("Spark of Genius II", Table.Translate("leader_trait_spark_of_genius_2"));
  }

  [Fact]
  public void Unknown_keys_fall_back_to_readable_text()
  {
    Assert.Equal("Mine Volatile Motes", Table.Translate("tech_mine_volatile_motes"));
    Assert.Equal("Jane Doe", LocalisationTable.Pretty("HUMAN1_CHR_Jane_Doe"));
    Assert.Equal("Shattered Ring", LocalisationTable.Empty.Translate("origin_shattered_ring"));
  }

  [Fact]
  public void First_takes_the_first_key_with_text()
  {
    Assert.Equal("Energy", Table.First("missing_key", "energy"));
    Assert.Equal("Something Else", Table.First("missing_key", "something_else"));
  }

  [Fact]
  public void Renders_adjective_names()
  {
    var name = Parse("""name={ key="%ADJECTIVE%" variables={ { key="adjective" value={ key="SPEC_Dekron" } } { key="1" value={ key="empire_suffix" } } } }""");

    Assert.Equal("Dekron Empire", Table.RenderName(name));
  }

  [Fact]
  public void Renders_names_with_save_variables_and_literals()
  {
    Assert.Equal("Kethis Prime", Table.RenderName(Parse("""name={ key="named_after" variables={ { key="NAME" value={ key="Kethis" literal=yes } } } }""")));
    Assert.Equal("Unimatrix Prime", Table.RenderName(Parse("""name={ key="Unimatrix Prime" literal=yes }""")));
  }

  [Fact]
  public void Renders_sequence_names()
  {
    var name = Parse("""name={ key="%SEQ%" variables={ { key="fmt" value={ key="HUMAN1_FLEET" } } { key="num" value={ key="3" literal=yes } } } }""");

    Assert.Equal("3rd Fleet", Table.RenderName(name));
  }

  [Fact]
  public void Folds_the_next_name_part_into_a_placeholder()
  {
    var name = Parse("""name={ key="%LEADER_2%" variables={ { key="1" value={ key="PLANT_CHR_Rhizome_of" } } { key="2" value={ key="Moss" literal=yes } } } }""");

    Assert.Equal("Rhizome of Moss", Table.RenderName(name));
  }

  [Theory]
  [InlineData("1", "1st", "I")]
  [InlineData("12", "12th", "XII")]
  [InlineData("23", "23rd", "XXIII")]
  public void Formats_ordinals_and_roman_numerals(string number, string ordinal, string roman)
  {
    Assert.Equal(ordinal, LocalisationTable.Ordinal(number));
    Assert.Equal(roman, LocalisationTable.RomanNumeral(number));
  }

  private static ClausewitzNode Parse(string text) => ClausewitzParser.Parse(text).Get("name")!;

  [Fact]
  public void Renders_war_names_with_both_adjectives()
  {
    var name = Parse("""
      name={ key=war_vs_adjectives variables={
        { key=1 value={ key=%ADJ% variables={ { key=adjective value={ key="The Borg" } } } } }
        { key=2 value={ key=%ADJECTIVE% variables={ { key=adjective value={ key=SPEC_Dekron } } } } }
        { key=3 value={ key=War } } } }
      """);

    Assert.Equal("The Borg - Dekron War", Table.RenderName(name));
  }
}
