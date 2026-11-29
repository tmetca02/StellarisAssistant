using System.Text.Json.Nodes;
using StellarisAssistant.Board;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Services.Reference;
using StellarisAssistant.Services.Snapshots;

namespace StellarisAssistant.Services.Boards;

internal sealed class BoardService(ISnapshotService snapshots, IReferenceService references) : IBoardService
{
  // More than every technology in the game (683 in 4.6).
  private const int TechnologyLimit = 5000;

  public async Task<SectorBoard?> BuildAsync(long gameId, string? atDate = null, CancellationToken cancellationToken = default)
  {
    var metrics = await snapshots.GetMetricsAsync(gameId, cancellationToken: cancellationToken);
    var stored = (await snapshots.GetSnapshotsAsync(gameId, cancellationToken)).Select(s => s.GameDate).ToList();
    var technologies = await TechnologiesAsync(cancellationToken);

    if (atDate is null)
    {
      var current = await snapshots.GetCurrentStateAsync(gameId, cancellationToken);
      return current is null ? null : BoardBuilder.Build(gameId, current.State, metrics, isHistorical: false, technologies, stored);
    }

    var historical = await snapshots.GetStateAtAsync(gameId, atDate, cancellationToken);
    return historical is null ? null : BoardBuilder.Build(gameId, historical.State, metrics, isHistorical: true, technologies, stored);
  }

  /// <summary>Every technology in the reference data (unplayable ones too: an empire can still have researched them).</summary>
  private async Task<IReadOnlyList<TechCatalogEntry>> TechnologiesAsync(CancellationToken cancellationToken)
  {
    var items = await references.SearchAsync(null, RefKind.Technology, TechnologyLimit, includeUnplayable: true, cancellationToken);
    return items
      .Select(t => new TechCatalogEntry(
        t.Key,
        t.Name,
        (string?)t.Details["area"] ?? string.Empty,
        t.Details["tier"] is JsonValue tier && tier.TryGetValue(out double value) ? (int)value : 0,
        IsTrue(t.Details["is_rare"]),
        t.Details["levels"] is not null,
        IsTrue(t.Details["is_dangerous"]),
        HasCategory(t.Details["category"], "archaeostudies"),
        IsTrue(t.Details["start_tech"]),
        Categories(t.Details["category"])))
      .ToList();
  }

  /// <summary>"Field Manipulation, Particles": the game's category keys, readable.</summary>
  private static string Categories(JsonNode? category) =>
    string.Join(", ", (category switch
    {
      JsonArray list => list.Select(c => (string?)c),
      JsonValue single => [(string?)single],
      _ => [],
    }).Where(c => !string.IsNullOrEmpty(c)).Select(c => LocalisationTable.Pretty(c!)));

  private static bool IsTrue(JsonNode? value) => value is JsonValue v && v.TryGetValue(out bool b) && b;

  /// <summary>category is a list in the game files (category = { archaeostudies }), but read a single value too.</summary>
  private static bool HasCategory(JsonNode? category, string name) => category switch
  {
    JsonArray list => list.Any(c => (string?)c == name),
    JsonValue single => (string?)single == name,
    _ => false,
  };
}
