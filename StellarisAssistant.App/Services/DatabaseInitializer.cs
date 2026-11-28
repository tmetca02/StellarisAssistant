using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Interfaces;

namespace StellarisAssistant.App.Services;

/// <summary>The outcome of preparing a database (create it if missing, apply the Data scripts).</summary>
public sealed record DatabaseInitResult(bool Succeeded, string Message, DateTimeOffset At);

/// <summary>
/// The one place the app initializes a database, used at startup, on a settings change, and by
/// Settings › Save. One run at a time; a connection that already initialized successfully isn't run
/// again, so Save (which prepares the new database before switching to it) and the change that
/// follows don't both apply the scripts.
/// </summary>
public sealed class DatabaseInitializer(IServiceScopeFactory scopes, ILogger<DatabaseInitializer> logger)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private DatabaseOptions? _lastOptions;

    /// <summary>The most recent result, for the Settings screen.</summary>
    public DatabaseInitResult? LastResult { get; private set; }

    public async Task<DatabaseInitResult> InitializeAsync(DatabaseOptions options, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (LastResult is { Succeeded: true } done && _lastOptions?.HasSameConnection(options) == true)
            {
                return done;
            }

            DatabaseInitResult result;
            try
            {
                // The facade is scoped, and this is a singleton, so it gets a scope of its own.
                await using var scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<IDatabaseFacade>().InitializeAsync(options, cancellationToken);
                result = new DatabaseInitResult(true, $"Database {options.DatabaseName} on {options.Host} is ready.", DateTimeOffset.Now);
                logger.LogInformation("Database {Database} on {Host} initialized", options.DatabaseName, options.Host);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Database initialization failed for {Database} on {Host}", options.DatabaseName, options.Host);
                result = new DatabaseInitResult(false, $"Couldn't prepare the database: {ex.Message}", DateTimeOffset.Now);
            }

            _lastOptions = options.Clone();
            LastResult = result;
            return result;
        }
        finally
        {
            _gate.Release();
        }
    }
}
