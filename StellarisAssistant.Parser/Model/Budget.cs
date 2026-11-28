namespace StellarisAssistant.Parser.Model;

/// <summary>
/// The player's stockpile and this month's budget. Income and expenses are by category (planet jobs,
/// ship upkeep...) then resource. Net comes from the game's own balance, which doesn't include
/// monthly market orders.
/// </summary>
public sealed record Budget
{
  public required IReadOnlyDictionary<string, double> Stockpile { get; init; }
  public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, double>> Income { get; init; }
  public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, double>> Expenses { get; init; }
  public required IReadOnlyDictionary<string, double> Net { get; init; }
  public required IReadOnlyDictionary<string, double> TotalIncome { get; init; }
  public required IReadOnlyDictionary<string, double> TotalExpenses { get; init; }

  public double StockpileOf(string resource) => Stockpile.GetValueOrDefault(resource);
  public double NetOf(string resource) => Net.GetValueOrDefault(resource);
}
