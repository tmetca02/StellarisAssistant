using Npgsql;
using StellarisAssistant.Core;

namespace StellarisAssistant.Database.Configuration;

/// <summary>
/// Creates the shared, pooled <see cref="NpgsqlDataSource"/> and maps PostgreSQL enums to C# enums.
/// Every enum in StellarisAssistant.Data/Types needs a MapEnum line here.
/// </summary>
internal static class DataSourceFactory
{
  public static NpgsqlDataSource Create(DatabaseOptions options)
  {
    var builder = new NpgsqlDataSourceBuilder(ConnectionStringFactory.BuildPostgres(options));

    // Members map by snake_case name: GameStatus.Archived = 'archived'.
    builder.MapEnum<GameStatus>("game_status");
    builder.MapEnum<SnapshotKind>("snapshot_kind");
    builder.MapEnum<RefKind>("ref_kind");
    builder.MapEnum<AlertSeverity>("alert_severity");
    builder.MapEnum<AlertStatus>("alert_status");
    builder.MapEnum<ChatEntryKind>("chat_entry_kind");
    builder.MapEnum<AlertRuleStatus>("alert_rule_status");
    builder.MapEnum<AlertRuleSource>("alert_rule_source");
    builder.MapEnum<PlanKind>("plan_kind");
    builder.MapEnum<GuideDocKind>("guide_doc_kind");

    return builder.Build();
  }
}
