using StellarisAssistant.Core;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Rules.Alerts;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Rules.Tests;

/// <summary>Nomadic empires: an arkship capital, and energy and minerals pooled as Operational Reserves.</summary>
public class NomadTests
{
  private const string Template = """
    date="2201.03.16"
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Aeloran Skyward Covenant" literal=yes }
        capital=754974720
        owned_planets={ 754974720 }
        modules={ standard_economy_module={ resource_conversions=nomadic_operational_reserves resources={ energy=1201 minerals=14459 food=2000 } } }
        budget={ current_month={ balance={ planet_jobs={ energy={ENERGY} minerals={MINERALS} food=10 } } } }
      }
    }
    colony={ 754974720={ carrier={ type=ship reference=0 } stability=74 num_sapient_pops=4965 final_designation=col_capital_nomad } }
    ships={ 0={ colony=754974720 planet_class=pc_ark planet_size=9 name={ key="Haghon the Watchful" literal=yes } coordinate={ origin=5 } } }
    planets={ planet={ 0={ name={ key="Wrong Star" literal=yes } planet_class="pc_b_star" } } }
    galactic_object={ 5={ name={ key="Aelor" literal=yes } } }
    situations={ situations={
      0={ country=0 type=situation_nomad_economy progress={RESERVES} last_month_progress=-40 approach=situation_nomad_economy_smooth_spending
          stage_durations={ { start=0 end=1000 } { start=1000 end=5000 } { start=5000 end=15000 } { start=15000 end=20000 } } stage={STAGE} }
    } }
    """;

  private static SaveContext Context(double energy = 30, double minerals = -10, double reserves = 9460, int stage = 2) =>
    new(SaveGame.FromText(Template
      .Replace("{ENERGY}", energy.ToString(System.Globalization.CultureInfo.InvariantCulture))
      .Replace("{MINERALS}", minerals.ToString(System.Globalization.CultureInfo.InvariantCulture))
      .Replace("{RESERVES}", reserves.ToString(System.Globalization.CultureInfo.InvariantCulture))
      .Replace("{STAGE}", stage.ToString(System.Globalization.CultureInfo.InvariantCulture))), LocalisationTable.Empty);

  [Fact]
  public void An_arkship_colony_reads_the_ship_not_a_planet_with_the_same_id()
  {
    var capital = Assert.Single(Context().GetPlanets());

    Assert.True(capital.IsArkship);
    Assert.True(capital.IsCapital);
    Assert.Equal(("Haghon the Watchful", "pc_ark", 9L, "Aelor"), (capital.Name, capital.ClassKey, capital.Size, capital.System));
    Assert.Equal("ship:0", capital.PlanetId);
  }

  [Fact]
  public void Reads_the_operational_reserves_situation()
  {
    var reserves = Context().GetOperationalReserves();

    Assert.NotNull(reserves);
    Assert.Equal((9460d, 20000d, 2, "Stable"), (reserves.Amount, reserves.Capacity, reserves.Stage, reserves.StageName));
    Assert.Equal([0d, 1000d, 5000d, 15000d], reserves.StageStarts);
  }

  [Fact]
  public void The_board_pools_energy_and_minerals_into_one_line()
  {
    var state = StateExtractor.Extract(Context(energy: 30, minerals: -50)).State;
    var board = Board.BoardBuilder.Build(1, state, [], isHistorical: false);

    Assert.DoesNotContain(board.Economy, l => l.Resource is "energy" or "minerals");
    var pooled = board.Economy[0];
    Assert.Equal(("operational_reserves", 9460d, -20d), (pooled.Resource, pooled.Stockpile, pooled.Net));
    Assert.Equal(473, pooled.RunwayMonths);
    Assert.NotNull(board.Reserves);
  }

  [Fact]
  public void Alerts_watch_the_pool_not_the_hidden_stockpiles()
  {
    // Minerals alone would run out in a month (14,459 stored, -15,000 a month); the pool is what counts.
    var falling = Detect(energy: 14000, minerals: -15000, reserves: 5600);
    Assert.DoesNotContain(falling, a => a.Fingerprint is "runway:energy" or "runway:minerals");
    var runway = Assert.Single(falling, a => a.Fingerprint == "runway:operational_reserves");
    Assert.Equal(AlertSeverity.Critical, runway.Severity); // 600 above Struggling at -1,000 a month
    Assert.Contains("falls to Struggling", runway.Title);

    var struggling = Detect(energy: 10, minerals: 10, reserves: 3000, stage: 1);
    Assert.Equal(AlertSeverity.Warning, Assert.Single(struggling, a => a.Fingerprint == "reserves:stage").Severity);
    Assert.Empty(Detect(energy: 10, minerals: 10));
  }

  private static IReadOnlyList<AlertCandidate> Detect(double energy, double minerals, double reserves = 9460, int stage = 2)
  {
    var state = StateExtractor.Extract(Context(energy, minerals, reserves, stage)).State;
    return new StockpileRunwayDetector().Detect(new DetectionContext(new StateView(state), null, new HashSet<string>())).ToList();
  }
}
