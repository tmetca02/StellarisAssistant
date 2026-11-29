using System.Globalization;

namespace StellarisAssistant.Parser.Clausewitz;

/// <summary>
/// One entry in a Clausewitz (Paradox script) block.
/// <code>
/// key=value     Key="key", Value="value"
/// key={ ... }   Key="key", IsBlock, Children
/// bare value    Key="",    Value="value"
/// { ... }       Key="",    IsBlock
/// key=rgb{...}  Key="key", Value="rgb", IsBlock (colour blocks keep their colour space)
/// key > 3       Key="key", Value="3", Operator=">" (game files compare with &lt; &gt; &lt;= &gt;= != ?=)
/// </code>
/// Lookups never throw for missing data: they return null, an empty string, 0 or an empty list,
/// because saves leave out anything at its default.
/// </summary>
public sealed class ClausewitzNode
{
  /// <summary>The "no id" value the game writes for an empty reference (uint.MaxValue).</summary>
  public const string NoneId = "4294967295";

  // Blocks with many children (country, planets, ships...) get a key index on first lookup.
  private const int IndexThreshold = 64;

  private Dictionary<string, ClausewitzNode>? _index;

  public ClausewitzNode(string key, string value, bool isBlock, List<ClausewitzNode>? children = null, string op = "=")
  {
    Key = key;
    Value = value;
    IsBlock = isBlock;
    Children = children ?? [];
    Operator = op;
  }

  public string Key { get; internal set; }

  /// <summary>The operator between key and value: "=" in saves; game files also compare (&lt; &gt; &lt;= &gt;= != ?=).</summary>
  public string Operator { get; }
  public string Value { get; }
  public bool IsBlock { get; }
  public IReadOnlyList<ClausewitzNode> Children { get; }

  /// <summary>The first child with this key, or null.</summary>
  public ClausewitzNode? Get(string key)
  {
    if (_index is not null)
    {
      return _index.GetValueOrDefault(key);
    }

    if (Children.Count > IndexThreshold)
    {
      var index = new Dictionary<string, ClausewitzNode>(Children.Count, StringComparer.Ordinal);
      foreach (var child in Children)
      {
        if (child.Key.Length > 0)
        {
          index.TryAdd(child.Key, child);
        }
      }

      _index = index;
      return index.GetValueOrDefault(key);
    }

    foreach (var child in Children)
    {
      if (child.Key == key)
      {
        return child;
      }
    }

    return null;
  }

  /// <summary>Follows a chain of keys: <c>Path("budget", "current_month", "income")</c>.</summary>
  public ClausewitzNode? Path(params ReadOnlySpan<string> keys)
  {
    ClausewitzNode? current = this;
    foreach (var key in keys)
    {
      current = current.Get(key);
      if (current is null)
      {
        return null;
      }
    }

    return current;
  }

  /// <summary>Every child with this key (repeated keys are common: <c>traits="a" traits="b"</c>).</summary>
  public IReadOnlyList<ClausewitzNode> All(string key) =>
    Children.Where(c => c.Key == key).ToList();

  public bool Has(string key) => Get(key) is not null;

  /// <summary>The scalar value of a child, or "" if it's missing or a block.</summary>
  public string Str(string key) => Get(key) is { IsBlock: false } child ? child.Value : string.Empty;

  /// <summary>A child's value as a number, or 0.</summary>
  public double Float(string key) =>
    double.TryParse(Str(key), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : 0;

  /// <summary>A child's value as an integer, or 0.</summary>
  public long Int(string key) =>
    long.TryParse(Str(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : 0;

  /// <summary>Bare (keyless) scalar values of this block: <c>{ 1 2 3 }</c>.</summary>
  public IReadOnlyList<string> Values() =>
    Children.Where(c => c.Key.Length == 0 && !c.IsBlock).Select(c => c.Value).ToList();

  /// <summary>Scalar values of a repeated key: <c>traits="a" traits="b"</c>.</summary>
  public IReadOnlyList<string> Strs(string key) =>
    Children.Where(c => c.Key == key && !c.IsBlock).Select(c => c.Value).ToList();

  /// <summary>Anonymous child blocks: <c>{ ... } { ... }</c>.</summary>
  public IReadOnlyList<ClausewitzNode> Blocks() =>
    Children.Where(c => c.Key.Length == 0 && c.IsBlock).ToList();

  /// <summary>Numeric key/value pairs of this block. Repeated keys are added together.</summary>
  public IReadOnlyDictionary<string, double> NumericValues()
  {
    var values = new Dictionary<string, double>(StringComparer.Ordinal);
    foreach (var child in Children)
    {
      if (child.Key.Length > 0 && !child.IsBlock &&
          double.TryParse(child.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
      {
        values[child.Key] = values.GetValueOrDefault(child.Key) + number;
      }
    }

    return values;
  }

  public override string ToString() =>
    IsBlock ? $"{Key}{Operator}{(Value.Length > 0 ? Value : string.Empty)}{{ {Children.Count} }}" : $"{Key}{Operator}{Value}";
}
