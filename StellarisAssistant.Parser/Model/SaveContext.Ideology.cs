using System.Globalization;
using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Parser.Model;

// Willpower (4.6) ideologies. Save layout:
//   ideologies = { ideologies = { <id> = {
//       type  origin  custodian (the Ideological Authority)  name  custody_cooldown_date
//       affected_empires = { <country> = { faction=<pop_faction> } }
//       emitters = { { emitter={ scope=colony|megastructure|... id=... } reach=<float> } ... }
//       affected_systems = { ... }  adopting_countries = { ... }  advocates = { <leader ids> }
//       tenet_info = { { tenet=<id in the top-level tenets block> cooldown=<date> } ... }
//   } } }
//   tenets = { <id> = { type=tenet_x tier=<slot> } }                       (shared by every ideology)
//   megastructures.<id> = { type=galactic_halls_<tier>_<ethic> planet modules flags }   (Galactic Halls)
// The player's progress is country.modules.standard_ideology_module; its Influence upkeep is the
// budget's balance.adopted_ideology line. Ideology names carry grammar markers ("ism|||vowel_ended:tism")
// the localiser doesn't resolve, so the name comes from the ideology's faction when it can.
public sealed partial class SaveContext
{
  private IReadOnlyList<Ideology>? _ideologies;

  /// <summary>Every ideology in the galaxy.</summary>
  public IReadOnlyList<Ideology> GetIdeologies() => _ideologies ??= ReadIdeologies();

  /// <summary>The ideology the player has adopted, or null.</summary>
  public Ideology? GetPlayerIdeology() =>
    GetIdeologies().FirstOrDefault(i => i.AdopterIds.Contains(Save.PlayerCountryId));

  /// <summary>The player's Ideological Strength, stage and momentum, or null without an ideology.</summary>
  public IdeologyState? GetIdeologyState()
  {
    var country = PlayerCountry;
    var module = country?.Path("modules", "standard_ideology_module");
    if (module is null || !module.Has("adopted_ideology"))
    {
      return null;
    }

    var strength = module.Float("value");
    var history = (module.Get("past_monthly_strength_values")?.Values() ?? []).Select(ParseNumber).ToList();
    var momenta = module.Get("past_monthly_strength_momenta")?.Values() ?? [];

    var bands = module.Get("stage_durations")?.Blocks() ?? [];
    var (stage, start, end, max) = (0, 0.0, 0.0, 0.0);
    for (var i = 0; i < bands.Count; i++)
    {
      max = Math.Max(max, bands[i].Float("end"));
      var inBand = strength >= bands[i].Float("start") && (strength < bands[i].Float("end") || i == bands.Count - 1);
      if (stage == 0 && inBand)
      {
        (stage, start, end) = (i + 1, bands[i].Float("start"), bands[i].Float("end"));
      }
    }

    return new IdeologyState
    {
      IdeologyId = module.Str("adopted_ideology"),
      Strength = strength,
      Momentum = momenta.Count > 0 ? ParseNumber(momenta[^1]) : 0,
      Stage = stage,
      StageStart = start,
      StageEnd = end,
      MaxStrength = max,
      PendingTenetLevels = module.Int("pending_levels"),
      InfluenceUpkeep = country?.Path("budget", "current_month", "balance", "adopted_ideology")?.Float("influence") ?? 0,
      History = history,
    };
  }

  /// <summary>Galaxy-wide potential followers (top-level <c>num_potential_followers</c>).</summary>
  public double PotentialFollowers => ParseNumber(Save.Scalar("num_potential_followers"));

  /// <summary>Leader id → the ideology they advocate.</summary>
  public IReadOnlyDictionary<string, string> AdvocateOf()
  {
    var advocates = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var ideology in GetIdeologies())
    {
      foreach (var leaderId in ideology.AdvocateIds)
      {
        advocates[leaderId] = ideology.Name;
      }
    }

    return advocates;
  }

  private List<Ideology> ReadIdeologies()
  {
    var root = Save.Section("ideologies");
    if (root?.Get("ideologies") is { IsBlock: true } inner)
    {
      root = inner;
    }

    var ours = OwnedSystemIds();
    var tenetBlock = Save.Section("tenets");
    var ideologies = new List<Ideology>();

    foreach (var node in root?.Children ?? [])
    {
      if (!node.IsBlock)
      {
        continue;
      }

      var type = node.Str("type");
      var originId = node.Str("origin");
      var authorityId = node.Str("custodian");
      var adopterIds = node.Get("adopting_countries")?.Values() ?? [];
      var advocateIds = node.Get("advocates")?.Values() ?? [];
      var systems = node.Get("affected_systems")?.Values() ?? [];

      var emitters = new List<IdeologyEmitter>();
      var halls = new List<GalacticHall>();
      foreach (var entry in node.Get("emitters")?.Blocks() ?? [])
      {
        var emitter = entry.Get("emitter");
        emitters.Add(new IdeologyEmitter(EmitterLabel(emitter), entry.Float("reach")));
        if (emitter?.Str("scope") == "megastructure" && ReadHall(emitter.Str("id")) is { } hall)
        {
          halls.Add(hall);
        }
      }

      var tenets = (node.Get("tenet_info")?.Blocks() ?? [])
        .Select(info =>
        {
          var id = info.Str("tenet");
          var tenet = tenetBlock?.Get(id);
          var key = tenet?.Str("type") ?? string.Empty;
          var name = key.Length > 0
            ? First(key, LocalisationTable.Pretty(key.StartsWith("tenet_", StringComparison.Ordinal) ? key[6..] : key))
            : $"tenet {id}";
          return new Tenet(id, key, name, tenet?.Str("tier") ?? string.Empty, info.Str("cooldown"));
        })
        .ToList();

      var factions = new Dictionary<string, string>(StringComparer.Ordinal);
      foreach (var empire in node.Get("affected_empires")?.Children ?? [])
      {
        if (!empire.IsBlock)
        {
          continue;
        }

        var factionId = empire.Str("faction");
        var factionName = Save.Section("pop_factions")?.Get(factionId) is { } faction ? RenderName(faction.Get("name")) : string.Empty;
        factions.TryAdd(CountryName(empire.Key), factionName.Length > 0 ? factionName : $"faction {factionId}");
      }

      var name = RenderName(node.Get("name"));
      if (name.Length == 0)
      {
        name = $"{LocalisationTable.Pretty(type)} ideology {node.Key}";
      }
      else if (name.Contains('|') || name.Contains('%'))
      {
        name = CleanIdeologyName(name, factions.Values.Order(StringComparer.Ordinal)) is { Length: > 0 } clean ? clean : name;
      }

      ideologies.Add(new Ideology
      {
        Id = node.Key,
        Name = name,
        Type = type,
        Origin = originId.Length > 0 ? CountryName(originId) : string.Empty,
        OriginId = originId,
        Authority = authorityId.Length > 0 ? CountryName(authorityId) : string.Empty,
        AuthorityId = authorityId,
        Adopters = adopterIds.Select(CountryName).ToList(),
        AdopterIds = adopterIds,
        Advocates = advocateIds.Select(id => Save.Leader(id) is { } leader ? RenderName(leader.Get("name")) : $"leader {id}").ToList(),
        AdvocateIds = advocateIds,
        Systems = systems.Count,
        SystemsOurs = systems.Count(ours.Contains),
        Emitters = emitters.OrderByDescending(e => e.Reach).ToList(),
        CustodyCooldown = node.Str("custody_cooldown_date"),
        Factions = factions,
        Tenets = tenets,
        Halls = halls,
      });
    }

    return ideologies;
  }

  /// <summary>"Order of Sildoranism" → "Sildoranism"; otherwise the raw name up to its grammar markers.</summary>
  private static string CleanIdeologyName(string raw, IEnumerable<string> factionNames)
  {
    foreach (var faction in factionNames)
    {
      var of = faction.LastIndexOf(" of ", StringComparison.Ordinal);
      if (of >= 0 && of + 4 < faction.Length)
      {
        return faction[(of + 4)..].Trim();
      }
    }

    var marker = raw.IndexOf("|||", StringComparison.Ordinal);
    if (marker >= 0)
    {
      raw = raw[..marker];
    }

    return raw.Replace(" ", string.Empty, StringComparison.Ordinal).Trim();
  }

  /// <summary>Systems holding one of the player's starbases (or outposts).</summary>
  public HashSet<string> OwnedSystemIds()
  {
    var ownFleets = OwnedFleetIds().ToHashSet(StringComparer.Ordinal);
    var owned = new HashSet<string>(StringComparer.Ordinal);
    var systemOfStarbase = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var system in Save.Section("galactic_object")?.Children ?? [])
    {
      foreach (var starbaseId in system.Get("starbases")?.Values() ?? [])
      {
        systemOfStarbase[starbaseId] = system.Key;
      }
    }

    foreach (var starbase in Save.Section("starbase_mgr")?.Get("starbases")?.Children ?? [])
    {
      if (starbase.IsBlock
          && Save.Ship(starbase.Str("station"))?.Str("fleet") is { } fleetId
          && ownFleets.Contains(fleetId)
          && systemOfStarbase.TryGetValue(starbase.Key, out var systemId))
      {
        owned.Add(systemId);
      }
    }

    return owned;
  }

  private string EmitterLabel(ClausewitzNode? emitter)
  {
    if (emitter is null)
    {
      return "unknown source";
    }

    var id = emitter.Str("id");
    var scope = emitter.Str("scope");
    switch (scope)
    {
      case "colony":
        var planetId = ColonyPlanet(id).PlanetId;
        return planetId.Length > 0 ? PlanetName(planetId) : $"colony {id}";
      case "megastructure":
        if (Save.Section("megastructures")?.Get(id) is { } mega && mega.Str("type").StartsWith("galactic_halls", StringComparison.Ordinal))
        {
          var planet = mega.Str("planet");
          return planet.Length > 0 ? $"Galactic Hall (over {PlanetName(planet)})" : $"Galactic Hall {id}";
        }

        return $"megastructure {id}";
      case "":
        return $"source {id}";
      default:
        return $"{scope} {id}";
    }
  }

  private GalacticHall? ReadHall(string id)
  {
    var mega = Save.Section("megastructures")?.Get(id);
    var type = mega?.Str("type") ?? string.Empty;
    if (mega is null || !type.StartsWith("galactic_halls", StringComparison.Ordinal))
    {
      return null;
    }

    // galactic_halls_<tier>_<ethic>, or galactic_halls_<ethic> before the first upgrade.
    var rest = type.StartsWith("galactic_halls_", StringComparison.Ordinal) ? type["galactic_halls_".Length..] : string.Empty;
    var split = rest.IndexOf('_');
    var (tier, ethic) = split >= 0 ? (rest[..split], rest[(split + 1)..]) : (string.Empty, rest);

    var chambers = (mega.Get("modules")?.Blocks() ?? [])
      .Select(module =>
      {
        var moduleType = module.Str("type");
        var shortName = moduleType.StartsWith("galactic_hall_module_", StringComparison.Ordinal) ? moduleType["galactic_hall_module_".Length..] : moduleType;
        var name = Localisation.First(moduleType, LocalisationTable.Pretty(shortName) + " Chamber");
        if (module.Str("construction_date") is { Length: > 0 } built)
        {
          name += $" (built {built})";
        }

        return module.Str("is_active") == "no" ? name + " [inactive]" : name;
      })
      .ToList();

    var planet = mega.Str("planet");
    return new GalacticHall(
      id,
      type,
      ethic,
      tier,
      planet.Length > 0 ? PlanetName(planet) : string.Empty,
      chambers,
      mega.Get("flags")?.Has("recently_relocated_hall") ?? false);
  }

  private static double ParseNumber(string text) =>
    double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : 0;
}
