namespace StellarisAssistant.App;

/// <summary>
/// Bound from the "Assistant" section of appsettings.json. Ingestion settings in the same section
/// (BookmarkEveryYears, StellarisFolder) belong to StellarisAssistant.Services.IngestionOptions.
/// </summary>
public sealed class AssistantOptions
{
    public const string SectionName = "Assistant";

    /// <summary>Stellaris save games folder. Empty = detect from Documents.</summary>
    public string SaveGamesFolder { get; set; } = string.Empty;

    /// <summary>Rebuild the sector board at most every N in-game months.</summary>
    public int RebuildEveryMonths { get; set; } = 12;

    /// <summary>Width of the Games page's right column (alerts and chat), in pixels; set by dragging its edge.</summary>
    public int SidePanelWidth { get; set; } = Services.LayoutPreferences.DefaultSideWidth;

    /// <summary>The navigation rail shows icons only.</summary>
    public bool RailCollapsed { get; set; }

    /// <summary>Colour theme: dark, light or star-trek (StellarisAssistant.UI.Themes). Applies to the tablet too.</summary>
    public string Theme { get; set; } = UI.Themes.Default;

    /// <summary>
    /// The Advisor Docs folder (markdown advisor docs and wiki libraries, loose or zipped), imported for
    /// the AI's search_guides tool. Empty = none.
    /// </summary>
    public string AdvisorDocsFolder { get; set; } = string.Empty;
}
