using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace StellarisAssistant.Core;

/// <summary>How the reference file is written and read: snake_case, kinds by name ("species_trait").</summary>
public static class ReferenceJson
{
  public static JsonSerializerOptions Options { get; } = new()
  {
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) },
    // Operators (>=) and game text (quotes, apostrophes) as written: the file is data, never HTML.
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
  };
}

/// <summary>
/// One game definition (a trait, civic, origin, ethic, authority or technology) for one game version.
/// Written by the Seeder to the reference file, imported into <c>ref_items</c>.
/// </summary>
/// <param name="Details">Its simple fields: scalars and plain lists (cost, opposites, area, tier...).</param>
/// <param name="Definition">
/// The full definition, expanded (inline scripts and variables), as ClausewitzJson entries: what the
/// rules engine evaluates. Null where no rule needs it (technologies).
/// </param>
public sealed record ReferenceItem(
  RefKind Kind,
  string Key,
  string Name,
  string Description,
  JsonObject Details,
  JsonArray? Definition);

/// <summary>A search hit: a reference item without its definition.</summary>
public sealed record ReferenceSearchResult(long Id, RefKind Kind, string Key, string Name, string Description, JsonObject Details, double Rank);
