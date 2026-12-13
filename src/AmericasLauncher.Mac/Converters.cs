// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>Value converters used by MainWindow.axaml.</summary>
public static class Converters
{
    /// <summary>True when the runner is on disk (any state but NotInstalled): shows the row's gear.</summary>
    public static readonly FuncValueConverter<RunnerHealthState, bool> IsInstalled =
        new(state => state != RunnerHealthState.NotInstalled);

    /// <summary>The icon in a runner's status tile, so its state is never shown by colour alone: a check when it is
    /// up to date, arrows for an update, a warning when it is broken, a download arrow when it is not installed.</summary>
    public static readonly FuncValueConverter<RunnerHealthState, Geometry?> StatusIcon =
        new(state => Icon(state switch
        {
            RunnerHealthState.UpToDate => "Icon.Check",
            RunnerHealthState.UpdateAvailable => "Icon.Sync",
            RunnerHealthState.Broken => "Icon.Warning",
            _ => "Icon.Download"
        }));

    /// <summary>A geometry from the theme (Styles/LauncherStyles.axaml).</summary>
    public static Geometry? Icon(string key) =>
        Application.Current?.TryGetResource(key, null, out var value) == true ? value as Geometry : null;
}
