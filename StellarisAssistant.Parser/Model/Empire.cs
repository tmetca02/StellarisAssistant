namespace StellarisAssistant.Parser.Model;

/// <summary>The player's empire: identity, power ratings and headline numbers.</summary>
public sealed record Empire
{
  public required string Id { get; init; }
  public required string Name { get; init; }
  public required string Adjective { get; init; }
  public required string Government { get; init; }
  public required string Authority { get; init; }
  public required string AuthorityKey { get; init; }
  public required string Origin { get; init; }
  public required IReadOnlyList<string> Civics { get; init; }

  /// <summary>Raw civic keys, e.g. <c>civic_path_of_the_self</c>.</summary>
  public required IReadOnlyList<string> CivicKeys { get; init; }

  public required IReadOnlyList<string> Ethics { get; init; }
  public required double MilitaryPower { get; init; }
  public required double EconomyPower { get; init; }
  public required double TechPower { get; init; }
  public required double VictoryScore { get; init; }
  public required long VictoryRank { get; init; }
  public required long EmpireSize { get; init; }
  public required long Pops { get; init; }
  public required long FleetSize { get; init; }
  public required long NavalCapacityUsed { get; init; }
  public required long StarbaseCapacity { get; init; }
  public required long StarbaseCapacityUsed { get; init; }

  /// <summary>The capital's colony id (since 4.5, <c>capital</c> points at a colony, not a planet).</summary>
  public required string CapitalColonyId { get; init; }

  /// <summary>Systems owned, counted as owned starbases (outposts included).</summary>
  public required int Systems { get; init; }

  public required IReadOnlyList<string> ColonyIds { get; init; }
  public required IReadOnlyList<string> SpeciesIds { get; init; }
  public required string RulerId { get; init; }

  /// <summary>Whether the empire has the Path of the Self civic, the only source of the Meditation decision.</summary>
  public bool HasPathOfTheSelf =>
    CivicKeys.Any(k => k.Contains("path_of_the_self", StringComparison.Ordinal))
    || Civics.Any(n => string.Equals(n, "Path of the Self", StringComparison.OrdinalIgnoreCase));
}

/// <summary>A policy and its selected option.</summary>
public sealed record Policy(string Key, string Name, string Value);

/// <summary>An active edict. <see cref="Expires"/> is null for perpetual edicts.</summary>
public sealed record Edict(string Key, string Name, string StartDate, bool IsPerpetual, string? Expires);
