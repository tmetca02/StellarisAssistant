namespace StellarisAssistant.Core;

/// <summary>One playthrough: a save folder the watcher has seen. Row of the <c>games</c> table.</summary>
/// <summary>A recorded game for the picker. Row of <c>fn_get_game_summaries</c>; dates are in-game, null before the first save.</summary>
public sealed record GameSummary(
  long GameId,
  string SaveFolder,
  string EmpireName,
  string GameVersion,
  GameStatus Status,
  string? FirstGameDate,
  string? LatestGameDate,
  int SaveCount,
  DateTimeOffset UpdatedAt);

public sealed record Game(
  long GameId,
  string SaveFolder,
  string EmpireName,
  string GameVersion,
  GameStatus Status,
  DateTimeOffset CreatedAt,
  DateTimeOffset UpdatedAt);
