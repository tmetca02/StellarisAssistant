using System.Data;
using StellarisAssistant.Core;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;

namespace StellarisAssistant.Services.Chat;

internal sealed class AiMemoryService(IDatabaseFacade database) : IAiMemoryService
{
  public async Task<IReadOnlyList<AiMemory>> GetAsync(long? gameId, string? query = null, int limit = 200, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_ai_memories");
    command.AddParameter("p_game_id", gameId).DbType = DbType.Int64;
    command.AddParameter("p_query", query).DbType = DbType.String;
    command.AddParameter("p_limit", limit);

    var memories = new List<AiMemory>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      memories.Add(new AiMemory(
        reader.GetInt64(0),
        reader.IsDBNull(1) ? null : reader.GetInt64(1),
        reader.IsDBNull(2) ? null : reader.GetString(2),
        reader.GetString(3),
        reader.IsDBNull(4) ? null : reader.GetString(4),
        reader.GetFieldValue<DateTimeOffset>(5),
        reader.GetFieldValue<DateTimeOffset>(6)));
    }

    return memories;
  }

  public async Task<long> SaveAsync(long? gameId, string content, string? gameDate, long? conversationId, long? memoryId = null, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_save_ai_memory", CommandType.StoredProcedure);
    // Typed, so a null still goes out as the right type.
    command.AddParameter("p_game_id", gameId).DbType = DbType.Int64;
    command.AddParameter("p_content", content);
    command.AddParameter("p_game_date", gameDate).DbType = DbType.String;
    command.AddParameter("p_conversation_id", conversationId).DbType = DbType.Int64;
    command.AddParameter("p_memory_id", memoryId).DbType = DbType.Int64;

    // The INOUT p_memory_id comes back as the CALL's result row.
    return Convert.ToInt64(await database.ExecuteScalarAsync(command, cancellationToken));
  }

  public async Task DeleteAsync(long memoryId, long? visibleToGameId = null, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_delete_ai_memory", CommandType.StoredProcedure);
    command.AddParameter("p_memory_id", memoryId);
    command.AddParameter("p_game_id", visibleToGameId).DbType = DbType.Int64;
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }
}
