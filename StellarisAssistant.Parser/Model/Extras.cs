namespace StellarisAssistant.Parser.Model;

/// <summary>A science, construction or colony ship and what it is doing.</summary>
public sealed record CivilianShip(
  string Id,
  string Name,
  string Class,
  string Leader,
  string Location,
  string Doing,
  string OrderKey,
  int Queued,
  string Next)
{
  public bool IsIdle => Doing.Length == 0;

  /// <summary>
  /// Doing science work: a survey, an anomaly or an excavation. A ship on an anomaly with surveys queued
  /// behind it is busy, not idle, so it counts toward "keep two science ships surveying".
  /// </summary>
  public bool IsSurveying =>
    OrderKey.StartsWith("survey", StringComparison.Ordinal)
    || OrderKey.Contains("anomaly", StringComparison.Ordinal)
    || OrderKey.StartsWith("excavate", StringComparison.Ordinal);
}

/// <summary>A situation the player is in (e.g. a deficit or an origin's story).</summary>
public sealed record Situation(string Id, string Type, string Name, string Stage, double Progress, double LastMonthProgress, string Approach);

/// <summary>The Galactic Community, or <see cref="IsFormed"/> false before it exists.</summary>
public sealed record GalacticCommunity(
  IReadOnlyList<string> Members,
  bool IsMember,
  IReadOnlyList<string> Council,
  bool IsOnCouncil,
  IReadOnlyDictionary<string, string> Details)
{
  public bool IsFormed => Members.Count > 0;
}

/// <summary>An archaeological site the player has surveyed or dug.</summary>
public sealed record ArchaeologySite(
  string Id,
  string Type,
  string Name,
  string Location,
  string Difficulty,
  int StagesDoneByUs,
  bool IsBeingExcavated,
  string Clues)
{
  /// <summary>The chapter being dug (1-based; 0 before the first dig).</summary>
  public int Chapter { get; init; }

  /// <summary>Days to the next roll while it's being dug.</summary>
  public string DaysLeft { get; init; } = string.Empty;

  /// <summary>The empire digging it now, when it isn't us.</summary>
  public string DugBy { get; init; } = string.Empty;
}

/// <summary>An astral rift the player owns or can interact with.</summary>
public sealed record AstralRift(string Id, string Name, string System, string Status, string Difficulty, string Clues, string DaysLeft);
