using System.Text.Json;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Services.State;

/// <summary>A save turned into what gets stored: the state document and the metrics row.</summary>
public sealed record ExtractedState(GameDate Date, string EmpireName, string GameVersion, JsonObject State, SnapshotMetrics Metrics);

/// <summary>
/// Builds the state document for a save from the parser's model. The layout is what deltas are
/// computed over, so lists that change one item at a time are objects keyed by id (planets by colony,
/// fleets, leaders...): a merge patch then carries only the items that changed. Lists replaced whole
/// (traits, jobs) stay arrays. Serialized with <see cref="StateJson.Options"/>: snake_case, so SQL reads naturally:
/// <c>state -> 'planets' -> '123' ->> 'stability'</c>.
/// </summary>
public static class StateExtractor
{
  /// <summary>Bump when the layout changes, so readers can tell old documents apart.</summary>
  /// <remarks>2: neighbors carry intel; wars and claims on our systems added. 3: adaptive_evolution added. 4: operational_reserves (nomads), arkship colonies.</remarks>
  public const int SchemaVersion = 4;

  public static ExtractedState Extract(SaveContext context)
  {
    var save = context.Save;
    if (!GameDate.TryParse(save.Date, out var date))
    {
      throw new SaveFormatException($"The save's date '{save.Date}' isn't a game date.");
    }

    var empire = context.GetEmpire() ?? throw new SaveFormatException("The save has no player empire.");
    var budget = context.GetBudget();
    var research = context.GetResearch();
    var fleets = context.GetFleets();
    var ideologyState = context.GetIdeologyState();

    var archive = Node(context.GetGrandArchive())!.AsObject();
    archive["exhibits"] = Keyed(context.GetExhibits(), e => e.Id);

    var state = new JsonObject
    {
      ["schema_version"] = SchemaVersion,
      ["meta"] = new JsonObject
      {
        ["date"] = save.Date,
        ["name"] = save.Name,
        ["version"] = save.VersionText,
        ["player_country_id"] = save.PlayerCountryId,
      },
      ["empire"] = Node(empire),
      ["budget"] = Node(budget),
      ["policies"] = Keyed(context.GetPolicies(), p => p.Key),
      ["edicts"] = Keyed(context.GetEdicts(), e => e.Key),
      ["planets"] = Keyed(context.GetPlanets(), p => p.ColonyId),
      ["deficits"] = Node(context.GetDeficits()),
      ["sectors"] = Keyed(context.GetSectors(), s => s.Name),
      ["fleets"] = Keyed(fleets, f => f.Id),
      ["starbases"] = Keyed(context.GetStarbases(), s => s.Id),
      ["civilian_ships"] = Keyed(context.GetCivilianShips(), s => s.Id),
      ["leaders"] = Keyed(context.GetLeaders(), l => l.Id),
      ["neighbors"] = Keyed(context.GetNeighbors(), n => n.Id),
      ["wars"] = Keyed(context.GetWars(), w => w.Id),
      ["claims"] = Keyed(context.GetClaimsOnUs(), c => $"{c.SystemId}:{c.ClaimantId}"),
      ["first_contacts"] = Node(context.GetFirstContacts()),
      ["trade_deals"] = Node(context.GetTradeDeals()),
      ["research"] = Node(research),
      ["traditions"] = Node(context.GetTraditions()),
      ["species"] = Keyed(context.GetSpecies(), s => s.Id),
      ["default_rights"] = Node(context.DefaultRights()),
      ["galaxy"] = Node(context.GetGalaxySettings()),
      ["dlcs"] = Node(context.GetDlcs()),
      ["projects"] = Node(context.GetProjects()),
      ["spy_networks"] = Node(context.GetSpyNetworks()),
      ["situations"] = Keyed(context.GetSituations(), s => s.Id),
      ["galactic_community"] = Node(context.GetGalacticCommunity()),
      ["archaeology_sites"] = Keyed(context.GetArchaeologySites(), s => s.Id),
      ["astral_rifts"] = Keyed(context.GetAstralRifts(), r => r.Id),
      ["ideologies"] = Keyed(context.GetIdeologies(), i => i.Id),
      ["grand_archive"] = archive,
    };

    if (ideologyState is not null)
    {
      state["ideology_state"] = Node(ideologyState);
    }

    // Evolutionary Predators games only: the Adaptive Evolution situation (no null section for the rest).
    if (context.GetAdaptiveEvolution() is { } evolution)
    {
      state["adaptive_evolution"] = Node(evolution);
    }

    // Nomadic empires only: energy and minerals pooled as Operational Reserves.
    if (context.GetOperationalReserves() is { } reserves)
    {
      state["operational_reserves"] = Node(reserves);
    }

    var metrics = new SnapshotMetrics
    {
      GameDate = save.Date,
      Energy = budget.StockpileOf("energy"),
      Minerals = budget.StockpileOf("minerals"),
      Food = budget.StockpileOf("food"),
      ConsumerGoods = budget.StockpileOf("consumer_goods"),
      Alloys = budget.StockpileOf("alloys"),
      Unity = budget.StockpileOf("unity"),
      Influence = budget.StockpileOf("influence"),
      Trade = budget.StockpileOf("trade"),
      EnergyNet = budget.NetOf("energy"),
      MineralsNet = budget.NetOf("minerals"),
      FoodNet = budget.NetOf("food"),
      ConsumerGoodsNet = budget.NetOf("consumer_goods"),
      AlloysNet = budget.NetOf("alloys"),
      UnityNet = budget.NetOf("unity"),
      InfluenceNet = budget.NetOf("influence"),
      TradeNet = budget.NetOf("trade"),
      PhysicsResearch = research.Monthly.GetValueOrDefault("physics"),
      SocietyResearch = research.Monthly.GetValueOrDefault("society"),
      EngineeringResearch = research.Monthly.GetValueOrDefault("engineering"),
      FleetPower = fleets.Where(f => f.IsMilitary).Sum(f => f.MilitaryPower),
      Colonies = empire.ColonyIds.Count,
      Pops = empire.Pops,
      Technologies = research.CompletedKeys.Count,
      IdeologyStrength = ideologyState?.Strength,
    };

    return new ExtractedState(date, empire.Name, save.VersionText, state, metrics);
  }

  private static JsonNode? Node<T>(T value) => JsonSerializer.SerializeToNode(value, StateJson.Options);

  /// <summary>Items as an object keyed by id. A repeated id (shouldn't happen) gets a #2, #3 suffix rather than failing.</summary>
  private static JsonObject Keyed<T>(IEnumerable<T> items, Func<T, string> key)
  {
    var keyed = new JsonObject();
    foreach (var item in items)
    {
      var id = key(item);
      var unique = id;
      for (var n = 2; keyed.ContainsKey(unique); n++)
      {
        unique = $"{id}#{n}";
      }

      keyed[unique] = Node(item);
    }

    return keyed;
  }
}
