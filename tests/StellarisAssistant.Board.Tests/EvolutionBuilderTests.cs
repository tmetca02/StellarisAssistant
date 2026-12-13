using StellarisAssistant.Parser.Model;

namespace StellarisAssistant.Board.Tests;

public class EvolutionBuilderTests
{
  private static readonly EvolutionTrait[] Traits =
  [
    new("trait_robust", "Robust", 2, ["organic", "positive", "leader", "habitability"]),
    new("trait_talented", "Talented", 1, ["organic", "positive", "leader"]),
    new("trait_spatial_mastery", "Spatial Mastery", 2, ["organic", "positive", "leader", "avian", "species"]),
    new("trait_flight", "Flight", 2, ["organic", "positive", "leader", "avian", "species", "genetic_ascension"]),
    new("trait_fertile", "Fertile", 2, ["organic", "positive", "pop_growth"]),
    new("trait_slow_breeders", "Slow Breeders", -1, ["organic", "negative", "pop_growth"]),
    new("trait_malleable_genes", "Malleable Genes", 6, ["organic", "positive", "special"]),
    new("trait_enduring", "Enduring", 1, ["organic", "positive", "leader", "individual"]),
  ];

  private static AdaptiveEvolution Evolution(params string[] owned) => new()
  {
    Progress = 1500,
    LastMonthProgress = 50,
    Target = 3000,
    Approach = "Incorporate",
    ApproachKey = "situation_evolutionary_predators_incorporate",
    RunCount = 3,
    DnaPools = ["avian"],
    RolledSpeciesPools = [],
    PendingChoices = ["leader", "avian"],
    FounderSpeciesId = "10",
    FounderSpecies = "Ssarathi",
    FounderTraitKeys = owned,
  };

  [Fact]
  public void Pools_follow_the_trait_tags()
  {
    var board = EvolutionBuilder.Build(Evolution("trait_malleable_genes", "trait_robust"), Traits, [new("trait_robust", "2210.01.01", true)], isGestalt: false);

    var leader = board.Pools.Single(p => p.Tag == "leader");
    // Phenotype traits (tag species) stay out of the general pools; Robust is owned, so one is left.
    Assert.Equal(["Enduring", "Talented", "Robust"], leader.Traits.Select(t => t.Name)); // owned last
    Assert.Equal(2, leader.Remaining);
    Assert.True(leader.OfferedNow);
    Assert.Equal("2210.01.01", leader.Traits.Single(t => t.Key == "trait_robust").GainedAt);

    var avian = board.Pools.Single(p => p.Tag == "avian");
    Assert.Equal((true, true, false), (avian.IsSpeciesPool, avian.HasDna, avian.EverRolled));
    Assert.Equal(["Flight", "Spatial Mastery"], avian.Traits.Select(t => t.Name));
    Assert.Equal(1, avian.Remaining); // Flight waits for genetic ascension

    Assert.Equal(["Fertile"], board.Pools.Single(p => p.Tag == "pop_growth").Traits.Select(t => t.Name)); // negatives aren't rolled
    Assert.False(board.Pools.Single(p => p.Tag == "mammalian").HasDna);
    Assert.DoesNotContain(board.Pools.SelectMany(p => p.Traits), t => t.Key == "trait_malleable_genes"); // special
    Assert.Equal(["Leaders", "Avian"], board.PendingChoices);
    Assert.Equal((30d, 2), (board.MonthsToRoll!.Value, board.RollsDone));
    Assert.Equal("random", board.Pools[^1].Tag); // Chaos, the longest list, comes last
  }

  [Fact]
  public void The_log_lists_the_pools_a_trait_could_have_come_from()
  {
    var board = EvolutionBuilder.Build(Evolution(), Traits,
      [new("trait_robust", "2210.01.01", true), new("trait_spatial_mastery", "2215.01.01", false)], isGestalt: false);

    Assert.Equal(["Leaders", "Habitability"], board.Log[0].Pools);
    Assert.Equal(["Avian"], board.Log[1].Pools);
    Assert.False(board.Log[1].ByRoll);
  }

  [Fact]
  public void Gestalts_do_not_roll_leader_only_traits() =>
    Assert.DoesNotContain(
      EvolutionBuilder.Build(Evolution(), Traits, [], isGestalt: true).Pools.Single(p => p.Tag == "leader").Traits,
      t => t.Key == "trait_enduring");
}

public class TimelineTests
{
  private static readonly int[] Years = Enumerable.Range(2200, 47).ToArray(); // 2200…2246
  private static readonly HashSet<int> Bookmarks = [2200, 2210, 2220, 2230, 2240];

  [Fact]
  public void The_live_board_lists_bookmark_years_and_every_year_since_the_last_bookmark() =>
    Assert.Equal(
      [2200, 2210, 2220, 2230, 2240, 2241, 2242, 2243, 2244, 2245, 2246],
      BoardBuilder.TimelineYears(Years, Bookmarks, 2246, isHistorical: false).Order());

  [Fact]
  public void A_picked_year_lists_five_years_on_either_side_instead() =>
    Assert.Equal(
      [2200, 2210, 2220, 2225, 2226, 2227, 2228, 2229, 2230, 2231, 2232, 2233, 2234, 2235, 2240, 2246],
      BoardBuilder.TimelineYears(Years, Bookmarks, 2230, isHistorical: true).Order());
}
