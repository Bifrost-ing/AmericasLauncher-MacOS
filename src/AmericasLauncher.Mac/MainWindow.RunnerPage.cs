// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The runner pages, as the Windows launcher's sub-pages of Launch (└── CNF, └── ReVIctory, ...): every installed
/// runner has a line under Launch in the sidebar, and its page has 1. Get the runner, 2. Play, 3. Game settings
/// and the log. Its buttons are the Launch page's own (bound to their text and state, calling the same handlers),
/// so both pages always agree; opening a runner's page selects it on the Launch page.
/// </summary>
public partial class MainWindow
{
    /// <summary>The runner ids that have a line in the sidebar now, in order.</summary>
    private List<string> _runnerNavIds = [];

    private void InitRunnerPages()
    {
        foreach (var p in _profiles)
            p.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(RunnerProfile.HealthState))
                    Dispatcher.UIThread.Post(RebuildRunnerNav);
            };
        RunnerPageLog.PropertyChanged += (_, e) =>
        {
            if (e.Property == TextBox.TextProperty && _runnerLogFollows) RunnerPageLog.CaretIndex = RunnerPageLog.Text?.Length ?? 0;
        };
        RebuildRunnerNav();
    }

    /// <summary>One line under Launch for each installed runner; the open page stays open.</summary>
    internal void RebuildRunnerNav()
    {
        var installed = VisibleRunners.Where(p => _catalog.IsInstalled(p)).ToList();
        var ids = installed.Select(p => p.Id).ToList();
        if (ids.SequenceEqual(_runnerNavIds)) return;
        _runnerNavIds = ids;
        var open = RunnerNavPanel.Children.OfType<RadioButton>().FirstOrDefault(r => r.IsChecked == true)?.Tag as string;
        RunnerNavPanel.Children.Clear();
        foreach (var p in installed)
        {
            var line = new RadioButton { GroupName = "Nav", Tag = p.Id };
            line.Classes.AddRange(["nav-radio", "nav-sub"]);
            ToolTip.SetTip(line, p.Name);
            var content = new Grid();
            var label = new TextBlock { Text = p.Name, VerticalAlignment = VerticalAlignment.Center, TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis };
            label.Classes.Add("nav-label");
            content.Children.Add(label);
            content.Children.Add(new TextBlock { Text = Monogram(p.Name), FontSize = 11, FontWeight = Avalonia.Media.FontWeight.SemiBold,
                VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center });
            line.Content = content;
            StyleRunnerNavLine(line);
            line.IsCheckedChanged += Nav_Checked;
            RunnerNavPanel.Children.Add(line);
            if (p.Id == open) line.IsChecked = true;
        }
        if (open != null && !ids.Contains(open)) ShowPage("LaunchView");   // its runner was removed
    }

    /// <summary>Fills the runner page for <paramref name="id"/> and selects that runner.</summary>
    private void OpenRunnerPage(string id)
    {
        if (VisibleRunners.FirstOrDefault(p => p.Id == id) is not { } profile) return;
        if (!ReferenceEquals(RunnerBox.SelectedItem, profile)) RunnerBox.SelectedItem = profile;
        RunnerPageTitle.Text = profile.Name;
        RunnerPageDescription.Text = MacLocalizer.T(profile.Notes ?? "");
        RunnerPageGitHubButton.IsVisible = !string.IsNullOrWhiteSpace(profile.GitUrl);
        RunnerPageF10Hint.IsVisible = MacGameSettings.For(profile).Count > 0;
        UpdateConsoleCard(profile);
        RunnerPageUninstallButton.IsVisible = MacRunnerUninstall.CanUninstall(profile);
        RunnerPageUninstallButton.IsEnabled = _installCts == null && _launchCts == null;
        RunnerPageLog.CaretIndex = RunnerPageLog.Text?.Length ?? 0;
    }

    private void RunnerPageGitHub_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is { GitUrl: { Length: > 0 } url }) OpenUrl(url);
    }

    private void RunnerPageFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is { } p) OpenInFinder(RunnerService.SourceDir(p));
    }

    private void RunnerPageLaunchOptions_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is { } p) OpenRunnerSettings_Click(new Button { Tag = p }, e);
    }

    /// <summary>Asks the player to remove a runner's copy (false = Cancel). A seam for tests.</summary>
    internal Func<RunnerProfile, Task<bool>>? ConfirmUninstallAsync { get; set; }

    private async void RunnerPageUninstall_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || _installCts != null || _launchCts != null) return;
        if (!MacRunnerUninstall.CanUninstall(profile)) return;
        var ok = ConfirmUninstallAsync is { } ask
            ? await ask(profile)
            : await MessageDialog.ShowAsync(this, MacLocalizer.T("Uninstall") + " " + profile.Name,
                MacLocalizer.T($"Remove {profile.Name} from the launcher's folder?\nYour saves, data and settings stay."), yesNo: true);
        if (!ok) return;
        try
        {
            MacRunnerUninstall.Uninstall(profile);
            Log(MacLocalizer.T($"{profile.Name} was uninstalled. Your saves and settings were kept."));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log("[!!] " + ex.Message);
        }
        profile.HealthState = _catalog.IsInstalled(profile) ? RunnerHealthState.UpToDate : RunnerHealthState.NotInstalled;
        UpdateRunnerLegendAndButtons(Selected);
        await RefreshVersionAsync();
        await CheckAllRunnersHealthAsync();
        OpenRunnerPage(profile.Id);
    }

    // ---- Xbox Series S / X (the `console` of the runner's macos.ini) ---------------------------------------------

    private void UpdateConsoleCard(RunnerProfile profile)
    {
        var ini = _catalog.Extras(profile).GameDirIni;
        RunnerPageConsoleCard.IsVisible = ini != "";
        RunnerPageConsoleButton.IsVisible = ini == ""; // the card replaces the banner chip, which is N/A for these runners
        if (ini == "") return;
        var console = MacGameDirIni.ConsoleOf(profile, ini);
        RunnerPageSeriesThumb.HorizontalAlignment = console == "series-s"
            ? Avalonia.Layout.HorizontalAlignment.Left : Avalonia.Layout.HorizontalAlignment.Right;
        var on = (Avalonia.Media.IBrush)this.FindResource("Text.OnHero")!;
        var off = (Avalonia.Media.IBrush)this.FindResource("Text.Heading")!;
        RunnerPageSeriesS.Foreground = console == "series-s" ? on : off;
        RunnerPageSeriesX.Foreground = console == "series-x" ? on : off;
    }

    private void RunnerPageConsole_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || sender is not Button { Tag: string console }) return;
        try { MacGameDirIni.SetConsole(profile, _catalog.Extras(profile).GameDirIni, console); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Log("[!!] " + ex.Message); }
        UpdateConsoleCard(profile);
    }

    // ---- Game Settings pop-up (as in the Windows launcher: the settings move into a window and back) -------------

    private async void RunnerPageGameSettings_Click(object? sender, RoutedEventArgs e)
    {
        UpdateGameSettings();   // read the file again: the game or its menu may have written it since
        var host = (Border)GameSettingsCard;
        if (GameSettingsBody.Parent != host) return;   // already in a pop-up
        host.Child = null;
        var win = NewDialog(MacLocalizer.T("Game Settings"), 860, 700);
        GameSettingsBody.Margin = new Avalonia.Thickness(4, 0, 12, 0);
        var close = DialogButton(MacLocalizer.T("Close"), primary: true);
        close.Click += (_, _) => win.Close();
        var scroll = new ScrollViewer { Content = GameSettingsBody, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
        win.Content = DialogLayout([scroll], close);
        try { await win.ShowDialog(this); }
        finally
        {
            scroll.Content = null;   // let go of the body before it goes back to its host
            win.Content = null;
            GameSettingsBody.Margin = default;
            host.Child = GameSettingsBody;
        }
    }
}
