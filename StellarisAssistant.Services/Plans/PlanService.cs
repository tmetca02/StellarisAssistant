using System.Data;
using System.Data.Common;
using System.Text.Json;
using StellarisAssistant.Core;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Services.Reference;

namespace StellarisAssistant.Services.Plans;

internal sealed class PlanService(IDatabaseFacade database, IReferenceService references) : IPlanService
{
  public async Task<IReadOnlyList<EmpirePlan>> GetPlansAsync(bool includeArchived = false, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_plans");
    command.AddParameter("p_include_archived", includeArchived);
    return await ReadAsync(command, cancellationToken);
  }

  public async Task<EmpirePlan?> GetPlanAsync(long planId, int? version = null, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_plan");
    command.AddParameter("p_plan_id", planId);
    if (version is not null)
    {
      command.AddParameter("p_version", version.Value);
    }

    return (await ReadAsync(command, cancellationToken)).FirstOrDefault();
  }

  public async Task<EmpirePlan?> GetGamePlanAsync(long gameId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_game_plan");
    command.AddParameter("p_game_id", gameId);
    return (await ReadAsync(command, cancellationToken)).FirstOrDefault();
  }

  public async Task<IReadOnlyList<PlanVersionInfo>> GetVersionsAsync(long planId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_plan_versions");
    command.AddParameter("p_plan_id", planId);

    var versions = new List<PlanVersionInfo>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      versions.Add(new PlanVersionInfo(reader.Get<int>("version"), reader.Get<string>("note"), reader.Get<DateTimeOffset>("created_at")));
    }

    return versions;
  }

  public async Task<(long PlanId, int Version)> SaveAsync(
    long? planId, PlanKind kind, string name, EmpireDesign design, PlanStrategy strategy, string note = "", CancellationToken cancellationToken = default)
  {
    if (string.IsNullOrWhiteSpace(name))
    {
      throw new ArgumentException("Give the plan a name.");
    }

    using var strategyJson = JsonDocument.Parse(PlanJson.Serialize(Clean(strategy)));
    await using var command = database.CreateCommand("sp_save_plan", CommandType.StoredProcedure);
    command.AddParameter("p_plan_id", planId).DbType = DbType.Int64; // typed, so a null still reads as bigint
    command.AddParameter("p_kind", kind);
    command.AddParameter("p_name", name.Trim());
    command.AddParameter("p_game_version", references.GameVersion);
    command.AddParameter("p_species_name", design.Species.Name.Trim());
    command.AddParameter("p_species_archetype", Archetype(design.Species.Archetype));
    command.AddParameter("p_traits", Keys(design.Species.Traits));
    command.AddParameter("p_secondary_species_name", design.SecondarySpecies?.Name.Trim()).DbType = DbType.String;
    command.AddParameter("p_secondary_species_archetype", design.SecondarySpecies is { } second ? Archetype(second.Archetype) : null).DbType = DbType.String;
    command.AddParameter("p_secondary_traits", Keys(design.SecondarySpecies?.Traits ?? []));
    command.AddParameter("p_ethics", Keys(design.Ethics));
    command.AddParameter("p_authority", Blank(design.Authority)).DbType = DbType.String;
    command.AddParameter("p_civics", Keys(design.Civics));
    command.AddParameter("p_origin", Blank(design.Origin)).DbType = DbType.String;
    command.AddParameter("p_is_nomadic", design.IsNomadic);
    command.AddParameter("p_strategy", strategyJson);
    command.AddParameter("p_note", note.Trim());

    // Both INOUT parameters come back as the CALL's one result row.
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    if (!await reader.ReadAsync(cancellationToken))
    {
      throw new InvalidOperationException("sp_save_plan returned nothing.");
    }

    return (reader.Get<long>("p_plan_id"), reader.Get<int>("p_version"));
  }

  public async Task<long> StartRunAsync(long templateId, long gameId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_start_plan_run", CommandType.StoredProcedure);
    command.AddParameter("p_template_id", templateId);
    command.AddParameter("p_game_id", gameId);
    return Convert.ToInt64(await database.ExecuteScalarAsync(command, cancellationToken));
  }

  public async Task LinkRunAsync(long planId, long? gameId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_link_plan_run", CommandType.StoredProcedure);
    command.AddParameter("p_plan_id", planId);
    command.AddParameter("p_game_id", gameId).DbType = DbType.Int64;
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  public async Task SetArchivedAsync(long planId, bool archived, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_set_plan_archived", CommandType.StoredProcedure);
    command.AddParameter("p_plan_id", planId);
    command.AddParameter("p_is_archived", archived);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  public async Task DeleteAsync(long planId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_delete_plan", CommandType.StoredProcedure);
    command.AddParameter("p_plan_id", planId);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  /// <summary>Blank entries dropped, keys trimmed, each listed once: the editor's empty rows don't reach the database.</summary>
  internal static PlanStrategy Clean(PlanStrategy strategy) => new(
    strategy.Traditions
      .Where(t => !string.IsNullOrWhiteSpace(t.Tree))
      .DistinctBy(t => t.Tree.Trim())
      .Select(t => new TraditionTreePlan(t.Tree.Trim(), Keys(t.Picks), t.Note.Trim()))
      .ToList(),
    strategy.AscensionPerks
      .Where(p => !string.IsNullOrWhiteSpace(p.Perk))
      .DistinctBy(p => p.Perk.Trim())
      .Select(p => new AscensionPerkPlan(p.Perk.Trim(), p.Note.Trim()))
      .ToList(),
    strategy.Notes.Trim());

  private static string[] Keys(IEnumerable<string> keys) =>
    keys.Select(k => k.Trim()).Where(k => k.Length > 0).Distinct(StringComparer.Ordinal).ToArray();

  /// <summary>BIOLOGICAL, LITHOID or MACHINE (the table's CHECK); anything else is taken as organic.</summary>
  internal static string Archetype(string? archetype) =>
    archetype?.Trim().ToUpperInvariant() is "LITHOID" or "MACHINE" ? archetype.Trim().ToUpperInvariant() : "BIOLOGICAL";

  private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

  private async Task<IReadOnlyList<EmpirePlan>> ReadAsync(DbCommand command, CancellationToken cancellationToken)
  {
    var plans = new List<EmpirePlan>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      plans.Add(Read(reader));
    }

    return plans;
  }

  private static EmpirePlan Read(DbDataReader r)
  {
    string? Text(string column) => r.GetOrNull<string>(column);
    string[] List(string column) => r.GetOrNull<string[]>(column) ?? [];

    return new EmpirePlan(
      r.Get<long>("plan_id"),
      r.Get<PlanKind>("kind"),
      r.Get<string>("name"),
      r.Get<string>("game_version"),
      r.GetNullable<long>("source_plan_id"),
      Text("source_name"),
      r.GetNullable<int>("source_version"),
      r.GetNullable<long>("game_id"),
      Text("empire_name"),
      r.Get<bool>("is_archived"),
      r.IsNull("version") ? 0 : r.Get<int>("version"),
      new EmpireDesign(
        new SpeciesDesign(Text("species_name") ?? string.Empty, Text("species_archetype") ?? "BIOLOGICAL", List("traits")),
        Text("secondary_species_name") is { } secondName ? new SpeciesDesign(secondName, Text("secondary_species_archetype") ?? "BIOLOGICAL", List("secondary_traits")) : null,
        List("ethics"),
        Text("authority"),
        List("civics"),
        Text("origin"),
        !r.IsNull("is_nomadic") && r.Get<bool>("is_nomadic")),
      r.IsNull("strategy") ? PlanStrategy.Empty : PlanJson.Deserialize(r.Get<string>("strategy")),
      Text("note") ?? string.Empty,
      r.Get<DateTimeOffset>("created_at"),
      r.Get<DateTimeOffset>("updated_at"));
  }
}
