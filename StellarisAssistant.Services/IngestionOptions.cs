namespace StellarisAssistant.Services;

/// <summary>Ingestion settings, bound from the "Assistant" section (the same one the app's other settings use).</summary>
public sealed class IngestionOptions
{
  public const string SectionName = "Assistant";

  /// <summary>Write a full snapshot (bookmark) every N in-game years; deltas in between.</summary>
  public int BookmarkEveryYears { get; set; } = 10;

  /// <summary>
  /// The Stellaris install folder, for localisation and game files. Empty: look in the Steam libraries.
  /// Without it, names are stored as their raw keys.
  /// </summary>
  public string StellarisFolder { get; set; } = string.Empty;
}
