namespace StellarisAssistant.Parser.Model;

/// <summary>
/// The player's stockpile and this month's budget. Income and expenses are by category (planet jobs,
/// ship upkeep...) then resource. Net is the game's own balance plus its trade balance: recurring
/// market orders are booked in separate trade_income/trade_expenses/trade_balance sections of the
/// month, under monthly_trades, so the resource tooltips in game include them and so does Net.
/// </summary>
public sealed record Budget
{
  public required IReadOnlyDictionary<string, double> Stockpile { get; init; }
  public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, double>> Income { get; init; }
  public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, double>> Expenses { get; init; }
  public required IReadOnlyDictionary<string, double> Net { get; init; }
  public required IReadOnlyDictionary<string, double> TotalIncome { get; init; }
  public required IReadOnlyDictionary<string, double> TotalExpenses { get; init; }

  /// <summary>What the monthly market orders bring in each month (bought resources, and trade from sales).</summary>
  public IReadOnlyDictionary<string, double> MarketIncome { get; init; } = new Dictionary<string, double>();

  /// <summary>What they cost each month (sold resources, and trade paid for purchases).</summary>
  public IReadOnlyDictionary<string, double> MarketExpenses { get; init; } = new Dictionary<string, double>();

  /// <summary>The orders' net effect on one resource (included in <see cref="Net"/>).</summary>
  public double MarketNetOf(string resource) => MarketIncome.GetValueOrDefault(resource) - MarketExpenses.GetValueOrDefault(resource);

  public bool HasMarketOrders => MarketIncome.Count > 0 || MarketExpenses.Count > 0;

  public double StockpileOf(string resource) => Stockpile.GetValueOrDefault(resource);
  public double NetOf(string resource) => Net.GetValueOrDefault(resource);
}
