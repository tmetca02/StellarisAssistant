using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Database.Models;

namespace StellarisAssistant.Database.Providers;

/// <summary>
/// SQL Server support, kept for comparison with the work setup. Connection, commands, retries and
/// transactions work; StellarisAssistant.Data's scripts are PostgreSQL only and are not run here.
/// </summary>
internal sealed class SqlServerProvider(DatabaseOptions options) : IDatabaseProvider
{
  // SqlClient has no IsTransient flag, so this is the usual list of error numbers that clear on
  // their own: timeouts, dropped connections, deadlock victim, and Azure SQL throttling/failover.
  private static readonly HashSet<int> TransientErrorNumbers =
  [
    -2, 20, 64, 233, 1205, 10053, 10054, 10060, 10928, 10929, 40197, 40501, 40613, 49918, 49919, 49920,
  ];

  public DatabaseOptions Options => options;
  public DatabaseProvider Kind => DatabaseProvider.MSSQL;
  public string MaintenanceDatabase => "master";
  public bool SupportsSchemaScripts => false;

  public async Task<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken)
  {
    // SqlClient pools by connection string, so a new SqlConnection per call is cheap.
    var connection = new SqlConnection(ConnectionStringFactory.BuildSqlServer(options));
    try
    {
      await connection.OpenAsync(cancellationToken);
      return connection;
    }
    catch
    {
      await connection.DisposeAsync();
      throw;
    }
  }

  public DbConnection CreateConnection(string? database = null) =>
    new SqlConnection(ConnectionStringFactory.BuildSqlServer(options, database));

  // SQL Server reads through procedures that return result sets, so both routine kinds run as
  // stored procedures and SqlClient binds the parameters by name. SqlCommand throws if CommandType is
  // ever set to TableDirect, so the translation happens here, before SqlClient sees it.
  public DbCommand CreateCommand(string commandText, CommandType commandType) =>
    new SqlCommand(commandText)
    {
      CommandType = commandType == CommandType.TableDirect ? CommandType.StoredProcedure : commandType,
    };

  public bool Owns(DbCommand command) => command is SqlCommand;

  // Nothing to do: SqlClient runs stored procedures itself.
  public void PrepareCommand(DbCommand command)
  {
  }

  public bool IsTransient(Exception exception) => exception switch
  {
    SqlException sql => sql.Errors.Cast<SqlError>().Any(e => TransientErrorNumbers.Contains(e.Number)),
    TimeoutException => true,
    _ => false,
  };

  // 4060: "Cannot open database requested by the login."
  public bool IsMissingDatabase(Exception exception) =>
    exception is SqlException { Number: 4060 };

  public async Task<bool> DatabaseExistsAsync(DbConnection maintenanceConnection, string name, CancellationToken cancellationToken)
  {
    await using var command = maintenanceConnection.CreateCommand();
    command.CommandText = "SELECT CASE WHEN DB_ID(@name) IS NULL THEN 0 ELSE 1 END";
    command.AddParameter("name", name);
    return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) == 1;
  }

  public async Task CreateDatabaseAsync(DbConnection maintenanceConnection, string name, CancellationToken cancellationToken)
  {
    await using var command = maintenanceConnection.CreateCommand();
    command.CommandText = $"CREATE DATABASE [{name}]";
    await command.ExecuteNonQueryAsync(cancellationToken);
  }

  public async Task<DatabaseConnectionTest> ProbeAsync(DbConnection openConnection, bool databaseExists, CancellationToken cancellationToken)
  {
    await using var command = openConnection.CreateCommand();
    command.CommandText = "SELECT CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(128))";
    var version = (string?)await command.ExecuteScalarAsync(cancellationToken);

    return new DatabaseConnectionTest(
      Provider: Kind,
      Succeeded: true,
      DatabaseExists: databaseExists,
      ServerVersion: version,
      PgvectorAvailable: false,
      PgvectorInstalled: false,
      Error: null);
  }
}
