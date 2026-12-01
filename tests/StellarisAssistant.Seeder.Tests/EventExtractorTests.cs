using StellarisAssistant.Core;
using StellarisAssistant.Parser.GameData;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Seeder.Tests;

public sealed class EventExtractorTests : IDisposable
{
  private readonly string _root = Path.Combine(Path.GetTempPath(), "sa-events-" + Guid.NewGuid().ToString("N"));

  public EventExtractorTests()
  {
    Write("common/event_chains/00_chains.txt", "relic_chain = { counter = { relic_shards = { max = 3 } } situation_log_category = precursors }\n");
    Write("common/special_projects/00_projects.txt", """
      special_project = {
        key = "DIG_PROJECT"
        days_to_research = 180
        tech_department = society_technology
        requirements = { shipclass_science_ship = 1 leader = scientist }
        on_success = { ship_event = { id = relic.3 } }
      }
      """);
    Write("common/archaeological_site_types/00_sites.txt", """
      old_vault = { desc = old_vault_desc stage = { difficulty = 1 event = vault.1 } stage = { difficulty = 2 event = vault.2 } }
      """);
    Write("common/astral_rifts/00_rifts.txt", "mirror = { name = astral_rift_mirror event = rift.1 }\n");
    Write("events/relic_events.txt", """
      namespace = relic
      ship_event = {
        id = relic.1
        title = relic.1.name
        desc = relic.1.desc
        event_chain = relic_chain
        option = { name = relic.1.a from = { enable_special_project = { name = "DIG_PROJECT" location = this } } }
        option = { name = relic.1.b custom_tooltip = relic_leave_tt }
      }
      ship_event = {
        id = relic.3
        title = relic.3.name
        desc = { text = relic.3.desc trigger = { always = yes } }
        option = {
          name = relic.3.a
          owner = { add_event_chain_counter = { event_chain = "relic_chain" counter = "relic_shards" amount = 1 } }
          hidden_effect = { country_event = { id = relic.4 } }
        }
      }
      country_event = { id = relic.4 is_triggered_only = yes immediate = { country_event = { id = relic.5 } } }
      country_event = { id = relic.5 title = relic.5.name desc = relic.5.desc option = { name = OK } }
      ship_event = { id = vault.1 title = vault.1.name desc = vault.1.desc option = { name = OK } }
      ship_event = { id = vault.2 title = vault.2.name desc = vault.2.desc option = { name = OK } }
      ship_event = { id = rift.1 title = rift.1.name desc = rift.1.desc option = { name = rift.1.a hidden_effect = { ship_event = { id = rift.2 } } } }
      ship_event = { id = rift.2 title = rift.2.name desc = rift.2.desc option = { name = OK } }
      ship_event = { id = unrelated.1 title = unrelated.1.name desc = unrelated.1.desc }
      """);
  }

  private List<ReferenceItem> Extract()
  {
    var text = LocalisationTable.FromYaml("""
      l_english:
       relic_chain_title:0 "Precursors - The Relic Makers"
       relic_chain_desc:0 "Ancient shards lie scattered."
       relic_shards:0 "Shards Recovered"
       DIG_PROJECT:0 "Dig at the Crater"
       DIG_PROJECT_DESC:0 "Excavate the crater."
       relic.1.name:0 "Strange Shard"
       relic.1.desc:0 "A shard hums on [From.GetName]."
       relic.1.a:0 "Dig deeper."
       relic.1.b:0 "Leave it."
       relic_leave_tt:0 "Nothing more will come of this."
       relic.3.name:0 "Dig Complete"
       relic.3.desc:0 "The dig found another shard."
       relic.3.a:0 "Excellent."
       relic.5.name:0 "The Makers Return"
       relic.5.desc:0 "They were never gone."
       OK:0 "OK"
       old_vault:0 "Sealed Vault"
       old_vault_desc:0 "A vault, sealed for ages."
       vault.1.name:0 "The Outer Door"
       vault.1.desc:0 "It opens."
       vault.2.name:0 "The Inner Door"
       vault.2.desc:0 "It opens too."
       astral_rift_mirror:0 "The Mirror"
       astral_rift_mirror_desc:0 "A rift of reflections."
       rift.1.name:0 "Reflections"
       rift.1.desc:0 "We see ourselves."
       rift.1.a:0 "Step through."
       rift.2.name:0 "Beyond the Glass"
       rift.2.desc:0 "Nothing is the same."
       unrelated.1.name:0 "Space Whale"
       unrelated.1.desc:0 "Big."
      """);
    return new EventExtractor(_root, new DefinitionReader(_root), text).Extract().ToList();
  }

  private static List<string> Effects(ReferenceItem item) => item.Details["effects"]?.AsArray().Select(e => (string)e!).ToList() ?? [];

  private static List<string> Events(ReferenceItem item) => item.Details["events"]?.AsArray().Select(e => (string)e!).ToList() ?? [];

  [Fact]
  public void A_chain_carries_its_goal_and_its_events_in_order_through_projects_and_hidden_events()
  {
    var chain = Extract().Single(i => i.Kind == RefKind.EventChain);

    Assert.Equal("Precursors - The Relic Makers", chain.Name);
    Assert.Equal("Ancient shards lie scattered.", chain.Description);
    Assert.Contains("Goal: Shards Recovered (counter relic_shards) up to 3", Effects(chain));

    // relic.1 → the project → relic.3 → relic.4 (no title, left out) → relic.5.
    Assert.Equal(["relic.1", "relic.3", "relic.5"], Events(chain));
  }

  [Fact]
  public void An_event_keeps_its_story_text_and_choices()
  {
    var items = Extract();
    var first = items.Single(i => i.Key == "relic.1");

    Assert.Equal(RefKind.Event, first.Kind);
    Assert.Equal("Strange Shard", first.Name);
    Assert.StartsWith("Part of the event chain \"Precursors - The Relic Makers\". A shard hums on", first.Description);
    Assert.Contains("Choice \"Dig deeper.\": starts the special project \"Dig at the Crater\"", Effects(first));
    Assert.Contains("Choice \"Leave it.\": Nothing more will come of this.", Effects(first));

    var done = items.Single(i => i.Key == "relic.3");
    Assert.Equal("The dig found another shard.", done.Description.Split(". ", 2)[1]);
    Assert.Contains(Effects(done), e => e.Contains("adds 1 to relic_shards (Precursors - The Relic Makers)") && e.Contains("leads to \"The Makers Return\""));
  }

  [Fact]
  public void Projects_sites_and_rifts_are_stories_too()
  {
    var items = Extract();

    var project = items.Single(i => i.Kind == RefKind.SpecialProject);
    Assert.Equal("Dig at the Crater", project.Name);
    Assert.Contains("Takes 180 days; needs a science ship, a scientist", Effects(project));
    Assert.Contains("When done: Dig Complete", Effects(project));

    var site = items.Single(i => i.Kind == RefKind.ArchaeologySite);
    Assert.Equal(("Sealed Vault", "A vault, sealed for ages."), (site.Name, site.Description));
    Assert.Equal(["vault.1", "vault.2"], Events(site));

    var rift = items.Single(i => i.Kind == RefKind.AstralRift);
    Assert.Equal("The Mirror", rift.Name);
    Assert.Equal(["rift.1", "rift.2"], Events(rift));
    Assert.Contains("Choice \"Step through.\": leads to \"Beyond the Glass\"", Effects(items.Single(i => i.Key == "rift.1")));
  }

  [Fact]
  public void Events_in_no_story_are_left_out() => Assert.DoesNotContain(Extract(), i => i.Key == "unrelated.1");

  private void Write(string relative, string text)
  {
    var path = Path.Combine(_root, relative);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, text);
  }

  public void Dispose() => Directory.Delete(_root, recursive: true);
}
