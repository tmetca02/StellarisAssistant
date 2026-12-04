using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;
using StellarisAssistant.Services.Reference;

namespace StellarisAssistant.Services.Guides;

internal sealed class GuideLibraryService(IDatabaseFacade database) : IGuideLibraryService
{
  public async Task<GuideImportResult> ImportFolderAsync(string folder, CancellationToken cancellationToken = default)
  {
    var files = GuideFolder.Read(folder);
    var known = (await GetDocsAsync(null, cancellationToken)).ToDictionary(d => d.FileName, d => d.ContentHash, StringComparer.Ordinal);

    int imported = 0, unchanged = 0, sections = 0;
    foreach (var file in files)
    {
      cancellationToken.ThrowIfCancellationRequested();
      var hash = Convert.ToHexString(SHA256.HashData(file.Content));
      if (known.GetValueOrDefault(file.FileName) == hash)
      {
        unchanged++;
        continue;
      }

      var document = GuideChunker.Split(file.FileName, Encoding.UTF8.GetString(file.Content).TrimStart('﻿'));
      sections += await SaveAsync(document, hash, cancellationToken);
      imported++;
    }

    var removed = known.Keys.Count(name => files.All(f => f.FileName != name));
    if (removed > 0)
    {
      await using var command = database.CreateCommand("sp_remove_guide_docs", CommandType.StoredProcedure);
      command.AddParameter("p_keep", files.Select(f => f.FileName).ToArray());
      await database.ExecuteNonQueryAsync(command, cancellationToken);
    }

    return new GuideImportResult(imported, unchanged, removed, sections);
  }

  private async Task<int> SaveAsync(GuideDocument document, string hash, CancellationToken cancellationToken)
  {
    var sections = new JsonArray(document.Sections.Select(s => (JsonNode)new JsonObject
    {
      ["page"] = s.Page,
      ["heading"] = s.Heading,
      ["wiki_version"] = s.WikiVersion,
      ["potentially_outdated"] = s.PotentiallyOutdated,
      ["body"] = s.Body,
    }).ToArray());

    using var json = JsonDocument.Parse(sections.ToJsonString());
    await using var command = database.CreateCommand("sp_import_guide_doc", CommandType.StoredProcedure);
    command.AddParameter("p_file_name", document.FileName);
    command.AddParameter("p_title", document.Title);
    command.AddParameter("p_kind", document.Kind);
    command.AddParameter("p_content_hash", hash);
    command.AddParameter("p_sections", json);
    return Convert.ToInt32(await database.ExecuteScalarAsync(command, cancellationToken));
  }

  public async Task<IReadOnlyList<GuideDocInfo>> GetDocsAsync(string? model = null, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_guide_docs");
    if (!string.IsNullOrWhiteSpace(model))
    {
      command.AddParameter("p_model", model);
    }

    var docs = new List<GuideDocInfo>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      docs.Add(new GuideDocInfo(
        reader.Get<long>("guide_doc_id"),
        reader.Get<string>("file_name"),
        reader.Get<string>("title"),
        reader.Get<GuideDocKind>("kind"),
        reader.Get<string>("content_hash"),
        reader.Get<int>("section_count"),
        reader.Get<int>("embedded_count"),
        reader.Get<DateTimeOffset>("imported_at")));
    }

    return docs;
  }

  public async Task<IReadOnlyList<GuideSearchResult>> SearchAsync(
    string query, float[]? queryEmbedding, string? model, GuideDocKind? kind = null, int limit = 6, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_search_guide_sections_hybrid");
    command.AddParameter("p_query", query);
    if (queryEmbedding is { Length: > 0 } && !string.IsNullOrWhiteSpace(model))
    {
      command.AddParameter("p_embedding", ReferenceService.VectorText(queryEmbedding));
      command.AddParameter("p_model", model);
    }

    if (kind is not null)
    {
      command.AddParameter("p_kind", kind.Value);
    }

    command.AddParameter("p_limit", limit);

    var results = new List<GuideSearchResult>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      results.Add(new GuideSearchResult(
        reader.Get<long>("guide_section_id"),
        reader.Get<string>("file_name"),
        reader.Get<string>("title"),
        reader.Get<GuideDocKind>("kind"),
        reader.Get<string>("page"),
        reader.Get<string>("heading"),
        reader.GetOrNull<string>("wiki_version"),
        reader.Get<bool>("potentially_outdated"),
        reader.Get<string>("body"),
        reader.Get<float>("rank"),
        reader.Get<string>("matched_by")));
    }

    return results;
  }

  public async Task<IReadOnlyList<GuideTextToEmbed>> GetSectionsToEmbedAsync(string model, int limit = 32, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_guide_sections_to_embed");
    command.AddParameter("p_model", model);
    command.AddParameter("p_limit", limit);

    var items = new List<GuideTextToEmbed>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      items.Add(new GuideTextToEmbed(reader.Get<long>("guide_section_id"), reader.Get<string>("text")));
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
      ["guide_section_id"] = e.Id,
      ["embedding"] = new JsonArray(e.Vector.Select(v => (JsonNode?)JsonValue.Create(v)).ToArray()),
    }).ToArray());

    using var document = JsonDocument.Parse(items.ToJsonString());
    await using var command = database.CreateCommand("sp_save_guide_embeddings", CommandType.StoredProcedure);
    command.AddParameter("p_model", model);
    command.AddParameter("p_items", document);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }

  public async Task<GuideEmbeddingStatus> GetEmbeddingStatusAsync(string model, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_guide_embedding_status");
    command.AddParameter("p_model", model);
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    return await reader.ReadAsync(cancellationToken)
      ? new GuideEmbeddingStatus(reader.Get<int>("item_count"), reader.Get<int>("embedded_count"))
      : new GuideEmbeddingStatus(0, 0);
  }
}
