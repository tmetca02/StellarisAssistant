using System.Text.Json.Nodes;

namespace StellarisAssistant.Services.State;

/// <summary>
/// JSON Merge Patch (RFC 7386). The C# twin of the SQL function <c>fn_jsonb_merge_patch</c>: this side
/// builds the deltas, PostgreSQL applies them. Objects merge member by member, a null member removes
/// it, and anything else (arrays included) is replaced whole.
/// </summary>
/// <remarks>
/// Null means "remove", so a document diffed this way must not hold null members itself; the state
/// serializer leaves nulls out.
/// </remarks>
public static class JsonMergePatch
{
  /// <summary>The patch that turns <paramref name="source"/> into <paramref name="target"/>. Neither is changed.</summary>
  public static JsonNode? Diff(JsonNode? source, JsonNode? target)
  {
    if (source is not JsonObject from || target is not JsonObject to)
    {
      return target?.DeepClone();
    }

    var patch = new JsonObject();
    foreach (var (key, _) in from)
    {
      if (!to.ContainsKey(key))
      {
        patch[key] = null;
      }
    }

    foreach (var (key, value) in to)
    {
      if (!from.TryGetPropertyValue(key, out var old))
      {
        patch[key] = value?.DeepClone();
      }
      else if (old is JsonObject && value is JsonObject)
      {
        if (Diff(old, value) is JsonObject { Count: > 0 } nested)
        {
          patch[key] = nested;
        }
      }
      else if (!JsonNode.DeepEquals(old, value))
      {
        patch[key] = value?.DeepClone();
      }
    }

    return patch;
  }

  /// <summary>Applies <paramref name="patch"/> to a copy of <paramref name="target"/>.</summary>
  public static JsonNode? Apply(JsonNode? target, JsonNode? patch)
  {
    if (patch is not JsonObject)
    {
      return patch?.DeepClone();
    }

    var result = target is JsonObject ? target.DeepClone() : new JsonObject();
    MergeInto((JsonObject)result, (JsonObject)patch);
    return result;
  }

  private static void MergeInto(JsonObject target, JsonObject patch)
  {
    foreach (var (key, value) in patch)
    {
      if (value is null)
      {
        target.Remove(key);
      }
      else if (value is JsonObject nested)
      {
        if (target[key] is not JsonObject existing)
        {
          existing = new JsonObject();
          target[key] = existing;
        }

        MergeInto(existing, nested);
      }
      else
      {
        target[key] = value.DeepClone();
      }
    }
  }
}
