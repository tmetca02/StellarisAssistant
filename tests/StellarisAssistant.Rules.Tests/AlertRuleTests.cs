using System.Globalization;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;
using System.Text.Json;
using StellarisAssistant.Rules.AlertRules;
using StellarisAssistant.Rules.Alerts;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Rules.Tests;

public class AlertRuleTests
{
  private const string Template = """
    date="{DATE}"
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Sildoran Commonwealth" literal=yes }
        capital=21
        owned_planets={ 21 22 }
        modules={ standard_economy_module={ resources={ alloys=500 } } }
        budget={ current_month={ balance={ planet_jobs={ alloys={ALLOYS_NET} } } } }
      }
    }
    colony={
      21={ carrier={ reference=7 } stability={STABILITY} }
      22={ carrier={ reference=8 } stability=80 }
    }
    planets={ planet={
      7={ name={ key="Sildor" literal=yes } planet_class="pc_continental" planet_size=20 }
      8={ name={ key="Vex" literal=yes } planet_class="pc_arid" planet_size=12 }
    } }
    """;

  private static StateView State(double alloysNet = 10, double stability = 70, string date = "2271.01.01")
  {
    var text = Template
      .Replace("{DATE}", date)
      .Replace("{ALLOYS_NET}", alloysNet.ToString(CultureInfo.InvariantCulture))
      .Replace("{STABILITY}", stability.ToString(CultureInfo.InvariantCulture));
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(text), LocalisationTable.Empty)).State;
    return new StateView(JsonNode.Parse(state.ToJsonString())!.AsObject());
  }

  private static AlertRule Rule(AlertRuleDefinition definition, string name = "Alloys dropping") =>
    new(5, 1, AlertRuleSource.AI, name, definition, AlertRuleStatus.Active, "", null, DateTimeOffset.UnixEpoch, null);

  private static IReadOnlyList<AlertCandidate> Detect(AlertRule rule, StateView current, StateView? previous = null, params string[] live) =>
    AlertEngine.Detect(new DetectionContext(current, previous, live.ToHashSet()), [new AlertRuleDetector(rule)]);

  private static readonly AlertRuleDefinition AlloysBelow = new(AlertRuleSubject.Empire, "alloys_net", "<", 0, ClearAt: 5);

  [Fact]
  public void Validates_metrics_comparisons_and_clear_side()
  {
    Assert.Empty(RuleLogic.Validate(AlloysBelow));
    Assert.Contains("Unknown empire metric 'fleet_strength'", RuleLogic.Validate(AlloysBelow with { Metric = "fleet_strength" })[0]);
    Assert.Single(RuleLogic.Validate(AlloysBelow with { Comparison = "=" }));
    Assert.Contains("alert side", RuleLogic.Validate(AlloysBelow with { ClearAt = -5 })[0]);
    Assert.Empty(RuleLogic.Validate(new AlertRuleDefinition(AlertRuleSubject.Planet, "stability", ">=", 90, 80)));
    Assert.Contains("Unknown planet metric", RuleLogic.Validate(new AlertRuleDefinition(AlertRuleSubject.Planet, "alloys_net", "<", 0))[0]);
  }

  [Fact]
  public void Empire_rules_raise_and_hold_until_clear_at()
  {
    var rule = Rule(AlloysBelow);

    var raised = Assert.Single(Detect(rule, State(alloysNet: -3)));
    Assert.Equal(("rule:5", 5L, "rule"), (raised.Fingerprint, raised.RuleId!.Value, raised.Detector));
    Assert.Equal("Alloys dropping: alloys net -3", raised.Title);

    // +2: no longer below 0, but not yet back to clear_at 5, so a live alert holds; a fresh one isn't raised.
    Assert.Empty(Detect(rule, State(alloysNet: 2)));
    Assert.Single(Detect(rule, State(alloysNet: 2), null, "rule:5"));
    Assert.Empty(Detect(rule, State(alloysNet: 6), null, "rule:5"));
  }

  [Fact]
  public void Sustained_rules_need_the_previous_save_too()
  {
    var rule = Rule(AlloysBelow with { Sustained = true });

    Assert.Empty(Detect(rule, State(alloysNet: -3)));
    Assert.Empty(Detect(rule, State(alloysNet: -3), State(alloysNet: 4)));
    Assert.Single(Detect(rule, State(alloysNet: -3), State(alloysNet: -1)));
  }

  [Fact]
  public void Planet_rules_fire_per_colony_with_their_own_title()
  {
    var rule = Rule(new AlertRuleDefinition(AlertRuleSubject.Planet, "stability", "<", 40, Title: "Unrest risk on {planet} ({value})"), "Unrest risk");

    var alert = Assert.Single(Detect(rule, State(stability: 31)));
    Assert.Equal("rule:5:21", alert.Fingerprint);
    Assert.Equal("Unrest risk on Sildor (31)", alert.Title);
  }

  [Fact]
  public void The_dry_run_counts_separate_alerts_over_the_history()
  {
    // Below 0 twice, with a recovery past clear_at (5) between; the dip back to 3 doesn't clear the second one.
    double[] nets = [10, -2, -4, 8, -1, 3, -6];
    var history = nets.Select((n, i) => new SnapshotMetrics { GameDate = $"{2260 + i}.01.01", AlloysNet = n }).ToList();

    var run = RuleDryRun.Run(AlloysBelow, history, State(alloysNet: -6), null);

    Assert.Equal((7, 2, 5, true), (run.SavesChecked, run.Raises, run.SavesFiring, run.FiresNow));
    Assert.Equal(("2260.01.01", "2266.01.01"), (run.FromDate, run.ToDate));
  }

  [Fact]
  public void Planet_dry_runs_check_the_latest_save()
  {
    var run = RuleDryRun.Run(new AlertRuleDefinition(AlertRuleSubject.Planet, "stability", "<", 40), [], State(stability: 20), null);

    Assert.True(run.FiresNow);
    Assert.Equal("fires on 1 colony at the latest save: Sildor (20)", run.Now);
  }

  /// <summary>Sildor (21) at 31 stability and short 40 minerals (5 trade); Vex (22) short 12 food (1.5 trade).</summary>
  private static StateView WithDeficits()
  {
    var state = State(stability: 31).Document.DeepClone().AsObject();
    state["deficits"] = JsonSerializer.SerializeToNode(new DeficitReport(
    [
      new PlanetDeficit("21", "Sildor", true, new Dictionary<string, double> { ["minerals"] = 40 }, new Dictionary<string, double>(), 5),
      new PlanetDeficit("22", "Vex", false, new Dictionary<string, double> { ["food"] = 12 }, new Dictionary<string, double>(), 1.5),
    ], 6.5, 1), StellarisAssistant.Core.StateJson.Options);
    return new StateView(state);
  }

  [Fact]
  public void Roll_ups_combine_a_planet_metric_across_colonies()
  {
    var view = WithDeficits();
    AlertRuleDefinition Of(RuleAggregate aggregate, string metric = "deficit_charge") => new(AlertRuleSubject.Empire, metric, ">", 0, Aggregate: aggregate);

    Assert.Equal(6.5, RuleMetrics.Value(Of(RuleAggregate.Sum), view));
    Assert.Equal(1.5, RuleMetrics.Value(Of(RuleAggregate.Min), view));
    Assert.Equal(5, RuleMetrics.Value(Of(RuleAggregate.Max), view));
    Assert.Equal(55.5, RuleMetrics.Value(Of(RuleAggregate.Average, "stability"), view)); // (31 + 80) / 2
    Assert.Equal(40, RuleMetrics.Value(Of(RuleAggregate.Sum, "shortfall_minerals"), view));
    Assert.Equal(1, RuleMetrics.Value(Of(RuleAggregate.Count, "stability") with { PlanetComparison = "<", PlanetThreshold = 40 }, view));
  }

  [Fact]
  public void A_trade_deficit_rule_raises_one_empire_alert()
  {
    var rule = Rule(new AlertRuleDefinition(AlertRuleSubject.Empire, "deficit_charge", ">", 5, Aggregate: RuleAggregate.Sum, Title: "Planet deficits cost {value} trade"), "Trade deficit");

    var alert = Assert.Single(Detect(rule, WithDeficits()));
    Assert.Equal(("rule:5", "Planet deficits cost 6.5 trade"), (alert.Fingerprint, alert.Title));
    Assert.Equal("Empire: total of colonies' deficit_charge > 5 · warning", RuleLogic.Describe(rule.Definition));

    var run = RuleDryRun.Run(rule.Definition, [new SnapshotMetrics { GameDate = "2270.01.01" }], WithDeficits(), null);
    Assert.True(run.FiresNow);
    Assert.Contains("roll-ups are checked on the latest save", run.Now);
  }

  [Fact]
  public void Percentages_divide_by_the_base_metric()
  {
    var view = WithDeficits(); // 6.5 trade of deficits; the fixture's budget has no trade income yet

    var share = new AlertRuleDefinition(AlertRuleSubject.Empire, "deficit_charge", ">", 25, Aggregate: RuleAggregate.Sum, Of: "trade_income");
    Assert.Null(RuleMetrics.Value(share, view)); // no base, no percentage

    var budget = view.Document.DeepClone().AsObject();
    budget["budget"]!["total_income"] = new JsonObject { ["trade"] = 20 };
    var withIncome = new StateView(budget);
    Assert.Equal(32.5, RuleMetrics.Value(share, withIncome));

    var rule = Rule(share with { Title = "Deficits take {value} of trade income" }, "Deficits eat trade");
    Assert.Equal("Deficits take 32.5% of trade income", Assert.Single(Detect(rule, withIncome)).Title);

    // Per colony: a share of a figure on the same colony. Colonies have no pops in the fixture: nothing fires.
    var idle = new AlertRuleDefinition(AlertRuleSubject.Planet, "idle_pops", ">", 15, Of: "pops");
    Assert.Empty(RuleLogic.Validate(idle));
    Assert.Empty(Detect(Rule(idle), view));
  }

  [Fact]
  public void Percentages_replay_over_history_when_both_metrics_are_stored()
  {
    var rule = new AlertRuleDefinition(AlertRuleSubject.Empire, "physics_research", "<", 30, Of: "research_total");
    var history = new[] { (10.0, 20.0, 20.0), (30.0, 40.0, 30.0), (12.0, 30.0, 30.0) }
      .Select((r, i) => new SnapshotMetrics { GameDate = $"{2260 + i}.01.01", PhysicsResearch = r.Item1, SocietyResearch = r.Item2, EngineeringResearch = r.Item3 })
      .ToList();

    // 20%, 30%, ~16.7%: raised, cleared, raised again.
    var run = RuleDryRun.Run(rule, history, State(), null);
    Assert.Equal((3, 2, 2), (run.SavesChecked, run.Raises, run.SavesFiring));

    Assert.Contains("for 'of'", RuleLogic.Validate(rule with { Of = "stability" })[0]);
    Assert.Contains("for 'of'", RuleLogic.Validate(new AlertRuleDefinition(AlertRuleSubject.Planet, "idle_pops", ">", 1, Of: "colonies"))[0]);
  }

  [Fact]
  public void Roll_ups_are_validated()
  {
    var sum = new AlertRuleDefinition(AlertRuleSubject.Empire, "deficit_charge", ">", 10, Aggregate: RuleAggregate.Sum);
    Assert.Empty(RuleLogic.Validate(sum));
    Assert.Contains("Unknown planet metric", RuleLogic.Validate(sum with { Metric = "alloys_net" })[0]);
    Assert.Contains("already checks every colony", RuleLogic.Validate(sum with { Subject = AlertRuleSubject.Planet })[0]);
    Assert.Contains("per-colony condition", RuleLogic.Validate(sum with { Aggregate = RuleAggregate.Count })[0]);
    Assert.Contains("only go with the count", RuleLogic.Validate(sum with { PlanetComparison = "<", PlanetThreshold = 1 })[0]);
  }

  [Fact]
  public void Definitions_round_trip_as_snake_case_json()
  {
    var json = AlertRuleJson.ToJson(AlloysBelow with { Sustained = true, Severity = AlertSeverity.Critical });

    Assert.Equal("empire", (string?)json["subject"]);
    Assert.Equal("critical", (string?)json["severity"]);
    Assert.Equal(5, (double?)json["clear_at"]);
    Assert.Equal(AlloysBelow with { Sustained = true, Severity = AlertSeverity.Critical }, AlertRuleJson.Definition(json.ToJsonString()));
  }
}
