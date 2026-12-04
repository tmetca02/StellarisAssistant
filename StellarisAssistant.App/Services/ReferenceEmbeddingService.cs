using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StellarisAssistant.AI;
using StellarisAssistant.Services.Guides;
using StellarisAssistant.Services.Reference;

namespace StellarisAssistant.App.Services;

/// <param name="Model">The embedding model in the settings, or null when embeddings are off.</param>
/// <param name="Working">Still embedding (items remain and the server is answering).</param>
/// <param name="Error">Why the last batch failed; it's retried after a pause or a settings change.</param>
public sealed record EmbeddingProgress(string? Model, int Embedded, int Total, bool Working, string? Error)
{
    public static EmbeddingProgress Off { get; } = new(null, 0, 0, false, null);
    public bool IsComplete => Model is not null && Total > 0 && Embedded >= Total;
}

/// <summary>
/// Embeds the reference data, then the advisor docs' sections, in the background with the embedding model
/// in the AI settings, a batch at a time, so the AI's search_reference and search_guides can search by
/// meaning as well as words. Only items that model hasn't
/// embedded are sent, so it resumes where it stopped, and changing the model embeds everything again with
/// the new one. Also embeds the AI's search queries with the same model (<see cref="IQueryEmbedder"/>).
/// </summary>
public sealed class ReferenceEmbeddingService(
    IServiceScopeFactory scopes,
    IOptionsMonitor<AiOptions> options,
    ReferenceEmbedder embedder,
    DatabaseReadiness database,
    ILogger<ReferenceEmbeddingService> logger) : IHostedService, IQueryEmbedder
{
    private const int BatchSize = 64;
    private const int GuideBatchSize = 16;
    private static readonly TimeSpan Recheck = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan NotImportedYet = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan AfterError = TimeSpan.FromMinutes(5);

    private CancellationTokenSource? _stopping;
    private CancellationTokenSource _nap = new();
    private IDisposable? _optionsChanged;

    public EmbeddingProgress Progress { get; private set; } = EmbeddingProgress.Off;

    /// <summary>Raised when <see cref="Progress"/> changes. May fire on any thread.</summary>
    public event Action? Changed;

    /// <summary>Used once some items are embedded with the current model: before that, words alone search just as well.</summary>
    public string? Model =>
        ReferenceEmbedder.ModelFor(options.CurrentValue) is { } model && Progress.Model == model && Progress.Embedded > 0 ? model : null;

    public async Task<float[]?> EmbedQueryAsync(string query, CancellationToken cancellationToken = default) =>
        await embedder.EmbedAsync(options.CurrentValue, [query], cancellationToken) is [var vector] ? vector : null;

    /// <summary>Tries again now, rather than after the pause that follows an error.</summary>
    public void RetryNow() => Interlocked.Exchange(ref _nap, new CancellationTokenSource()).Cancel();

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _stopping = new CancellationTokenSource();
        _optionsChanged = options.OnChange(_ => RetryNow());
        _ = Task.Run(() => RunAsync(_stopping.Token), CancellationToken.None);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _optionsChanged?.Dispose();
        _stopping?.Cancel();
        return Task.CompletedTask;
    }

    private async Task RunAsync(CancellationToken stopping)
    {
        try
        {
            await database.WaitAsync(stopping);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        while (!stopping.IsCancellationRequested)
        {
            var nap = _nap.Token;
            var current = options.CurrentValue;
            if (ReferenceEmbedder.ModelFor(current) is not { } model)
            {
                Report(EmbeddingProgress.Off);
                await NapAsync(Timeout.InfiniteTimeSpan, nap, stopping); // until the settings change
                continue;
            }

            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var references = scope.ServiceProvider.GetRequiredService<IReferenceService>();
                var guides = scope.ServiceProvider.GetRequiredService<IGuideLibraryService>();
                var status = await references.GetEmbeddingStatusAsync(model, stopping);
                var guideStatus = await guides.GetEmbeddingStatusAsync(model, stopping);
                var total = status.ItemCount + guideStatus.SectionCount;
                var embedded = status.EmbeddedCount + guideStatus.EmbeddedCount;
                if (status.ItemCount == 0 || (status.IsComplete && guideStatus.IsComplete))
                {
                    Report(new EmbeddingProgress(model, embedded, total, false, null));
                    await NapAsync(status.ItemCount == 0 ? NotImportedYet : Recheck, nap, stopping);
                    continue;
                }

                Report(new EmbeddingProgress(model, embedded, total, true, null));
                if (!status.IsComplete)
                {
                    // The reference data first: search_reference is the AI's most used tool.
                    var batch = await references.GetItemsToEmbedAsync(model, BatchSize, stopping);
                    var vectors = await embedder.EmbedAsync(current, batch.Select(b => b.Text).ToList(), stopping);
                    if (vectors is null)
                    {
                        continue; // the settings changed under us
                    }

                    await references.SaveEmbeddingsAsync(model, batch.Select((b, i) => (b.Id, vectors[i])).ToList(), stopping);
                }
                else
                {
                    // Then the advisor docs' sections, which are longer: smaller batches.
                    var batch = await guides.GetSectionsToEmbedAsync(model, GuideBatchSize, stopping);
                    var vectors = await embedder.EmbedAsync(current, batch.Select(b => b.Text).ToList(), stopping);
                    if (vectors is null)
                    {
                        continue;
                    }

                    await guides.SaveEmbeddingsAsync(model, batch.Select((b, i) => (b.Id, vectors[i])).ToList(), stopping);
                }
            }
            catch (OperationCanceledException) when (stopping.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Embedding the reference data with {Model} failed", model);
                Report(Progress with { Model = model, Working = false, Error = ex.Message });
                await NapAsync(AfterError, nap, stopping);
            }
        }
    }

    private static async Task NapAsync(TimeSpan delay, CancellationToken nap, CancellationToken stopping)
    {
        using var either = CancellationTokenSource.CreateLinkedTokenSource(nap, stopping);
        try
        {
            await Task.Delay(delay, either.Token);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void Report(EmbeddingProgress progress)
    {
        if (progress != Progress)
        {
            Progress = progress;
            Changed?.Invoke();
        }
    }
}
