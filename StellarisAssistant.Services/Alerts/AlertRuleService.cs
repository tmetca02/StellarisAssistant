using System.Data;
using System.Data.Common;
using System.Text.Json;
using StellarisAssistant.Core;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Rules;
using StellarisAssistant.Rules.AlertRules;
using StellarisAssistant.Services.Snapshots;

namespace StellarisAssistant.Services.Alerts;

internal sealed class AlertRuleService(IDatabaseFacade database, ISnapshotService snapshots) : IAlertRuleService
{
  public async Task<IReadOnlyList<AlertRule>> GetRulesAsync(
    long gameId, AlertRuleStatus? status = null, bool includeDismissed = false, CancellationToken cancellationToken = default)
  {
    await using var command = RulesCommand(database, gameId, status, includeDismissed);
    return await ReadRulesAsync(await database.ExecuteReaderAsync(command, cancellationToken), cancellationToken);
  }

  public async Task<AlertRule> ProposeAsync(
    long gameId,
    bool forAllGames,
    string name,
    AlertRuleDefinition definition,
    string rationale,
    long? conversationId,
    CancellationToken cancellationToken = default)
  {
    var problems = RuleLogic.Validate(definition).ToList();
    if (string.IsNullOrWhiteSpace(name))
    {
      problems.Insert(0, "Give the rule a short name.");
    }

    if (problems.Count > 0)
    {
      throw new ArgumentException(string.Join(" ", problems));
    }

    var dryRun = await DryRunAsync(gameId, definition, cancellationToken);

    using var definitionJson = JsonDocument.Parse(AlertRuleJson.ToJson(definition).ToJsonString());
    using var dryRunJson = JsonDocument.Parse(JsonSerializer.Serialize(dryRun, AlertRuleJson.Options));

    await using var command = database.CreateCommand("sp_propose_alert_rule", CommandType.StoredProcedure);
    command.AddParameter("p_game_id", forAllGames ? null : gameId).DbType = DbType.Int64;
    command.AddParameter("p_name", name.Trim());
    command.AddParameter("p_definition", definitionJson);
    command.AddParameter("p_rationale", rationale ?? string.Empty);
    command.AddParameter("p_dry_run", dryRunJson);
    command.AddParameter("p_conversation_id", conversationId).DbType = DbType.Int64;
    command.AddParameter("p_source", AlertRuleSource.AI);

    long id;
    try
    {
      // The INOUT p_alert_rule_id comes back as the CALL's result row.
      id = Convert.ToInt64(await database.ExecuteScalarAsync(command, cancellationToken));
    }
    catch (DbException ex) when (ex.Message.Contains("alert_rules_live_name_key", StringComparison.Ordinal))
    {
      throw new ArgumentException($"There's already a rule called \"{name.Trim()}\"; pick another name or ask the player to dismiss that one.");
    }

    return new AlertRule(id, forAllGames ? null : gameId, AlertRuleSource.AI, name.Trim(), definition, AlertRuleStatus.Proposed,
      rationale ?? string.Empty, dryRun, DateTimeOffset.Now, null);
  }

  public async Task SetStatusAsync(long alertRuleId, AlertRuleStatus status, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_set_alert_rule_status", CommandType.StoredProcedure);
    command.AddParameter("p_alert_rule_id", alertRuleId);
    command.AddParameter("p_status", status);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  public async Task DeleteAsync(long alertRuleId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_delete_alert_rule", CommandType.StoredProcedure);
    command.AddParameter("p_alert_rule_id", alertRuleId);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  /// <summary>The rule replayed over the stored metrics and checked against the latest two saves.</summary>
  private async Task<AlertRuleDryRun> DryRunAsync(long gameId, AlertRuleDefinition definition, CancellationToken cancellationToken)
  {
    var current = await snapshots.GetCurrentStateAsync(gameId, cancellationToken)
      ?? throw new ArgumentException("No save of this game is stored yet, so the rule can't be tried.");
    var history = await snapshots.GetMetricsAsync(gameId, cancellationToken: cancellationToken);

    StateView? previous = null;
    if (history.LastOrDefault(m => string.CompareOrdinal(m.GameDate, current.GameDate) < 0) is { } before
        && await snapshots.GetStateAtAsync(gameId, before.GameDate, cancellationToken) is { } earlier
        && earlier.GameDate != current.GameDate)
    {
      previous = new StateView(earlier.State);
    }

    return RuleDryRun.Run(definition, history, new StateView(current.State), previous);
  }

  internal static DbCommand RulesCommand(IDatabaseFacade database, long gameId, AlertRuleStatus? status, bool includeDismissed)
  {
    var command = database.CreateCommand("fn_get_alert_rules");
    command.AddParameter("p_game_id", gameId);
    if (status is { } wanted)
    {
      command.AddParameter("p_status", wanted);
    }

    command.AddParameter("p_include_dismissed", includeDismissed);
    return command;
  }

  /// <summary>Rules from fn_get_alert_rules. A definition that can't be read back is skipped rather than failing every save.</summary>
  internal static async Task<IReadOnlyList<AlertRule>> ReadRulesAsync(DbDataReader reader, CancellationToken cancellationToken)
  {
    await using (reader)
    {
      var rules = new List<AlertRule>();
      while (await reader.ReadAsync(cancellationToken))
      {
        AlertRuleDefinition? definition;
        try
        {
          definition = AlertRuleJson.Definition(reader.Get<string>("definition"));
        }
        catch (JsonException)
        {
          definition = null;
        }

        if (definition is null)
        {
          continue;
        }

        AlertRuleDryRun? dryRun = null;
        if (!reader.IsNull("dry_run"))
        {
          try
          {
            dryRun = JsonSerializer.Deserialize<AlertRuleDryRun>(reader.Get<string>("dry_run"), AlertRuleJson.Options);
          }
          catch (JsonException)
          {
          }
        }

        rules.Add(new AlertRule(
          reader.Get<long>("alert_rule_id"),
          reader.GetNullable<long>("game_id"),
          reader.Get<AlertRuleSource>("source"),
          reader.Get<string>("name"),
          definition,
          reader.Get<AlertRuleStatus>("status"),
          reader.Get<string>("rationale"),
          dryRun,
          reader.Get<DateTimeOffset>("created_at"),
          reader.GetNullable<DateTimeOffset>("approved_at")));
      }

      return rules;
    }
  }
}
