using StellarisAssistant.Database.Configuration;

namespace StellarisAssistant.Database.Tests;

public class ConnectionStringFactoryTests
{
  private static DatabaseOptions Options(int port = 0, string username = "postgres") => new()
  {
    Host = "localhost",
    Port = port,
    DatabaseName = "stellaris_assistant",
    Username = username,
    Password = "secret",
  };

  [Fact]
  public void Postgres_uses_5432_when_port_is_not_set()
  {
    var connectionString = ConnectionStringFactory.BuildPostgres(Options());

    Assert.Contains("Port=5432", connectionString);
    Assert.Contains("Database=stellaris_assistant", connectionString);
  }

  [Fact]
  public void Postgres_can_target_another_database()
  {
    var connectionString = ConnectionStringFactory.BuildPostgres(Options(), "postgres");

    Assert.Contains("Database=postgres", connectionString);
  }

  [Fact]
  public void SqlServer_puts_a_non_default_port_after_a_comma()
  {
    var connectionString = ConnectionStringFactory.BuildSqlServer(Options(port: 14330));

    Assert.Contains("Data Source=localhost,14330", connectionString);
  }

  [Fact]
  public void SqlServer_uses_windows_authentication_without_a_username()
  {
    var connectionString = ConnectionStringFactory.BuildSqlServer(Options(username: ""));

    Assert.Contains("Integrated Security=True", connectionString);
    Assert.DoesNotContain("User ID", connectionString);
  }
}
