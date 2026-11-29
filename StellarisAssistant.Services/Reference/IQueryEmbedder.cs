namespace StellarisAssistant.Services.Reference;

/// <summary>
/// Turns a search query into an embedding with the model the reference data was embedded with, for
/// <see cref="IReferenceService.SearchHybridAsync"/>. The app implements it from the AI settings.
/// </summary>
public interface IQueryEmbedder
{
  /// <summary>The embedding model, or null when embeddings aren't set up (or the reference data isn't embedded yet).</summary>
  string? Model { get; }

  /// <summary>The query's embedding, or null when it can't be made right now.</summary>
  Task<float[]?> EmbedQueryAsync(string query, CancellationToken cancellationToken = default);
}
