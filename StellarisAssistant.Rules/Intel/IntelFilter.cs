using StellarisAssistant.Parser.Model;

namespace StellarisAssistant.Rules.Intel;

/// <summary>Intel categories, as in the game's <c>common/intel_categories</c>.</summary>
public enum IntelCategory
{
  Government,
  Diplomacy,
  Economy,
  Technology,
  Military,
}

/// <summary>
/// What the player's empire knows about another country. The save holds every country's true figures;
/// the game shows them only at enough intel. Everything that reads other countries (the board's
/// threats, the alert detectors, later the AI's tools) goes through here, so nothing leaks what the
/// player couldn't see in game.
/// </summary>
/// <remarks>
/// Levels are Stellaris 4.6's <c>common/intel_levels/00_intel_levels.txt</c>: intel 0 to 100 maps to
/// level 0 to 10, and each level unlocks a tier of each category. Relative fleet power is the military
/// category's first tier (intel 30). Galactic custodian and emperor also reveal fleets; that's not modelled.
/// </remarks>
public static class IntelFilter
{
  // Lower bound of each intel level 0..10.
  private static readonly double[] LevelFloors = [0, 10, 20, 30, 40, 50, 60, 70, 80, 90, 99];

  // Category tier unlocked at each level 0..10.
  private static readonly Dictionary<IntelCategory, int[]> Tiers = new()
  {
    [IntelCategory.Government] = [0, 1, 1, 1, 2, 2, 2, 3, 3, 3, 4],
    [IntelCategory.Diplomacy] = [0, 0, 1, 1, 1, 2, 2, 2, 3, 3, 4],
    [IntelCategory.Economy] = [0, 0, 0, 1, 1, 1, 2, 2, 2, 3, 4],
    [IntelCategory.Technology] = [0, 0, 0, 1, 1, 1, 2, 2, 2, 3, 4],
    [IntelCategory.Military] = [0, 0, 0, 1, 1, 1, 2, 2, 2, 3, 4],
  };

  /// <summary>The intel level (0 to 10) for an intel value.</summary>
  public static int Level(double intel)
  {
    var level = 0;
    for (var i = 0; i < LevelFloors.Length; i++)
    {
      if (intel >= LevelFloors[i])
      {
        level = i;
      }
    }

    return level;
  }

  /// <summary>The tier of a category the player has unlocked (0 = nothing).</summary>
  public static int Tier(IntelCategory category, double intel) => Tiers[category][Level(intel)];

  public static KnownNeighbor Apply(Neighbor neighbor) =>
    new(
      neighbor,
      Tier(IntelCategory.Military, neighbor.Intel) >= 1 ? neighbor.MilitaryPower : null,
      Tier(IntelCategory.Economy, neighbor.Intel) >= 1 ? neighbor.EconomyPower : null,
      Tier(IntelCategory.Technology, neighbor.Intel) >= 1 ? neighbor.TechPower : null);

  public static IReadOnlyList<KnownNeighbor> Apply(IEnumerable<Neighbor> neighbors) => neighbors.Select(Apply).ToList();
}

/// <summary>
/// A neighbor as the player sees it: the powers are null where intel doesn't reach. Opinion, threat
/// and agreements are always visible once first contact is complete.
/// </summary>
public sealed record KnownNeighbor(Neighbor Source, double? MilitaryPower, double? EconomyPower, double? TechPower)
{
  public string Id => Source.Id;
  public string Name => Source.Name;
  public string Type => Source.Type;
  public double Opinion => Source.Opinion;
  public double Threat => Source.Threat;
  public double Intel => Source.Intel;
  public IReadOnlyList<string> Agreements => Source.Agreements;
  public bool IsRegularEmpire => Source.IsRegularEmpire;

  public bool IsRival => Source.Agreements.Any(a => a.Equals("Rivalry", StringComparison.OrdinalIgnoreCase));

  /// <summary>
  /// Empires, fallen empires and marauders. Space fauna, guardians, enclaves and caravaneers are left
  /// out: their opinion sits at a fixed default and they don't act against us on their own.
  /// </summary>
  public bool CanThreaten =>
    Source.IsRegularEmpire
    || Type.Contains("fallen", StringComparison.Ordinal)
    || Type.Contains("awakened", StringComparison.Ordinal)
    || Type.Contains("marauder", StringComparison.Ordinal);

  /// <summary>Why it counts as unfriendly ("Rival, opinion of us -40"), or null if it doesn't.</summary>
  public string? UnfriendlyReason
  {
    get
    {
      var reasons = new List<string>();
      if (IsRival)
      {
        reasons.Add("Rival");
      }

      if (Opinion < 0)
      {
        reasons.Add($"opinion of us {Opinion.ToString("0", System.Globalization.CultureInfo.InvariantCulture)}");
      }

      if (Threat > 0)
      {
        reasons.Add($"threat {Threat.ToString("0", System.Globalization.CultureInfo.InvariantCulture)}");
      }

      return reasons.Count > 0 ? string.Join(", ", reasons) : null;
    }
  }
}
