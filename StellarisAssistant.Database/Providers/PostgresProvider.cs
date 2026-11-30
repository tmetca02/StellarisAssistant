using System.Data;
using System.Data.Common;
using System.Text.RegularExpressions;
using Npgsql;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Database.Models;

namespace StellarisAssistant.Database.Providers;

internal sealed partial class PostgresProvider(DatabaseOptions options) : IDatabaseProvider, IAsyncDisposable, IDisposable
{
  // Built on first use. It pools connections and holds the enum mappings, and loads the database's
  // type information when it opens its first connection, so InitializeAsync must run before that.
  private readonly Lazy<NpgsqlDataSource> _dataSource = new(() => DataSourceFactory.Create(options));

  public DatabaseOptions Options => options;
  public DatabaseProvider Kind => DatabaseProvider.PostgreSQL;
  public string MaintenanceDatabase => "postgres";
  public bool SupportsSchemaScripts => true;

  public async Task<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken) =>
    await _dataSource.Value.OpenConnectionAsync(cancellationToken);

  public DbConnection CreateConnection(string? database = null) =>
    new NpgsqlConnection(ConnectionStringFactory.BuildPostgres(options, database));

  // TableDirect and StoredProcedure stay as they are until PrepareCommand, which needs the parameters.
  public DbCommand CreateCommand(string commandText, CommandType commandType) =>
    new NpgsqlCommand(commandText) { CommandType = commandType };

  // PostgreSQL calls functions with SELECT and procedures with CALL, and Npgsql's StoredProcedure
  // only generates CALL. So the call is written here, from the routine name and the parameters,
  // using named arguments (p_status => @p_status): parameter order doesn't matter, as on SQL Server.
  public bool Owns(DbCommand command) => command is NpgsqlCommand;

  public void PrepareCommand(DbCommand command)
  {
    switch (command.CommandType)
    {
      case CommandType.TableDirect:
        command.CommandText = $"SELECT * FROM {RoutineName(command.CommandText)}({Arguments(command, includeOutput: false)})";
        command.CommandType = CommandType.Text;
        break;

      case CommandType.StoredProcedure:
        command.CommandText = $"CALL {RoutineName(command.CommandText)}({Arguments(command, includeOutput: true)})";
        command.CommandType = CommandType.Text;
        break;

      // Text: already SQL, sent as written. After the first attempt a routine command is Text too,
      // which is what makes this safe to run again on a retry.
    }
  }

  private static string RoutineName(string commandText)
  {
    var name = commandText.Trim();
    return RoutineNamePattern().IsMatch(name)
      ? name
      : throw new ArgumentException($"'{commandText}' isn't a function or procedure name (letters, digits and underscores, optionally schema.name).", nameof(commandText));
  }

  private static string Arguments(DbCommand command, bool includeOutput)
  {
    var arguments = new List<string>();

    foreach (DbParameter parameter in command.Parameters)
    {
      var name = parameter.ParameterName.TrimStart('@', ':');
      if (!IdentifierPattern().IsMatch(name))
      {
        throw new ArgumentException($"'{parameter.ParameterName}' isn't a valid parameter name.", nameof(command));
      }

      switch (parameter.Direction)
      {
        case ParameterDirection.Input:
        case ParameterDirection.InputOutput:
          arguments.Add($"{name} => @{name}");
          break;

        // PostgreSQL 14+ needs OUT arguments in a CALL, as NULL; their values come back as a result row.
        case ParameterDirection.Output when includeOutput:
          arguments.Add($"{name} => NULL");
          break;

        // ReturnValue has no PostgreSQL equivalent: a function's result is its rows.
      }
    }

    return string.Join(", ", arguments);
  }

  [GeneratedRegex("^[A-Za-z_][A-Za-z0-9_]*(\\.[A-Za-z_][A-Za-z0-9_]*)?$")]
  private static partial Regex RoutineNamePattern();

  [GeneratedRegex("^[A-Za-z_][A-Za-z0-9_]*$")]
  private static partial Regex IdentifierPattern();

  // Npgsql classifies its own errors: network failures, timeouts, serialization failures, deadlocks.
  public bool IsTransient(Exception exception) =>
    exception is NpgsqlException { IsTransient: true };

  public bool IsMissingDatabase(Exception exception) =>
    exception is PostgresException { SqlState: PostgresErrorCodes.InvalidCatalogName };

  public async Task<bool> DatabaseExistsAsync(DbConnection maintenanceConnection, string name, CancellationToken cancellationToken)
  {
    await using var command = maintenanceConnection.CreateCommand();
    command.CommandText = "SELECT EXISTS (SELECT 1 FROM pg_database WHERE datname = @name)";
    command.AddParameter("name", name);
    return await command.ExecuteScalarAsync(cancellationToken) is true;
  }

  public async Task CreateDatabaseAsync(DbConnection maintenanceConnection, string name, CancellationToken cancellationToken)
  {
    await using var command = maintenanceConnection.CreateCommand();
    command.CommandText = $"CREATE DATABASE \"{name}\"";
    await command.ExecuteNonQueryAsync(cancellationToken);
  }

  public async Task<DatabaseConnectionTest> ProbeAsync(DbConnection openConnection, bool databaseExists, CancellationToken cancellationToken)
  {
    await using var command = openConnection.CreateCommand();
    command.CommandText =
      """
      SELECT current_setting('server_version') AS server_version,
             EXISTS (SELECT 1 FROM pg_available_extensions WHERE name = 'vector') AS pgvector_available,
             EXISTS (SELECT 1 FROM pg_extension WHERE extname = 'vector') AS pgvector_installed
      """;
    await using var reader = await command.ExecuteReaderAsync(cancellationToken);
    await reader.ReadAsync(cancellationToken);

    return new DatabaseConnectionTest(
      Provider: Kind,
      Succeeded: true,
      DatabaseExists: databaseExists,
      ServerVersion: reader.Get<string>("server_version"),
      PgvectorAvailable: reader.Get<bool>("pgvector_available"),
      PgvectorInstalled: databaseExists && reader.Get<bool>("pgvector_installed"),
      Error: null);
  }

  public async ValueTask DisposeAsync()
  {
    if (_dataSource.IsValueCreated)
    {
      await _dataSource.Value.DisposeAsync();
    }
  }

  public void Dispose()
  {
    if (_dataSource.IsValueCreated)
    {
      _dataSource.Value.Dispose();
    }
  }
}
