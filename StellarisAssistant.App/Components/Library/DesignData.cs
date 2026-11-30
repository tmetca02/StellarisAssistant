using StellarisAssistant.Core;
using StellarisAssistant.Rules.Design;
using StellarisAssistant.Services.Reference;

namespace StellarisAssistant.App.Components.Library;

/// <param name="Notice">Said once when the reference data had to be refreshed.</param>
/// <param name="Error">Why the design checks can't be trusted (old reference data that couldn't be refreshed).</param>
public sealed record DesignData(ReferenceLists Ref, DesignRules Rules, string? Notice, string? Error)
{
    private static readonly RefKind[] DesignKinds =
    [
        RefKind.Ethic, RefKind.Authority, RefKind.Civic, RefKind.Origin, RefKind.SpeciesTrait,
        RefKind.TraditionTree, RefKind.Tradition, RefKind.AscensionPerk, RefKind.ScriptedTrigger,
    ];

    /// <summary>
    /// What the plan editor and the wizard pick from, and the rules engine that checks the picks.
    /// Reference data from an older release (no scripted triggers, no world-preference flags) makes the
    /// rules too lenient, so it's refreshed from the file this release ships with first; if that fails,
    /// the error says why instead of the pages quietly checking with old data.
    /// </summary>
    public static async Task<DesignData> LoadAsync(IReferenceService references)
    {
        var definitions = await references.GetDefinitionsAsync(DesignKinds);
        string? notice = null;
        string? error = null;
        if (!IsCurrent(definitions))
        {
            try
            {
                var import = await references.ImportIfChangedAsync();
                definitions = await references.GetDefinitionsAsync(DesignKinds);
                notice = import.Imported ? $"Updated the game's reference data in the database ({import.ItemCount:N0} items)." : null;
                if (!IsCurrent(definitions))
                {
                    error = "The game's reference data in the database is still from an older release after updating it. " +
                        "Check the Reference page's import date, then restart the app.";
                }
            }
            catch (Exception ex)
            {
                error = $"The game's reference data in the database is from an older release, and updating it failed: {ex.Message} " +
                    "Until it's updated, the design checks miss things (world preferences, ascension paths).";
            }
        }

        return new DesignData(await ReferenceLists.LoadAsync(references), new DesignRules(DesignCatalog.From(definitions)), notice, error);
    }

    private static bool IsCurrent(IReadOnlyList<ReferenceItem> definitions) =>
        definitions.Any(d => d.Kind == RefKind.ScriptedTrigger)
        && definitions.Any(d => d.Kind == RefKind.SpeciesTrait && d.Details["preference"] is not null);
}
