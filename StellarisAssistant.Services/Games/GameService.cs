using System.Data;
using StellarisAssistant.Core;
using StellarisAssistant.Database.Extensions;
using StellarisAssistant.Database.Interfaces;

namespace StellarisAssistant.Services.Games;

internal sealed class GameService(IDatabaseFacade database) : IGameService
{
  public async Task<IReadOnlyList<Game>> GetGamesAsync(GameStatus? status = null, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_games");
    if (status is not null)
    {
      command.AddParameter("p_status", status.Value);
    }

    var games = new List<Game>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      games.Add(new Game(
        reader.Get<long>("game_id"),
        reader.Get<string>("save_folder"),
        reader.Get<string>("empire_name"),
        reader.Get<string>("game_version"),
        reader.Get<GameStatus>("status"),
        reader.Get<DateTimeOffset>("created_at"),
        reader.Get<DateTimeOffset>("updated_at")));
    }

    return games;
  }

  public async Task<IReadOnlyList<GameSummary>> GetSummariesAsync(CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("fn_get_game_summaries");

    var games = new List<GameSummary>();
    await using var reader = await database.ExecuteReaderAsync(command, cancellationToken);
    while (await reader.ReadAsync(cancellationToken))
    {
      games.Add(new GameSummary(
        reader.Get<long>("game_id"),
        reader.Get<string>("save_folder"),
        reader.Get<string>("empire_name"),
        reader.Get<string>("game_version"),
        reader.Get<GameStatus>("status"),
        reader.GetOrNull<string>("first_game_date"),
        reader.GetOrNull<string>("latest_game_date"),
        reader.Get<int>("save_count"),
        reader.Get<DateTimeOffset>("updated_at")));
    }

    return games;
  }

  public async Task<long> UpsertGameAsync(string saveFolder, string empireName, string gameVersion, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_upsert_game", CommandType.StoredProcedure);
    command.AddParameter("p_save_folder", saveFolder);
    command.AddParameter("p_empire_name", empireName);
    command.AddParameter("p_game_version", gameVersion);

    // The INOUT p_game_id comes back as the CALL's result row.
    return Convert.ToInt64(await database.ExecuteScalarAsync(command, cancellationToken));
  }

  public async Task DeleteAsync(long gameId, CancellationToken cancellationToken = default)
  {
    await using var command = database.CreateCommand("sp_delete_game", CommandType.StoredProcedure);
    command.AddParameter("p_game_id", gameId);
    await database.ExecuteNonQueryAsync(command, cancellationToken);
  }
}
