using StellarisAssistant.Core;

namespace StellarisAssistant.Services.Reference;

/// <summary>Game reference data (traits, civics, origins, ethics, authorities, technologies) for this release's game version.</summary>
public interface IReferenceService
{
  /// <summary>"4.6": the game version this release supports, which the shipped reference file is for.</summary>
  string GameVersion { get; }

  /// <summary>
  /// Imports the reference file this release ships with, unless the database already holds that exact
  /// file (compared by hash). Cheap when nothing changed; run on startup and after a database switch.
  /// </summary>
  Task<ReferenceImportResult> ImportIfChangedAsync(CancellationToken cancellationToken = default);

  /// <summary>When the reference data was last imported, or null if it never was.</summary>
  Task<ReferenceImportInfo?> GetImportInfoAsync(CancellationToken cancellationToken = default);

  /// <summary>
  /// Full-text search, every word matched as a prefix. An empty query lists everything (of a kind) by name.
  /// Civics and origins the empire designer never offers are left out unless <paramref name="includeUnplayable"/>.
  /// </summary>
  Task<IReadOnlyList<ReferenceSearchResult>> SearchAsync(
    string? query, RefKind? kind = null, int limit = 50, bool includeUnplayable = false, CancellationToken cancellationToken = default);

  /// <summary>
  /// Hybrid search: full-text matches on any of the query's words, fused with the items nearest
  /// <paramref name="queryEmbedding"/> (made by <paramref name="model"/>). Without an embedding it's an
  /// any-word full-text search. Made for questions ("which trait helps food") rather than names as typed.
  /// </summary>
  Task<IReadOnlyList<ReferenceSearchResult>> SearchHybridAsync(
    string query, float[]? queryEmbedding, string? model, RefKind? kind = null, int limit = 10, CancellationToken cancellationToken = default);

  /// <summary>The next items <paramref name="model"/> hasn't embedded, with the text to embed.</summary>
  Task<IReadOnlyList<ReferenceTextToEmbed>> GetItemsToEmbedAsync(string model, int limit = 64, CancellationToken cancellationToken = default);

  /// <summary>Stores embeddings made by <paramref name="model"/>, by item id.</summary>
  Task SaveEmbeddingsAsync(string model, IReadOnlyList<(long Id, float[] Vector)> embeddings, CancellationToken cancellationToken = default);

  Task<ReferenceEmbeddingStatus> GetEmbeddingStatusAsync(string model, CancellationToken cancellationToken = default);

  /// <summary>Every item of the given kinds with its full definition: what the design rules engine reads.</summary>
  Task<IReadOnlyList<ReferenceItem>> GetDefinitionsAsync(IReadOnlyList<RefKind> kinds, CancellationToken cancellationToken = default);

  /// <summary>One item with its full definition, or null.</summary>
  Task<ReferenceItem?> GetAsync(RefKind kind, string key, CancellationToken cancellationToken = default);
}

public sealed record ReferenceImportInfo(string GameVersion, string ContentHash, int ItemCount, DateTimeOffset ImportedAt);

/// <param name="Imported">False when the database already held this file.</param>
public sealed record ReferenceImportResult(bool Imported, string GameVersion, int ItemCount);
