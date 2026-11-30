using StellarisAssistant.Core;

namespace StellarisAssistant.Services.Plans;

/// <summary>Empire plans: templates, the runs started from them for a game, and every saved version.</summary>
public interface IPlanService
{
  /// <summary>Every plan at its latest version: templates first, then runs, most recently changed first.</summary>
  Task<IReadOnlyList<EmpirePlan>> GetPlansAsync(bool includeArchived = false, CancellationToken cancellationToken = default);

  /// <summary>One plan at <paramref name="version"/> (the latest when null), or null.</summary>
  Task<EmpirePlan?> GetPlanAsync(long planId, int? version = null, CancellationToken cancellationToken = default);

  /// <summary>The run <paramref name="gameId"/> follows, at its latest version, or null.</summary>
  Task<EmpirePlan?> GetGamePlanAsync(long gameId, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<PlanVersionInfo>> GetVersionsAsync(long planId, CancellationToken cancellationToken = default);

  /// <summary>
  /// Saves a plan: a new one (<paramref name="planId"/> null) or the next version of an existing one. Saving
  /// what the latest version already says adds no version.
  /// </summary>
  /// <returns>The plan id and the version that holds this content.</returns>
  Task<(long PlanId, int Version)> SaveAsync(
    long? planId, PlanKind kind, string name, EmpireDesign design, PlanStrategy strategy, string note = "", CancellationToken cancellationToken = default);

  /// <summary>Starts a run of a template for a game (the game's previous run is archived).</summary>
  /// <returns>The new run's id.</returns>
  Task<long> StartRunAsync(long templateId, long gameId, CancellationToken cancellationToken = default);

  /// <summary>Links a run to a game, or unlinks it (null).</summary>
  Task LinkRunAsync(long planId, long? gameId, CancellationToken cancellationToken = default);

  Task SetArchivedAsync(long planId, bool archived, CancellationToken cancellationToken = default);

  Task DeleteAsync(long planId, CancellationToken cancellationToken = default);
}
