using System.ComponentModel;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;
using StellarisAssistant.App.Components.Library;
using StellarisAssistant.Core;
using StellarisAssistant.Rules.Design;
using StellarisAssistant.Services.Agent;

namespace StellarisAssistant.App.Services.Design;

/// <summary>
/// A set of changes to an empire design, as the design chat's AI writes them. Every field is optional:
/// only what's given changes. Keys or in-game names both work; they're matched to the game's keys.
/// </summary>
public sealed class DesignChange
{
    [JsonPropertyName("name"), Description("The empire's name (also the template's name).")]
    public string? Name { get; set; }

    [JsonPropertyName("species_name"), Description("The founder species' name.")]
    public string? SpeciesName { get; set; }

    [JsonPropertyName("species_class"), Description("The founder species class: Organic, Lithoid or Machine (keys BIOLOGICAL, LITHOID, MACHINE).")]
    public string? SpeciesClass { get; set; }

    [JsonPropertyName("nomadic"), Description("True for a nomadic empire (lives on Arkships; Nomads DLC), false for a planet-bound one.")]
    public bool? Nomadic { get; set; }

    [JsonPropertyName("origin"), Description("The origin. Setting it can narrow the ethics and authority, and some origins set the world preference.")]
    public string? Origin { get; set; }

    [JsonPropertyName("world_preference"), Description("The founder species' world (climate) preference trait. Ignored when the origin or being nomadic sets it.")]
    public string? WorldPreference { get; set; }

    [JsonPropertyName("traits"), Description("The full set of chosen founder traits, replacing the current ones. Leave out the world preference and the traits the origin or civics add.")]
    public List<string>? Traits { get; set; }

    [JsonPropertyName("add_traits"), Description("Founder traits to add, keeping the rest.")]
    public List<string>? AddTraits { get; set; }

    [JsonPropertyName("remove_traits"), Description("Founder traits to remove.")]
    public List<string>? RemoveTraits { get; set; }

    [JsonPropertyName("ethics"), Description("The full set of ethics (3 points: regular 1, fanatic 2), replacing the current ones.")]
    public List<string>? Ethics { get; set; }

    [JsonPropertyName("authority"), Description("The authority.")]
    public string? Authority { get; set; }

    [JsonPropertyName("civics"), Description("The full set of civics, replacing the current ones.")]
    public List<string>? Civics { get; set; }

    [JsonPropertyName("tradition_trees"), Description("Tradition trees in the order to adopt them (up to 7), replacing the current order.")]
    public List<string>? TraditionTrees { get; set; }

    [JsonPropertyName("ascension_perks"), Description("Ascension perks in the order to take them (up to 8), replacing the current order.")]
    public List<string>? AscensionPerks { get; set; }
}

public sealed record DesignItem(string Key, string Name, int? Cost = null);

public sealed record SpeciesView(
    string Name,
    string SpeciesClass,
    DesignItem? WorldPreference,
    IReadOnlyList<DesignItem> Traits,
    IReadOnlyList<DesignItem> AddedByOriginOrCivics,
    int TraitPointsLeft,
    int TraitPicksLeft);

public sealed record DesignState(
    string Name,
    string Goal,
    SpeciesView Species,
    SpeciesView? SecondSpecies,
    DesignItem? Origin,
    bool Nomadic,
    IReadOnlyList<DesignItem> Ethics,
    string EthicsPoints,
    DesignItem? Authority,
    IReadOnlyList<DesignItem> Civics,
    string CivicPoints,
    IReadOnlyList<DesignItem> TraditionTrees,
    IReadOnlyList<DesignItem> AscensionPerks,
    IReadOnlyList<string> Issues);

public sealed record OptionSummary(string Key, string Name, int? Cost, bool Blocked, string? WhyBlocked, string? Effects);

public sealed record OptionList(string Area, string Note, int Total, IReadOnlyList<OptionSummary> Options);

public sealed record DesignCheck(
    IReadOnlyList<string> Changes,
    IReadOnlyList<string> NewProblems,
    IReadOnlyList<string> FixedProblems,
    IReadOnlyList<string> SideEffects,
    string TraitPoints,
    string EthicsPoints,
    string CivicPoints);

public sealed record ProposalResult(int Id, string Status, IReadOnlyList<string> Problems);

/// <summary>A change the AI proposed, shown in the chat with an Apply button.</summary>
/// <param name="Problems">What applying it would break, as of when it was proposed; empty when it fits.</param>
public sealed record DesignProposal(int Id, DesignChange Change, string Why, IReadOnlyList<string> Lines, IReadOnlyList<string> Problems);

/// <summary>
/// The design chat's tools, over the designer's live draft. The AI reads the draft, lists what the rules
/// engine allows, tries changes without touching the draft, and proposes changes the player applies.
/// It never changes the draft itself: only <see cref="Apply"/> does, from the player's button.
/// </summary>
public sealed class DesignTools(PlanDraft draft, DesignRules rules, ReferenceLists refs)
{
    private const int DefaultListLimit = 40;
    private readonly List<DesignProposal> _proposals = [];
    private int _nextId = 1;

    /// <summary>Proposals waiting for the player, oldest first.</summary>
    public IReadOnlyList<DesignProposal> Proposals => _proposals;

    /// <summary>Raised when a proposal is added, applied or dismissed. May fire during an AI turn.</summary>
    public event Action? ProposalsChanged;

    // ---------------------------------------------------------------- Tools

    [Description("The empire design as it stands: name, the player's goal (their own words), founder species (class, world preference, chosen traits, traits the origin or civics add, trait points and picks left), second species if any, origin, nomadic or not, ethics, authority, civics, tradition trees and ascension perks in order, and the design check's problems. Read it before suggesting anything, and again after the player applies a change.")]
    public DesignState GetDesign() => State(draft);

    [Description("What the empire creator allows in one area of the design, given the rest of it, with each option's cost, a short summary of its effects, and (with includeBlocked) why a blocked one doesn't fit. Areas: species_class, world_preference, trait, ethic, authority, origin, civic, tradition_tree, ascension_perk. Traits, ethics and civics are listed as if none of that kind were picked yet, so the whole set can be compared.")]
    public OptionList ListOptions(
        [Description("species_class, world_preference, trait, ethic, authority, origin, civic, tradition_tree or ascension_perk.")] string area,
        [Description("Only options whose name, key or effects contain these words.")] string? query = null,
        [Description("For tradition_tree or ascension_perk: the slot (1-based) to list for. Omit for perks to get each perk's earliest slot.")] int? slot = null,
        [Description("Also list options the rules block, with the reason.")] bool includeBlocked = false,
        [Description("How many options, 1 to 80.")] int limit = DefaultListLimit)
    {
        var design = draft.ToDesign();
        var trees = draft.Trees.Select(t => t.Tree).ToList();
        var perks = draft.Perks.Select(p => p.Perk).ToList();
        string note = string.Empty;
        IReadOnlyList<DesignOption> options;
        switch (Normalize(area))
        {
            case "speciesclass":
                options = DesignCatalog.Archetypes
                    .Select(a => new DesignOption(a.Key, a.Label, 0, false, [], []))
                    .ToList();
                note = string.Join("; ", DesignCatalog.Archetypes.Select(a => $"{a.Label}: {a.TraitPoints} trait points, up to {a.MaxTraits} traits"));
                break;
            case "worldpreference":
                options = rules.PreferenceOptions(design, secondary: false);
                note = options.Count == 0 ? "The origin or being nomadic sets the world preference." : string.Empty;
                break;
            case "trait":
            {
                var preferences = design.Species.Traits.Where(IsPreference).ToList();
                var empty = design with { Species = design.Species with { Traits = preferences } };
                options = rules.TraitOptions(empty, secondary: false);
                var budget = rules.Budget(empty, secondary: false);
                note = $"Listed as if no traits were chosen: {budget.Left} points and {budget.MaxPicks - budget.Picks} picks to spend (after any traits the origin or civics add). Negative costs give points back.";
                break;
            }
            case "ethic":
                options = rules.EthicOptions(design with { Ethics = [] });
                note = $"Listed as if no ethics were picked: {DesignCatalog.EthicsPoints} points, regular 1, fanatic 2, one per axis.";
                break;
            case "authority":
                options = rules.AuthorityOptions(design);
                break;
            case "origin":
                options = rules.OriginOptions(design);
                break;
            case "civic":
            {
                var empty = design with { Civics = [] };
                options = rules.CivicOptions(empty);
                note = $"Listed as if no civics were picked: {rules.CivicPointsAvailable(empty)} civic points (each costs 1 unless its cost says otherwise).";
                break;
            }
            case "traditiontree":
            {
                var index = Math.Clamp((slot ?? 1) - 1, 0, PlanStrategy.TreeSlots - 1);
                var others = trees.Select((t, i) => i == index ? string.Empty : t).ToList();
                options = rules.TreeOptions(design, others, perks, index);
                note = $"For tree slot {index + 1}. An ascension tree needs its path perk among the ascension perks.";
                break;
            }
            case "ascensionperk":
                if (slot is { } perkSlot)
                {
                    var index = Math.Clamp(perkSlot - 1, 0, PlanStrategy.PerkSlots - 1);
                    var others = perks.Select((p, i) => i == index ? string.Empty : p).ToList();
                    options = rules.PerkOptions(design, trees, others, index);
                    note = $"For perk slot {index + 1}.";
                }
                else
                {
                    var earliest = EarliestPerkSlots(design, trees);
                    options = earliest.Select(e => new DesignOption(e.Key, refs.Label(e.Key), e.Value + 1, false, [], [])).ToList();
                    note = "Cost here is the earliest perk slot each perk fits (some need perks taken before them).";
                }

                break;
            default:
                throw new ArgumentException($"Unknown area '{area}'. Use species_class, world_preference, trait, ethic, authority, origin, civic, tradition_tree or ascension_perk.");
        }

        var matching = options
            .Where(o => includeBlocked || !o.IsBlocked)
            .Select(o => new OptionSummary(
                o.Key,
                Label(o.Key, o.Name),
                Normalize(area) is "speciesclass" or "authority" or "origin" or "traditiontree" ? null : o.Cost,
                o.IsBlocked,
                o.IsBlocked ? string.Join("; ", o.Reasons) : null,
                Effects(o.Key)))
            .Where(o => string.IsNullOrWhiteSpace(query) || Matches(o, query))
            .ToList();
        var shown = matching.Take(Math.Clamp(limit, 1, 80)).ToList();
        return new OptionList(area, note, matching.Count, shown);
    }

    [Description("Tries changes on a copy of the design and reports what they'd do: the changes in words, problems they'd add or fix, side effects (an origin narrowing ethics, say), and the trait, ethics and civic points afterwards. The design itself doesn't change. Use it to work out a combination before proposing it.")]
    public DesignCheck CheckDesign([Description("The changes to try.")] DesignChange changes)
    {
        var trial = Clone(draft);
        var (lines, unknown, sideEffects) = ApplyTo(trial, changes);
        var (added, fixedProblems) = Compare(draft, trial);
        var design = trial.ToDesign();
        var budget = rules.Budget(design, secondary: false);
        return new DesignCheck(
            lines,
            [.. unknown, .. added],
            fixedProblems,
            sideEffects,
            $"{budget.Used} of {budget.Available} points, {budget.Picks} of {budget.MaxPicks} picks",
            $"{rules.EthicsSpent(design)} of {DesignCatalog.EthicsPoints}",
            $"{rules.CivicPointsUsed(design)} of {rules.CivicPointsAvailable(design)}");
    }

    [Description("Shows the player a change card in the chat with an Apply button; only the player can apply it. Propose one coherent step at a time (the traits, or the civics), after talking it through, with a short reason. A change that would add problems is shown but can't be applied until it's fixed, so check_design first.")]
    public ProposalResult ProposeChanges(
        [Description("The changes to propose.")] DesignChange changes,
        [Description("Why, in a sentence or two, for the card.")] string why)
    {
        var trial = Clone(draft);
        var (lines, unknown, _) = ApplyTo(trial, changes);
        var (added, _) = Compare(draft, trial);
        var problems = unknown.Concat(added).ToList();
        if (lines.Count == 0)
        {
            throw new ArgumentException("The proposal doesn't change anything.");
        }

        var proposal = new DesignProposal(_nextId++, changes, why.Trim(), lines, problems);
        _proposals.Add(proposal);
        ProposalsChanged?.Invoke();
        return new ProposalResult(
            proposal.Id,
            problems.Count == 0 ? "Shown to the player with an Apply button. Wait for them to apply or say what they think." : "Shown to the player, but it can't be applied: fix the problems and propose again.",
            problems);
    }

    /// <summary>The tools as the model sees them; the reference and guide searches come from the game tools.</summary>
    public IList<AITool> AsTools(GameTools? search)
    {
        var tools = new List<AITool>
        {
            AIFunctionFactory.Create(GetDesign, "get_design"),
            AIFunctionFactory.Create(ListOptions, "list_options"),
            AIFunctionFactory.Create(CheckDesign, "check_design"),
            AIFunctionFactory.Create(ProposeChanges, "propose_changes"),
        };
        if (search is not null)
        {
            tools.Add(AIFunctionFactory.Create((Func<string, string?, int, CancellationToken, Task<IReadOnlyList<ReferenceSummary>>>)search.SearchReferenceAsync, "search_reference"));
            tools.Add(AIFunctionFactory.Create((Func<string, string?, int, CancellationToken, Task<IReadOnlyList<GuideSummary>>>)search.SearchGuidesAsync, "search_guides"));
        }

        return tools;
    }

    // ---------------------------------------------------------------- The player's side

    /// <summary>Applies a proposal to the draft, checked again first (the draft may have changed since). Returns why not, or null.</summary>
    public string? Apply(int id)
    {
        if (_proposals.FirstOrDefault(p => p.Id == id) is not { } proposal)
        {
            return "That proposal is gone.";
        }

        var trial = Clone(draft);
        var (_, unknown, _) = ApplyTo(trial, proposal.Change);
        var (added, _) = Compare(draft, trial);
        if (unknown.Count > 0 || added.Count > 0)
        {
            return "It doesn't fit the design any more: " + string.Join("; ", unknown.Concat(added));
        }

        ApplyTo(draft, proposal.Change);
        _proposals.Remove(proposal);
        ProposalsChanged?.Invoke();
        return null;
    }

    public void Dismiss(int id)
    {
        if (_proposals.RemoveAll(p => p.Id == id) > 0)
        {
            ProposalsChanged?.Invoke();
        }
    }

    // ---------------------------------------------------------------- Changes

    /// <summary>Applies changes to a draft. Returns the changes in words, keys it couldn't match, and what the rules changed besides.</summary>
    private (List<string> Lines, List<string> Unknown, List<string> SideEffects) ApplyTo(PlanDraft target, DesignChange change)
    {
        var lines = new List<string>();
        var unknown = new List<string>();
        var side = new List<string>();

        string? One(string? value, string what, IEnumerable<(string Key, string Name)> candidates)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var key = Resolve(value, candidates);
            if (key is null)
            {
                unknown.Add($"no {what} called '{value.Trim()}'");
            }

            return key;
        }

        List<string>? Many(List<string>? values, string what, IEnumerable<(string Key, string Name)> candidates)
        {
            if (values is null)
            {
                return null;
            }

            var list = candidates.ToList();
            return values.Select(v => One(v, what, list)).OfType<string>().Distinct().ToList();
        }

        if (change.Name is { } name && name.Trim().Length > 0 && name.Trim() != target.Name)
        {
            target.Name = name.Trim();
            lines.Add($"Name: {target.Name}");
        }

        if (change.SpeciesName is { } speciesName && speciesName.Trim().Length > 0 && speciesName.Trim() != target.Species.Name)
        {
            target.Species.Name = speciesName.Trim();
            lines.Add($"Species name: {target.Species.Name}");
        }

        if (change.Nomadic is { } nomadic && nomadic != target.IsNomadic)
        {
            target.IsNomadic = nomadic;
            OriginPicker.DropOverriddenPreference(target, rules);
            lines.Add(nomadic ? "Nomadic empire" : "Planet-bound empire (not nomadic)");
        }

        if (One(change.Origin, "origin", rules.Catalog.Origins.Values.Select(o => (o.Key, o.Name))) is { } origin && origin != target.Origin)
        {
            if (OriginPicker.Apply(target, rules, origin) is { } effects)
            {
                side.Add(effects);
            }

            lines.Add($"Origin: {Name(origin)}");
        }

        if (One(change.SpeciesClass, "species class", DesignCatalog.Archetypes.Select(a => (a.Key, a.Label))) is { } archetype && archetype != target.Species.Archetype)
        {
            target.Species.Archetype = archetype;
            lines.Add($"Species class: {DesignCatalog.Archetype(archetype).Label}");
        }

        var traitNames = rules.Catalog.Traits.Values.Select(t => (t.Key, t.Name)).ToList();
        if (One(change.WorldPreference, "world preference", rules.Catalog.Traits.Values.Where(t => t.IsPreference).Select(t => (t.Key, t.Name))) is { } preference
            && !target.Species.Traits.Contains(preference))
        {
            target.Species.Traits.RemoveAll(IsPreference);
            target.Species.Traits.Add(preference);
            OriginPicker.DropOverriddenPreference(target, rules);
            lines.Add($"World preference: {Name(preference)}");
        }

        if (Many(change.Traits, "trait", traitNames) is { } traits)
        {
            target.Species.Traits.RemoveAll(t => !IsPreference(t));
            target.Species.Traits.AddRange(traits.Where(t => !IsPreference(t)));
            lines.Add($"Traits: {Names(traits)}");
        }

        if (Many(change.RemoveTraits, "trait", traitNames) is { Count: > 0 } remove)
        {
            target.Species.Traits.RemoveAll(remove.Contains);
            lines.Add($"Remove traits: {Names(remove)}");
        }

        if (Many(change.AddTraits, "trait", traitNames) is { Count: > 0 } add)
        {
            target.Species.Traits.AddRange(add.Where(t => !target.Species.Traits.Contains(t)));
            lines.Add($"Add traits: {Names(add)}");
        }

        if (Many(change.Ethics, "ethic", rules.Catalog.Ethics.Values.Select(e => (e.Key, e.Name))) is { } ethics)
        {
            target.Ethics.Clear();
            target.Ethics.AddRange(ethics);
            lines.Add($"Ethics: {Names(ethics)}");
        }

        if (One(change.Authority, "authority", rules.Catalog.Authorities.Values.Select(a => (a.Key, a.Name))) is { } authority && authority != target.Authority)
        {
            target.Authority = authority;
            lines.Add($"Authority: {Name(authority)}");
        }

        if (Many(change.Civics, "civic", rules.Catalog.Civics.Values.Select(c => (c.Key, c.Name))) is { } civics)
        {
            target.Civics.Clear();
            target.Civics.AddRange(civics);
            lines.Add($"Civics: {Names(civics)}");
        }

        if (Many(change.TraditionTrees, "tradition tree", rules.Catalog.TraditionTrees.Values.Select(t => (t.Key, t.Name))) is { } treeKeys)
        {
            if (treeKeys.Count > target.Trees.Count)
            {
                side.Add($"Only {target.Trees.Count} tree slots: {Names(treeKeys.Skip(target.Trees.Count))} left out.");
            }

            for (var i = 0; i < target.Trees.Count; i++)
            {
                var tree = target.Trees[i];
                tree.Tree = i < treeKeys.Count ? treeKeys[i] : string.Empty;
                tree.Picks.Clear();
                tree.Picks.AddRange((refs.TreePicks.GetValueOrDefault(tree.Tree) ?? []).Select(o => o.Key));
            }

            lines.Add($"Tradition trees: {Names(treeKeys.Take(target.Trees.Count))}");
        }

        if (Many(change.AscensionPerks, "ascension perk", rules.Catalog.AscensionPerks.Values.Select(p => (p.Key, p.Name))) is { } perkKeys)
        {
            if (perkKeys.Count > target.Perks.Count)
            {
                side.Add($"Only {target.Perks.Count} perk slots: {Names(perkKeys.Skip(target.Perks.Count))} left out.");
            }

            for (var i = 0; i < target.Perks.Count; i++)
            {
                target.Perks[i].Perk = i < perkKeys.Count ? perkKeys[i] : string.Empty;
            }

            lines.Add($"Ascension perks: {Names(perkKeys.Take(target.Perks.Count))}");
        }

        // The designer shows a second species exactly when the origin or a civic adds one.
        target.HasSecondSpecies = rules.SecondarySpeciesSources(target.ToDesign()).Count > 0;
        return (lines, unknown, side);
    }

    /// <summary>Errors the trial adds, and problems (any level) it fixes, against the current draft.</summary>
    private (List<string> Added, List<string> Fixed) Compare(PlanDraft before, PlanDraft after)
    {
        var had = rules.Validate(before.ToDesign(), before.ToStrategy()).Where(i => i.Level != DesignIssueLevel.Note).Select(i => i.Message).ToHashSet();
        var now = rules.Validate(after.ToDesign(), after.ToStrategy()).Where(i => i.Level != DesignIssueLevel.Note).ToList();
        var added = now.Where(i => i.Level == DesignIssueLevel.Error && !had.Contains(i.Message)).Select(i => i.Message.TrimEnd('.')).Distinct().ToList();
        var nowMessages = now.Select(i => i.Message).ToHashSet();
        var fixedProblems = had.Where(m => !nowMessages.Contains(m)).Select(m => m.TrimEnd('.')).ToList();
        return (added, fixedProblems);
    }

    // ---------------------------------------------------------------- Reading

    private DesignState State(PlanDraft source)
    {
        var design = source.ToDesign();
        var strategy = source.ToStrategy();
        var issues = rules.Validate(design, strategy)
            .Where(i => i.Level != DesignIssueLevel.Note)
            .OrderBy(i => i.Level)
            .Select(i => $"{i.Level} ({i.Area}): {i.Message}")
            .ToList();

        return new DesignState(
            source.Name,
            source.Notes,
            Species(design, secondary: false),
            design.SecondarySpecies is null ? null : Species(design, secondary: true),
            design.Origin is { } origin ? Item(origin) : null,
            design.IsNomadic,
            design.Ethics.Select(e => Item(e, rules.Catalog.Ethics.TryGetValue(e, out var ethic) ? ethic.Cost : null)).ToList(),
            $"{rules.EthicsSpent(design)} of {DesignCatalog.EthicsPoints}",
            design.Authority is { } authority ? Item(authority) : null,
            design.Civics.Select(c => Item(c)).ToList(),
            $"{rules.CivicPointsUsed(design)} of {rules.CivicPointsAvailable(design)}",
            strategy.Traditions.Select(t => Item(t.Tree)).ToList(),
            strategy.AscensionPerks.Select(p => Item(p.Perk)).ToList(),
            issues);
    }

    private SpeciesView Species(EmpireDesign design, bool secondary)
    {
        var species = secondary ? design.SecondarySpecies ?? SpeciesDesign.Empty : design.Species;
        var budget = rules.Budget(design, secondary);
        var preference = species.Traits.FirstOrDefault(IsPreference) ?? rules.ForcedPreference(design, secondary);
        var forced = rules.ForcedTraits(design, secondary).Where(t => !IsPreference(t) && !species.Traits.Contains(t));
        return new SpeciesView(
            species.Name,
            DesignCatalog.Archetype(species.Archetype).Label,
            preference is null ? null : Item(preference),
            species.Traits.Where(t => !IsPreference(t)).Select(t => Item(t, TraitCost(t))).ToList(),
            forced.Select(t => Item(t, TraitCost(t))).ToList(),
            budget.Left,
            budget.MaxPicks - budget.Picks);
    }

    /// <summary>Each perk's earliest slot (0-based), with placeholder perks counted as taken before it.</summary>
    private Dictionary<string, int> EarliestPerkSlots(EmpireDesign design, IReadOnlyList<string> trees)
    {
        var earliest = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var slot = 0; slot < PlanStrategy.PerkSlots; slot++)
        {
            var before = Enumerable.Range(0, PlanStrategy.PerkSlots).Select(i => i < slot ? $"slot_{i}" : string.Empty).ToList();
            foreach (var option in rules.PerkOptions(design, trees, before, slot).Where(o => !o.IsBlocked))
            {
                earliest.TryAdd(option.Key, slot);
            }
        }

        return earliest;
    }

    // ---------------------------------------------------------------- Wording

    private bool IsPreference(string key) => rules.Catalog.Traits.TryGetValue(key, out var trait) && trait.IsPreference;

    private int? TraitCost(string key) => rules.Catalog.Traits.TryGetValue(key, out var trait) ? trait.Cost : null;

    private DesignItem Item(string key, int? cost = null) => new(key, Name(key), cost);

    private string Name(string key) =>
        DesignCatalog.Archetypes.FirstOrDefault(a => a.Key == key)?.Label
        ?? (refs.Labels.ContainsKey(key) ? refs.Label(key) : rules.Catalog.Name(key));

    private string Label(string key, string fallback) => refs.Labels.ContainsKey(key) ? refs.Label(key) : fallback;

    private string Names(IEnumerable<string> keys) => string.Join(", ", keys.Select(Name).DefaultIfEmpty("none"));

    private string? Effects(string key)
    {
        var info = rules.Catalog.InfoOf(key) ?? refs.InfoOf(key);
        if (info is null)
        {
            return null;
        }

        var text = info.Effects.Count > 0 ? string.Join("; ", info.Effects.Take(3)) : info.Description;
        return text.Length <= 220 ? text : text[..219].TrimEnd() + "…";
    }

    private static bool Matches(OptionSummary option, string query) =>
        query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).All(word =>
            option.Name.Contains(word, StringComparison.OrdinalIgnoreCase)
            || option.Key.Contains(word, StringComparison.OrdinalIgnoreCase)
            || (option.Effects?.Contains(word, StringComparison.OrdinalIgnoreCase) ?? false));

    /// <summary>"tradition_trees" → "traditiontree": no separators, lower case, a plural s dropped.</summary>
    private static string Normalize(string area)
    {
        var text = area.Replace("_", string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty).Trim().ToLowerInvariant();
        return text != "speciesclass" && text.EndsWith('s') ? text[..^1] : text;
    }

    /// <summary>A game key from a key or an in-game name (case doesn't matter), or null.</summary>
    private static string? Resolve(string value, IEnumerable<(string Key, string Name)> candidates)
    {
        var text = value.Trim();
        var list = candidates.ToList();
        return list.Where(c => c.Key == text).Select(c => c.Key).FirstOrDefault()
            ?? list.Where(c => string.Equals(c.Key, text, StringComparison.OrdinalIgnoreCase)).Select(c => c.Key).FirstOrDefault()
            ?? list.Where(c => string.Equals(c.Name, text, StringComparison.OrdinalIgnoreCase)).Select(c => c.Key).FirstOrDefault();
    }

    private static PlanDraft Clone(PlanDraft d) => new()
    {
        PlanId = d.PlanId,
        Kind = d.Kind,
        Name = d.Name,
        GameId = d.GameId,
        SourceName = d.SourceName,
        SourceVersion = d.SourceVersion,
        IsArchived = d.IsArchived,
        Version = d.Version,
        LatestVersion = d.LatestVersion,
        Species = Copy(d.Species),
        SecondSpecies = Copy(d.SecondSpecies),
        HasSecondSpecies = d.HasSecondSpecies,
        Origin = d.Origin,
        IsNomadic = d.IsNomadic,
        Authority = d.Authority,
        Ethics = [.. d.Ethics],
        Civics = [.. d.Civics],
        Trees = d.Trees.Select(t => new TreeDraft { Tree = t.Tree, Picks = [.. t.Picks], Note = t.Note }).ToList(),
        Perks = d.Perks.Select(p => new PerkDraft { Perk = p.Perk, Note = p.Note }).ToList(),
        Notes = d.Notes,
        VersionNote = d.VersionNote,
    };

    private static SpeciesDraft Copy(SpeciesDraft s) => new() { Name = s.Name, Archetype = s.Archetype, Traits = [.. s.Traits] };
}
