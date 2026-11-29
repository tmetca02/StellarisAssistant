using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.Localisation;
using StellarisAssistant.Parser.Saves;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  private static readonly string[] AgreementKeys =
  [
    "research_agreement", "commercial_pact", "non_aggression_pledge", "defensive_pact", "migration_treaty",
    "closed_borders", "rivalry", "alliance", "guarantee", "truce", "embassy",
  ];

  /// <summary>
  /// Whether first contact with a country is complete (the player's relation carries communications=yes).
  /// Anything not yet met stays hidden from names and lists.
  /// </summary>
  public bool IsKnown(string countryId)
  {
    if (countryId == Save.PlayerCountryId)
    {
      return true;
    }

    var relation = PlayerCountry?.Get("relations_manager")?.All("relation").FirstOrDefault(r => r.Str("country") == countryId);
    return relation?.Str("communications") == "yes";
  }

  /// <summary>A country's name, or "Unknown empire" until first contact is complete.</summary>
  public string CountryName(string countryId)
  {
    var country = Save.Country(countryId);
    if (country is null)
    {
      return $"country {countryId}";
    }

    if (!IsKnown(countryId))
    {
      return "Unknown empire";
    }

    var name = RenderName(country.Get("name"));
    // Some spawned empires carry an empty name key in the save.
    return name.Length > 0 ? name : $"Unnamed empire ({countryId})";
  }

  public string FederationName(string federationId) =>
    IsId(federationId) && Save.Section("federation")?.Get(federationId) is { } federation
      ? RenderName(federation.Get("name"))
      : string.Empty;

  /// <summary>Empires and actors the player has met, regular empires first.</summary>
  public IReadOnlyList<Neighbor> GetNeighbors()
  {
    var player = Save.PlayerCountryId;
    var neighbors = new List<Neighbor>();
    var intel = GetIntel();

    foreach (var relation in PlayerCountry?.Get("relations_manager")?.All("relation") ?? [])
    {
      var id = relation.Str("country");
      var country = Save.Country(id);
      if (country is null || id == player || relation.Str("communications") != "yes")
      {
        continue;
      }

      // Our relation entry holds OUR opinion of them. The opinion the game shows for an empire is
      // THEIRS of us, kept in their relations_manager under our country id.
      var theirs = country.Get("relations_manager")?.All("relation").FirstOrDefault(r => r.Str("country") == player);
      var ethos = country.Get("ethos");

      neighbors.Add(new Neighbor(
        id,
        CountryName(id),
        country.Str("type"),
        (ethos?.Strs("ethic") ?? []).Concat(ethos?.Get("ethics")?.Values() ?? []).Select(Translate).ToList(),
        Translate(country.Get("government")?.Str("authority") ?? string.Empty),
        theirs?.Float("relation_current") ?? 0,
        theirs?.Float("trust") ?? 0,
        relation.Float("relation_current"),
        relation.Float("threat"),
        country.Float("military_power"),
        country.Float("economy_power"),
        country.Float("tech_power"),
        relation.Str("embassy") == "yes",
        AgreementKeys.Where(k => relation.Str(k) == "yes" || relation.Has(k + "_date")).Select(LocalisationTable.Pretty).ToList(),
        intel.GetValueOrDefault(id)));
    }

    return Disambiguate(neighbors.OrderByDescending(n => n.IsRegularEmpire).ToList());
  }

  /// <summary>Some actors share a display name (a marauder empire and its raider fleet): add the type, then the id.</summary>
  private static List<Neighbor> Disambiguate(List<Neighbor> neighbors)
  {
    foreach (var sameName in neighbors.GroupBy(n => n.Name).Where(g => g.Count() > 1).ToList())
    {
      var typeCounts = sameName.GroupBy(n => n.Type).ToDictionary(g => g.Key, g => g.Count());
      foreach (var neighbor in sameName)
      {
        var label = LocalisationTable.Pretty(neighbor.Type);
        var suffix = typeCounts[neighbor.Type] > 1 ? $" ({label} #{neighbor.Id})" : $" ({label})";
        neighbors[neighbors.IndexOf(neighbor)] = neighbor with { Name = neighbor.Name + suffix };
      }
    }

    return neighbors;
  }

  /// <summary>The player's first contacts, in progress and finished.</summary>
  public IReadOnlyList<FirstContact> GetFirstContacts() =>
    (Save.Section("first_contacts")?.Get("contacts")?.Children ?? [])
      .Where(c => c.Str("owner") == Save.PlayerCountryId)
      .Select(c => new FirstContact(
        CountryName(c.Str("country")),
        LocalisationTable.Pretty(c.Str("stage")),
        c.Str("status"),
        c.Int("clues"),
        c.Float("days_left"),
        Save.Leader(c.Str("leader")) is { } leader ? RenderName(leader.Get("name")) : string.Empty))
      .ToList();

  /// <summary>Active trade deals. Finished deals can linger in the save and are left out.</summary>
  public IReadOnlyList<TradeDeal> GetTradeDeals()
  {
    var player = Save.PlayerCountryId;
    GameDate.TryParse(Save.Date, out var today);
    var deals = new List<TradeDeal>();

    foreach (var deal in Save.Section("trade_deal")?.Children ?? [])
    {
      var (first, second) = (deal.Get("first"), deal.Get("second"));
      if (first is null || second is null)
      {
        continue;
      }

      ClausewitzNode mine, theirs;
      if (first.Str("country") == player)
      {
        (mine, theirs) = (first, second);
      }
      else if (second.Str("country") == player)
      {
        (mine, theirs) = (second, first);
      }
      else
      {
        continue;
      }

      var start = deal.Str("date");
      var years = deal.Int("length");
      if (years > 0 && GameDate.TryParse(start, out var started) && today != default && today >= started.AddYears((int)years))
      {
        continue;
      }

      deals.Add(new TradeDeal(
        CountryName(theirs.Str("country")),
        mine.Get("monthly_resources")?.NumericValues() ?? new Dictionary<string, double>(),
        theirs.Get("monthly_resources")?.NumericValues() ?? new Dictionary<string, double>(),
        start,
        years));
    }

    return deals;
  }
}
