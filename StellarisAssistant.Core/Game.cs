namespace StellarisAssistant.Core;

/// <summary>One playthrough: a save folder the watcher has seen. Row of the <c>games</c> table.</summary>
public sealed record Game(
  long GameId,
  string SaveFolder,
  string EmpireName,
  string GameVersion,
  GameStatus Status,
  DateTimeOffset CreatedAt,
  DateTimeOffset UpdatedAt);
