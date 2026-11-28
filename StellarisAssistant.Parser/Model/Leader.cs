namespace StellarisAssistant.Parser.Model;

/// <summary>
/// A leader the player owns. <see cref="Assignment"/> is resolved from the save: governor, fleet or
/// science-ship command, first contact, spymaster, envoy, official... "Unassigned" when idle.
/// </summary>
public sealed record Leader(
  string Id,
  string Name,
  string Class,
  long Level,
  long Age,
  IReadOnlyList<string> Traits,
  IReadOnlyList<string> TraitKeys,
  string Assignment,
  string Council,
  bool IsRuler);

/// <summary>A sector and the player's colonies in it. The last group, "Unsectored", holds frontier colonies.</summary>
public sealed record Sector(string Name, string Governor, bool IsCore, IReadOnlyList<string> ColonyIds)
{
  public bool IsUnsectored => Name == SaveContext.UnsectoredName;
}
