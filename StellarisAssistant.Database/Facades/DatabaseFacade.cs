using System.Data;
using System.Data.Common;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Database.Models;
using StellarisAssistant.Database.Providers;
using StellarisAssistant.Database.Scripts;

namespace StellarisAssistant.Database.Facades;

/// <summary>
/// Provider-neutral connection, execution, retry and transaction handling. Everything that differs
/// between PostgreSQL and SQL Server lives in the <see cref="IDatabaseProvider"/>.
/// </summary>
/// <remarks>
/// Holds no provider or settings of its own. Each public method takes the current provider from the
/// factory once and uses it, and the settings it was built from, for the whole operation. A settings
/// change therefore applies from the next call, and never halfway through a retry or a transaction.
/// </remarks>
internal sealed partial class DatabaseFacade(
  IProviderFactory providerFactory,
  ILogger<DatabaseFacade> logger) : IDatabaseFacade
{
  private readonly IProviderFactory _providerFactory = providerFactory ?? throw new ArgumentNullException(nameof(providerFactory));
  private readonly ILogger<DatabaseFacade> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

  public DatabaseProvider Provider => _providerFactory.GetProvider().Kind;

  // ---------------------------------------------------------------- Setup

  public Task<DatabaseConnectionTest> TestConnectionAsync(CancellationToken cancellationToken = default) =>
    TestAsync(_providerFactory.GetProvider(), cancellationToken);

  public Task<DatabaseConnectionTest> TestConnectionAsync(DatabaseOptions candidate, CancellationToken cancellationToken = default) =>
    WithTemporaryProviderAsync(candidate, provider => TestAsync(provider, cancellationToken));

  public Task InitializeAsync(CancellationToken cancellationToken = default) =>
    InitializeAsync(_providerFactory.GetProvider(), cancellationToken);

  public Task InitializeAsync(DatabaseOptions candidate, CancellationToken cancellationToken = default) =>
    WithTemporaryProviderAsync<object?>(candidate, async provider =>
    {
      await InitializeAsync(provider, cancellationToken);
      return null;
    });

  private async Task<DatabaseConnectionTest> TestAsync(IDatabaseProvider provider, CancellationToken cancellationToken)
  {
    try
    {
      return await ProbeAsync(provider, provider.Options.DatabaseName, databaseExists: true, cancellationToken);
    }
    catch (Exception ex) when (provider.IsMissingDatabase(ex))
    {
      // The server answered but our database isn't there yet. InitializeAsync creates it.
      try
      {
        return await ProbeAsync(provider, provider.MaintenanceDatabase, databaseExists: false, cancellationToken);
      }
      catch (Exception inner) when (inner is not OperationCanceledException)
      {
        return DatabaseConnectionTest.Failure(provider.Kind, inner.Message);
      }
    }
    catch (Exception ex) when (ex is not OperationCanceledException)
    {
      return DatabaseConnectionTest.Failure(provider.Kind, ex.Message);
    }
  }

  private Task InitializeAsync(IDatabaseProvider provider, CancellationToken cancellationToken) =>
    // Every step is idempotent, so the whole thing can simply run again after a transient error.
    WithRetryAsync<object?>(provider, async token =>
    {
      await EnsureDatabaseExistsAsync(provider, token);

      if (!provider.SupportsSchemaScripts)
      {
        _logger.LogWarning("Skipping schema scripts: StellarisAssistant.Data is written for PostgreSQL, not {Provider}", provider.Kind);
        return null;
      }

      // A plain connection, not the pooled one: on PostgreSQL the pooled data source maps enums such as
      // game_status and loads type information when it first opens, and these scripts may create those types.
      await using var connection = provider.CreateConnection();
      await connection.OpenAsync(token);
      await new ScriptRunner(_logger).RunAsync(connection, token);
      return null;
    }, cancellationToken);

  /// <summary>
  /// Runs <paramref name="work"/> against a provider built from <paramref name="candidate"/> rather than
  /// the current settings, then disposes it. The factory and its connection pools aren't touched.
  /// </summary>
  private static async Task<T> WithTemporaryProviderAsync<T>(DatabaseOptions candidate, Func<IDatabaseProvider, Task<T>> work)
  {
    ArgumentNullException.ThrowIfNull(candidate);
    var provider = Factories.ProviderFactory.Create(candidate);
    try
    {
      return await work(provider);
    }
    finally
    {
      await Factories.ProviderFactory.DisposeProviderAsync(provider);
    }
  }

  // ---------------------------------------------------------------- Commands

  public DbCommand CreateCommand(string commandText, CommandType commandType = CommandType.TableDirect)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(commandText);
    return _providerFactory.GetProvider().CreateCommand(commandText, commandType);
  }

  public Task<DbDataReader> ExecuteReaderAsync(DbCommand command, CancellationToken cancellationToken = default)
  {
    var provider = ProviderFor(command);

    return WithRetryAsync(provider, async token =>
    {
      // Not disposed here: the reader owns the connection, and CloseConnection returns it to the
      // pool when the caller disposes the reader. Retries only cover opening and executing, before
      // any rows reach the caller.
      var connection = await provider.OpenConnectionAsync(token);
      try
      {
        Bind(provider, command, connection);
        return await command.ExecuteReaderAsync(CommandBehavior.CloseConnection, token);
      }
      catch
      {
        await connection.DisposeAsync();
        throw;
      }
    }, cancellationToken);
  }

  public Task<int> ExecuteNonQueryAsync(DbCommand command, CancellationToken cancellationToken = default)
  {
    var provider = ProviderFor(command);

    return WithRetryAsync(provider, async token =>
    {
      await using var connection = await provider.OpenConnectionAsync(token);
      Bind(provider, command, connection);
      return await command.ExecuteNonQueryAsync(token);
    }, cancellationToken);
  }

  public Task<object?> ExecuteScalarAsync(DbCommand command, CancellationToken cancellationToken = default)
  {
    var provider = ProviderFor(command);

    return WithRetryAsync(provider, async token =>
    {
      await using var connection = await provider.OpenConnectionAsync(token);
      Bind(provider, command, connection);
      return await command.ExecuteScalarAsync(token);
    }, cancellationToken);
  }

  // ---------------------------------------------------------------- Transactions

  public Task ExecuteInTransactionAsync(Func<IDatabaseTransaction, CancellationToken, Task> work, CancellationToken cancellationToken = default) =>
    ExecuteInTransactionAsync<object?>(async (transaction, token) =>
    {
      await work(transaction, token);
      return null;
    }, cancellationToken);

  public Task<T> ExecuteInTransactionAsync<T>(Func<IDatabaseTransaction, CancellationToken, Task<T>> work, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(work);
    var provider = _providerFactory.GetProvider();

    return WithRetryAsync(provider, async token =>
    {
      await using var connection = await provider.OpenConnectionAsync(token);
      await using var transaction = await connection.BeginTransactionAsync(token);

      var result = await work(new DatabaseTransaction(connection, transaction, provider), token);

      await transaction.CommitAsync(token);
      return result;
      // If work throws, disposing the uncommitted transaction rolls it back.
    }, cancellationToken);
  }

  // ---------------------------------------------------------------- Helpers

  /// <summary>
  /// The current provider, checked against the command. A command created just before a switch to
  /// another provider is the old provider's type (an NpgsqlCommand can't run on a SqlConnection), so
  /// it fails clearly here instead of deep inside the driver.
  /// </summary>
  private IDatabaseProvider ProviderFor(DbCommand command)
  {
    ArgumentNullException.ThrowIfNull(command);
    var provider = _providerFactory.GetProvider();

    if (!provider.Owns(command))
    {
      throw new InvalidOperationException(
        $"This command was created for a different database provider than the current one ({provider.Kind}). " +
        "The database settings changed after it was created; create the command again.");
    }

    return provider;
  }

  private static void Bind(IDatabaseProvider provider, DbCommand command, DbConnection connection)
  {
    provider.PrepareCommand(command);
    command.Connection = connection;
    command.Transaction = null;
  }

  /// <summary>Retries transient errors with exponential backoff (200 ms, 400 ms, 800 ms by default).</summary>
  private async Task<T> WithRetryAsync<T>(IDatabaseProvider provider, Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken)
  {
    var options = provider.Options;
    var maxAttempts = Math.Max(0, options.MaxRetryAttempts) + 1;

    for (var attempt = 1; ; attempt++)
    {
      try
      {
        return await operation(cancellationToken);
      }
      catch (Exception ex) when (attempt < maxAttempts && !cancellationToken.IsCancellationRequested && IsTransient(provider, ex))
      {
        var delay = options.RetryBaseDelay * Math.Pow(2, attempt - 1);
        _logger.LogWarning(ex,
          "Transient database error on attempt {Attempt} of {MaxAttempts}; retrying in {DelayMs} ms",
          attempt, maxAttempts, delay.TotalMilliseconds);
        await Task.Delay(delay, cancellationToken);
      }
    }
  }

  // Also looks one level down, e.g. a dropped connection wrapped by ScriptRunner's error message.
  private static bool IsTransient(IDatabaseProvider provider, Exception exception) =>
    provider.IsTransient(exception) || (exception.InnerException is { } inner && provider.IsTransient(inner));

  private static async Task<DatabaseConnectionTest> ProbeAsync(IDatabaseProvider provider, string database, bool databaseExists, CancellationToken cancellationToken)
  {
    await using var connection = provider.CreateConnection(database);
    await connection.OpenAsync(cancellationToken);
    return await provider.ProbeAsync(connection, databaseExists, cancellationToken);
  }

  private async Task EnsureDatabaseExistsAsync(IDatabaseProvider provider, CancellationToken cancellationToken)
  {
    var name = provider.Options.DatabaseName;
    if (!DatabaseNamePattern().IsMatch(name))
    {
      // CREATE DATABASE can't take a parameter, so the name is checked before it goes into the SQL.
      throw new InvalidOperationException($"Database name '{name}' must be lower-case letters, digits and underscores, starting with a letter or underscore.");
    }

    await using var connection = provider.CreateConnection(provider.MaintenanceDatabase);
    await connection.OpenAsync(cancellationToken);

    if (await provider.DatabaseExistsAsync(connection, name, cancellationToken))
    {
      return;
    }

    _logger.LogInformation("Creating {Provider} database {Database}", provider.Kind, name);
    await provider.CreateDatabaseAsync(connection, name, cancellationToken);
  }

  [GeneratedRegex("^[a-z_][a-z0-9_]{0,62}$")]
  private static partial Regex DatabaseNamePattern();
}
