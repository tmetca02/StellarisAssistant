using StellarisAssistant.Database.Configuration;

namespace StellarisAssistant.Database.Models;

/// <summary>Result of <see cref="Interfaces.IDatabaseFacade.TestConnectionAsync"/>.</summary>
public sealed record DatabaseConnectionTest(
  DatabaseProvider Provider,
  bool Succeeded,
  bool DatabaseExists,
  string? ServerVersion,
  bool PgvectorAvailable,
  bool PgvectorInstalled,
  string? Error)
{
  public static DatabaseConnectionTest Failure(DatabaseProvider provider, string error) =>
    new(provider, false, false, null, false, false, error);

  private string ServerName => Provider == DatabaseProvider.MSSQL ? "SQL Server" : "PostgreSQL";

  /// <summary>One line for the Settings screen.</summary>
  public string Summary =>
    !Succeeded ? $"Couldn't connect: {Error}"
    : !DatabaseExists ? $"Connected to {ServerName} {ServerVersion}. The database doesn't exist yet; saving these settings creates it."
    : Provider == DatabaseProvider.MSSQL ? $"Connected to SQL Server {ServerVersion}"
    : !PgvectorAvailable ? $"Connected to PostgreSQL {ServerVersion}, but the pgvector extension isn't installed on the server."
    : $"Connected to PostgreSQL {ServerVersion} · pgvector {(PgvectorInstalled ? "enabled" : "available")}";
}
