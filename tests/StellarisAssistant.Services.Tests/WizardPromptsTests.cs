using StellarisAssistant.Services.Wizard;

namespace StellarisAssistant.Services.Tests;

public class WizardPromptsTests
{
  private static readonly string[] Offered = ["trait_intelligent", "trait_strong", "trait_repugnant"];

  [Fact]
  public void Reads_suggestions_and_drops_keys_it_was_not_offered()
  {
    var answer = """
      Here you go:
      ```json
      {"suggestions": [
        {"keys": ["trait_intelligent", "trait_repugnant", "trait_made_up"], "why": "Research first; Repugnant pays for it."},
        {"keys": ["trait_made_up"], "why": "Nothing valid in this one."},
        {"keys": ["trait_intelligent", "trait_repugnant"], "why": "A repeat of the first."},
        {"keys": ["trait_strong"], "why": " Strong armies. "}
      ]}
      ```
      """;

    var suggestions = WizardPrompts.Parse(answer, Offered);

    Assert.Equal(2, suggestions.Count);
    Assert.Equal(["trait_intelligent", "trait_repugnant"], suggestions[0].Keys);
    Assert.Equal("Research first; Repugnant pays for it.", suggestions[0].Why);
    Assert.Equal("Strong armies.", suggestions[1].Why);
  }

  [Fact]
  public void An_answer_that_is_not_json_gives_no_suggestions()
  {
    Assert.Empty(WizardPrompts.Parse("I think Intelligent would be great!", Offered));
    Assert.Empty(WizardPrompts.Parse("{ not json", Offered));
    Assert.Empty(WizardPrompts.Parse("""{"ideas": []}""", Offered));
  }

  [Fact]
  public void At_most_three_suggestions_are_kept()
  {
    var answer = """{"suggestions": [{"keys": ["trait_intelligent"]}, {"keys": ["trait_strong"]}, {"keys": ["trait_repugnant"]}, {"keys": ["trait_intelligent", "trait_strong"]}]}""";
    Assert.Equal(3, WizardPrompts.Parse(answer, Offered).Count);
  }

  [Fact]
  public void The_prompt_carries_the_goal_the_design_and_every_option()
  {
    var prompt = WizardPrompts.User(new WizardAsk(
      "Traits", "A set within 2 points.", "Tall research empire", "Ethics: Fanatic Materialist",
      [new WizardOption("trait_intelligent", "Intelligent", "cost 2; Job Efficiency for Researcher jobs: +10%"), new WizardOption("trait_strong", "Strong", new string('x', 400))]));

    Assert.Contains("The player's goal: Tall research empire", prompt);
    Assert.Contains("Ethics: Fanatic Materialist", prompt);
    Assert.Contains("trait_intelligent | Intelligent | cost 2; Job Efficiency for Researcher jobs: +10%", prompt);
    Assert.Contains("…", prompt); // long details are cut short
    Assert.Contains("(not given", WizardPrompts.User(new WizardAsk("Ethics", "x", " ", "", [])));
  }
}
