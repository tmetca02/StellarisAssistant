using System.Data;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Services.Ingestion;

namespace StellarisAssistant.Services.Reference;

internal sealed class ReferenceService(IDatabaseFacade database) : IReferenceService
{
  private const string DataAssemblyName = "StellarisAssistant.Data";

  public string GameVersion { get; } = $"{GameVersionGate.SupportedVersion.Major}.{GameVersionGate.SupportedVersion.Minor}";

  public async Task<ReferenceImportResult> ImportIfChangedAsync(CancellationToken cancellationToken = default)
  {
    var file = ReadShippedFile(GameVersion)
      ?? throw new InvalidOperationException($"This release has no reference file for game version {GameVersion} (StellarisAssistant.Data/Reference/{GameVersion}).");

    var hash = Convert.ToHexString(SHA256.HashData(file));
    if (await GetImportInfoAsync(cancellationToken) is { } current && current.ContentHash == hash)
    {
      return new ReferenceImportResult(false, GameVersion, current.ItemCount);
    }

    // JSON Lines in, one JSON array out: the procedure unpacks it with jsonb_to_recordset.
    var items = new JsonArray();
    foreach (var line in Encoding.UTF8.GetString(file).Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    {
      items.Add(JsonNode.Parse(line));
    }

    using var document = JsonDocument.Parse(items.ToJsonString());
    await using var command = database.CreateCommand("sp_import_ref_items", CommandType.StoredProcedure);
    command.AddParameter("p_game_version", GameVersion);
    command.AddParameter("p_content_hash", hash);
    command.AddParameter("p_items", document); // JsonDocument is sent as jsonb

    var count = Convert.ToInt32(await database.ExecuteScalarAsync(command, cancellationToken));
    return new ReferenceImportResult(true, GameVersion, count);
  }

  public async Task<ReferenceImportInfo?> GetImportInfoAsync(CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_ref_import");
    command.AddParameter("p_game_version", GameVersion);

    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    return await reader.ReadAsync(cancellationToken)
      ? new ReferenceImportInfo(GameVersion, reader.GetString(0), reader.GetInt32(1), reader.GetFieldValue<DateTimeOffset>(2))
      : null;
  }

  public async Task<IReadOnlyList<ReferenceSearchResult>> SearchAsync(
    string? query, RefKind? kind = null, int limit = 50, bool includeUnplayable = false, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_search_ref_items");
    command.AddParameter("p_game_version", GameVersion);
    if (!string.IsNullOrWhiteSpace(query))
    {
      command.AddParameter("p_query", query);
    }

    if (kind is not null)
    {
      command.AddParameter("p_kind", kind.Value);
    }

    command.AddParameter("p_limit", limit);
    if (includeUnplayable)
    {
      command.AddParameter("p_include_unplayable", true);
    }

    var results = new List<ReferenceSearchResult>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      results.Add(new ReferenceSearchResult(
        reader.GetInt64(0),
        reader.GetFieldValue<RefKind>(1),
        reader.GetString(2),
        reader.GetString(3),
        reader.GetString(4),
        ParseObject(reader.GetString(5)),
        reader.GetFloat(6)));
    }

    return results;
  }

  public async Task<IReadOnlyList<ReferenceSearchResult>> SearchHybridAsync(
    string query, float[]? queryEmbedding, string? model, RefKind? kind = null, int limit = 10, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_search_ref_items_hybrid");
    command.AddParameter("p_game_version", GameVersion);
    command.AddParameter("p_query", query);
    if (queryEmbedding is { Length: > 0 } && !string.IsNullOrWhiteSpace(model))
    {
      // pgvector's text format; the function casts it, so no vector type is needed on this side.
      command.AddParameter("p_embedding", VectorText(queryEmbedding));
      command.AddParameter("p_model", model);
    }

    if (kind is not null)
    {
      command.AddParameter("p_kind", kind.Value);
    }

    command.AddParameter("p_limit", limit);

    var results = new List<ReferenceSearchResult>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      results.Add(new ReferenceSearchResult(
        reader.GetInt64(0),
        reader.GetFieldValue<RefKind>(1),
        reader.GetString(2),
        reader.GetString(3),
        reader.GetString(4),
        ParseObject(reader.GetString(5)),
        reader.GetFloat(6),
        reader.GetString(7)));
    }

    return results;
  }

  public async Task<IReadOnlyList<ReferenceTextToEmbed>> GetItemsToEmbedAsync(string model, int limit = 64, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_ref_items_to_embed");
    command.AddParameter("p_game_version", GameVersion);
    command.AddParameter("p_model", model);
    command.AddParameter("p_limit", limit);

    var items = new List<ReferenceTextToEmbed>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      items.Add(new ReferenceTextToEmbed(reader.GetInt64(0), reader.GetString(1)));
    }

    return items;
  }

  public async Task SaveEmbeddingsAsync(string model, IReadOnlyList<(long Id, float[] Vector)> embeddings, CancellationToken cancellationToken = default)
  {
    if (embeddings.Count == 0)
    {
      return;
    }

    var items = new JsonArray(embeddings.Select(e => (JsonNode)new JsonObject
    {
      ["ref_item_id"] = e.Id,
      ["embedding"] = new JsonArray(e.Vector.Select(v => (JsonNode?)JsonValue.Create(v)).ToArray()),
    }).ToArray());

    using var document = JsonDocument.Parse(items.ToJsonString());
    await using var command = database.CreateCommand("sp_save_ref_embeddings", CommandType.StoredProcedure);
    command.AddParameter("p_model", model);
    command.AddParameter("p_items", document);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  public async Task<ReferenceEmbeddingStatus> GetEmbeddingStatusAsync(string model, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_ref_embedding_status");
    command.AddParameter("p_game_version", GameVersion);
    command.AddParameter("p_model", model);

    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    return await reader.ReadAsync(cancellationToken)
      ? new ReferenceEmbeddingStatus(reader.GetInt32(0), reader.GetInt32(1))
      : new ReferenceEmbeddingStatus(0, 0);
  }

  /// <summary>"[0.1,-0.2,...]": pgvector's input format, written culture-invariant.</summary>
  internal static string VectorText(float[] vector) =>
    "[" + string.Join(',', vector.Select(v => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture))) + "]";

  public async Task<ReferenceItem?> GetAsync(RefKind kind, string key, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_ref_item");
    command.AddParameter("p_game_version", GameVersion);
    command.AddParameter("p_kind", kind);
    command.AddParameter("p_key", key);

    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    if (!await reader.ReadAsync(cancellationToken))
    {
      return null;
    }

    return new ReferenceItem(
      reader.GetFieldValue<RefKind>(1),
      reader.GetString(2),
      reader.GetString(3),
      reader.GetString(4),
      ParseObject(reader.GetString(5)),
      reader.IsDBNull(6) ? null : JsonNode.Parse(reader.GetString(6)) as JsonArray);
  }

  /// <summary>The reference file embedded in StellarisAssistant.Data for <paramref name="gameVersion"/>, or null.</summary>
  internal static byte[]? ReadShippedFile(string gameVersion)
  {
    var assembly = Assembly.Load(DataAssemblyName);
    var name = assembly.GetManifestResourceNames()
      .FirstOrDefault(n => n.Replace('\\', '/').Equals($"Reference/{gameVersion}/ref_items.jsonl", StringComparison.OrdinalIgnoreCase));
    if (name is null)
    {
      return null;
    }

    using var stream = assembly.GetManifestResourceStream(name)!;
    using var buffer = new MemoryStream();
    stream.CopyTo(buffer);
    return buffer.ToArray();
  }

  private static JsonObject ParseObject(string json) => JsonNode.Parse(json) as JsonObject ?? new JsonObject();
}
