using System.Text.Json.Nodes;

namespace StellarisAssistant.Services.Evolution;

/// <summary>A trait the founder species gained, first seen at <paramref name="GameDate"/>.</summary>
/// <param name="ByRoll">An Adaptive Evolution roll happened since the save before (the run count went up).</param>
public sealed record EvolutionGain(string TraitKey, string GameDate, int RunCount, bool ByRoll);

/// <summary>The founder species' trait gains in an Evolutionary Predators game, for the Adaptive Evolution tab.</summary>
public interface IEvolutionService
{
  /// <summary>Records the traits the founder gained between two consecutive states. Does nothing outside Evolutionary Predators games.</summary>
  Task RecordAsync(long gameId, JsonObject? previous, JsonObject current, CancellationToken cancellationToken = default);

  /// <summary>
  /// Rebuilds the gains from the stored saves (oldest first), for a game recorded before this was kept.
  /// Stored saves thin out to bookmarks over time, so older dates are approximate. Returns how many were found.
  /// </summary>
  Task<int> BackfillAsync(long gameId, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<EvolutionGain>> GetGainsAsync(long gameId, CancellationToken cancellationToken = default);
}
