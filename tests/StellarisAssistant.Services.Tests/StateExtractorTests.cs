using System.Text.Json.Nodes;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Services.Tests;

public class StateExtractorTests
{
  private const string Gamestate = """
    date="2261.02.30"
    name="Borg Collective"
    version="Corona Borealis v4.6.0"
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Borg Collective" literal=yes }
        government={ authority="auth_machine_intelligence" }
        num_sapient_pops=6100 capital=21
        owned_planets={ 21 22 }
        owned_leaders={ 7 }
        fleets_manager={ owned_fleets={ { fleet=100 } { fleet=101 } } }
        modules={ standard_economy_module={ resources={ energy=5000 minerals=2400 alloys=900 } } }
        budget={ current_month={
          income={ planet_jobs={ energy=180 physics_research=40 } }
          expenses={ ship_upkeep={ energy=40 } }
          balance={ planet_jobs={ energy=180 physics_research=40 } ship_upkeep={ energy=-40 } }
        } }
        tech_status={ technology="tech_lasers_1" technology="tech_mining_1" }
      }
    }
    colony={ 21={ carrier={ reference=1 } } 22={ carrier={ reference=2 } } }
    planets={ planet={ 1={ name={ key="Unimatrix Zero" literal=yes } } 2={ name={ key="Unimatrix One" literal=yes } } } }
    leaders={ 7={ name={ key="Locutus" literal=yes } class="commander" } }
    fleet={
      100={ name={ key="Cube" literal=yes } ship_class="shipclass_military" military_power=1500 }
      101={ name={ key="Sphere" literal=yes } ship_class="shipclass_military" military_power=500 }
    }
    """;

  private static ExtractedState Extract() =>
    StateExtractor.Extract(new SaveContext(SaveGame.FromText(Gamestate), LocalisationTable.Empty));

  [Fact]
  public void Keys_lists_that_change_item_by_item_by_id()
  {
    var state = Extract().State;

    Assert.Equal(new[] { "21", "22" }, state["planets"]!.AsObject().Select(p => p.Key));
    Assert.Equal("Unimatrix Zero", (string?)state["planets"]!["21"]!["name"]);
    Assert.Equal("Locutus", (string?)state["leaders"]!["7"]!["name"]);
    Assert.Equal(new[] { "100", "101" }, state["fleets"]!.AsObject().Select(f => f.Key));
  }

  [Fact]
  public void Uses_snake_case_and_the_saves_own_date()
  {
    var extracted = Extract();

    Assert.Equal("2261.02.30", extracted.Date.ToString());
    Assert.Equal("2261.02.30", (string?)extracted.State["meta"]!["date"]);
    Assert.NotNull(extracted.State["empire"]!["capital_colony_id"]);
    Assert.Equal(StateExtractor.SchemaVersion, (int?)extracted.State["schema_version"]);
  }

  [Fact]
  public void Never_writes_null_members()
  {
    // Null means "remove" in a merge patch, so a null member would be lost on the first delta.
    static void Walk(JsonNode? node, string path)
    {
      switch (node)
      {
        case JsonObject obj:
          foreach (var (key, value) in obj)
          {
            Assert.True(value is not null, $"{path}.{key} is null");
            Walk(value, $"{path}.{key}");
          }

          break;
        case JsonArray array:
          for (var i = 0; i < array.Count; i++)
          {
            Walk(array[i], $"{path}[{i}]");
          }

          break;
      }
    }

    Walk(Extract().State, "state");
  }

  [Fact]
  public void Fills_the_metrics_row()
  {
    var metrics = Extract().Metrics;

    Assert.Equal("2261.02.30", metrics.GameDate);
    Assert.Equal(5000, metrics.Energy);
    Assert.Equal(140, metrics.EnergyNet);
    Assert.Equal(40, metrics.PhysicsResearch);
    Assert.Equal(2000, metrics.FleetPower);
    Assert.Equal(2, metrics.Colonies);
    Assert.Equal(6100, metrics.Pops);
    Assert.Equal(2, metrics.Technologies);
    Assert.Null(metrics.IdeologyStrength);
  }
}
