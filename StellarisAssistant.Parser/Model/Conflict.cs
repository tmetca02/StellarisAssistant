namespace StellarisAssistant.Parser.Model;

/// <summary>
/// A war the player is part of. Names are as the player sees them ("Unknown empire" before first
/// contact). Exhaustion is 0 to 1 (the game shows it as a percentage).
/// </summary>
public sealed record War(
  string Id,
  string Name,
  string StartDate,
  bool WeAreAttacker,
  IReadOnlyList<WarParticipant> Attackers,
  IReadOnlyList<WarParticipant> Defenders,
  string AttackerWarGoal,
  string DefenderWarGoal,
  double AttackerExhaustion,
  double DefenderExhaustion)
{
  public IReadOnlyList<WarParticipant> Enemies => WeAreAttacker ? Defenders : Attackers;
  public double OurExhaustion => WeAreAttacker ? AttackerExhaustion : DefenderExhaustion;
  public double EnemyExhaustion => WeAreAttacker ? DefenderExhaustion : AttackerExhaustion;
}

public sealed record WarParticipant(string CountryId, string Name, bool IsPrimary);

/// <summary>Another country's claim on a system the player owns. <see cref="Strength"/> is the number of claims laid.</summary>
public sealed record SystemClaim(string SystemId, string System, string ClaimantId, string Claimant, string Date, long Strength);
