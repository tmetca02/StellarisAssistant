using Microsoft.Data.SqlClient;
using Npgsql;

namespace StellarisAssistant.Database.Configuration;

/// <summary>
/// Builds connection strings from <see cref="DatabaseOptions"/>. Each provider uses its own
/// keywords (Host/Username for Npgsql, Data Source/User ID for SqlClient), so one string can't serve both.
/// </summary>
internal static class ConnectionStringFactory
{
  private const string ApplicationName = "StellarisAssistant";

  public static string BuildPostgres(DatabaseOptions options, string? database = null)
  {
    var builder = new NpgsqlConnectionStringBuilder
    {
      Host = options.Host,
      Port = options.Port > 0 ? options.Port : 5432,
      Database = database ?? options.DatabaseName,
      Username = options.Username,
      Password = string.IsNullOrEmpty(options.Password) ? null : options.Password,
      SslMode = options.SSLOption switch
      {
        SSLOptions.Disable => SslMode.Disable,
        SSLOptions.Require => SslMode.Require,
        _ => SslMode.Prefer,
      },
      ApplicationName = ApplicationName,
    };

    return builder.ConnectionString;
  }

  public static string BuildSqlServer(DatabaseOptions options, string? database = null)
  {
    var builder = new SqlConnectionStringBuilder
    {
      // SQL Server puts the port after a comma, and only needs it when it isn't 1433.
      DataSource = options.Port is > 0 and not 1433 ? $"{options.Host},{options.Port}" : options.Host,
      InitialCatalog = database ?? options.DatabaseName,
      ApplicationName = ApplicationName,
      Encrypt = options.SSLOption == SSLOptions.Require
        ? SqlConnectionEncryptOption.Mandatory
        : SqlConnectionEncryptOption.Optional,
      // Like Npgsql's Prefer/Require: encrypt without validating the server certificate.
      // Use SqlConnectionEncryptOption.Strict where the certificate must be trusted.
      TrustServerCertificate = true,
    };

    if (string.IsNullOrEmpty(options.Username))
    {
      builder.IntegratedSecurity = true;
    }
    else
    {
      builder.UserID = options.Username;
      builder.Password = options.Password;
    }

    return builder.ConnectionString;
  }
}
