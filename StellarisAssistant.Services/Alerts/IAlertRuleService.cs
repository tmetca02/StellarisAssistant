using StellarisAssistant.Core;

namespace StellarisAssistant.Services.Alerts;

/// <summary>Alert rules: drafted by the AI, approved (or not) by the player, run after every save.</summary>
public interface IAlertRuleService
{
  /// <summary>The rules a game sees (its own and the all-games ones): proposed first, then active, then off.</summary>
  Task<IReadOnlyList<AlertRule>> GetRulesAsync(long gameId, AlertRuleStatus? status = null, bool includeDismissed = false, CancellationToken cancellationToken = default);

  /// <summary>
  /// Validates a drafted rule, replays it over the game's stored history (the dry run) and stores it as
  /// proposed. Throws <see cref="ArgumentException"/> listing what's wrong with it.
  /// </summary>
  /// <param name="forAllGames">The rule applies to every game rather than just <paramref name="gameId"/>.</param>
  Task<AlertRule> ProposeAsync(
    long gameId,
    bool forAllGames,
    string name,
    AlertRuleDefinition definition,
    string rationale,
    long? conversationId,
    CancellationToken cancellationToken = default);

  /// <summary>Approve (active), switch off, switch back on, or dismiss.</summary>
  Task SetStatusAsync(long alertRuleId, AlertRuleStatus status, CancellationToken cancellationToken = default);

  /// <summary>Deletes a rule. Its past alerts stay; a live one resolves at the next save.</summary>
  Task DeleteAsync(long alertRuleId, CancellationToken cancellationToken = default);
}
