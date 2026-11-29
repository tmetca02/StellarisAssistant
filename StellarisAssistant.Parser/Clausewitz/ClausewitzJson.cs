using System.Text.Json.Nodes;

namespace StellarisAssistant.Parser.Clausewitz;

/// <summary>
/// Converts Clausewitz blocks to JSON without losing anything a rule needs: order, repeated keys and
/// operators. A block is an array of entries; each entry is <c>{"k": key, "o": operator, "v": value}</c>,
/// where "k" is left out for a bare value, "o" for "=", and "v" is a string or (for a block) an array.
/// <code>
/// potential = { ethics = { NOT = { value = ethic_gestalt_consciousness } } count > 2 }
/// [{"k":"ethics","v":[{"k":"NOT","v":[{"k":"value","v":"ethic_gestalt_consciousness"}]}]},{"k":"count","o":">","v":"2"}]
/// </code>
/// </summary>
public static class ClausewitzJson
{
  public static JsonArray ToJson(ClausewitzNode block)
  {
    var entries = new JsonArray();
    foreach (var child in block.Children)
    {
      var entry = new JsonObject();
      if (child.Key.Length > 0)
      {
        entry["k"] = child.Key;
      }

      if (child.Operator != "=")
      {
        entry["o"] = child.Operator;
      }

      if (child.IsBlock)
      {
        if (child.Value.Length > 0)
        {
          entry["t"] = child.Value; // a colour block's space: rgb, hsv
        }

        entry["v"] = ToJson(child);
      }
      else
      {
        entry["v"] = child.Value;
      }

      entries.Add(entry);
    }

    return entries;
  }

  /// <summary>Back from <see cref="ToJson"/>: for code that evaluates stored definitions.</summary>
  public static ClausewitzNode FromJson(string key, JsonArray entries)
  {
    var children = new List<ClausewitzNode>(entries.Count);
    foreach (var item in entries)
    {
      if (item is not JsonObject entry)
      {
        continue;
      }

      var childKey = (string?)entry["k"] ?? string.Empty;
      var op = (string?)entry["o"] ?? "=";
      if (entry["v"] is JsonArray nested)
      {
        var block = FromJson(childKey, nested);
        children.Add(new ClausewitzNode(childKey, (string?)entry["t"] ?? string.Empty, isBlock: true, block.Children.ToList(), op));
      }
      else
      {
        children.Add(new ClausewitzNode(childKey, (string?)entry["v"] ?? string.Empty, isBlock: false, op: op));
      }
    }

    return new ClausewitzNode(key, string.Empty, isBlock: true, children);
  }
}
