using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  /// <summary>The player's active situations.</summary>
  public IReadOnlyList<Situation> GetSituations()
  {
    var root = Save.Section("situations");
    if (root?.Get("situations") is { IsBlock: true } inner)
    {
      root = inner;
    }

    return (root?.Children ?? [])
      .Where(s => s.IsBlock && s.Str("country") == Save.PlayerCountryId)
      .Select(s =>
      {
        var type = s.Str("type");
        var approach = s.Str("approach");
        return new Situation(
          s.Key,
          type,
          First(type, type + "_name", "situation_" + type),
          s.Str("stage"),
          s.Float("progress"),
          s.Float("last_month_progress"),
          approach.Length > 0 ? First(approach, approach + "_name") : string.Empty);
      })
      .ToList();
  }

  /// <summary>The Galactic Community: members, council and its other settings.</summary>
  public GalacticCommunity GetGalacticCommunity()
  {
    var community = Save.Section("galactic_community");
    var me = Save.PlayerCountryId;
    var members = community?.Get("members")?.Values() ?? [];
    var council = community?.Get("council")?.Values() ?? [];

    string Name(string id) => id == me ? "us" : CountryName(id);

    // Everything else, generically: scalars and short lists.
    var details = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var child in community?.Children ?? [])
    {
      if (child.Key is "" or "members" or "council")
      {
        continue;
      }

      var label = LocalisationTable.Pretty(child.Key);
      if (!child.IsBlock)
      {
        details.TryAdd(label, Localisation.First(child.Value));
      }
      else if (child.Values() is { Count: > 0 and <= 40 } values)
      {
        details.TryAdd(label, string.Join(", ", values.Select(v => Localisation.First(v))));
      }
    }

    return new GalacticCommunity(
      members.Select(Name).ToList(),
      members.Contains(me),
      council.Select(Name).ToList(),
      council.Contains(me),
      details);
  }

  /// <summary>
  /// Archaeological sites on planets the player has surveyed, has dug, or can see. Others are left out so
  /// nothing is spoiled.
  /// </summary>
  public IReadOnlyList<ArchaeologySite> GetArchaeologySites()
  {
    var me = Save.PlayerCountryId;
    var root = Save.Section("archaeological_sites");
    if (root?.Get("sites") is { IsBlock: true } inner)
    {
      root = inner;
    }

    var sites = new List<ArchaeologySite>();
    foreach (var site in root?.Children ?? [])
    {
      if (!site.IsBlock)
      {
        continue;
      }

      var planetId = site.Get("location")?.Str("id") ?? string.Empty;
      var doneByUs = site.Get("completed")?.Blocks().Count(d => d.Str("country") == me) ?? 0;
      var visible = doneByUs > 0
        || site.Str("last_excavator_country") == me
        || SurveyedByPlayer(planetId)
        || (site.Get("visible_to")?.Values().Contains(me) ?? false);
      if (!visible)
      {
        continue;
      }

      var where = string.Empty;
      if (Save.Planet(planetId) is { } planet)
      {
        where = RenderName(planet.Get("name"));
        if (SystemOfPlanet(planetId) is { Length: > 0 } system)
        {
          where += $" ({SystemName(system)})";
        }
      }

      var type = site.Str("type");
      var digger = site.Str("last_excavator_country");
      var digging = IsId(site.Str("excavator_fleet"));
      sites.Add(new ArchaeologySite(
        site.Key,
        type,
        First(type, type + "_name"),
        where,
        site.Str("difficulty"),
        doneByUs,
        digging,
        site.Str("clues"))
      {
        Chapter = doneByUs > 0 ? 0 : (int)site.Int("index") + 1,
        DaysLeft = digging ? site.Str("days_left") : string.Empty,
        DugBy = digging && digger != me && IsId(digger) ? CountryName(digger) : string.Empty,
      });
    }

    return sites;
  }

  /// <summary>Astral rifts the player owns or can interact with.</summary>
  public IReadOnlyList<AstralRift> GetAstralRifts()
  {
    var me = Save.PlayerCountryId;
    var root = Save.Section("astral_rifts");
    if (root?.Get("rifts") is { IsBlock: true } inner)
    {
      root = inner;
    }

    return (root?.Children ?? [])
      .Where(r => r.IsBlock && (r.Str("owner") == me || (r.Get("interactable_by")?.Values().Contains(me) ?? false)))
      .Select(r =>
      {
        var name = RenderName(r.Get("name"));
        return new AstralRift(
          r.Key,
          string.IsNullOrWhiteSpace(name) ? "Astral rift" : name,
          SystemName(r.Get("coordinate")?.Str("origin") ?? string.Empty),
          LocalisationTable.Pretty(r.Str("status")),
          r.Str("difficulty"),
          r.Str("clues"),
          r.Str("days_left"));
      })
      .ToList();
  }

  private bool SurveyedByPlayer(string planetId)
  {
    var surveyedBy = Save.Planet(planetId)?.Get("surveyed_by");
    if (surveyedBy is null)
    {
      return false;
    }

    return surveyedBy.IsBlock
      ? surveyedBy.Values().Contains(Save.PlayerCountryId)
      : surveyedBy.Value == Save.PlayerCountryId;
  }
}
