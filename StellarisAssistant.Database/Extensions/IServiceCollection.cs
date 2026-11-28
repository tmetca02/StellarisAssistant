using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Facades;
using StellarisAssistant.Database.Factories;
using StellarisAssistant.Database.Interfaces;

namespace StellarisAssistant.Database.Extensions;

public static class ServiceCollectionExtensions
{
  /// <summary>
  /// Registers the database, bound to a configuration section (usually <c>configuration.GetSection("Database")</c>).
  /// The binding follows the section: when the settings file changes, the next database call uses the new
  /// settings, with no restart.
  /// </summary>
  public static void AddDatabase(this IServiceCollection services, IConfiguration configuration, Action<DatabaseOptions>? options = null)
  {
    ArgumentNullException.ThrowIfNull(configuration);

    AddDefaults(services);
    // Registers a change token too, which is what makes IOptionsMonitor<DatabaseOptions> pick up edits.
    services.Configure<DatabaseOptions>(configuration);
    AddCore(services, options);
  }

  /// <summary>Registers the database from code only. Settings can't change at runtime this way (tests, tools).</summary>
  public static void AddDatabase(this IServiceCollection services, Action<DatabaseOptions>? options = null)
  {
    AddDefaults(services);
    AddCore(services, options);
  }

  private static void AddDefaults(IServiceCollection services)
  {
    services.AddOptions<DatabaseOptions>().Configure((options) =>
    {
      options.Host = "localhost";
      options.Port = 0; // provider default: 5432 PostgreSQL, 1433 SQL Server
      options.DatabaseName = "stellaris_assistant";
      options.Username = "postgres";
    });
  }

  private static void AddCore(IServiceCollection services, Action<DatabaseOptions>? options)
  {
    // Runs last, so it can override both the defaults and configuration.
    if (options != null)
    {
      services.Configure(options);
    }

    // The factory owns every provider (and PostgreSQL connection pool) it creates, swaps them when the
    // settings change, and disposes them; the container disposes the factory on shutdown.
    services.AddSingleton<IProviderFactory, ProviderFactory>();

    // Stateless: it asks the factory for the current provider on every call.
    services.AddScoped<IDatabaseFacade, DatabaseFacade>();
  }
}
