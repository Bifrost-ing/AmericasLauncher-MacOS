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
        RunnerPageF10Hint.IsVisible = MacGameSettings.For(profile).Count > 0;
        UpdateConsoleCard(profile);
        UpdateGameSettings();   // read settings.ini again: the game or its F10 menu may have written it since
        UpdateRunnerToolButton(profile);
        RunnerPageControlsButton.IsVisible = MacGameSettings.PreparesRecentPipelines(profile) && RunnerService.HasSource(profile);
        UpdatePlayWith(profile);
        PlaceLaunchOptions(profile);
        RunnerPageGameCard.IsVisible = RunnerPageGameToggles.Children.Any(c => c.IsVisible);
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
        if (RunnerPageAdvanced.IsVisible)
        {
            RunnerPageAdvanced.IsExpanded = true;
            RunnerPageAdvanced.BringIntoView();
        }
        else if (Selected is { } p) OpenRunnerSettings_Click(new Button { Tag = p }, e);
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
            using var activity = BeginActivity(MacLocalizer.T("Removing") + " " + profile.Name);
            await Task.Run(() => MacRunnerUninstall.Uninstall(profile));   // a large build: off the UI thread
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

    // ---- The runner's add-on (mac.tool: WinMac's FSR 4) -----------------------------------------------------------

    private void UpdateRunnerToolButton(RunnerProfile profile)
    {
        var tool = _catalog.Extras(profile).Tool;
        // A first-run step: on the page until it is done (or while it runs), then only in the More menu.
        RunnerPageToolButton.IsVisible = tool != null && _catalog.IsInstalled(profile)
            && (!_catalog.ToolInstalled(profile) || _toolRunning);
        if (tool == null) return;
        var installed = _catalog.ToolInstalled(profile);
        RunnerPageToolButton.Content = MacLocalizer.T(_installCts != null && _toolRunning ? "■  Cancel"
            : installed && tool.ReinstallLabel != "" ? tool.ReinstallLabel : tool.Label);
        RunnerPageToolButton.IsEnabled = _launchCts == null && (_installCts == null || _toolRunning);
        ToolTip.SetTip(RunnerPageToolButton, MacLocalizer.T(tool.Hint));
    }

    /// <summary>WinMac's Prepare recent pipelines: a start with WINMAC_PREWARM=recent, which rebuilds the Metal pipelines
    /// of earlier play with the current settings and quits without playing.</summary>
    private void RunnerPageRecent_Click(object? sender, RoutedEventArgs e)
    {
        if (_launchCts != null || _installCts != null) return;
        Log(MacLocalizer.T("Preparing the Metal pipelines of your earlier play. This takes several minutes; the game quits by itself."));
        CurrentOperation = LaunchAsync(oneOff: new Dictionary<string, string> { ["WINMAC_PREWARM"] = "recent" });
    }

    /// <summary>True while the add-on's script runs (the button is its Cancel then).</summary>
    private bool _toolRunning;

    /// <summary>Runs the add-on's script; while it runs, the same button cancels it. Not while a game runs: the
    /// build would take memory the game needs.</summary>
    private async void RunnerPageTool_Click(object? sender, RoutedEventArgs e)
    {
        if (_toolRunning)
        {
            Log("Cancelling...");
            _installCts?.Cancel();
            return;
        }
        if (Selected is not { } profile || _installCts != null || _launchCts != null) return;
        using var cts = new CancellationTokenSource();
        _installCts = cts;
        _toolRunning = true;
        SetBusy(true);
        UpdateRunnerToolButton(profile);
        try { await Installer.RunToolAsync(profile, Log, cts.Token); }
        catch (Exception ex) { Log("ERROR: " + ex.Message); }
        finally
        {
            _installCts = null;
            _toolRunning = false;
            SetBusy(false);
            UpdateRunnerToolButton(profile);
        }
    }

    // ---- Xbox Series S / X (the `console` of the runner's macos.ini) ---------------------------------------------

    private void UpdateConsoleCard(RunnerProfile profile)
    {
        var ini = _catalog.Extras(profile).GameDirIni;
        RunnerPageConsoleCard.IsVisible = ini != "";
        // The card replaces the banner chip; a runner with no console choice shows neither (no disabled "N/A" button).
        RunnerPageConsoleButton.IsVisible = ini == "" && _catalog.SupportsConsole(profile);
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
}
