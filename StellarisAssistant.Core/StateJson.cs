using System.Text.Json;
using System.Text.Json.Serialization;

namespace StellarisAssistant.Core;

/// <summary>
/// How the state document is serialized: written by the snapshot extractor, read by the board and
/// anything else that reads a stored state back into the parser's records.
/// </summary>
public static class StateJson
{
  public static JsonSerializerOptions Options { get; } = new()
  {
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    // Null means "remove" in a merge patch, so the state never holds null members.
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    // A NaN or infinity (a division by zero in a derived figure) can't be stored in jsonb as a number.
    NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
  };
}
