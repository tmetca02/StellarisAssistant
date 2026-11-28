namespace StellarisAssistant.Database.Configuration;

/// <summary>
/// Bound from the "Database" configuration section. Read through IOptionsMonitor, so a change to the
/// settings file switches the database at runtime without a restart.
/// </summary>
public class DatabaseOptions
{
  public const string SectionName = "Database";

  public string Host { get; set; } = "";

  /// <summary>0 = the provider's default port (5432 PostgreSQL, 1433 SQL Server).</summary>
  public int Port { get; set; } = 0;

  public string DatabaseName { get; set; } = "";

  /// <summary>SQL Server only: leave empty to use Windows authentication.</summary>
  public string Username { get; set; } = "";

  public string Password { get; set; } = "";
  public SSLOptions SSLOption { get; set; } = SSLOptions.Prefer;
  public DatabaseProvider Provider { get; set; } = DatabaseProvider.PostgreSQL;

  /// <summary>Retries after a transient error (0 = no retries).</summary>
  public int MaxRetryAttempts { get; set; } = 3;

  /// <summary>Delay before the first retry; doubles on each attempt after that.</summary>
  public TimeSpan RetryBaseDelay { get; set; } = TimeSpan.FromMilliseconds(200);

  /// <summary>Same provider, server, database and credentials: nothing that would need a new connection pool.</summary>
  public bool HasSameConnection(DatabaseOptions other) =>
    Provider == other.Provider
    && string.Equals(Host, other.Host, StringComparison.OrdinalIgnoreCase)
    && Port == other.Port
    && DatabaseName == other.DatabaseName
    && Username == other.Username
    && Password == other.Password
    && SSLOption == other.SSLOption;

  /// <summary>A copy, to edit without touching the bound instance.</summary>
  public DatabaseOptions Clone() => (DatabaseOptions)MemberwiseClone();

  /// <summary>The connection string these settings build, with any password masked: for showing in Settings.</summary>
  public string DescribeConnection()
  {
    var masked = Clone();
    if (masked.Password.Length > 0)
    {
      masked.Password = "********";
    }

    return Provider == DatabaseProvider.MSSQL
      ? ConnectionStringFactory.BuildSqlServer(masked)
      : ConnectionStringFactory.BuildPostgres(masked);
  }

  /// <summary>Every setting is the same.</summary>
  public bool IsEquivalentTo(DatabaseOptions other) =>
    HasSameConnection(other)
    && MaxRetryAttempts == other.MaxRetryAttempts
    && RetryBaseDelay == other.RetryBaseDelay;
}
