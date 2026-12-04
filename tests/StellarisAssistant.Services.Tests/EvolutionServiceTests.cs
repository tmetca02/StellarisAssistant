using System.Text.Json.Nodes;
using StellarisAssistant.Services.Evolution;

namespace StellarisAssistant.Services.Tests;

public class EvolutionServiceTests
{
  private static JsonObject State(int? runCount, params string[] traits)
  {
    var state = new JsonObject
    {
      ["species"] = new JsonObject { ["10"] = new JsonObject { ["trait_keys"] = new JsonArray(traits.Select(t => (JsonNode)t).ToArray()) } },
    };
    if (runCount is { } run)
    {
      state["adaptive_evolution"] = new JsonObject
      {
        ["founder_species_id"] = "10",
        ["founder_trait_keys"] = new JsonArray(traits.Select(t => (JsonNode)t).ToArray()),
        ["run_count"] = run,
      };
    }

    return state;
  }

  [Fact]
  public void A_trait_gained_while_the_run_count_rose_came_from_a_roll()
  {
    var before = EvolutionService.Founder(State(2, "trait_a"))!.Value;
    var after = EvolutionService.Founder(State(3, "trait_a", "trait_b"))!.Value;

    Assert.Equal([("trait_b", 3, true)], EvolutionService.Gained(before, after));
    Assert.Equal([("trait_b", 2, false)], EvolutionService.Gained(before, EvolutionService.Founder(State(2, "trait_a", "trait_b"))!.Value));
  }

  [Fact]
  public void An_older_state_without_the_section_reads_the_species_list_and_credits_no_roll()
  {
    var old = EvolutionService.Founder(State(null, "trait_a"), "10")!.Value;
    var now = EvolutionService.Founder(State(4, "trait_a", "trait_b"), "10")!.Value;

    Assert.Equal(-1, old.RunCount);
    Assert.Equal([("trait_b", 4, false)], EvolutionService.Gained(old, now));
    Assert.Null(EvolutionService.Founder(State(null, "trait_a"))); // no section, no species id: not an Evolutionary Predators state
  }
}

public class StateSectionTests
{
  [Fact]
  public void A_re_read_save_adds_only_the_sections_the_stored_state_lacks()
  {
    var stored = new JsonObject { ["schema_version"] = 2, ["empire"] = new JsonObject { ["name"] = "Old" } };
    var fresh = new JsonObject { ["schema_version"] = 3, ["empire"] = new JsonObject { ["name"] = "New" }, ["adaptive_evolution"] = new JsonObject { ["run_count"] = 2 } };

    var added = StellarisAssistant.Services.Snapshots.SnapshotService.NewSections(stored, fresh);

    Assert.Equal(["adaptive_evolution", "schema_version"], added.Select(p => p.Key).Order());
    Assert.Equal(3, (int?)added["schema_version"]);
    Assert.Empty(StellarisAssistant.Services.Snapshots.SnapshotService.NewSections(fresh, fresh));
  }
}
