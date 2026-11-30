using System.Data.Common;

namespace StellarisAssistant.Database.Extensions;

/// <summary>
/// Reads result columns by name rather than by position, so a routine's columns can be reordered (or
/// one added) without silently shifting every read, and the code says which column it reads.
/// A name the result doesn't have fails with the column's name, not an index.
/// </summary>
public static class DbDataReaderExtensions
{
  /// <summary>A non-null column's value, as <typeparamref name="T"/> (long for bigint, int for integer, string for text and jsonb...).</summary>
  public static T Get<T>(this DbDataReader reader, string column) => reader.GetFieldValue<T>(Ordinal(reader, column));

  /// <summary>A column that may be null, for reference types (text, jsonb, arrays).</summary>
  public static T? GetOrNull<T>(this DbDataReader reader, string column) where T : class
  {
    var ordinal = Ordinal(reader, column);
    return reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<T>(ordinal);
  }

  /// <summary>A column that may be null, for value types (numbers, dates, enums).</summary>
  public static T? GetNullable<T>(this DbDataReader reader, string column) where T : struct
  {
    var ordinal = Ordinal(reader, column);
    return reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<T>(ordinal);
  }

  public static bool IsNull(this DbDataReader reader, string column) => reader.IsDBNull(Ordinal(reader, column));

  private static int Ordinal(DbDataReader reader, string column)
  {
    try
    {
      return reader.GetOrdinal(column);
    }
    catch (IndexOutOfRangeException ex)
    {
      throw new InvalidOperationException($"The result has no column named '{column}'.", ex);
    }
  }
}
