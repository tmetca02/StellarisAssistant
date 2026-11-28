using System.Text.Json.Nodes;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Services.Tests;

public class JsonMergePatchTests
{
  // RFC 7386 appendix A: target, patch, result.
  [Theory]
  [InlineData("""{"a":"b"}""", """{"a":"c"}""", """{"a":"c"}""")]
  [InlineData("""{"a":"b"}""", """{"b":"c"}""", """{"a":"b","b":"c"}""")]
  [InlineData("""{"a":"b"}""", """{"a":null}""", """{}""")]
  [InlineData("""{"a":"b","b":"c"}""", """{"a":null}""", """{"b":"c"}""")]
  [InlineData("""{"a":["b"]}""", """{"a":"c"}""", """{"a":"c"}""")]
  [InlineData("""{"a":"c"}""", """{"a":["b"]}""", """{"a":["b"]}""")]
  [InlineData("""{"a":{"b":"c"}}""", """{"a":{"b":"d","c":null}}""", """{"a":{"b":"d"}}""")]
  [InlineData("""{"a":[{"b":"c"}]}""", """{"a":[1]}""", """{"a":[1]}""")]
  [InlineData("""["a","b"]""", """["c","d"]""", """["c","d"]""")]
  [InlineData("""{"a":"b"}""", """["c"]""", """["c"]""")]
  [InlineData("""{"e":null}""", """{"a":1}""", """{"e":null,"a":1}""")]
  [InlineData("""[1,2]""", """{"a":"b","c":null}""", """{"a":"b"}""")]
  [InlineData("""{}""", """{"a":{"bb":{"ccc":null}}}""", """{"a":{"bb":{}}}""")]
  public void Applies_the_rfc_examples(string target, string patch, string expected)
  {
    var result = JsonMergePatch.Apply(JsonNode.Parse(target), JsonNode.Parse(patch));

    Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), result), result?.ToJsonString());
  }

  [Fact]
  public void Diff_then_apply_gives_the_target()
  {
    var source = JsonNode.Parse("""
      { "date": "2250.01.01", "planets": { "1": { "pops": 10, "jobs": [1, 2] }, "2": { "pops": 5 } },
        "budget": { "net": { "energy": 12.5, "alloys": 3 } }, "gone": { "x": 1 } }
      """);
    var target = JsonNode.Parse("""
      { "date": "2250.02.01", "planets": { "1": { "pops": 11, "jobs": [1, 2, 3] }, "3": { "pops": 1 } },
        "budget": { "net": { "energy": 12.5, "alloys": 4 } }, "new": [] }
      """);

    var patch = JsonMergePatch.Diff(source, target);

    Assert.True(JsonNode.DeepEquals(target, JsonMergePatch.Apply(source, patch)));
    Assert.False(patch!.AsObject()["budget"]!["net"]!.AsObject().ContainsKey("energy")); // unchanged values stay out
    Assert.Null(patch["planets"]!["2"]); // removed
    Assert.Null(patch["gone"]);
  }

  [Fact]
  public void Diff_of_equal_documents_is_empty()
  {
    var document = JsonNode.Parse("""{ "a": { "b": [1, { "c": 2 }] } }""")!;

    var patch = JsonMergePatch.Diff(document, document.DeepClone());

    Assert.Empty(patch!.AsObject());
  }

  [Fact]
  public void Leaves_its_inputs_alone()
  {
    var source = JsonNode.Parse("""{ "a": { "b": 1 } }""");
    var patch = JsonNode.Parse("""{ "a": { "b": 2, "c": 3 } }""");

    JsonMergePatch.Apply(source, patch);
    JsonMergePatch.Diff(source, patch);

    Assert.Equal("""{"a":{"b":1}}""", source!.ToJsonString());
    Assert.Equal("""{"a":{"b":2,"c":3}}""", patch!.ToJsonString());
  }
}
