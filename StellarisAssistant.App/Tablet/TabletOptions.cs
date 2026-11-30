namespace StellarisAssistant.App.Tablet;

/// <summary>Bound from the "Tablet" section of the settings. Off unless the user turns it on.</summary>
public sealed class TabletOptions
{
    public const string SectionName = "Tablet";
    public const int DefaultPort = 5180;

    /// <summary>Serve the board and alerts on the local network.</summary>
    public bool Enabled { get; set; }

    public int Port { get; set; } = DefaultPort;
}
