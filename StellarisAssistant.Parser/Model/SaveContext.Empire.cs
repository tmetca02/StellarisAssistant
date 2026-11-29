using StellarisAssistant.Parser.Clausewitz;

namespace StellarisAssistant.Parser.Model;

public sealed partial class SaveContext
{
  /// <summary>The player's empire, or null if the save has no player country.</summary>
  public Empire? GetEmpire()
  {
    var country = PlayerCountry;
    if (country is null)
    {
      return null;
    }

    var government = country.Get("government");
    var civicKeys = government?.Get("civics")?.Values() ?? [];
    var ethos = country.Get("ethos");
    var ethicKeys = (ethos?.Strs("ethic") ?? []).Concat(ethos?.Get("ethics")?.Values() ?? []);
    var authorityKey = government?.Str("authority") ?? string.Empty;

    return new Empire
    {
      Id = Save.PlayerCountryId,
      Name = RenderName(country.Get("name")),
      Adjective = RenderName(country.Get("adjective")),
      Government = Translate(government?.Str("type") ?? string.Empty),
      Authority = Translate(authorityKey),
      AuthorityKey = authorityKey,
      Origin = Translate(government?.Str("origin") ?? string.Empty),
      Civics = civicKeys.Select(Translate).ToList(),
      CivicKeys = civicKeys,
      Ethics = ethicKeys.Select(Translate).ToList(),
      MilitaryPower = country.Float("military_power"),
      EconomyPower = country.Float("economy_power"),
      TechPower = country.Float("tech_power"),
      VictoryRank = country.Int("victory_rank"),
      VictoryScore = country.Float("victory_score"),
      EmpireSize = country.Int("empire_size"),
      Pops = country.Int("num_sapient_pops"),
      FleetSize = country.Int("fleet_size"),
      NavalCapacityUsed = country.Int("used_naval_capacity"),
      StarbaseCapacity = country.Int("starbase_capacity"),
      StarbaseCapacityUsed = country.Int("starbase_capacity_used"),
      CapitalColonyId = country.Str("capital"),
      Systems = OwnedStarbaseIds().Count,
      ColonyIds = country.Get("owned_planets")?.Values() ?? [],
      SpeciesIds = country.Get("owned_species_refs")?.Values() ?? [],
      RulerId = country.Str("ruler"),
    };
  }

  /// <summary>Policies and their selected options.</summary>
  public IReadOnlyList<Policy> GetPolicies() =>
    (PlayerCountry?.Get("active_policies")?.Blocks() ?? [])
      .Select(b =>
      {
        var key = b.Str("policy");
        return new Policy(key, First("policy_" + key, key), Translate(b.Str("selected")));
      })
      .ToList();

  /// <summary>Active edicts.</summary>
  public IReadOnlyList<Edict> GetEdicts() =>
    (PlayerCountry?.Get("edicts")?.Blocks() ?? [])
      .Select(b =>
      {
        var key = b.Str("edict");
        var perpetual = b.Str("perpetual") == "yes";
        return new Edict(key, First("edict_" + key, key), b.Str("start_date"), perpetual, perpetual ? null : b.Str("date"));
      })
      .ToList();

  /// <summary>The player's stockpile and this month's budget.</summary>
  public Budget GetBudget()
  {
    var country = PlayerCountry;
    var month = country?.Path("budget", "current_month");

    var income = ByCategory(month?.Get("income"));
    var expenses = ByCategory(month?.Get("expenses"));

    var net = new Dictionary<string, double>(StringComparer.Ordinal);
    // The trade sections hold the monthly market orders (and nothing in "balance" repeats them).
    foreach (var section in new[] { "balance", "trade_balance" })
    {
      foreach (var category in month?.Get(section)?.Children ?? [])
      {
        foreach (var (resource, amount) in category.NumericValues())
        {
          net[resource] = net.GetValueOrDefault(resource) + amount;
        }
      }
    }

    return new Budget
    {
      Stockpile = country?.Path("modules", "standard_economy_module", "resources")?.NumericValues()
        ?? new Dictionary<string, double>(),
      Income = income,
      Expenses = expenses,
      Net = net,
      TotalIncome = Totals(income),
      TotalExpenses = Totals(expenses),
      MarketIncome = month?.Path("trade_income", "monthly_trades")?.NumericValues() ?? new Dictionary<string, double>(),
      MarketExpenses = month?.Path("trade_expenses", "monthly_trades")?.NumericValues() ?? new Dictionary<string, double>(),
    };
  }

  /// <summary>Fleet ids the player owns (military, civilian and starbases: a starbase is a one-ship fleet).</summary>
  public IReadOnlyList<string> OwnedFleetIds() =>
    (PlayerCountry?.Path("fleets_manager", "owned_fleets")?.Blocks() ?? [])
      .Select(b => b.Str("fleet"))
      .Where(id => id.Length > 0)
      .ToList();

  /// <summary>Starbase ids (outposts included) whose station belongs to one of the player's fleets.</summary>
  public IReadOnlyList<string> OwnedStarbaseIds()
  {
    var ownFleets = OwnedFleetIds().ToHashSet(StringComparer.Ordinal);
    var ids = new List<string>();

    foreach (var starbase in Save.Section("starbase_mgr")?.Get("starbases")?.Children ?? [])
    {
      if (!starbase.IsBlock)
      {
        continue;
      }

      var station = Save.Ship(starbase.Str("station"));
      if (station is not null && ownFleets.Contains(station.Str("fleet")))
      {
        ids.Add(starbase.Key);
      }
    }

    return ids;
  }

  private static IReadOnlyDictionary<string, IReadOnlyDictionary<string, double>> ByCategory(ClausewitzNode? block) =>
    (block?.Children ?? [])
      .Where(c => c.IsBlock)
      .GroupBy(c => c.Key, StringComparer.Ordinal)
      .ToDictionary(g => g.Key, g => g.First().NumericValues(), StringComparer.Ordinal);

  private static IReadOnlyDictionary<string, double> Totals(IReadOnlyDictionary<string, IReadOnlyDictionary<string, double>> byCategory)
  {
    var totals = new Dictionary<string, double>(StringComparer.Ordinal);
    foreach (var amounts in byCategory.Values)
    {
      foreach (var (resource, amount) in amounts)
      {
        totals[resource] = totals.GetValueOrDefault(resource) + amount;
      }
    }

    return totals;
  }
}
