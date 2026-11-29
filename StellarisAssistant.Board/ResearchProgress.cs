namespace StellarisAssistant.Board;

/// <summary>A technology from the game's reference data: what the board needs to place it.</summary>
/// <param name="IsRepeatable">A repeatable (levels in its definition): listed apart, not in its tier.</param>
/// <param name="IsDangerous">Dangerous research (is_dangerous): can draw a crisis or upset fallen empires.</param>
/// <param name="IsArchaeostudies">In the Archaeostudies category: comes from relics and archaeology, not the normal draw.</param>
/// <param name="IsStartTech">Every empire starts with it, so the research view leaves it out.</param>
/// <param name="Category">Its research category as shown in game ("Field Manipulation"); several joined with ", ".</param>
public sealed record TechCatalogEntry(
  string Key,
  string Name,
  string Area,
  int Tier,
  bool IsRare,
  bool IsRepeatable,
  bool IsDangerous = false,
  bool IsArchaeostudies = false,
  bool IsStartTech = false,
  string Category = "");

/// <summary>
/// Researched technologies by discipline and tier, which the game's own screen only lists newest
/// first. Totals count every technology in the game files, including ones this empire may never be
/// offered (other authorities, events, crises), so "not researched" isn't "still to come".
/// Starting technologies and tier 0 are left out: every empire has (or is handed) them.
/// </summary>
public sealed record ResearchProgress(IReadOnlyList<ResearchArea> Areas, int Researched)
{
  public int Total => Areas.Sum(a => a.Tiers.Sum(t => t.Researched.Count + t.NotResearched.Count) + a.Repeatables.Count);
}

/// <param name="Monthly">Research points a month in this discipline.</param>
/// <param name="Stored">Points stored in this discipline (not yet spent on a technology).</param>
/// <param name="Current">What this discipline is researching now, if anything.</param>
public sealed record ResearchArea(
  string Area,
  string Label,
  double Monthly,
  double Stored,
  CurrentResearch? Current,
  IReadOnlyList<ResearchTier> Tiers,
  IReadOnlyList<TechEntry> Repeatables)
{
  public int Researched => Tiers.Sum(t => t.Researched.Count) + Repeatables.Count(r => r.IsResearched);
}

public sealed record ResearchTier(int Tier, IReadOnlyList<TechEntry> Researched, IReadOnlyList<TechEntry> NotResearched)
{
  public int Total => Researched.Count + NotResearched.Count;
}

public sealed record TechEntry(
  string Key,
  string Name,
  bool IsRare,
  bool IsResearched,
  bool IsDangerous = false,
  bool IsArchaeostudies = false,
  string Category = "");

public sealed record CurrentResearch(string Name, double Progress, string Started);
