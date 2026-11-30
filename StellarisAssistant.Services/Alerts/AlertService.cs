using System.Data;
using System.Data.Common;
using System.Text.Json;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Rules;
using StellarisAssistant.Rules.AlertRules;
using StellarisAssistant.Rules.Alerts;

namespace StellarisAssistant.Services.Alerts;

internal sealed class AlertService(IDatabaseFacade database) : IAlertService
{
  public Task<AlertRunResult> DetectAsync(long gameId, JsonObject state, JsonObject? previous, CancellationToken cancellationToken = default) =>
    // The live fingerprints (for hysteresis) and the apply happen in one transaction, so a detector
    // never decides against a set of alerts that changed underneath it.
    database.ExecuteInTransactionAsync(
      async (transaction, ct) =>
      {
        await using var read = AlertsCommand(gameId, includeResolved: false, limit: 10_000);
        var live = (await ReadAlertsAsync(await transaction.ExecuteReaderAsync(read, ct), ct))
          .Select(a => a.Fingerprint)
          .ToHashSet(StringComparer.Ordinal);

        // The player's approved rules run beside the built-in detectors.
        await using var rulesCommand = AlertRuleService.RulesCommand(database, gameId, AlertRuleStatus.Active, includeDismissed: false);
        var rules = await AlertRuleService.ReadRulesAsync(await transaction.ExecuteReaderAsync(rulesCommand, ct), ct);

        var view = new StateView(state);
        var context = new DetectionContext(view, previous is null ? null : new StateView(previous), live);
        var candidates = AlertEngine.Detect(context, AlertEngine.BuiltIn.Concat(rules.Select(r => new AlertRuleDetector(r))));

        using var document = JsonDocument.Parse(ToJson(candidates).ToJsonString());
        await using var apply = database.CreateCommand("sp_apply_alerts", CommandType.StoredProcedure);
        apply.AddParameter("p_game_id", gameId);
        apply.AddParameter("p_game_date", view.GameDate);
        apply.AddParameter("p_alerts", document);

        // The INOUT p_raised comes back as the CALL's result row.
        var raised = Convert.ToInt32(await transaction.ExecuteScalarAsync(apply, ct));
        return new AlertRunResult(view.GameDate, candidates.Count, raised);
      },
      cancellationToken);

  public async Task<IReadOnlyList<Alert>> GetAlertsAsync(
    long gameId, bool includeResolved = false, int limit = 200, CancellationToken cancellationToken = default)
  {
    await using var command = AlertsCommand(gameId, includeResolved, limit);
    return await ReadAlertsAsync(await database.ExecuteReaderAsync(command, cancellationToken), cancellationToken);
  }

  public Task AcknowledgeAsync(long alertId, CancellationToken cancellationToken = default) =>
    SetStatusAsync(alertId, AlertStatus.Acknowledged, null, cancellationToken);

  public Task SnoozeAsync(long alertId, string untilGameDate, CancellationToken cancellationToken = default) =>
    SetStatusAsync(alertId, AlertStatus.Snoozed, untilGameDate, cancellationToken);

  public Task ReopenAsync(long alertId, CancellationToken cancellationToken = default) =>
    SetStatusAsync(alertId, AlertStatus.Open, null, cancellationToken);

  private async Task SetStatusAsync(long alertId, AlertStatus status, string? snoozedUntil, CancellationToken cancellationToken)
  {
    await using var command = database.CreateCommand("sp_set_alert_status", CommandType.StoredProcedure);
    command.AddParameter("p_alert_id", alertId);
    command.AddParameter("p_status", status);
    if (snoozedUntil is not null)
    {
      command.AddParameter("p_snoozed_until", snoozedUntil);
    }

    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  /// <summary>The candidates as sp_apply_alerts reads them: an array of flat objects, severities in the enum's spelling.</summary>
  internal static JsonArray ToJson(IEnumerable<AlertCandidate> candidates) =>
    new(candidates.Select(c => (JsonNode)new JsonObject
    {
      ["detector"] = c.Detector,
      ["fingerprint"] = c.Fingerprint,
      ["severity"] = c.Severity.ToString().ToLowerInvariant(),
      ["title"] = c.Title,
      ["detail"] = c.Detail,
      ["evidence"] = c.Evidence.DeepClone(),
      ["rule_id"] = c.RuleId,
    }).ToArray());

  private DbCommand AlertsCommand(long gameId, bool includeResolved, int limit)
  {
    var command = database.CreateCommand("fn_get_alerts");
    command.AddParameter("p_game_id", gameId);
    command.AddParameter("p_include_resolved", includeResolved);
    command.AddParameter("p_limit", limit);
    return command;
  }

  private static async Task<IReadOnlyList<Alert>> ReadAlertsAsync(DbDataReader reader, CancellationToken cancellationToken)
  {
    await using (reader)
    {
      var alerts = new List<Alert>();
      while (await reader.ReadAsync(cancellationToken))
      {
        alerts.Add(new Alert(
          reader.Get<long>("alert_id"),
          reader.Get<string>("detector"),
          reader.Get<string>("fingerprint"),
          reader.Get<AlertSeverity>("severity"),
          reader.Get<string>("title"),
          reader.Get<string>("detail"),
          JsonNode.Parse(reader.Get<string>("evidence"))?.AsObject() ?? [],
          reader.Get<AlertStatus>("status"),
          reader.Get<string>("raised_at"),
          reader.Get<string>("updated_at"),
          reader.GetOrNull<string>("resolved_at"),
          reader.GetOrNull<string>("snoozed_until")));
      }

      return alerts;
    }
  }
}
