using System.Text.Json.Nodes;
using StellarisAssistant.Core;
using StellarisAssistant.Services.Reference;

namespace StellarisAssistant.App.Components.Library;

/// <summary>A plan as the editor changes it: mutable lists the page reorders in place, saved as a new version.</summary>
public sealed class PlanDraft
{
    public long? PlanId { get; init; }
    public PlanKind Kind { get; init; }
    public string Name { get; set; } = string.Empty;
    public long? GameId { get; init; }
    public string? SourceName { get; init; }
    public int? SourceVersion { get; init; }
    public bool IsArchived { get; init; }

    /// <summary>The version shown (0 for a new plan).</summary>
    public int Version { get; init; }

    /// <summary>The plan's newest version, to tell "saved" from "no changes" and to flag an older version opened.</summary>
    public int LatestVersion { get; init; }

    public int? LoadedOlderVersion => Version > 0 && Version < LatestVersion ? Version : null;

    public SpeciesDraft Species { get; init; } = new();

    /// <summary>The second starting species, kept even while hidden so switching origins back and forth doesn't lose it.</summary>
    public SpeciesDraft SecondSpecies { get; init; } = new();

    /// <summary>Whether the design has a second species (only offered when the origin or a civic adds one).</summary>
    public bool HasSecondSpecies { get; set; }

    public string Origin { get; set; } = string.Empty;

    /// <summary>The designer's Nomads toggle: a nomadic empire (arkships), which changes the origins and civics that fit.</summary>
    public bool IsNomadic { get; set; }

    public string Authority { get; set; } = string.Empty;
    public List<string> Ethics { get; init; } = [];
    public List<string> Civics { get; init; } = [];
    /// <summary>The tradition tree slots, in order (seven; empty ones have no tree yet).</summary>
    public List<TreeDraft> Trees { get; init; } = Pad<TreeDraft>([], PlanStrategy.TreeSlots);

    /// <summary>The ascension perk slots, in order (eight; empty ones have no perk yet).</summary>
    public List<PerkDraft> Perks { get; init; } = Pad<PerkDraft>([], PlanStrategy.PerkSlots);
    public string Notes { get; set; } = string.Empty;
    public string VersionNote { get; set; } = string.Empty;

    public static PlanDraft From(EmpirePlan plan, int latestVersion) => new()
    {
        PlanId = plan.PlanId,
        Kind = plan.Kind,
        Name = plan.Name,
        GameId = plan.GameId,
        SourceName = plan.SourceName,
        SourceVersion = plan.SourceVersion,
        IsArchived = plan.IsArchived,
        Version = plan.Version,
        LatestVersion = latestVersion,
        Species = SpeciesDraft.From(plan.Design.Species),
        SecondSpecies = SpeciesDraft.From(plan.Design.SecondarySpecies ?? SpeciesDesign.Empty),
        HasSecondSpecies = plan.Design.SecondarySpecies is not null,
        Origin = plan.Design.Origin ?? string.Empty,
        IsNomadic = plan.Design.IsNomadic,
        Authority = plan.Design.Authority ?? string.Empty,
        Ethics = [.. plan.Design.Ethics],
        Civics = [.. plan.Design.Civics],
        Trees = Pad(plan.Strategy.Traditions.Select(t => new TreeDraft { Tree = t.Tree, Picks = [.. t.Picks], Note = t.Note }), PlanStrategy.TreeSlots),
        Perks = Pad(plan.Strategy.AscensionPerks.Select(p => new PerkDraft { Perk = p.Perk, Note = p.Note }), PlanStrategy.PerkSlots),
        Notes = plan.Strategy.Notes,
    };

    public EmpireDesign ToDesign() =>
        new(Species.ToDesign(), HasSecondSpecies ? SecondSpecies.ToDesign() : null, Ethics, Blank(Authority), Civics, Blank(Origin), IsNomadic);

    /// <summary>The filled slots, in order (empty slots are left out).</summary>
    public PlanStrategy ToStrategy() => new(
        Trees.Where(t => t.Tree.Length > 0).Select(t => new TraditionTreePlan(t.Tree, t.Picks.ToList(), t.Note)).ToList(),
        Perks.Where(p => p.Perk.Length > 0).Select(p => new AscensionPerkPlan(p.Perk, p.Note)).ToList(),
        Notes);

    /// <summary>The items, then empty slots up to <paramref name="slots"/> (a plan saved with more keeps them all).</summary>
    private static List<T> Pad<T>(IEnumerable<T> items, int slots) where T : new()
    {
        var list = items.ToList();
        while (list.Count < slots)
        {
            list.Add(new T());
        }

        return list;
    }

    private static string? Blank(string value) => value.Trim().Length == 0 ? null : value.Trim();
}

public sealed class SpeciesDraft
{
    public string Name { get; set; } = string.Empty;

    /// <summary>BIOLOGICAL, LITHOID or MACHINE.</summary>
    public string Archetype { get; set; } = "BIOLOGICAL";

    public List<string> Traits { get; init; } = [];

    public static SpeciesDraft From(SpeciesDesign species) => new() { Name = species.Name, Archetype = species.Archetype, Traits = [.. species.Traits] };

    public SpeciesDesign ToDesign() => new(Name, Archetype, Traits);
}

public sealed class TreeDraft
{
    public string Tree { get; set; } = string.Empty;
    public List<string> Picks { get; init; } = [];
    public string Note { get; set; } = string.Empty;
}

public sealed class PerkDraft
{
    public string Perk { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}

/// <summary>A choice in a picker: the game key and what the player reads. A disabled one is listed, greyed, with why.</summary>
public sealed record RefOption(string Key, string Label, bool Disabled = false, string? Why = null)
{
    /// <summary>Rules-engine options for a picker, invalid ones left out; <paramref name="cost"/> formats the cost into the label (null: no cost shown).</summary>
    public static IReadOnlyList<RefOption> From(IEnumerable<StellarisAssistant.Rules.Design.DesignOption> options, Func<int, string?>? cost = null) =>
        options.Where(o => !o.IsBlocked).Select(o => new RefOption(
            o.Key,
            cost?.Invoke(o.Cost) is { } shown ? $"{o.Name} · {shown}" : o.Name,
            o.IsBlocked,
            o.IsBlocked ? string.Join("; ", o.Reasons) : null)).ToList();

    /// <summary>"2", "−1": a trait's or ethic's points (a real minus sign).</summary>
    public static string Points(int cost) => cost < 0 ? "\u2212" + (-cost) : cost.ToString(System.Globalization.CultureInfo.InvariantCulture);
}

/// <summary>The tradition trees, their picks and the ascension perks the editor offers, labelled by name (with the key when two share a name).</summary>
public sealed record ReferenceLists(
    IReadOnlyList<RefOption> Trees,
    IReadOnlyDictionary<string, IReadOnlyList<RefOption>> TreePicks,
    IReadOnlyList<RefOption> Perks,
    IReadOnlyDictionary<string, string> Labels,
    IReadOnlyDictionary<string, StellarisAssistant.Rules.Design.ItemInfo> Info)
{
    public static ReferenceLists Empty { get; } = new([], new Dictionary<string, IReadOnlyList<RefOption>>(), [], new Dictionary<string, string>(),
        new Dictionary<string, StellarisAssistant.Rules.Design.ItemInfo>());

    public StellarisAssistant.Rules.Design.ItemInfo? InfoOf(string key) => Info.GetValueOrDefault(key);

    /// <summary>A key's label, or the key itself when the reference data doesn't have it.</summary>
    public string Label(string key) => Labels.TryGetValue(key, out var label) ? label : key;

    private const int Limit = 5000;

    public static async Task<ReferenceLists> LoadAsync(IReferenceService references)
    {
        async Task<IReadOnlyList<ReferenceSearchResult>> Of(RefKind kind) => await references.SearchAsync(null, kind, Limit);

        var trees = await Of(RefKind.TraditionTree);
        var traditionItems = await references.SearchAsync(null, RefKind.Tradition, Limit, includeUnplayable: true);
        var traditions = traditionItems.ToDictionary(t => t.Key, t => t.Name);
        var perks = await Of(RefKind.AscensionPerk);

        static IReadOnlyList<string> Effects(JsonNode? node) => (node as JsonArray ?? []).Select(n => (string?)n).OfType<string>().ToList();
        var info = new Dictionary<string, StellarisAssistant.Rules.Design.ItemInfo>(StringComparer.Ordinal);
        foreach (var item in traditionItems.Concat(perks))
        {
            info[item.Key] = new(item.Description, Effects(item.Details["effects"]));
        }

        foreach (var tree in trees)
        {
            // A tree's own effects are what adopting and finishing it give.
            var adopt = Effects(tree.Details["adopt_effects"]).Select(e => "Adopt: " + e);
            var finish = Effects(tree.Details["finish_effects"]).Select(e => "Finish: " + e);
            info[tree.Key] = new(tree.Description, adopt.Concat(finish).ToList());
        }
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);

        IReadOnlyList<RefOption> Options(IEnumerable<ReferenceSearchResult> items)
        {
            var list = items.ToList();
            var shared = list.GroupBy(i => i.Name).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
            var options = list
                .Select(i => new RefOption(i.Key, shared.Contains(i.Name) ? $"{i.Name} ({i.Key})" : i.Name))
                .OrderBy(o => o.Label, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
            foreach (var option in options)
            {
                labels[option.Key] = option.Label;
            }

            return options;
        }

        var treePicks = trees.ToDictionary(
            t => t.Key,
            t => (IReadOnlyList<RefOption>)(t.Details["traditions"] as JsonArray ?? [])
                .Select(n => (string?)n)
                .OfType<string>()
                .Select(key => new RefOption(key, traditions.GetValueOrDefault(key, key)))
                .ToList());
        foreach (var option in treePicks.Values.SelectMany(o => o))
        {
            labels.TryAdd(option.Key, option.Label);
        }

        return new ReferenceLists(
            Options(trees),
            treePicks,
            Options(perks),
            labels,
            info);
    }
}
