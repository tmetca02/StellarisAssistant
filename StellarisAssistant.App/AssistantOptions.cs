namespace StellarisAssistant.App;

/// <summary>Bound from the "Assistant" section of appsettings.json.</summary>
public sealed class AssistantOptions
{
    public const string SectionName = "Assistant";

    /// <summary>Stellaris save games folder. Empty = detect from Documents.</summary>
    public string SaveGamesFolder { get; set; } = string.Empty;

    /// <summary>Write a full snapshot (bookmark) every N in-game years.</summary>
    public int BookmarkEveryYears { get; set; } = 10;

    /// <summary>Rebuild the sector board at most every N in-game months.</summary>
    public int RebuildEveryMonths { get; set; } = 12;
}
