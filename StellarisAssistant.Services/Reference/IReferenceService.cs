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

  /// <summary>One item with its full definition, or null.</summary>
  Task<ReferenceItem?> GetAsync(RefKind kind, string key, CancellationToken cancellationToken = default);
}

public sealed record ReferenceImportInfo(string GameVersion, string ContentHash, int ItemCount, DateTimeOffset ImportedAt);

/// <param name="Imported">False when the database already held this file.</param>
public sealed record ReferenceImportResult(bool Imported, string GameVersion, int ItemCount);
