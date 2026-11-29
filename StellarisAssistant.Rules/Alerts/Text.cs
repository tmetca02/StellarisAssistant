using System.Globalization;

namespace StellarisAssistant.Rules.Alerts;

/// <summary>Number formatting for alert titles: the board's compact style.</summary>
internal static class Text
{
  public static string Compact(double value)
  {
    var magnitude = Math.Abs(value);
    return magnitude switch
    {
      >= 1_000_000 => (value / 1_000_000).ToString("0.#", CultureInfo.InvariantCulture) + "M",
      >= 10_000 => (value / 1_000).ToString("0", CultureInfo.InvariantCulture) + "k",
      >= 1_000 => (value / 1_000).ToString("0.#", CultureInfo.InvariantCulture) + "k",
      >= 100 => value.ToString("0", CultureInfo.InvariantCulture),
      _ => value.ToString("0.#", CultureInfo.InvariantCulture),
    };
  }

  public static string Whole(double value) => value.ToString("0", CultureInfo.InvariantCulture);

  public static string Percent(double fraction) => (fraction * 100).ToString("0", CultureInfo.InvariantCulture) + "%";

  /// <summary>"6 months", "2.5 years".</summary>
  public static string Months(double months) =>
    months < 24
      ? $"{Math.Max(0, Math.Floor(months)).ToString("0", CultureInfo.InvariantCulture)} month{(Math.Floor(months) == 1 ? "" : "s")}"
      : $"{(months / 12).ToString("0.#", CultureInfo.InvariantCulture)} years";

  public static string List(IReadOnlyList<string> items, int max = 3) =>
    items.Count <= max ? string.Join(", ", items) : $"{string.Join(", ", items.Take(max))} and {items.Count - max} more";
}
