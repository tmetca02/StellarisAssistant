using System.Text.Json.Nodes;
using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.GameData;

namespace StellarisAssistant.Parser.Tests;

public sealed class DefinitionReaderTests : IDisposable
{
  private readonly string _root = Path.Combine(Path.GetTempPath(), "sa-defs-" + Guid.NewGuid().ToString("N"));

  public DefinitionReaderTests()
  {
    Write("common/scripted_variables/00_vars.txt", "@trait_cost = 2\n");
    Write("common/inline_scripts/traits/research.txt", """
      modifier = { $JOB$_bonus_workforce_mult = $AMOUNT|0.1$ }
      [[GENETIC] species_possible_add = { can_add_genetic_traits = yes } ]
      [[!GENETIC] robotic = yes ]
      """);
    Write("common/traits/01_traits.txt", """
      @local_cost = 3
      trait_intelligent = {
        cost = @trait_cost
        opposites = { "trait_erudite" }
        inline_script = { script = traits/research JOB = researcher GENETIC = yes }
      }
      trait_logic_engines = {
        cost = @local_cost
        inline_script = { script = traits/research JOB = engineer AMOUNT = 0.2 }
      }
      trait_intelligent = { cost = 99 }
      """);
    Write("common/traits/02_more.txt", "inline_script = { script = traits/research JOB = x }\ntrait_from_script = { cost > 1 }\n");
  }

  [Fact]
  public void Resolves_variables_and_expands_inline_scripts()
  {
    var traits = new DefinitionReader(_root).Read("traits").ToDictionary(d => d.Key);

    var intelligent = traits["trait_intelligent"].Node;
    Assert.Equal("2", intelligent.Str("cost"));
    Assert.Equal("0.1", intelligent.Get("modifier")!.Str("researcher_bonus_workforce_mult"));
    Assert.True(intelligent.Has("species_possible_add"));
    Assert.False(intelligent.Has("robotic"));
    Assert.False(intelligent.Has("inline_script"));

    var logic = traits["trait_logic_engines"].Node;
    Assert.Equal("3", logic.Str("cost"));
    Assert.Equal("0.2", logic.Get("modifier")!.Str("engineer_bonus_workforce_mult"));
    Assert.Equal("yes", logic.Str("robotic"));
  }

  [Fact]
  public void Keeps_the_first_definition_and_reads_operators()
  {
    var definitions = new DefinitionReader(_root).Read("traits");

    Assert.Equal("2", definitions.Single(d => d.Key == "trait_intelligent").Node.Str("cost"));
    Assert.Equal("traits/01_traits.txt", definitions[0].File);

    var cost = definitions.Single(d => d.Key == "trait_from_script").Node.Get("cost")!;
    Assert.Equal(">", cost.Operator);
    Assert.Equal("1", cost.Value);
  }

  [Theory]
  [InlineData("a = $X$", "a = 1")]
  [InlineData("a = $Y|5$", "a = 5")]
  [InlineData("a = $Z$", "a = $Z$")]
  [InlineData("[[X] b = 2 ]", " b = 2 ")]
  [InlineData("[[!X] b = 2 ]", "")]
  [InlineData("[[X] c = @[ 1 + 2 ] ]", " c = @[ 1 + 2 ] ")]
  public void Applies_inline_script_parameters(string text, string expected) =>
    Assert.Equal(expected, DefinitionReader.ApplyParameters(text, new Dictionary<string, string> { ["X"] = "1" }));

  [Fact]
  public void Converts_blocks_to_json_and_back_with_operators()
  {
    var node = ClausewitzParser.Parse("potential = { ethics = { NOT = { value = ethic_gestalt } } count >= 2 }").Get("potential")!;

    var json = ClausewitzJson.ToJson(node);
    var expected = """[{"k":"ethics","v":[{"k":"NOT","v":[{"k":"value","v":"ethic_gestalt"}]}]},{"k":"count","o":">=","v":"2"}]""";
    Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), json), json.ToJsonString());

    var back = ClausewitzJson.FromJson("potential", json);
    Assert.Equal(">=", back.Get("count")!.Operator);
    Assert.Equal("ethic_gestalt", back.Path("ethics", "NOT")!.Str("value"));
  }

  private void Write(string relative, string text)
  {
    var path = Path.Combine(_root, relative);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, text);
  }

  public void Dispose() => Directory.Delete(_root, recursive: true);
}
