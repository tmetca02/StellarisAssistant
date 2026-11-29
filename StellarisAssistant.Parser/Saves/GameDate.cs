using System.Globalization;

namespace StellarisAssistant.Parser.Saves;

/// <summary>An in-game date as the save writes it: <c>2261.03.01</c>. Months always have 30 days.</summary>
public readonly record struct GameDate(int Year, int Month, int Day) : IComparable<GameDate>
{
  public static bool TryParse(string? text, out GameDate date)
  {
    date = default;
    var parts = text?.Trim().Trim('"').Split('.');
    if (parts is not { Length: 3 }
        || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var year)
        || !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var month)
        || !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var day))
    {
      return false;
    }

    date = new GameDate(year, month, day);
    return true;
  }

  public GameDate AddYears(int years) => this with { Year = Year + years };

  /// <summary>Months later (or earlier, if negative); the day stays (every month has 30 days).</summary>
  public GameDate AddMonths(int months)
  {
    var index = Year * 12 + (Month - 1) + months;
    return this with { Year = index / 12, Month = index % 12 + 1 };
  }

  /// <summary>Whole years from this date to <paramref name="later"/> (0 if it isn't later).</summary>
  public int YearsUntil(GameDate later)
  {
    var years = later.Year - Year;
    if (later.Month < Month || (later.Month == Month && later.Day < Day))
    {
      years--;
    }

    return Math.Max(0, years);
  }

  public int CompareTo(GameDate other) =>
    (Year, Month, Day).CompareTo((other.Year, other.Month, other.Day));

  public static bool operator <(GameDate a, GameDate b) => a.CompareTo(b) < 0;
  public static bool operator >(GameDate a, GameDate b) => a.CompareTo(b) > 0;
  public static bool operator <=(GameDate a, GameDate b) => a.CompareTo(b) <= 0;
  public static bool operator >=(GameDate a, GameDate b) => a.CompareTo(b) >= 0;

  public override string ToString() => $"{Year:D4}.{Month:D2}.{Day:D2}";
}
