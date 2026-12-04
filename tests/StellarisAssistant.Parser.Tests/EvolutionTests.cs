using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Tests;

public class EvolutionTests
{
  private const string Gamestate = """
    player={ { name="unnamed" country=0 } }
    country={
      0={
        name={ key="Living Pride Concord" literal=yes }
        founder_species_ref=10
        flags={
          consumed_mammalian_dna=62920320
          consumed_avian_dna=62920320
          smorgasblorg_mammalian=62920320
          evolutionary_predators_incorporate=62854080
          evopred_first_absorb_flag=62854080
          leader_evopred=62920320
          avian_evopred=62920320
          leviathan_evo_pred=62920320
        }
        variables={ num_evopred_situations_ran=3 smorgasblorg_phenotypes=1 }
      }
    }
    species_db={
      10={ name={ key="Ssarathi" literal=yes } class="REP" traits={ trait="trait_malleable_genes" trait="trait_robust" } }
    }
    situations={ situations={
      0={ country=12 type=voidworm_country_situation progress=0 }
      1={ country=0 type=evolutionary_predators_situation progress=1860 last_month_progress=30 approach=situation_evolutionary_predators_incorporate
          stage_durations={ { start=0 end=3000 } } stage=0 }
    } }
    """;

  private static readonly LocalisationTable Text = LocalisationTable.FromYaml("""
    l_english:
     situation_evolutionary_predators_incorporate:0 "Incorporate"
    """);

  [Fact]
  public void Reads_the_situation_and_its_flags()
  {
    var evolution = new SaveContext(SaveGame.FromText(Gamestate), Text).GetAdaptiveEvolution();

    Assert.NotNull(evolution);
    Assert.Equal((1860d, 30d, 3000d, "Incorporate"), (evolution.Progress, evolution.LastMonthProgress, evolution.Target, evolution.Approach));
    Assert.Equal((3, 2), (evolution.RunCount, evolution.RollsDone));
    Assert.Equal(["avian", "mammalian"], evolution.DnaPools);
    Assert.Equal(["mammalian"], evolution.RolledSpeciesPools);
    Assert.Equal(["avian", "leader", "leviathan"], evolution.PendingChoices);
    Assert.Equal(("10", "Ssarathi"), (evolution.FounderSpeciesId, evolution.FounderSpecies));
    Assert.Equal(["trait_malleable_genes", "trait_robust"], evolution.FounderTraitKeys);
  }

  [Fact]
  public void Is_null_without_the_situation()
  {
    var other = Gamestate.Replace("evolutionary_predators_situation", "some_other_situation");
    Assert.Null(new SaveContext(SaveGame.FromText(other), Text).GetAdaptiveEvolution());
  }
}
