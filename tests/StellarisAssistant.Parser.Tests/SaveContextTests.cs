using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Tests;

public class SaveContextTests
{
  private const string Gamestate = """
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Borg Collective" literal=yes }
        government={ type="gov_driven_assimilators" authority="auth_machine_intelligence" origin="origin_great_mosaic"
          civics={ "civic_machine_assimilator" "civic_galvanic_retrofitting" } }
        ethos={ ethic="ethic_gestalt_consciousness" }
        military_power=48000.5 empire_size=212 num_sapient_pops=6100 capital=21
        owned_planets={ 21 22 }
        fleets_manager={ owned_fleets={ { fleet=100 } { fleet=101 } } }
        modules={ standard_economy_module={ resources={ energy=5000 minerals=2400 alloys=900 } } }
        budget={ current_month={
          income={ planet_jobs={ energy=180 minerals=95 } country_base={ energy=30 } }
          expenses={ ship_upkeep={ energy=40 alloys=12 } }
          balance={ planet_jobs={ energy=180 minerals=95 } country_base={ energy=30 } ship_upkeep={ energy=-40 alloys=-12 } }
          trade_income={ monthly_trades={ minerals=15 trade=21 } }
          trade_expenses={ monthly_trades={ energy=30 trade=20 } }
          trade_balance={ monthly_trades={ energy=-30 minerals=15 trade=1 } }
        } }
        active_policies={ { policy="economic_policy" selected="civilian_economy" } }
        edicts={ { edict="capacity_overload" start_date="2260.01.01" perpetual=yes } }
      }
    }
    ships={ 500={ fleet=100 } 501={ fleet=999 } }
    starbase_mgr={ starbases={ 1={ station=500 } 2={ station=501 } } }
    """;

  private static readonly LocalisationTable Text = LocalisationTable.FromYaml("""
    l_english:
     civic_machine_assimilator:0 "Driven Assimilator"
     tech_planetary_unification:0 "Planetary Unification"
     tech_planetary_unification_machine_intelligence:0 "Uniform Data Standards"
    """);

  private static SaveContext Context() => new(SaveGame.FromText(Gamestate), Text);

  [Fact]
  public void Reads_the_player_empire()
  {
    var empire = Context().GetEmpire()!;

    Assert.Equal("Borg Collective", empire.Name);
    Assert.Equal("auth_machine_intelligence", empire.AuthorityKey);
    Assert.Equal(new[] { "Driven Assimilator", "Galvanic Retrofitting" }, empire.Civics);
    Assert.Equal(48000.5, empire.MilitaryPower);
    Assert.Equal(6100, empire.Pops);
    Assert.Equal("21", empire.CapitalColonyId);
    Assert.Equal(new[] { "21", "22" }, empire.ColonyIds);
    Assert.Equal(1, empire.Systems);
    Assert.False(empire.HasPathOfTheSelf);
  }

  [Fact]
  public void Gestalt_empires_see_their_own_names()
  {
    var context = Context();

    Assert.True(context.IsMachine);
    Assert.Equal("Uniform Data Standards", context.Translate("tech_planetary_unification"));
  }

  [Fact]
  public void Reads_the_budget()
  {
    var budget = Context().GetBudget();

    Assert.Equal(5000, budget.StockpileOf("energy"));
    Assert.Equal(180, budget.Income["planet_jobs"]["energy"]);
    Assert.Equal(210, budget.TotalIncome["energy"]);
    Assert.Equal(40, budget.TotalExpenses["energy"]);
    Assert.Equal(-12, budget.NetOf("alloys"));
  }

  [Fact]
  public void Counts_monthly_market_orders_in_the_net()
  {
    var budget = Context().GetBudget();

    // Selling 30 energy for 21 trade and buying 15 minerals for 20 trade, as the game books them.
    Assert.Equal(140, budget.NetOf("energy"));
    Assert.Equal(110, budget.NetOf("minerals"));
    Assert.Equal(1, budget.NetOf("trade"));
    Assert.Equal(-30, budget.MarketNetOf("energy"));
    Assert.Equal(15, budget.MarketIncome["minerals"]);
    Assert.Equal(20, budget.MarketExpenses["trade"]);
  }

  [Fact]
  public void Reads_policies_and_edicts()
  {
    var context = Context();

    var policy = Assert.Single(context.GetPolicies());
    Assert.Equal("economic_policy", policy.Key);

    var edict = Assert.Single(context.GetEdicts());
    Assert.True(edict.IsPerpetual);
    Assert.Null(edict.Expires);
  }
}
