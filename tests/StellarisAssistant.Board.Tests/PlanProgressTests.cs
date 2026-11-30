using System.Text.Json.Nodes;
using StellarisAssistant.Board;
using StellarisAssistant.Core;

namespace StellarisAssistant.Board.Tests;

public class PlanProgressTests
{
  private static readonly TraditionCatalog Catalog = new(
    new Dictionary<string, TreeEntry>
    {
      ["tradition_discovery"] = new("tradition_discovery", "Discovery", false, ["tr_discovery_a", "tr_discovery_b", "tr_discovery_c"], ["+10% research"], ["+1 perk"]),
      ["tradition_expansion"] = new("tradition_expansion", "Expansion", false, ["tr_expansion_a", "tr_expansion_b"], [], []),
      ["tradition_genetics"] = new("tradition_genetics", "Genetics", true, ["tr_genetics_a"], [], []),
    },
    new Dictionary<string, CatalogEntry>
    {
      ["tr_discovery_a"] = new("tr_discovery_a", "Science Division", ["+1 scientist"]),
      ["tr_discovery_b"] = new("tr_discovery_b", "Faith in Science", []),
      ["tr_discovery_c"] = new("tr_discovery_c", "Polytechnic Education", []),
      ["tr_expansion_a"] = new("tr_expansion_a", "Reach for the Stars", []),
    },
    new Dictionary<string, CatalogEntry>
    {
      ["ap_technological_ascendancy"] = new("ap_technological_ascendancy", "Technological Ascendancy", ["+50% rare tech chance"]),
      ["ap_one_vision"] = new("ap_one_vision", "One Vision", []),
      ["ap_interstellar_dominion"] = new("ap_interstellar_dominion", "Interstellar Dominion", []),
    });

  private static EmpirePlan Plan(PlanStrategy strategy) => new(
    1, PlanKind.Run, "Tall Technocracy", "4.6", null, null, null, 7, "Sildoran", false, 3,
    EmpireDesign.Empty, strategy, "", DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch);

  private static readonly PlanStrategy Strategy = new(
    [
      new TraditionTreePlan("tradition_discovery", ["tr_discovery_a", "tr_discovery_b", "tr_discovery_c"], "first"),
      new TraditionTreePlan("tradition_expansion", ["tr_expansion_a"]),
    ],
    [new AscensionPerkPlan("ap_technological_ascendancy"), new AscensionPerkPlan("ap_one_vision", "for unity")],
    "Go tall.");

  private static JsonObject State(string traditions) => new() { ["traditions"] = JsonNode.Parse(traditions) };

  [Fact]
  public void The_first_untaken_step_is_next_and_the_rest_wait()
  {
    var state = State("""
      { "trees": [ { "key": "tradition_discovery", "name": "Discovery", "picked": ["Science Division"], "is_finished": false, "picked_keys": ["tr_discovery_a"] } ],
        "ascension_perks": ["Technological Ascendancy"], "ascension_perk_keys": ["ap_technological_ascendancy"] }
      """);

    var progress = PlanProgressBuilder.Build(Plan(Strategy), state, Catalog);

    var discovery = progress.Trees[0];
    Assert.Equal(PlanStepStatus.Next, discovery.Status);
    Assert.Equal([PlanStepStatus.Taken, PlanStepStatus.Next, PlanStepStatus.Planned], discovery.Picks.Select(p => p.Status));
    Assert.Equal(PlanStepStatus.Planned, progress.Trees[1].Status);
    Assert.Equal("Faith in Science (Discovery)", progress.NextTradition);

    Assert.Equal([PlanStepStatus.Taken, PlanStepStatus.Next], progress.Perks.Select(p => p.Status));
    Assert.Equal("One Vision", progress.NextPerk);
    Assert.Equal("for unity", progress.Perks[1].Note);
    Assert.Equal(1, progress.TraditionsTaken);
    Assert.Equal(4, progress.TraditionsPlanned);
  }

  [Fact]
  public void A_finished_tree_hands_the_next_step_to_adopting_the_next_one()
  {
    var state = State("""
      { "trees": [ { "key": "tradition_discovery", "picked_keys": ["tr_discovery_a", "tr_discovery_b", "tr_discovery_c"], "is_finished": true } ],
        "ascension_perk_keys": [] }
      """);

    var progress = PlanProgressBuilder.Build(Plan(Strategy), state, Catalog);

    Assert.Equal(PlanStepStatus.Taken, progress.Trees[0].Status);
    Assert.True(progress.Trees[0].IsFinished);
    Assert.Equal(PlanStepStatus.Next, progress.Trees[1].Status);
    Assert.False(progress.Trees[1].IsAdopted);
    Assert.Equal("Adopt Expansion", progress.NextTradition);
    Assert.Equal(PlanStepStatus.Next, progress.Perks[0].Status);
  }

  [Fact]
  public void Older_states_without_keys_are_matched_by_name()
  {
    var state = State("""
      { "trees": [ { "key": "tradition_discovery", "picked": ["Science Division", "Faith in Science"], "is_finished": false } ] }
      """);

    var progress = PlanProgressBuilder.Build(Plan(Strategy), state, Catalog);

    Assert.Equal([PlanStepStatus.Taken, PlanStepStatus.Taken, PlanStepStatus.Next], progress.Trees[0].Picks.Select(p => p.Status));
  }

  [Fact]
  public void Picks_and_perks_off_the_plan_are_listed_and_a_finished_plan_has_no_next_step()
  {
    var plan = Plan(new PlanStrategy([new TraditionTreePlan("tradition_expansion", ["tr_expansion_a"])], [new AscensionPerkPlan("ap_one_vision")]));
    var state = State("""
      { "trees": [ { "key": "tradition_expansion", "picked_keys": ["tr_expansion_a"] }, { "key": "tradition_genetics", "picked_keys": [] } ],
        "ascension_perk_keys": ["ap_one_vision", "ap_interstellar_dominion"] }
      """);

    var progress = PlanProgressBuilder.Build(plan, state, Catalog);

    Assert.Null(progress.NextTradition);
    Assert.Null(progress.NextPerk);
    Assert.Equal(["Genetics"], progress.OffPlanTrees);
    Assert.Equal(["Interstellar Dominion"], progress.OffPlanPerks);
  }

  [Fact]
  public void Unknown_keys_still_read_and_strategies_round_trip_through_json()
  {
    var plan = Plan(new PlanStrategy([new TraditionTreePlan("tradition_new_thing", ["tr_new_thing_first_pick"])], [new AscensionPerkPlan("ap_brand_new")]));
    var progress = PlanProgressBuilder.Build(plan, new JsonObject(), Catalog);

    Assert.Equal("New thing", progress.Trees[0].Name);
    Assert.Equal("Brand new", progress.Perks[0].Name);
    Assert.Equal("Adopt New thing", progress.NextTradition);

    var json = PlanJson.Serialize(Strategy);
    Assert.Contains("\"ascension_perks\":[{\"perk\":\"ap_technological_ascendancy\",\"note\":\"\"}", json);
    var back = PlanJson.Deserialize(json);
    Assert.Equal(Strategy.Traditions[0].Picks, back.Traditions[0].Picks);
    Assert.Equal("Go tall.", back.Notes);
    Assert.Empty(PlanJson.Deserialize("""{"traditions":[{"tree":"tradition_x"}],"ascension_perks":[]}""").Traditions[0].Picks);
  }
}
