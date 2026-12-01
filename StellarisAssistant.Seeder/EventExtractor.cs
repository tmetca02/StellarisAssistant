using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using StellarisAssistant.Core;
using StellarisAssistant.Parser.Clausewitz;
using StellarisAssistant.Parser.GameData;
using StellarisAssistant.Parser.Localisation;

namespace StellarisAssistant.Seeder;

/// <summary>
/// The game's stories, for the AI to advise on: event chains (Precursors, the Horizon Signal...), special
/// projects, archaeology sites and astral rifts, and the events that tell them. Each story's events are found
/// by following the game's own links from where the story starts (a chain's tagged events, a project's
/// outcome, a dig site's stages, a rift's entry event), so every event knows which story it belongs to. An
/// event keeps its title, its text and its choices, with what each choice leads to.
/// </summary>
internal sealed partial class EventExtractor(string gameRoot, DefinitionReader definitions, LocalisationTable localisation)
{
  /// <summary>How far to follow follow-up events from a story's start; deeper chains are rare and generic.</summary>
  private const int MaxDepth = 30;

  /// <summary>Events per story at most, so a link into a generic event pool can't swallow it.</summary>
  private const int MaxEventsPerStory = 80;

  private sealed record RawEvent(string Id, string Type, ClausewitzNode Node, string File);

  private sealed record Story(RefKind Kind, string Key, string Name, List<string> Roots, ReferenceItem Item);

  private Dictionary<string, RawEvent>? _events;

  /// <summary>Special project key → its outcome events, so the walk goes from an event through the project it starts.</summary>
  private Dictionary<string, List<string>> _projectRoots = new(StringComparer.Ordinal);

  /// <summary>Each event's links, worked out once (the walk and the chain index both need them).</summary>
  private readonly Dictionary<string, Links> _links = new(StringComparer.Ordinal);

  /// <summary>Chain key → the events that carry it or touch it.</summary>
  private Dictionary<string, List<string>>? _chainEvents;

  private Links LinksOf(RawEvent raw)
  {
    if (!_links.TryGetValue(raw.Id, out var links))
    {
      _links[raw.Id] = links = References(raw.Node);
    }

    return links;
  }

  public IEnumerable<ReferenceItem> Extract()
  {
    _events = ReadEvents();
    _chainEvents = new Dictionary<string, List<string>>(StringComparer.Ordinal);
    foreach (var raw in _events.Values)
    {
      var chains = LinksOf(raw).Chains.Concat(LinksOf(raw).Counters.Select(c => c.Chain)).ToList();
      if (raw.Node.Str("event_chain").Trim('"') is { Length: > 0 } tagged)
      {
        chains.Insert(0, tagged);
      }

      foreach (var chain in chains.Distinct())
      {
        if (!_chainEvents.TryGetValue(chain, out var list))
        {
          _chainEvents[chain] = list = [];
        }

        list.Add(raw.Id);
      }
    }
    var projects = ReadSpecialProjects();
    _projectRoots = projects.ToDictionary(p => p.Key, p => p.Value.Roots, StringComparer.Ordinal);
    var stories = new List<Story>();
    stories.AddRange(Chains());
    stories.AddRange(projects.Values);
    stories.AddRange(ArchaeologySites());
    stories.AddRange(AstralRifts());

    // An event belongs to the chain it's tagged with (or touches) first; the rest to the first story whose
    // walk reaches it. So a chain keeps its own events even when another story's follow-ups lead into them.
    var owner = new Dictionary<string, Story>(StringComparer.Ordinal);
    foreach (var story in stories.Where(s => s.Kind == RefKind.EventChain))
    {
      foreach (var id in story.Roots.Where(_events.ContainsKey))
      {
        owner.TryAdd(id, story);
      }
    }

    foreach (var story in stories)
    {
      var reached = Walk(story.Roots)
        .Where(id => !owner.TryGetValue(id, out var claimed) || claimed == story)
        .Take(MaxEventsPerStory)
        .ToList();
      foreach (var id in reached)
      {
        owner[id] = story;
      }

      var told = reached.Where(id => HasTitle(_events[id])).ToList();
      story.Item.Details["events"] = new JsonArray(told.Select(id => JsonValue.Create(id)).ToArray<JsonNode?>());
      var steps = told.Take(12).Select(id => $"Event: {Title(_events[id])}");
      AppendEffects(story.Item, steps);
    }

    // Every story, even one whose events another story told first (a chain's projects).
    foreach (var story in stories)
    {
      yield return story.Item;
    }

    foreach (var (id, story) in owner.OrderBy(o => o.Key, StringComparer.Ordinal))
    {
      if (HasTitle(_events[id]))
      {
        yield return EventItem(_events[id], story, projects);
      }
    }
  }

  // ---------------------------------------------------------------- Stories

  private IEnumerable<Story> Chains()
  {
    foreach (var definition in definitions.Read("event_chains"))
    {
      if (definition.Key.StartsWith("test_", StringComparison.Ordinal) || definition.File.Contains("tutorial", StringComparison.Ordinal))
      {
        continue;
      }

      var name = localisation.First(definition.Key + "_title", definition.Key);
      var details = new JsonObject { ["file"] = definition.File, ["category"] = definition.Node.Str("situation_log_category") };
      var effects = new List<string>();
      foreach (var counter in definition.Node.Get("counter")?.Children.Where(c => c.IsBlock) ?? [])
      {
        var max = counter.Str("max");
        effects.Add(max.Length > 0 ? $"Goal: {localisation.First(counter.Key, counter.Key)} (counter {counter.Key}) up to {max}" : $"Counter: {counter.Key}");
      }

      var item = new ReferenceItem(RefKind.EventChain, definition.Key, name, localisation.TranslateText(definition.Key + "_desc"), details, null);
      SetEffects(item, effects);

      // The chain's events are the ones the game tags with it; follow-ups are found from them.
      var roots = _chainEvents!.GetValueOrDefault(definition.Key) ?? [];
      yield return new Story(RefKind.EventChain, definition.Key, name, roots, item);
    }
  }

  private Dictionary<string, Story> ReadSpecialProjects()
  {
    var projects = new Dictionary<string, Story>(StringComparer.Ordinal);
    foreach (var (node, file) in TopLevel("common/special_projects").Where(n => n.Node.Key == "special_project"))
    {
      var key = node.Str("key").Trim('"');
      if (key.Length == 0 || projects.ContainsKey(key))
      {
        continue;
      }

      var name = localisation.First(key, key + "_NAME");
      var effects = new List<string>();
      var days = node.Str("days_to_research");
      var cost = node.Float("cost");
      var needs = Requirements(node.Get("requirements"));
      effects.Add(string.Join("; ", new[]
      {
        days.Length > 0 ? $"Takes {days} days" : string.Empty,
        cost > 0 ? $"costs {cost:0} {DepartmentWord(node.Str("tech_department"))}research" : string.Empty,
        needs,
      }.Where(s => s.Length > 0)));

      var roots = new List<string>();
      foreach (var outcome in new[] { "on_success", "on_fail", "on_start" })
      {
        var ids = References(node.Get(outcome)).Events;
        roots.AddRange(ids);
        var titled = Visible(ids).Select(Title).Distinct().ToList();
        if (titled.Count > 0)
        {
          effects.Add($"{Words(outcome)}: {string.Join(" or ", titled)}");
        }
      }

      var details = new JsonObject
      {
        ["file"] = file,
        ["days"] = days,
        ["department"] = node.Str("tech_department"),
        ["location"] = node.Str("event_scope"),
      };
      var item = new ReferenceItem(RefKind.SpecialProject, key, name, localisation.TranslateText(key + "_DESC"), details, null);
      SetEffects(item, effects.Where(e => e.Length > 0));
      projects[key] = new Story(RefKind.SpecialProject, key, name, roots, item);
    }

    return projects;
  }

  private IEnumerable<Story> ArchaeologySites()
  {
    foreach (var definition in definitions.Read("archaeological_site_types"))
    {
      var stages = definition.Node.All("stage").Where(s => s.IsBlock).ToList();
      if (stages.Count == 0)
      {
        continue;
      }

      var name = localisation.First(definition.Key, definition.Key + "_name");
      var roots = stages.SelectMany(s => References(s).Events).ToList();
      var effects = new List<string>
      {
        $"{stages.Count} chapters; difficulty {string.Join(", ", stages.Select(s => s.Str("difficulty")).Where(d => d.Length > 0))}",
      };
      var details = new JsonObject { ["file"] = definition.File, ["chapters"] = stages.Count, ["category"] = definition.Node.Str("situation_log_category") };
      var item = new ReferenceItem(RefKind.ArchaeologySite, definition.Key, name, localisation.TranslateText(definition.Node.Str("desc")), details, null);
      SetEffects(item, effects);
      yield return new Story(RefKind.ArchaeologySite, definition.Key, name, roots, item);
    }
  }

  private IEnumerable<Story> AstralRifts()
  {
    foreach (var definition in definitions.Read("astral_rifts"))
    {
      var nameKey = definition.Node.Str("name");
      var name = localisation.First(nameKey.Length > 0 ? nameKey : definition.Key);
      var roots = References(definition.Node).Events.ToList();
      var details = new JsonObject { ["file"] = definition.File };
      var item = new ReferenceItem(RefKind.AstralRift, definition.Key, name, localisation.TranslateText(nameKey + "_desc"), details, null);
      yield return new Story(RefKind.AstralRift, definition.Key, name, roots, item);
    }
  }

  // ---------------------------------------------------------------- Events

  private ReferenceItem EventItem(RawEvent raw, Story story, Dictionary<string, Story> projects)
  {
    var text = Desc(raw.Node);
    var effects = new List<string>();
    foreach (var option in raw.Node.All("option").Where(o => o.IsBlock))
    {
      var choice = OptionName(option);
      var outcome = Outcome(option, projects);
      effects.Add(outcome.Length > 0 ? $"Choice \"{choice}\": {outcome}" : $"Choice \"{choice}\"");
    }

    // What happens whatever is chosen.
    var always = Outcome(raw.Node.Get("immediate"), projects, includeHidden: false);
    if (always.Length > 0)
    {
      effects.Insert(0, $"On arrival: {always}");
    }

    var storyWord = StoryWord(story.Kind);
    var details = new JsonObject
    {
      ["file"] = raw.File,
      ["type"] = raw.Type,
      ["story_kind"] = story.Kind.ToString(),
      ["story_key"] = story.Key,
      ["story"] = story.Name,
    };
    var description = $"Part of {storyWord} \"{story.Name}\". {text}".Trim();
    var item = new ReferenceItem(RefKind.Event, raw.Id, Title(raw), description, details, null);
    SetEffects(item, effects);
    return item;
  }

  /// <summary>What an option (or an immediate block) does, in short: follow-up events, projects, counters, tooltips.</summary>
  private string Outcome(ClausewitzNode? block, Dictionary<string, Story> projects, bool includeHidden = true)
  {
    if (block is null)
    {
      return string.Empty;
    }

    var refs = References(block);
    var parts = new List<string>();
    parts.AddRange(Tooltips(block).Select(localisation.TranslateText).Where(t => t.Length > 0).Select(t => t.Replace('\n', ' ')));
    parts.AddRange(refs.Projects.Select(p => $"starts the special project \"{(projects.TryGetValue(p, out var s) ? s.Name : localisation.First(p))}\""));
    parts.AddRange(refs.Counters.Select(c => $"adds {c.Amount} to {c.Counter} ({ChainName(c.Chain)})"));
    parts.AddRange(refs.Chains.Where(c => !refs.Counters.Any(x => x.Chain == c)).Select(c => $"advances the chain \"{ChainName(c)}\""));
    parts.AddRange(refs.Technologies.Select(t => $"gives the technology {localisation.First(t)}"));
    parts.AddRange(refs.Modifiers.Select(m => $"adds the modifier {localisation.First(m)}"));
    if (includeHidden)
    {
      var next = Visible(refs.Events).Select(Title).Distinct().ToList();
      if (next.Count > 0)
      {
        parts.Add($"leads to {string.Join(" or ", next.Select(n => $"\"{n}\""))}");
      }
    }

    var text = string.Join("; ", parts.Distinct());
    return text.Length <= 600 ? text : text[..597] + "...";
  }

  /// <summary>The titled events these lead to, looking through hidden (untitled) events that only pass the story on.</summary>
  private List<RawEvent> Visible(IEnumerable<string> ids, int depth = 0)
  {
    var found = new List<RawEvent>();
    foreach (var raw in ids.Where(_events!.ContainsKey).Select(id => _events[id]))
    {
      if (HasTitle(raw))
      {
        found.Add(raw);
      }
      else if (depth < 3)
      {
        found.AddRange(Visible(LinksOf(raw).Events, depth + 1));
      }
    }

    return found;
  }

  private string ChainName(string key) => localisation.First(key + "_title", key);

  private IEnumerable<string> Tooltips(ClausewitzNode block)
  {
    foreach (var child in block.Children)
    {
      if (child.Key is "custom_tooltip" && !child.IsBlock)
      {
        yield return child.Value.Trim('"');
      }
      else if (child.IsBlock && child.Key is not ("hidden_effect" or "trigger" or "limit" or "allow" or "potential"))
      {
        foreach (var inner in Tooltips(child))
        {
          yield return inner;
        }
      }
    }
  }

  // ---------------------------------------------------------------- Links

  private sealed record Links(
    List<string> Events,
    List<string> Projects,
    List<string> Chains,
    List<(string Chain, string Counter, string Amount)> Counters,
    List<string> Technologies,
    List<string> Modifiers);

  /// <summary>Everything a block points to: events it fires, projects it starts, chains it touches.</summary>
  private static Links References(ClausewitzNode? block)
  {
    var links = new Links([], [], [], [], [], []);
    if (block is not null)
    {
      Collect(block, links);
    }

    return links;
  }

  private static void Collect(ClausewitzNode node, Links links)
  {
    foreach (var child in node.Children)
    {
      if (child.IsBlock)
      {
        switch (child.Key)
        {
          case var k when k == "event" || k.EndsWith("_event", StringComparison.Ordinal):
            if (child.Str("id") is { Length: > 0 } id)
            {
              Add(links.Events, id);
            }

            break;
          case "enable_special_project":
            Add(links.Projects, child.Str("name").Trim('"'));
            break;
          case "begin_event_chain":
            Add(links.Chains, child.Str("event_chain").Trim('"'));
            break;
          case "add_event_chain_counter":
            links.Counters.Add((child.Str("event_chain").Trim('"'), child.Str("counter").Trim('"'), child.Str("amount")));
            break;
          case "give_technology" or "add_research_option":
            Add(links.Technologies, child.Str("tech").Trim('"'));
            break;
          case "add_modifier":
            Add(links.Modifiers, child.Str("modifier").Trim('"'));
            break;
        }

        // Triggers say when, not what happens.
        if (child.Key is "trigger" or "limit" or "potential" or "allow" or "is_triggered_only")
        {
          continue;
        }

        // A chain named inside another effect: a point of interest or special project that belongs to it.
        if (child.Key != "add_event_chain_counter" && child.Str("event_chain").Trim('"') is { Length: > 0 } chain)
        {
          Add(links.Chains, chain);
        }

        Collect(child, links);
      }
      else if (child.Key == "event" && EventId().IsMatch(child.Value))
      {
        Add(links.Events, child.Value.Trim('"'));
      }
      else if (child.Key == "end_event_chain")
      {
        Add(links.Chains, child.Value.Trim('"'));
      }
    }
  }

  private static void Add(List<string> list, string value)
  {
    if (value.Length > 0 && !list.Contains(value))
    {
      list.Add(value);
    }
  }

  /// <summary>Events reachable from the roots, nearest first, through the events they fire.</summary>
  private IEnumerable<string> Walk(IEnumerable<string> roots)
  {
    var seen = new HashSet<string>(StringComparer.Ordinal);
    var queue = new Queue<(string Id, int Depth)>(roots.Where(_events!.ContainsKey).Distinct().Select(id => (id, 0)));
    while (queue.Count > 0)
    {
      var (id, depth) = queue.Dequeue();
      if (!seen.Add(id))
      {
        continue;
      }

      yield return id;
      if (depth >= MaxDepth)
      {
        continue;
      }

      var links = LinksOf(_events[id]);
      var next = links.Events.Concat(links.Projects.SelectMany(p => _projectRoots.GetValueOrDefault(p) ?? []));
      foreach (var following in next.Where(_events.ContainsKey))
      {
        queue.Enqueue((following, depth + 1));
      }
    }
  }

  // ---------------------------------------------------------------- Reading

  /// <summary>Every event in events/: top-level blocks like country_event = { id = ... }.</summary>
  private Dictionary<string, RawEvent> ReadEvents()
  {
    var events = new Dictionary<string, RawEvent>(StringComparer.Ordinal);
    foreach (var (node, file) in TopLevel("events"))
    {
      if ((node.Key == "event" || node.Key.EndsWith("_event", StringComparison.Ordinal)) && node.Str("id") is { Length: > 0 } id)
      {
        events.TryAdd(id, new RawEvent(id, node.Key, node, file));
      }
    }

    return events;
  }

  private IEnumerable<(ClausewitzNode Node, string File)> TopLevel(string folder)
  {
    var path = Path.Combine(gameRoot, folder);
    if (!Directory.Exists(path))
    {
      yield break;
    }

    foreach (var file in Directory.EnumerateFiles(path, "*.txt").Order(StringComparer.Ordinal))
    {
      ClausewitzNode root;
      try
      {
        root = ClausewitzParser.Parse(File.ReadAllText(file));
      }
      catch (Exception ex) when (ex is FormatException or InvalidOperationException)
      {
        Console.Error.WriteLine($"  skipped {Path.GetFileName(file)}: {ex.Message}");
        continue;
      }

      var relative = Path.GetRelativePath(gameRoot, file).Replace('\\', '/');
      foreach (var node in root.Children.Where(n => n.IsBlock))
      {
        yield return (node, relative);
      }
    }
  }

  // ---------------------------------------------------------------- Wording

  private bool HasTitle(RawEvent raw) => TitleKey(raw.Node) is { Length: > 0 } key && localisation.TryGetRaw(key, out _);

  private static string TitleKey(ClausewitzNode node) =>
    node.Get("title") is { } title ? (title.IsBlock ? title.Str("text") : title.Value).Trim('"') : string.Empty;

  private string Title(RawEvent raw) => localisation.Translate(TitleKey(raw.Node));

  /// <summary>The event's text: a plain key, or the first of its conditional texts.</summary>
  private string Desc(ClausewitzNode node)
  {
    foreach (var desc in node.All("desc"))
    {
      var key = desc.IsBlock
        ? desc.Str("text") is { Length: > 0 } text ? text : desc.Get("first_valid")?.All("desc").Select(d => d.IsBlock ? d.Str("text") : d.Value).FirstOrDefault() ?? string.Empty
        : desc.Value;
      var translated = localisation.TranslateText(key.Trim('"'));
      if (translated.Length > 0)
      {
        return translated;
      }
    }

    return string.Empty;
  }

  private string OptionName(ClausewitzNode option)
  {
    var name = option.Get("name") is { } n ? (n.IsBlock ? n.Str("text") : n.Value).Trim('"') : string.Empty;
    return name.Length == 0 ? "OK" : localisation.First(name);
  }

  private static string Requirements(ClausewitzNode? requirements)
  {
    if (requirements is null)
    {
      return string.Empty;
    }

    var parts = new List<string>();
    foreach (var child in requirements.Children.Where(c => !c.IsBlock))
    {
      parts.Add(child.Key switch
      {
        "shipclass_science_ship" => "a science ship",
        "shipclass_constructor" => "a construction ship",
        "shipclass_military" => $"military fleet power {child.Value}",
        "shipclass_transport" => "an army transport",
        "leader" => $"a {child.Value}",
        "skill" => $"skill {child.Value}",
        "assault_armies" or "armies" => $"{child.Value} armies",
        _ => string.Empty,
      });
    }

    var needs = string.Join(", ", parts.Where(p => p.Length > 0));
    return needs.Length > 0 ? $"needs {needs}" : string.Empty;
  }

  private static string DepartmentWord(string department) => department switch
  {
    "physics_technology" => "physics ",
    "society_technology" => "society ",
    "engineering_technology" => "engineering ",
    _ => string.Empty,
  };

  private static string Words(string outcome) => outcome switch
  {
    "on_success" => "When done",
    "on_fail" => "If it fails",
    _ => "On starting",
  };

  private static string StoryWord(RefKind kind) => kind switch
  {
    RefKind.EventChain => "the event chain",
    RefKind.SpecialProject => "the special project",
    RefKind.ArchaeologySite => "the archaeology site",
    _ => "the astral rift",
  };

  private static void SetEffects(ReferenceItem item, IEnumerable<string> effects)
  {
    var list = effects.Where(e => e.Length > 0).ToList();
    if (list.Count > 0)
    {
      item.Details["effects"] = new JsonArray(list.Select(e => JsonValue.Create(e)).ToArray<JsonNode?>());
    }
  }

  private static void AppendEffects(ReferenceItem item, IEnumerable<string> more)
  {
    var existing = item.Details["effects"] is JsonArray array ? array.Select(e => (string?)e).OfType<string>().ToList() : [];
    SetEffects(item, existing.Concat(more));
  }

  [GeneratedRegex(@"^""?[a-z_]+\.\d+""?$")]
  private static partial Regex EventId();
}
