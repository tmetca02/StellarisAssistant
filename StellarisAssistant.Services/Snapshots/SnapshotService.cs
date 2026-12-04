using System.Data;
using System.Data.Common;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Options;
using StellarisAssistant.Core;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Parser.Saves;
using StellarisAssistant.Services.State;

namespace StellarisAssistant.Services.Snapshots;

internal sealed class SnapshotService(IDatabaseFacade database, IOptionsMonitor<IngestionOptions> options) : ISnapshotService
{
  public Task<SnapshotWriteResult> SaveAsync(long gameId, ExtractedState state, CancellationToken cancellationToken = default) =>
    // The current state is read inside the transaction, and the delta computed there too: if another
    // save of this game lands first, sp_save_snapshot raises a serialization failure, the facade retries
    // the whole unit, and the retry diffs against the new current state.
    database.ExecuteInTransactionAsync(
      async (transaction, ct) =>
      {
        await using var read = CurrentStateCommand(gameId);
        var current = await ReadCurrentStateAsync(await transaction.ExecuteReaderAsync(read, ct), ct);
        var date = state.Date.ToString();

        var kind = SnapshotKind.Bookmark;
        JsonNode payload = state.State;
        if (current is not null)
        {
          var currentDate = ParseDate(current.GameDate);
          if (state.Date == currentDate)
          {
            // The same save read again: unchanged, unless this version of the app extracts sections the
            // stored state lacks (the newest save is re-read at every startup, so an update shows at once).
            if (NewSections(current.State, state.State) is { Count: > 0 } sections)
            {
              using var added = JsonDocument.Parse(sections.ToJsonString());
              await using var add = database.CreateCommand("sp_add_state_sections", CommandType.StoredProcedure);
              add.AddParameter("p_game_id", gameId);
              add.AddParameter("p_game_date", date);
              add.AddParameter("p_sections", added);
              await transaction.ExecuteNonQueryAsync(add, ct);
              return new SnapshotWriteResult(SnapshotWriteOutcome.Refreshed, date, current.SnapshotId, 0, current.State);
            }

            return new SnapshotWriteResult(SnapshotWriteOutcome.Duplicate, date, current.SnapshotId, 0);
          }

          if (state.Date < currentDate)
          {
            return new SnapshotWriteResult(SnapshotWriteOutcome.OlderThanCurrent, date, null, 0);
          }

          var years = Math.Max(1, options.CurrentValue.BookmarkEveryYears);
          if (state.Date < ParseDate(current.LastBookmarkDate).AddYears(years))
          {
            kind = SnapshotKind.Delta;
            payload = JsonMergePatch.Diff(current.State, state.State)!;
          }
        }

        var json = payload.ToJsonString();
        using var document = JsonDocument.Parse(json);

        await using var save = database.CreateCommand("sp_save_snapshot", CommandType.StoredProcedure);
        save.AddParameter("p_game_id", gameId);
        save.AddParameter("p_game_date", date);
        save.AddParameter("p_kind", kind);
        save.AddParameter("p_payload", document); // JsonDocument is sent as jsonb
        if (kind == SnapshotKind.Delta)
        {
          save.AddParameter("p_previous_date", current!.GameDate);
        }

        // The INOUT p_snapshot_id (left at its default) comes back as the CALL's result row.
        var snapshotId = Convert.ToInt64(await transaction.ExecuteScalarAsync(save, ct));

        await using var metrics = MetricsCommand(gameId, state.Metrics);
        await transaction.ExecuteNonQueryAsync(metrics, ct);

        var outcome = kind == SnapshotKind.Bookmark ? SnapshotWriteOutcome.Bookmark : SnapshotWriteOutcome.Delta;
        return new SnapshotWriteResult(outcome, date, snapshotId, json.Length, current?.State);
      },
      cancellationToken);

  /// <summary>Top-level sections in <paramref name="fresh"/> that <paramref name="stored"/> doesn't have, with the newer schema version.</summary>
  internal static JsonObject NewSections(JsonObject stored, JsonObject fresh)
  {
    var sections = new JsonObject();
    foreach (var (key, value) in fresh)
    {
      if (!stored.ContainsKey(key) && value is not null)
      {
        sections[key] = value.DeepClone();
      }
    }

    if (sections.Count > 0 && fresh["schema_version"] is { } version)
    {
      sections["schema_version"] = version.DeepClone();
    }

    return sections;
  }

  public async Task<CurrentState?> GetCurrentStateAsync(long gameId, CancellationToken cancellationToken = default)
  {
    await using var command = CurrentStateCommand(gameId);
    return await ReadCurrentStateAsync(await database.ExecuteReaderAsync(command, cancellationToken), cancellationToken);
  }

  public async Task<HistoricalState?> GetStateAtAsync(long gameId, string gameDate, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_state_at");
    command.AddParameter("p_game_id", gameId);
    command.AddParameter("p_game_date", gameDate);

    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    if (!await reader.ReadAsync(cancellationToken))
    {
      return null;
    }

    return new HistoricalState(reader.Get<long>("snapshot_id"), reader.Get<string>("game_date"), ParseState(reader.Get<string>("state")));
  }

  public async Task<IReadOnlyList<SnapshotInfo>> GetSnapshotsAsync(long gameId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_snapshots");
    command.AddParameter("p_game_id", gameId);

    var snapshots = new List<SnapshotInfo>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      snapshots.Add(new SnapshotInfo(
        reader.Get<long>("snapshot_id"),
        reader.Get<string>("game_date"),
        reader.Get<SnapshotKind>("kind"),
        reader.GetNullable<long>("base_snapshot_id"),
        reader.Get<int>("payload_bytes"),
        reader.Get<DateTimeOffset>("created_at")));
    }

    return snapshots;
  }

  public async Task<IReadOnlyList<SnapshotMetrics>> GetMetricsAsync(
    long gameId, string? fromDate = null, string? toDate = null, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_snapshot_metrics");
    command.AddParameter("p_game_id", gameId);
    if (fromDate is not null)
    {
      command.AddParameter("p_from_date", fromDate);
    }

    if (toDate is not null)
    {
      command.AddParameter("p_to_date", toDate);
    }

    var rows = new List<SnapshotMetrics>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      // By column name: the function returns the table's row type (SETOF snapshot_metrics).
      double D(string column) => reader.Get<double>(column);

      rows.Add(new SnapshotMetrics
      {
        GameDate = reader.Get<string>("game_date"),
        Energy = D("energy"),
        Minerals = D("minerals"),
        Food = D("food"),
        ConsumerGoods = D("consumer_goods"),
        Alloys = D("alloys"),
        Unity = D("unity"),
        Influence = D("influence"),
        Trade = D("trade"),
        EnergyNet = D("energy_net"),
        MineralsNet = D("minerals_net"),
        FoodNet = D("food_net"),
        ConsumerGoodsNet = D("consumer_goods_net"),
        AlloysNet = D("alloys_net"),
        UnityNet = D("unity_net"),
        InfluenceNet = D("influence_net"),
        TradeNet = D("trade_net"),
        PhysicsResearch = D("physics_research"),
        SocietyResearch = D("society_research"),
        EngineeringResearch = D("engineering_research"),
        FleetPower = D("fleet_power"),
        Colonies = reader.Get<int>("colonies"),
        Pops = reader.Get<long>("pops"),
        Technologies = reader.Get<int>("technologies"),
        IdeologyStrength = reader.GetNullable<double>("ideology_strength"),
      });
    }

    return rows;
  }

  private DbCommand CurrentStateCommand(long gameId)
  {
    var command = database.CreateCommand("fn_get_current_state");
    command.AddParameter("p_game_id", gameId);
    return command;
  }

  private static async Task<CurrentState?> ReadCurrentStateAsync(DbDataReader reader, CancellationToken cancellationToken)
  {
    await using (reader)
    {
      if (!await reader.ReadAsync(cancellationToken))
      {
        return null;
      }

      return new CurrentState(reader.Get<long>("snapshot_id"), reader.Get<string>("game_date"), reader.Get<string>("last_bookmark_date"), ParseState(reader.Get<string>("state")));
    }
  }

  private DbCommand MetricsCommand(long gameId, SnapshotMetrics m)
  {
    var command = database.CreateCommand("sp_save_snapshot_metrics", CommandType.StoredProcedure);
    command.AddParameter("p_game_id", gameId);
    command.AddParameter("p_game_date", m.GameDate);
    command.AddParameter("p_energy", m.Energy);
    command.AddParameter("p_minerals", m.Minerals);
    command.AddParameter("p_food", m.Food);
    command.AddParameter("p_consumer_goods", m.ConsumerGoods);
    command.AddParameter("p_alloys", m.Alloys);
    command.AddParameter("p_unity", m.Unity);
    command.AddParameter("p_influence", m.Influence);
    command.AddParameter("p_trade", m.Trade);
    command.AddParameter("p_energy_net", m.EnergyNet);
    command.AddParameter("p_minerals_net", m.MineralsNet);
    command.AddParameter("p_food_net", m.FoodNet);
    command.AddParameter("p_consumer_goods_net", m.ConsumerGoodsNet);
    command.AddParameter("p_alloys_net", m.AlloysNet);
    command.AddParameter("p_unity_net", m.UnityNet);
    command.AddParameter("p_influence_net", m.InfluenceNet);
    command.AddParameter("p_trade_net", m.TradeNet);
    command.AddParameter("p_physics_research", m.PhysicsResearch);
    command.AddParameter("p_society_research", m.SocietyResearch);
    command.AddParameter("p_engineering_research", m.EngineeringResearch);
    command.AddParameter("p_fleet_power", m.FleetPower);
    command.AddParameter("p_colonies", m.Colonies);
    command.AddParameter("p_pops", m.Pops);
    command.AddParameter("p_technologies", m.Technologies);
    // Typed, so a null (no ideology) still goes out as double precision rather than an untyped null.
    command.AddParameter("p_ideology_strength", m.IdeologyStrength).DbType = DbType.Double;
    return command;
  }

  private static GameDate ParseDate(string text) =>
    GameDate.TryParse(text, out var date) ? date : throw new FormatException($"'{text}' isn't a game date.");

  private static JsonObject ParseState(string json) =>
    JsonNode.Parse(json)?.AsObject() ?? throw new InvalidDataException("A stored state isn't a JSON object.");
}
