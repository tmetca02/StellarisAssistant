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
}
