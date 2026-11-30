using System.Text;
using System.Text.Json;

namespace StellarisAssistant.Services.Wizard;

/// <summary>A choice the wizard offers the AI: its key, name, and what it costs and does, briefly.</summary>
public sealed record WizardOption(string Key, string Name, string Detail);

/// <summary>
/// One Suggest request: the step, the rules for a valid answer, the player's goal, the design so far,
/// and the options the rules engine allows (the only keys an answer may use).
/// </summary>
/// <param name="Instructions">What a suggestion is for this step ("a set of traits within 2 points...").</param>
public sealed record WizardAsk(string Step, string Instructions, string Goal, string DesignSoFar, IReadOnlyList<WizardOption> Options);

/// <summary>A suggestion: the keys to apply (one, or a set in order) and why they fit the goal.</summary>
public sealed record WizardSuggestion(IReadOnlyList<string> Keys, string Why);

/// <summary>
/// The wizard's prompts and how its answers are read. The AI only proposes: answers are JSON, keys it
/// wasn't offered are dropped, and the rules engine checks every suggestion before it can be applied.
/// </summary>
public static class WizardPrompts
{
  public const int MaxSuggestions = 3;

  private const int MaxDetail = 220;

  public static string SystemPrompt { get; } = """
    You help a Stellaris 4.6 player design an empire in the empire creator, one step at a time.
    Suggest choices that serve the player's goal and fit the design so far. Use only the option keys
    you are given: every one of them is valid at this step. Reply with JSON only, no other text:
    {"suggestions": [{"keys": ["key", ...], "why": "one or two sentences, in plain words"}]}
    Give 1 to 3 suggestions, best first, each a complete answer for the step.
    """;

  public static string User(WizardAsk ask)
  {
    var text = new StringBuilder();
    text.AppendLine($"Step: {ask.Step}");
    text.AppendLine($"What to suggest: {ask.Instructions}");
    text.AppendLine();
    text.AppendLine($"The player's goal: {(string.IsNullOrWhiteSpace(ask.Goal) ? "(not given: suggest strong, well-rounded choices)" : ask.Goal.Trim())}");
    text.AppendLine();
    text.AppendLine("The design so far:");
    text.AppendLine(ask.DesignSoFar.Length > 0 ? ask.DesignSoFar : "(nothing picked yet)");
    text.AppendLine();
    text.AppendLine("Options (key | name | cost and effects):");
    foreach (var option in ask.Options)
    {
      var detail = option.Detail.ReplaceLineEndings(" ");
      text.AppendLine($"{option.Key} | {option.Name} | {(detail.Length <= MaxDetail ? detail : detail[..(MaxDetail - 1)] + "…")}");
    }

    return text.ToString();
  }

  /// <summary>
  /// The suggestions in an answer: the first JSON object in it (models sometimes wrap it in a code
  /// fence or a sentence), keys not offered dropped, empty or repeated suggestions dropped.
  /// </summary>
  public static IReadOnlyList<WizardSuggestion> Parse(string answer, IReadOnlyCollection<string> offered)
  {
    var start = answer.IndexOf('{');
    var end = answer.LastIndexOf('}');
    if (start < 0 || end <= start)
    {
      return [];
    }

    var allowed = offered as IReadOnlySet<string> ?? offered.ToHashSet(StringComparer.Ordinal);
    try
    {
      using var json = JsonDocument.Parse(answer[start..(end + 1)]);
      if (!json.RootElement.TryGetProperty("suggestions", out var list) || list.ValueKind != JsonValueKind.Array)
      {
        return [];
      }

      var suggestions = new List<WizardSuggestion>();
      foreach (var item in list.EnumerateArray().Where(i => i.ValueKind == JsonValueKind.Object))
      {
        var keys = item.TryGetProperty("keys", out var k) && k.ValueKind == JsonValueKind.Array
          ? k.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.String).Select(e => e.GetString()!).Where(allowed.Contains).Distinct().ToList()
          : [];
        var why = item.TryGetProperty("why", out var w) && w.ValueKind == JsonValueKind.String ? w.GetString()!.Trim() : string.Empty;
        if (keys.Count > 0 && suggestions.All(s => !s.Keys.SequenceEqual(keys)))
        {
          suggestions.Add(new WizardSuggestion(keys, why));
        }
      }

      return suggestions.Take(MaxSuggestions).ToList();
    }
    catch (JsonException)
    {
      return [];
    }
  }
}
