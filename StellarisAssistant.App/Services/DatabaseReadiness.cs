namespace StellarisAssistant.App.Services;

/// <summary>
/// Completes once the first database initialization has run (whether or not it succeeded), so
/// services that need the schema don't race the startup scripts.
/// </summary>
public sealed class DatabaseReadiness
{
    private readonly TaskCompletionSource _initialized = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task WaitAsync(CancellationToken cancellationToken) => _initialized.Task.WaitAsync(cancellationToken);

    internal void MarkInitialized() => _initialized.TrySetResult();
}
