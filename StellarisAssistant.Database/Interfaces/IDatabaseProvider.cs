using System.Data.Common;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Models;

namespace StellarisAssistant.Database.Interfaces;

/// <summary>
/// Everything that differs between PostgreSQL and SQL Server. The facade owns the shared behaviour
/// (retries, transactions, connection lifetime) and asks the provider only for these specifics.
/// </summary>
internal interface IDatabaseProvider
{
  DatabaseProvider Kind { get; }

  /// <summary>The settings this provider was built from. Fixed for its lifetime; a change builds a new provider.</summary>
  DatabaseOptions Options { get; }

  /// <summary>The database every server has, used to check for and create ours ("postgres" / "master").</summary>
  string MaintenanceDatabase { get; }

  /// <summary>Whether StellarisAssistant.Data's scripts can run here. They're written for PostgreSQL.</summary>
  bool SupportsSchemaScripts { get; }

  /// <summary>An open, pooled connection to the app database, ready for app queries.</summary>
  Task<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken);

  /// <summary>
  /// A plain, unopened connection, for setup work: probing, creating the database, running scripts.
  /// On PostgreSQL this bypasses the data source, so its enum mappings aren't loaded before the types exist.
  /// </summary>
  DbConnection CreateConnection(string? database = null);

  /// <summary>
  /// A command for this provider. SqlClient refuses <see cref="System.Data.CommandType.TableDirect"/>
  /// outright, so a provider may translate the command type here as well as in <see cref="PrepareCommand"/>.
  /// </summary>
  DbCommand CreateCommand(string commandText, System.Data.CommandType commandType);

  /// <summary>
  /// Turns a routine command into what this provider executes, just before it runs:
  /// <see cref="System.Data.CommandType.TableDirect"/> is a function or procedure that returns rows,
  /// <see cref="System.Data.CommandType.StoredProcedure"/> is a procedure, and
  /// <see cref="System.Data.CommandType.Text"/> is left alone. Must be safe to call again on the
  /// same command, because retries call it on every attempt.
  /// </summary>
  void PrepareCommand(DbCommand command);

  /// <summary>Whether <paramref name="command"/> is this provider's command type (NpgsqlCommand / SqlCommand).</summary>
  bool Owns(DbCommand command);

  /// <summary>Errors worth retrying: dropped connections, timeouts, deadlocks, failovers.</summary>
  bool IsTransient(Exception exception);

  /// <summary>The server answered, but the requested database doesn't exist.</summary>
  bool IsMissingDatabase(Exception exception);

  Task<bool> DatabaseExistsAsync(DbConnection maintenanceConnection, string name, CancellationToken cancellationToken);

  /// <summary><paramref name="name"/> must already be validated: CREATE DATABASE can't take a parameter.</summary>
  Task CreateDatabaseAsync(DbConnection maintenanceConnection, string name, CancellationToken cancellationToken);

  Task<DatabaseConnectionTest> ProbeAsync(DbConnection openConnection, bool databaseExists, CancellationToken cancellationToken);
}
