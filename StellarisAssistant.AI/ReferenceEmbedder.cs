using Microsoft.Extensions.AI;

namespace StellarisAssistant.AI;

/// <summary>
/// Turns reference items and search queries into embeddings with the embedding model in the AI settings,
/// for hybrid reference search. Both sides must use the same model, so the model id travels with the vectors.
/// </summary>
public sealed class ReferenceEmbedder(ChatClientFactory factory)
{
  /// <summary>The embedding model the settings name, or null when embeddings aren't set up.</summary>
  public static string? ModelFor(AiOptions options) =>
    options.ResolvedEmbeddingEndpoint is null ? null : options.EmbeddingModel.Trim();

  /// <summary>One vector per text, in order; null when embeddings aren't set up.</summary>
  public async Task<IReadOnlyList<float[]>?> EmbedAsync(AiOptions options, IReadOnlyList<string> texts, CancellationToken cancellationToken = default)
  {
    using var generator = factory.CreateEmbeddingGenerator(options);
    if (generator is null || texts.Count == 0)
    {
      return generator is null ? null : [];
    }

    var embeddings = await generator.GenerateAsync(texts, cancellationToken: cancellationToken);
    if (embeddings.Count != texts.Count)
    {
      throw new InvalidOperationException($"The embedding server returned {embeddings.Count} vectors for {texts.Count} texts.");
    }

    return embeddings.Select(e => e.Vector.ToArray()).ToList();
  }
}
