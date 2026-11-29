using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace StellarisAssistant.App.Services;

/// <summary>
/// Layout the user sets by hand: the right column's width and whether the rail is collapsed. Kept in
/// memory while dragging, saved to the user settings file (Assistant section) when a change is done,
/// so it survives a restart.
/// </summary>
public sealed class LayoutPreferences(IOptionsMonitor<AssistantOptions> options, ILogger<LayoutPreferences> logger)
{
    public const int DefaultSideWidth = 360;
    public const int MinSideWidth = 280;
    public const int MaxSideWidth = 900;

    private int? _sideWidth;
    private bool? _railCollapsed;

    public int SideWidth => _sideWidth ??= Clamp(options.CurrentValue.SidePanelWidth);

    public bool RailCollapsed => _railCollapsed ??= options.CurrentValue.RailCollapsed;

    /// <summary>Raised when either setting changes.</summary>
    public event Action? Changed;

    /// <summary>Sets the width while dragging, without saving.</summary>
    public void PreviewSideWidth(int width)
    {
        var clamped = Clamp(width);
        if (clamped != SideWidth)
        {
            _sideWidth = clamped;
            Changed?.Invoke();
        }
    }

    public Task SetSideWidthAsync(int width)
    {
        PreviewSideWidth(width);
        return SaveAsync();
    }

    public Task ToggleRailAsync()
    {
        _railCollapsed = !RailCollapsed;
        Changed?.Invoke();
        return SaveAsync();
    }

    /// <summary>Writes both settings; a failure only costs the setting at the next start.</summary>
    public async Task SaveAsync()
    {
        try
        {
            await UserSettingsFile.UpdateAsync(root =>
            {
                var app = UserSettingsFile.Section(root, AssistantOptions.SectionName);
                app["SidePanelWidth"] = SideWidth;
                app["RailCollapsed"] = RailCollapsed;
            }, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Couldn't save the layout settings");
        }
    }

    private static int Clamp(int width) => Math.Clamp(width <= 0 ? DefaultSideWidth : width, MinSideWidth, MaxSideWidth);
}
