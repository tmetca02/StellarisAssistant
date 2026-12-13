using System.Text.Json;
using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Model;
using StellarisAssistant.Rules.Intel;

namespace StellarisAssistant.Rules;

/// <summary>
/// Typed, lazily read sections of a stored state document. A section missing from an older document
/// reads as empty. Other countries are only available through the intel filter.
/// </summary>
public sealed class StateView(JsonObject state)
{
  private Empire? _empire;
  private Budget? _budget;
  private OperationalReserves? _reserves;
  private Dictionary<string, Planet>? _planets;
  private List<Fleet>? _fleets;
  private List<KnownNeighbor>? _neighbors;
  private List<War>? _wars;
  private List<SystemClaim>? _claims;
  private DeficitReport? _deficits;
  private Research? _research;
  private bool _deficitsRead;

  public JsonObject Document { get; } = state;

  public string GameDate => (string?)Document["meta"]?["date"] ?? string.Empty;

  public Empire? Empire => _empire ??= Read<Empire>("empire");
  public Budget? Budget => _budget ??= Read<Budget>("budget");

  /// <summary>A nomadic empire's pooled energy and minerals, or null.</summary>
  public OperationalReserves? Reserves => _reserves ??= Read<OperationalReserves>("operational_reserves");
  public IReadOnlyDictionary<string, Planet> Planets => _planets ??= ReadKeyed<Planet>("planets");
  public IReadOnlyList<Fleet> Fleets => _fleets ??= ReadKeyed<Fleet>("fleets").Values.ToList();

  /// <summary>Met countries, filtered to what our intel shows.</summary>
  public IReadOnlyList<KnownNeighbor> Neighbors =>
    _neighbors ??= IntelFilter.Apply(ReadKeyed<Neighbor>("neighbors").Values).ToList();

  public Research? Research => _research ??= Read<Research>("research");

  /// <summary>Willpower Ideological Strength; null without an adopted ideology.</summary>
  public double? IdeologyStrength => (double?)Document["ideology_state"]?["strength"];

  public IReadOnlyList<War> Wars => _wars ??= ReadKeyed<War>("wars").Values.ToList();
  public IReadOnlyList<SystemClaim> Claims => _claims ??= ReadKeyed<SystemClaim>("claims").Values.ToList();

  public DeficitReport? Deficits
  {
    get
    {
      if (!_deficitsRead)
      {
        _deficits = Read<DeficitReport>("deficits");
        _deficitsRead = true;
      }

      return _deficits;
    }
  }

  /// <summary>Our military fleets' power (starbases left out, as on the board).</summary>
  public double FleetPower => Fleets.Where(f => f.IsMilitary).Sum(f => f.MilitaryPower);

  private T? Read<T>(string section) where T : class =>
    Document[section] is JsonNode node ? node.Deserialize<T>(StateJson.Options) : null;

  private Dictionary<string, T> ReadKeyed<T>(string section) =>
    Document[section] is JsonObject node
      ? node.Deserialize<Dictionary<string, T>>(StateJson.Options) ?? new Dictionary<string, T>()
      : new Dictionary<string, T>();
}
