using StellarisAssistant.Parser.Clausewitz;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  /// <summary>
  /// The player's intel on each country, 0 to 100 (<c>intel_manager</c>). What it unlocks is set in
  /// the game's <c>common/intel_levels</c>; the rules project's intel filter applies it.
  /// </summary>
  public IReadOnlyDictionary<string, double> GetIntel()
  {
    var intel = new Dictionary<string, double>(StringComparer.Ordinal);
    // Each entry is an anonymous pair: { <country id> { intel=25.1 stale_intel={...} } }.
    foreach (var entry in PlayerCountry?.Path("intel_manager", "intel")?.Blocks() ?? [])
    {
      var id = entry.Values().FirstOrDefault();
      var value = entry.Blocks().FirstOrDefault();
      if (id is not null && value is not null)
      {
        intel[id] = value.Float("intel");
      }
    }

    return intel;
  }

  /// <summary>
  /// Wars the player is part of. Ended wars linger in the save as <c>id=none</c> and are skipped.
  /// </summary>
  public IReadOnlyList<War> GetWars()
  {
    var player = Save.PlayerCountryId;
    var wars = new List<War>();

    foreach (var war in Save.Section("war")?.Children ?? [])
    {
      if (!war.IsBlock)
      {
        continue;
      }

      var attackers = Participants(war.Get("attackers"));
      var defenders = Participants(war.Get("defenders"));
      var attacking = attackers.Any(p => p.CountryId == player);
      if (!attacking && defenders.All(p => p.CountryId != player))
      {
        continue;
      }

      var name = RenderName(war.Get("name"));
      wars.Add(new War(
        war.Key,
        name.Length > 0 ? name : $"War {war.Key}",
        war.Str("start_date"),
        attacking,
        attackers,
        defenders,
        WarGoal(war.Get("attacker_war_goal")),
        WarGoal(war.Get("defender_war_goal")),
        war.Float("attacker_war_exhaustion"),
        war.Float("defender_war_exhaustion")));
    }

    return wars;
  }

  /// <summary>Claims other countries have laid on systems the player owns, strongest first.</summary>
  public IReadOnlyList<SystemClaim> GetClaimsOnUs()
  {
    var player = Save.PlayerCountryId;
    var claims = new List<SystemClaim>();

    foreach (var systemId in OwnedSystemIds())
    {
      foreach (var claim in Save.System(systemId)?.Get("claims")?.Blocks() ?? [])
      {
        var owner = claim.Str("owner");
        if (owner.Length == 0 || owner == player || owner == ClausewitzNode.NoneId)
        {
          continue;
        }

        claims.Add(new SystemClaim(systemId, SystemName(systemId), owner, CountryName(owner), claim.Str("date"), claim.Int("claims")));
      }
    }

    return claims.OrderByDescending(c => c.Strength).ThenBy(c => c.System, StringComparer.CurrentCulture).ToList();
  }

  // Either { { country=1 call_type=primary } ... } or a bare list of ids.
  private List<WarParticipant> Participants(ClausewitzNode? side)
  {
    if (side is null)
    {
      return [];
    }

    var entries = side.Blocks().Select(b => (Id: b.Str("country"), Primary: b.Str("call_type") is "primary" or ""))
      .Concat(side.Values().Select(v => (Id: v, Primary: true)))
      .Where(e => e.Id.Length > 0);
    return entries.Select(e => new WarParticipant(e.Id, CountryName(e.Id), e.Primary)).ToList();
  }

  private string WarGoal(ClausewitzNode? goal)
  {
    var type = goal?.Str("type") ?? string.Empty;
    return type.Length == 0 ? string.Empty : Translate(type);
  }
}
