namespace StellarisAssistant.Core;

/// <summary>
/// Lifecycle of a game (one save folder). Mirrors the PostgreSQL enum <c>game_status</c>
/// (StellarisAssistant.Data/Types/0001_game_status.sql); Npgsql maps members by snake_case name.
/// Keep both in the same order.
/// </summary>
public enum GameStatus
{
    Active,
    Archived,
}
