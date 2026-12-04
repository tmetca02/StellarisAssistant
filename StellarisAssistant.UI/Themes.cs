namespace StellarisAssistant.UI;

/// <summary>
/// The colour themes (wwwroot/css/app.css in the App project defines each as a block of --sa-* values).
/// The key goes in the page's data-theme attribute; the label is what Settings shows.
/// </summary>
public static class Themes
{
    public const string Default = "dark";

    public static IReadOnlyList<(string Key, string Label)> All { get; } =
    [
        ("dark", "Dark"),
        ("light", "Light"),
        ("star-trek", "Star Trek"),
    ];

    /// <summary>A known theme's key, or the default for anything else (an old or hand-edited setting).</summary>
    public static string Normalize(string? key) =>
        All.Any(t => t.Key == key) ? key! : Default;
}
