using System.Globalization;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Rules.Alerts;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Rules.Tests;

public class DetectorTests
{
  // A small empire. The {PLACEHOLDERS} vary per test.
  private const string Template = """
    date="2271.01.01"
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Sildoran Commonwealth" literal=yes }
        capital=21
        owned_planets={ 21 }
        fleets_manager={ owned_fleets={ { fleet=100 } } }
        modules={ standard_economy_module={ resources={ energy=5000 minerals={MINERALS} } } }
        budget={ current_month={ balance={ planet_jobs={ energy=20 minerals={MINERALS_NET} } } } }
        relations_manager={
          relation={ country=3 communications=yes rivalry=yes }
          relation={ country=4 communications=yes }
        }
        intel_manager={ intel={ { 3 { intel=45 } } { 4 { intel=5 } } } }
      }
      3={ name={ key="Reyenne Alliance" literal=yes } type="default" military_power={RIVAL_POWER}
          relations_manager={ relation={ country=0 relation_current=-40 } } }
      4={ name={ key="Kel Hegemony" literal=yes } type="default" military_power=90000
          relations_manager={ relation={ country=0 relation_current=-60 } } }
    }
    colony={ 21={ carrier={ reference=7 } stability={STABILITY} num_sapient_pops=1000 pop_jobs={ 900 } } }
    pop_jobs={ 900={ type="civilian" workforce={CIVILIANS} } }
    planets={ planet={ 7={ name={ key="Sildor" literal=yes } planet_class="pc_continental" planet_size=20 } } }
    fleet={ 100={ name={ key="Home Guard" literal=yes } ship_class="shipclass_military" military_power=1000 } }
    galactic_object={ 40={ name={ key="Sol" literal=yes } starbases={ 1 } claims={ { owner=3 claims=10 } } } }
    ships={ 500={ fleet=100 } }
    starbase_mgr={ starbases={ 1={ station=500 } } }
    war={
      7={ name={ key="Reyenne Aggression" literal=yes } start_date="2270.03.01"
          attackers={ { country=3 call_type=primary } } defenders={ { country=0 call_type=primary } }
          defender_war_exhaustion=0.1 }
    }
    """;

  private static StateView State(
    double minerals = 1000, double mineralsNet = 20, double stability = 70, double civilians = 0, double rivalPower = 500)
  {
    static string N(double value) => value.ToString(CultureInfo.InvariantCulture);
    var text = Template
      .Replace("{MINERALS}", N(minerals))
      .Replace("{MINERALS_NET}", N(mineralsNet))
      .Replace("{STABILITY}", N(stability))
      .Replace("{CIVILIANS}", N(civilians))
      .Replace("{RIVAL_POWER}", N(rivalPower));
    var state = StateExtractor.Extract(new SaveContext(SaveGame.FromText(text), LocalisationTable.Empty)).State;

    // Through JSON text, as it comes back from the database.
    return new StateView(JsonNode.Parse(state.ToJsonString())!.AsObject());
  }

  private static IReadOnlyList<AlertCandidate> Detect(StateView current, StateView? previous = null, params string[] live) =>
    AlertEngine.Detect(new DetectionContext(current, previous, live.ToHashSet()));

  [Fact]
  public void Runway_warns_at_two_years_and_is_critical_at_six_months()
  {
    // 25 months: nothing yet.
    Assert.Empty(Detect(State(minerals: 1000, mineralsNet: -40)).Where(c => c.Fingerprint == "runway:minerals"));

    var warning = Assert.Single(Detect(State(minerals: 1000, mineralsNet: -50)), c => c.Fingerprint == "runway:minerals");
    Assert.Equal(AlertSeverity.Warning, warning.Severity);
    Assert.Equal("Minerals runs out in 20 months", warning.Title);

    var critical = Assert.Single(Detect(State(minerals: 100, mineralsNet: -50)), c => c.Fingerprint == "runway:minerals");
    Assert.Equal(AlertSeverity.Critical, critical.Severity);
  }

  [Fact]
  public void Runway_holds_a_raised_alert_until_three_years()
  {
    // 30 months: not raised fresh, but kept while live.
    var thirtyMonths = State(minerals: 1500, mineralsNet: -50);
    Assert.Empty(Detect(thirtyMonths).Where(c => c.Fingerprint == "runway:minerals"));
    Assert.Single(Detect(thirtyMonths, null, "runway:minerals"), c => c.Fingerprint == "runway:minerals");
  }

  [Fact]
  public void Stability_flags_low_and_falling_planets()
  {
    var low = Assert.Single(Detect(State(stability: 25)), c => c.Detector == "planet_stability");
    Assert.Equal(AlertSeverity.Critical, low.Severity);

    var falling = Assert.Single(Detect(State(stability: 52), State(stability: 70)), c => c.Detector == "planet_stability");
    Assert.Equal(AlertSeverity.Warning, falling.Severity);
    Assert.Equal("Stability falling on Sildor: 70 to 52", falling.Title);

    Assert.Empty(Detect(State(stability: 62), State(stability: 70)).Where(c => c.Detector == "planet_stability"));
  }

  [Fact]
  public void Unemployment_raises_at_fifteen_percent_and_holds_to_ten()
  {
    Assert.Empty(Detect(State(civilians: 120)).Where(c => c.Detector == "unemployment"));
    Assert.Single(Detect(State(civilians: 120), null, "unemployment:21"), c => c.Detector == "unemployment");
    Assert.Equal("150 idle pops on Sildor", Assert.Single(Detect(State(civilians: 150)), c => c.Detector == "unemployment").Title);
  }

  [Fact]
  public void Claims_and_wars_are_raised()
  {
    var alerts = Detect(State());

    var claim = Assert.Single(alerts, c => c.Detector == "claims");
    Assert.Equal("Reyenne Alliance claims Sol", claim.Title);
    Assert.Equal("claims:3", claim.Fingerprint);
    Assert.Equal(AlertSeverity.Warning, claim.Severity);

    var war = Assert.Single(alerts, c => c.Detector == "war");
    Assert.Equal("Reyenne Alliance declared war on us", war.Title);
    Assert.Equal(AlertSeverity.Critical, war.Severity);
  }

  [Fact]
  public void Rival_fleets_only_count_where_intel_reaches()
  {
    // Kel has a huge fleet but we have intel 5 on it: nothing. Reyenne at intel 45 shows its fleet.
    Assert.Empty(Detect(State(rivalPower: 900)).Where(c => c.Detector == "rival_fleet"));

    var fleet = Assert.Single(Detect(State(rivalPower: 2500)), c => c.Detector == "rival_fleet");
    Assert.Equal("fleet:3", fleet.Fingerprint);
    Assert.Equal(AlertSeverity.Critical, fleet.Severity);
    Assert.Equal("Reyenne Alliance's fleet is 2.5x ours", fleet.Title);

    // A claimant whose fleet outmatches ours makes its claims critical.
    Assert.Equal(AlertSeverity.Critical, Assert.Single(Detect(State(rivalPower: 2500)), c => c.Detector == "claims").Severity);
  }
}
