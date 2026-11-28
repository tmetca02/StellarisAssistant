using System.Data;
using System.Data.Common;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Models;

namespace StellarisAssistant.Database.Interfaces;

/// <summary>
/// A standard, provider-neutral way to connect to and talk to the database. It owns connections,
/// retries on transient errors, and transactions; services own the SQL they run.
/// </summary>
public interface IDatabaseFacade
{
  /// <summary>The provider for the current settings. Can change at runtime when the settings change.</summary>
  DatabaseProvider Provider { get; }

  /// <summary>
  /// Checks the server and database without changing anything (Settings › Test connection).
  /// Connection problems come back in the result instead of throwing.
  /// </summary>
  Task<DatabaseConnectionTest> TestConnectionAsync(CancellationToken cancellationToken = default);

  /// <summary>
  /// Tests settings that aren't in use yet (Settings › Test connection, and before saving), with a
  /// temporary provider. The current provider and its connections are left alone.
  /// </summary>
  Task<DatabaseConnectionTest> TestConnectionAsync(DatabaseOptions candidate, CancellationToken cancellationToken = default);

  /// <summary>
  /// Creates the database if it's missing, then applies StellarisAssistant.Data's scripts
  /// (PostgreSQL only). Safe on every startup. Call it once, before any query.
  /// </summary>
  Task InitializeAsync(CancellationToken cancellationToken = default);

  /// <summary>
  /// <see cref="InitializeAsync(CancellationToken)"/> for settings that aren't in use yet, with a
  /// temporary provider: prepares a database before the app switches to it.
  /// </summary>
  Task InitializeAsync(DatabaseOptions candidate, CancellationToken cancellationToken = default);

  /// <summary>
  /// A command for the configured provider. <paramref name="commandText"/> is a routine name, not SQL:
  /// <list type="bullet">
  ///   <item><see cref="CommandType.TableDirect"/> (default): a routine that returns rows, e.g. <c>fn_get_games</c>.
  ///   PostgreSQL runs <c>SELECT * FROM fn_get_games(p_status => @p_status)</c>; SQL Server runs a stored procedure.</item>
  ///   <item><see cref="CommandType.StoredProcedure"/>: a procedure, e.g. <c>sp_upsert_game</c>.
  ///   PostgreSQL runs <c>CALL sp_upsert_game(...)</c>; SQL Server runs a stored procedure.</item>
  ///   <item><see cref="CommandType.Text"/>: raw SQL, sent unchanged. Avoid in services.</item>
  /// </list>
  /// Add parameters with <c>AddParameter</c>, named exactly as the routine's parameters.
  /// </summary>
  DbCommand CreateCommand(string commandText, CommandType commandType = CommandType.TableDirect);

  /// <summary>
  /// Opens a connection and runs the command. The reader owns the connection:
  /// dispose the reader (<c>await using</c>) to return it to the pool.
  /// </summary>
  Task<DbDataReader> ExecuteReaderAsync(DbCommand command, CancellationToken cancellationToken = default);

  /// <summary>Runs the command on its own connection. Returns the rows affected.</summary>
  Task<int> ExecuteNonQueryAsync(DbCommand command, CancellationToken cancellationToken = default);

  /// <summary>Runs the command on its own connection. Returns the first column of the first row.</summary>
  Task<object?> ExecuteScalarAsync(DbCommand command, CancellationToken cancellationToken = default);

  /// <summary>
  /// Runs <paramref name="work"/> in one transaction: committed if it completes, rolled back if it throws.
  /// On a transient error the whole unit is retried, so the work must be safe to run again from the start.
  /// </summary>
  Task ExecuteInTransactionAsync(Func<IDatabaseTransaction, CancellationToken, Task> work, CancellationToken cancellationToken = default);

  /// <inheritdoc cref="ExecuteInTransactionAsync(Func{IDatabaseTransaction, CancellationToken, Task}, CancellationToken)"/>
  Task<T> ExecuteInTransactionAsync<T>(Func<IDatabaseTransaction, CancellationToken, Task<T>> work, CancellationToken cancellationToken = default);
}
