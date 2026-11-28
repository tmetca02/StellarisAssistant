using StellarisAssistant.Database.Providers;

namespace StellarisAssistant.Database.Interfaces;

internal interface IProviderFactory
{
  /// <summary>
  /// The provider for the current settings. Take it once at the start of an operation and keep it
  /// for that whole operation (retries and transactions included): after a settings change the next
  /// call returns a new provider, and the old one is disposed after a grace period.
  /// </summary>
  IDatabaseProvider GetProvider();
}
