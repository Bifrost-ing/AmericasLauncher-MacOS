// SPDX-License-Identifier: GPL-3.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// The runner page's Play with choice (the device the game is played with), its More menu (what is rarely needed)
/// and its Advanced section (the runner's launch options, moved here from Settings while the page is shown).
/// </summary>
public partial class MainWindow
{
    /// <summary>The launch variable behind Play with (WinMac's button prompts, and with them whether pads are seen).</summary>
    private const string PlayWithKey = "WINMAC_PROMPTS";

    private static readonly (string Choice, string Label, string Hint)[] PlayWithChoices =
    [
        ("default", "Automatic", "Keyboard, mouse and any paired controller all work; the prompts show your keys."),
        ("keyboard and mouse", "Keyboard and mouse", "The game sees no controller and shows your keys in its prompts."),
        ("Xbox controller", "Xbox", "Pair the controller with macOS first (System Settings, Bluetooth). The prompts show Xbox buttons."),
        ("DualSense / PlayStation controller", "DualSense", "Pair the controller with macOS first (System Settings, Bluetooth). The prompts show PlayStation buttons."),
        ("Nintendo controller", "Nintendo", "Pair the controller with macOS first (System Settings, Bluetooth). The prompts show Nintendo buttons."),
    ];

    private void UpdatePlayWith(RunnerProfile profile)
    {
        var entry = MacGameSettings.LaunchVariables(profile).FirstOrDefault(e => e.Key == PlayWithKey);
        RunnerPagePlayCard.IsVisible = entry != null;
        RunnerPagePlayWithBar.Children.Clear();
        if (entry == null) return;
        var current = MacGameSettings.CurrentChoice(entry, LaunchVariable);
        void Hint(string choice) => RunnerPagePlayWithHint.Text =
            MacLocalizer.T(PlayWithChoices.FirstOrDefault(c => c.Choice.Equals(choice, StringComparison.OrdinalIgnoreCase)).Hint ?? "");
        foreach (var (choice, label, _) in PlayWithChoices)
        {
            var segment = new RadioButton
            {
                Content = MacLocalizer.T(label), GroupName = "runner-play-with",
                IsChecked = choice.Equals(current, StringComparison.OrdinalIgnoreCase)
            };
            segment.Classes.Add("segment");
            segment.IsCheckedChanged += (_, _) =>
            {
                if (segment.IsChecked != true || choice.Equals(current, StringComparison.OrdinalIgnoreCase)) return;
                current = choice;
                var problem = ApplyLaunchChoice(entry, choice, MacGameSettings.FilePath(profile, _catalog.Extras(profile)));
                Hint(choice);
                if (problem != null) RunnerPagePlayWithHint.Text = MacLocalizer.T("Not saved: " + problem);
            };
            RunnerPagePlayWithBar.Children.Add(segment);
        }
        Hint(current);
    }

    // ---- More: the rarely needed actions, in a menu ------------------------------------------------------------

    private void RunnerPageMore_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || sender is not Control anchor) return;
        var idle = _launchCts == null && _installCts == null;
        var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
        void Item(string header, bool enabled, EventHandler<RoutedEventArgs> click, string? tip = null)
        {
            var item = new MenuItem { Header = MacLocalizer.T(header), IsEnabled = enabled };
            if (tip != null) ToolTip.SetTip(item, MacLocalizer.T(tip));
            item.Click += click;
            menu.Items.Add(item);
        }
        if (_catalog.Extras(profile).Tool is { } tool && _catalog.IsInstalled(profile) && _catalog.ToolInstalled(profile))
            Item(tool.ReinstallLabel != "" ? tool.ReinstallLabel : tool.Label, idle, RunnerPageTool_Click, tool.Hint);
        if (MacGameSettings.PreparesRecentPipelines(profile) && _catalog.IsInstalled(profile))
            Item("Prepare recent pipelines", idle, RunnerPageRecent_Click,
                "Builds the Metal pipelines you used in earlier play again, with your current settings, then quits. Useful after a cache reset or an update: the first minutes of play get smoother. Takes several minutes.");
        if (BenchButton.IsVisible)
            Item(BenchButton.Content as string ?? "Benchmark", BenchButton.IsEnabled, Bench_Click);
        if (!string.IsNullOrWhiteSpace(profile.GitUrl))
            Item("Open on GitHub", true, RunnerPageGitHub_Click);
        Item("Show in Finder", true, RunnerPageFolder_Click);
        if (MacRunnerUninstall.CanUninstall(profile))
        {
            menu.Items.Add(new Separator());
            Item("Uninstall…", idle, RunnerPageUninstall_Click,
                "Removes this runner's source and build. Your saves, data and settings stay; a copy you added yourself is never touched.");
        }
        menu.ShowAt(anchor);
    }

    // ---- Advanced: the launch options editor, borrowed from Settings while the runner page shows ----------------

    /// <summary>Moves the launch options editor into the runner page's Advanced section for an installed runner
    /// (its runner picker hidden: the page is the runner), or back to Settings for anything else.</summary>
    private void PlaceLaunchOptions(RunnerProfile? onPage)
    {
        var here = onPage != null && !onPage.IsCustom && _catalog.IsInstalled(onPage);
        RunnerPageAdvanced.IsVisible = onPage != null && !onPage.IsCustom;
        var content = (LaunchOptionsCard.Child ?? RunnerPageAdvancedHost.Child) as Control;
        if (content == null) return;   // in a pop-up right now
        LaunchOptionsCard.Child = RunnerPageAdvancedHost.Child = null;
        if (here)
        {
            _launchOptionsTarget = onPage;
            LoadLaunchOptionsEditor();
            RunnerPageAdvancedHost.Child = content;
        }
        else LaunchOptionsCard.Child = content;
        LaunchOptionsRunnerLabel.IsVisible = LaunchOptionsRunnerBox.IsVisible = !here;
        RunnerPageAdvancedHost.IsVisible = here;
    }
}
