using StellarisAssistant.Parser.Clausewitz;

namespace StellarisAssistant.Parser.Tests;

public class ClausewitzParserTests
{
  [Fact]
  public void Parses_scalars_blocks_and_repeated_keys()
  {
    var root = ClausewitzParser.Parse("""
      name="Borg Collective"
      capital=12
      traits="trait_a" traits="trait_b"
      budget={ income=10.5 expenses={ energy=3 } }
      """);

    Assert.Equal("Borg Collective", root.Str("name"));
    Assert.Equal(12, root.Int("capital"));
    Assert.Equal(new[] { "trait_a", "trait_b" }, root.Strs("traits"));
    Assert.Equal(10.5, root.Path("budget")!.Float("income"));
    Assert.Equal(3, root.Path("budget", "expenses")!.Float("energy"));
  }

  [Fact]
  public void Reads_bare_value_lists_and_anonymous_blocks()
  {
    var root = ClausewitzParser.Parse("owned_planets={ 1 2 3 } player={ { name=a country=0 } { name=b country=4 } }");

    Assert.Equal(new[] { "1", "2", "3" }, root.Get("owned_planets")!.Values());
    Assert.Equal(new[] { "0", "4" }, root.Get("player")!.Blocks().Select(b => b.Str("country")));
  }

  [Fact]
  public void Skips_comments_and_keeps_escaped_quotes()
  {
    var root = ClausewitzParser.Parse("""
      # a comment with = and { braces }
      title="The \"Great\" Khan" # trailing comment
      """);

    Assert.Equal("The \"Great\" Khan", root.Str("title"));
    Assert.Single(root.Children);
  }

  [Fact]
  public void Keeps_comparison_operators_out_of_values()
  {
    var root = ClausewitzParser.Parse("trigger={ years_passed>=10 opinion < 50 }");
    var trigger = root.Get("trigger")!;

    Assert.Equal("10", trigger.Str("years_passed"));
    Assert.Equal("50", trigger.Str("opinion"));
  }

  [Fact]
  public void Keeps_the_colour_space_of_colour_blocks()
  {
    var root = ClausewitzParser.Parse("flag_colour=rgb { 255 128 0 }");
    var colour = root.Get("flag_colour")!;

    Assert.True(colour.IsBlock);
    Assert.Equal("rgb", colour.Value);
    Assert.Equal(new[] { "255", "128", "0" }, colour.Values());
  }

  [Fact]
  public void Missing_data_reads_as_empty_rather_than_throwing()
  {
    var root = ClausewitzParser.Parse("a=1");

    Assert.Null(root.Get("missing"));
    Assert.Null(root.Path("a", "deeper"));
    Assert.Equal(string.Empty, root.Str("missing"));
    Assert.Equal(0, root.Float("missing"));
    Assert.Empty(root.All("missing"));
  }

  [Fact]
  public void Large_blocks_are_looked_up_through_an_index()
  {
    var body = string.Join(" ", Enumerable.Range(0, 200).Select(i => $"{i}={{ id={i} }}"));
    var root = ClausewitzParser.Parse(body);

    Assert.Equal(150, root.Get("150")!.Int("id"));
    Assert.Null(root.Get("500"));
  }

  [Fact]
  public void Numeric_values_add_up_repeated_keys()
  {
    var values = ClausewitzParser.Parse("energy=2 minerals=5 energy=3 name=x").NumericValues();

    Assert.Equal(5, values["energy"]);
    Assert.Equal(5, values["minerals"]);
    Assert.False(values.ContainsKey("name"));
  }

  [Fact]
  public void Index_finds_top_level_sections_without_parsing_them()
  {
    const string text = "date=\"2261.03.01\"\ncountry={ 0={ name=\"a } b\" } }\nfleet={ }\ncountry={ 9={ } }";

    var index = ClausewitzParser.IndexTopLevel(text);

    Assert.Equal("\"2261.03.01\"", text[index["date"][0].Start..index["date"][0].End]);
    Assert.Equal(2, index["country"].Count);
    // The brace inside the quoted name doesn't end the block early.
    Assert.Equal("{ 0={ name=\"a } b\" } }", text[index["country"][0].Start..index["country"][0].End]);
    Assert.True(index.ContainsKey("fleet"));
  }
}
