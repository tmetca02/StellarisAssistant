using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace StellarisAssistant.App.Services;

/// <summary>The Windows folder picker, for Browse buttons in the Blazor pages.</summary>
public sealed class FolderPicker
{
    /// <returns>The chosen folder, or null if the dialog was cancelled.</returns>
    public Task<string?> PickAsync(string title, string? initialFolder) =>
        Application.Current.Dispatcher.InvokeAsync(() =>
        {
            var dialog = new OpenFolderDialog
            {
                Title = title,
                InitialDirectory = !string.IsNullOrWhiteSpace(initialFolder) && Directory.Exists(initialFolder) ? initialFolder : string.Empty,
            };

            return dialog.ShowDialog(Application.Current.MainWindow) == true ? dialog.FolderName : null;
        }).Task;
}
