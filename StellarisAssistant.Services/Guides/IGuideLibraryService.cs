using StellarisAssistant.Core;

namespace StellarisAssistant.Services.Guides;

/// <summary>An imported advisor doc, for the Settings page.</summary>
public sealed record GuideDocInfo(long Id, string FileName, string Title, GuideDocKind Kind, string ContentHash, int SectionCount, int EmbeddedCount, DateTimeOffset ImportedAt);

/// <summary>What an import did: docs added or changed, unchanged, and removed (no longer in the folder).</summary>
public sealed record GuideImportResult(int Imported, int Unchanged, int Removed, int Sections);

/// <summary>A section a search found, with its doc.</summary>
public sealed record GuideSearchResult(
  long Id,
  string FileName,
  string Title,
  GuideDocKind Kind,
  string Page,
  string Heading,
  string? WikiVersion,
  bool PotentiallyOutdated,
  string Body,
  float Rank,
  string MatchedBy);

public sealed record GuideTextToEmbed(long Id, string Text);

public sealed record GuideEmbeddingStatus(int SectionCount, int EmbeddedCount)
{
  public bool IsComplete => EmbeddedCount >= SectionCount;
}

/// <summary>The advisor docs: imported from the player's Advisor Docs folder, searched by the AI.</summary>
public interface IGuideLibraryService
{
  /// <summary>Imports the folder's docs that are new or changed, and removes the docs no longer in it.</summary>
  Task<GuideImportResult> ImportFolderAsync(string folder, CancellationToken cancellationToken = default);

  /// <param name="model">The embedding model to count embedded sections for, or null.</param>
  Task<IReadOnlyList<GuideDocInfo>> GetDocsAsync(string? model = null, CancellationToken cancellationToken = default);

  /// <summary>Sections matching the query's words or, with an embedding, its meaning; best first.</summary>
  Task<IReadOnlyList<GuideSearchResult>> SearchAsync(
    string query, float[]? queryEmbedding, string? model, GuideDocKind? kind = null, int limit = 6, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<GuideTextToEmbed>> GetSectionsToEmbedAsync(string model, int limit = 32, CancellationToken cancellationToken = default);

  Task SaveEmbeddingsAsync(string model, IReadOnlyList<(long Id, float[] Vector)> embeddings, CancellationToken cancellationToken = default);

  Task<GuideEmbeddingStatus> GetEmbeddingStatusAsync(string model, CancellationToken cancellationToken = default);
}
