namespace StellarisAssistant.Parser.Model;

/// <summary>
/// The Evolutionary Predators origin's Adaptive Evolution situation and what the save keeps about it.
/// The game rolls a random positive trait from a pool chosen at each completion (event bio.1005); the
/// pools are tags (pop_growth, leader, mammalian...). The save doesn't keep which pool each roll used,
/// only the flags below.
/// </summary>
public sealed record AdaptiveEvolution
{
  /// <summary>The situation's progress towards the next roll, and its gain last month.</summary>
  public required double Progress { get; init; }
  public required double LastMonthProgress { get; init; }

  /// <summary>Progress the next roll needs (the stage's end: 1,000 × the run count).</summary>
  public required double Target { get; init; }

  /// <summary>The approach (Consume, Incorporate, Synthesize) by name, and its key.</summary>
  public required string Approach { get; init; }
  public required string ApproachKey { get; init; }

  /// <summary>num_evopred_situations_ran: 1 before the first roll, so rolls done = this − 1.</summary>
  public required int RunCount { get; init; }

  public int RollsDone => Math.Max(0, RunCount - 1);

  /// <summary>Species-class pools whose DNA the empire holds now (consumed_X_dna flags): mammalian, reptilian...</summary>
  public required IReadOnlyList<string> DnaPools { get; init; }

  /// <summary>Species-class pools rolled from at least once (smorgasblorg_X flags).</summary>
  public required IReadOnlyList<string> RolledSpeciesPools { get; init; }

  /// <summary>The pools offered by a choice waiting for the player (X_evopred flags), empty when none is pending.</summary>
  public required IReadOnlyList<string> PendingChoices { get; init; }

  /// <summary>The founder species (the one the rolls change) and its trait keys.</summary>
  public required string FounderSpeciesId { get; init; }
  public required string FounderSpecies { get; init; }
  public required IReadOnlyList<string> FounderTraitKeys { get; init; }
}
