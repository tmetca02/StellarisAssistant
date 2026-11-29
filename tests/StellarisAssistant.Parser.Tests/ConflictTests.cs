using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Tests;

public class ConflictTests
{
  private const string Gamestate = """
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Borg Collective" literal=yes }
        fleets_manager={ owned_fleets={ { fleet=100 } } }
        relations_manager={ relation={ country=3 communications=yes } }
        intel_manager={ intel={ { 3 { intel=35.5 stale_intel={ } } } { 9 { intel=20 } } } }
      }
      3={ name={ key="Kazon Sects" literal=yes } type="default" }
      9={ name={ key="Hidden Ones" literal=yes } type="default" }
    }
    galactic_object={
      40={ name={ key="Sol" literal=yes } starbases={ 1 } claims={ { owner=3 date="2265.02.12" claims=10 } { owner=0 claims=2 } } }
      41={ name={ key="Vega" literal=yes } starbases={ 2 } claims={ { owner=3 claims=5 } } }
      42={ name={ key="Rigel" literal=yes } starbases={ 3 } claims={ { owner=9 claims=1 } } }
    }
    ships={ 500={ fleet=100 } 501={ fleet=999 } 502={ fleet=100 } }
    starbase_mgr={ starbases={ 1={ station=500 } 2={ station=501 } 3={ station=502 } } }
    war={
      4=none
      7={
        name={ key="Kazon Aggression" literal=yes }
        start_date="2270.03.01"
        attackers={ { country=3 call_type=primary } }
        defenders={ { country=0 call_type=primary } }
        attacker_war_goal={ type="wg_conquest" }
        attacker_war_exhaustion=0.25
        defender_war_exhaustion=0.5
      }
      8={ attackers={ { country=3 } } defenders={ { country=9 } } }
    }
    """;

  private static SaveContext Context() => new(SaveGame.FromText(Gamestate), LocalisationTable.Empty);

  [Fact]
  public void Reads_intel_per_country()
  {
    var intel = Context().GetIntel();

    Assert.Equal(35.5, intel["3"]);
    Assert.Equal(20, intel["9"]);
    Assert.Equal(35.5, Assert.Single(Context().GetNeighbors()).Intel);
  }

  [Fact]
  public void Reads_only_wars_we_are_in()
  {
    var war = Assert.Single(Context().GetWars());

    Assert.Equal("7", war.Id);
    Assert.Equal("Kazon Aggression", war.Name);
    Assert.False(war.WeAreAttacker);
    Assert.Equal("Kazon Sects", Assert.Single(war.Enemies).Name);
    Assert.Equal(0.5, war.OurExhaustion);
    Assert.Equal(0.25, war.EnemyExhaustion);
  }

  [Fact]
  public void Reads_claims_on_our_systems_only()
  {
    var claims = Context().GetClaimsOnUs();

    // Vega's starbase isn't ours; our own claim on Sol is left out; Rigel's claimant hasn't been met.
    Assert.Equal(2, claims.Count);
    Assert.Equal(("Sol", "Kazon Sects", 10L), (claims[0].System, claims[0].Claimant, claims[0].Strength));
    Assert.Equal(("Rigel", "Unknown empire"), (claims[1].System, claims[1].Claimant));
  }
}
