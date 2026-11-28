using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.Database.Configuration;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Database.Providers;

namespace StellarisAssistant.Database.Factories;

/// <summary>
/// Hands out the provider for the current <see cref="DatabaseOptions"/> and swaps it when they change.
/// A singleton: it owns every provider it creates (and so every PostgreSQL connection pool).
/// </summary>
internal sealed class ProviderFactory : IProviderFactory, IAsyncDisposable, IDisposable
{
  /// <summary>
  /// How long a replaced provider stays alive. Operations that took it just before the switch can
  /// still open connections; anything longer than this is a query nobody should be waiting on.
  /// </summary>
  internal static readonly TimeSpan RetiredProviderGracePeriod = TimeSpan.FromSeconds(30);

  private readonly IOptionsMonitor<DatabaseOptions> _options;
  private readonly ILogger<ProviderFactory> _logger;
  private readonly IDisposable? _subscription;
  private readonly Lock _gate = new();
  private readonly List<IDatabaseProvider> _retired = [];
  private IDatabaseProvider? _current;
  private bool _disposed;

  public ProviderFactory(IOptionsMonitor<DatabaseOptions> options, ILogger<ProviderFactory> logger)
  {
    _options = options ?? throw new ArgumentNullException(nameof(options));
    _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    _subscription = _options.OnChange(OnOptionsChanged);
  }

  public IDatabaseProvider GetProvider()
  {
    // Fast path: no lock once a provider exists.
    var current = Volatile.Read(ref _current);
    if (current is not null)
    {
      return current;
    }

    lock (_gate)
    {
      ObjectDisposedException.ThrowIf(_disposed, this);
      if (_current is null)
      {
        var created = Create(_options.CurrentValue);
        Volatile.Write(ref _current, created);
        _logger.LogInformation("Using {Provider} at {Host}, database {Database}",
          created.Kind, created.Options.Host, created.Options.DatabaseName);
      }

      return _current;
    }
  }

  /// <summary>A new provider for <paramref name="options"/>. The caller owns it (see <see cref="DisposeProviderAsync"/>).</summary>
  internal static IDatabaseProvider Create(DatabaseOptions options) => options.Provider switch
  {
    DatabaseProvider.MSSQL => new SqlServerProvider(options),
    DatabaseProvider.PostgreSQL => new PostgresProvider(options),
    _ => throw new NotSupportedException($"Database provider {options.Provider} isn't supported yet."),
  };

  private void OnOptionsChanged(DatabaseOptions options, string? name)
  {
    if (name != Options.DefaultName)
    {
      return;
    }

    IDatabaseProvider retiring;
    lock (_gate)
    {
      // A settings file save often raises two change events, and edits to other sections raise one
      // too; only a real change to these options replaces the provider.
      if (_disposed || _current is null || _current.Options.IsEquivalentTo(options))
      {
        return;
      }

      retiring = _current;
      _retired.Add(retiring);
      // The next GetProvider builds the replacement from the new settings.
      Volatile.Write(ref _current, null);
    }

    _logger.LogInformation("Database settings changed; replacing the {Provider} provider", retiring.Kind);
    _ = DisposeAfterGracePeriodAsync(retiring);
  }

  private async Task DisposeAfterGracePeriodAsync(IDatabaseProvider provider)
  {
    await Task.Delay(RetiredProviderGracePeriod).ConfigureAwait(false);

    lock (_gate)
    {
      // Already disposed with the factory.
      if (!_retired.Remove(provider))
      {
        return;
      }
    }

    try
    {
      await DisposeProviderAsync(provider).ConfigureAwait(false);
    }
    catch (Exception ex)
    {
      _logger.LogWarning(ex, "Disposing a replaced {Provider} provider failed", provider.Kind);
    }
  }

  internal static ValueTask DisposeProviderAsync(IDatabaseProvider provider) => provider switch
  {
    IAsyncDisposable asyncDisposable => asyncDisposable.DisposeAsync(),
    IDisposable disposable => DisposeSync(disposable),
    _ => ValueTask.CompletedTask,
  };

  private static ValueTask DisposeSync(IDisposable disposable)
  {
    disposable.Dispose();
    return ValueTask.CompletedTask;
  }

  private List<IDatabaseProvider> TakeAllForDisposal()
  {
    lock (_gate)
    {
      if (_disposed)
      {
        return [];
      }

      _disposed = true;
      _subscription?.Dispose();

      var all = new List<IDatabaseProvider>(_retired);
      _retired.Clear();
      if (_current is not null)
      {
        all.Add(_current);
        Volatile.Write(ref _current, null);
      }

      return all;
    }
  }

  public async ValueTask DisposeAsync()
  {
    foreach (var provider in TakeAllForDisposal())
    {
      await DisposeProviderAsync(provider).ConfigureAwait(false);
    }
  }

  public void Dispose()
  {
    foreach (var provider in TakeAllForDisposal())
    {
      (provider as IDisposable)?.Dispose();
    }
  }
}
