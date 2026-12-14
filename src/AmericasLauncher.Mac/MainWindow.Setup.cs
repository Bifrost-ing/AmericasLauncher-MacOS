// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>v1.9.7 on the Mac: renamable Custom Runners (pencil on the card) and Home > Quick Play.</summary>
public partial class MainWindow
{
    // ---- Custom Runners: rename (Launch page, pencil on the card) -----------------------------------------------

    private void ApplyCustomRunnerNames()
    {
        foreach (var p in _profiles.Where(p => p.IsCustom))
            if (_config.CustomRunnerNames.TryGetValue(p.Id, out var name) && !string.IsNullOrWhiteSpace(name))
                p.Name = name;
    }

    /// <summary>Gives a Custom Runner a new name (trimmed, at most 40 characters) and saves it. False when nothing changed.</summary>
    internal bool RenameRunner(RunnerProfile profile, string? name)
    {
        if (!profile.IsCustom) return false;
        name = (name ?? "").Trim();
        if (name.Length == 0) return false;
        if (name.Length > 40) name = name[..40];
        profile.Name = name;
        _config.CustomRunnerNames[profile.Id] = name;
        _configService.Save(_config);
        UpdateOneClickState();
        return true;
    }

    private async void RenameRunner_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;   // not a click on the card
        if (sender is not Button { Tag: RunnerProfile profile } || !profile.IsCustom) return;
        var name = await AskTextAsync("Rename runner", "Name for this Custom Runner:", profile.Name);
        if (name != null) RenameRunner(profile, name);
    }

    /// <summary>A small window in the launcher's colours with one text box. Null when cancelled.</summary>
    private async Task<string?> AskTextAsync(string title, string label, string initial)
    {
        var box = new TextBox { Text = initial, Classes = { "modern-text-box" }, MaxLength = 40 };
        var win = NewDialog(title, 420, 190);
        var ok = DialogButton("OK", primary: true);
        var cancel = DialogButton("Cancel", primary: false);
        ok.Click += (_, _) => win.Close(box.Text);
        cancel.Click += (_, _) => win.Close(null);
        box.KeyDown += (_, k) => { if (k.Key == Key.Enter) win.Close(box.Text); };
        win.Content = DialogLayout([Txt(label), box], ok, cancel);
        win.Opened += (_, _) => { box.Focus(); box.SelectAll(); };
        return await win.ShowDialog<string?>(this);
    }

    private static TextBlock Txt(string text, double size = 13, string color = "#C7C7CF") => new()
    {
        Text = text, FontSize = size, Foreground = Brush.Parse(color), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8)
    };

    private static Button DialogButton(string text, bool primary)
    {
        var b = new Button
        {
            Content = text,
            Classes = { "patriot-blue-button" },
            Padding = new Thickness(primary ? 22 : 18, 8),
            Margin = new Thickness(primary ? 0 : 8, 0, 0, 0)
        };
        if (!primary) b.Classes.Add("secondary-button");
        return b;
    }

    private static Window NewDialog(string title, double width, double height) => new()
    {
        Title = title, Width = width, Height = height, WindowStartupLocation = WindowStartupLocation.CenterOwner,
        Background = Brush.Parse("#18181D"), ShowInTaskbar = false, CanResize = true
    };

    private static Control DialogLayout(IEnumerable<Control> body, params Button[] buttons)
    {
        var grid = new Grid { Margin = new Thickness(20), RowDefinitions = new RowDefinitions("*,Auto") };
        var stack = new StackPanel();
        foreach (var c in body) stack.Children.Add(c);
        grid.Children.Add(stack);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        foreach (var b in buttons) bar.Children.Add(b);
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        return grid;
    }

    // ---- Home > Quick Play --------------------------------------------------------------------------------------

    private bool _oneClickUpdateReady;   // the button says "Update" (a check found something)

    /// <summary>Quick Play's main runner: first in its setup list, picked already and marked Recommended. It was
    /// VIctory Halfwave until its GitHub repository was taken down (DMCA, December 2026; see
    /// <see cref="RemovedRunnerIds"/>), then VIctory-macOS until GitHub blocked its repository too (DMCA,
    /// 3 December 2026).</summary>
    internal const string QuickPlayMainRunnerId = "macbox";

    /// <summary>Runners taken out of the list because their repositories were taken down (DMCA, December 2026):
    /// VIctory Halfwave and VIctory-macOS. A Quick Play setup that still names one says so.</summary>
    internal static readonly string[] RemovedRunnerIds = ["victory-halfwave", "victory-macos"];

    /// <summary>The runners Quick Play's setup offers: the main runner first, the rest in card order.</summary>
    internal List<RunnerProfile> QuickPlayChoices() =>
        _profiles.Where(p => p.Id == QuickPlayMainRunnerId).Concat(_profiles.Where(p => p.Id != QuickPlayMainRunnerId)).ToList();

    private RunnerProfile? OneClickProfile =>
        string.IsNullOrEmpty(_config.OneClickRunnerId) ? null : _profiles.FirstOrDefault(p => p.Id == _config.OneClickRunnerId);

    private void UpdateOneClickState()
    {
        if (OneClickInfoText == null) return;
        var p = OneClickProfile;
        var has = p != null;
        OneClickInfoText.Text = has
            ? $"Runner: {p!.Name}. Check Update, Build, then Play."
            : RemovedRunnerIds.Contains(_config.OneClickRunnerId)
                ? "This runner was removed: its GitHub repository was taken down. Set up Quick Play with another runner."
                : "Set up once: pick a runner (MacBox GDK is recommended) and its settings. After that it is just Check Update, Build and Play.";
        OneClickSetupButton.IsVisible = !has;
        OneClickCheckButton.IsVisible = OneClickBuildButton.IsVisible = OneClickPlayButton.IsVisible = has;
        OneClickCheckButton.Content = _oneClickUpdateReady ? "Update" : "Check Update";
        OneClickChangeItem.IsEnabled = OneClickDeleteItem.IsEnabled = has;
        if (!has) OneClickStatusText.Text = "";
    }

    private async void OneClickDelete_Click(object? sender, RoutedEventArgs e)
    {
        if (OneClickProfile == null) return;
        if (!await MessageDialog.ShowAsync(this, "Delete Setup",
                "Delete the Quick Play setup? Installed runners and their settings are kept.", yesNo: true)) return;
        _config.OneClickRunnerId = "";
        _configService.Save(_config);
        _oneClickUpdateReady = false;
        UpdateOneClickState();
    }

    private async void OneClickChange_Click(object? sender, RoutedEventArgs e)
    {
        if (OneClickProfile is { } p) await ShowRunnerSettingsPopupAsync(p, finishSetup: false);
    }

    /// <summary>New Setup: pick a runner, then its settings in a pop-up; Save finishes the setup.</summary>
    private async void OneClickNewSetup_Click(object? sender, RoutedEventArgs e)
    {
        if (OneClickProfile != null &&
            !await MessageDialog.ShowAsync(this, "New Setup", "Start a new setup? It replaces the current one.", yesNo: true))
            return;

        var list = new ListBox
        {
            ItemsSource = QuickPlayChoices(), Background = Brush.Parse("#141418"), Foreground = Brush.Parse("#FFFFFF"),
            BorderBrush = Brush.Parse("#34343B"), FontSize = 13, Height = 260,
            ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<RunnerProfile>((p, _) => new TextBlock
            {
                Text = p?.Id == QuickPlayMainRunnerId ? $"{p.Name}  (Recommended)" : p?.Name
            })
        };
        list.SelectedItem = QuickPlayChoices().FirstOrDefault();
        var win = NewDialog("New Setup", 460, 440);
        var next = DialogButton("Next", primary: true);
        var cancel = DialogButton("Cancel", primary: false);
        next.Click += (_, _) => { if (list.SelectedItem is RunnerProfile picked) win.Close(picked); };
        cancel.Click += (_, _) => win.Close(null);
        list.DoubleTapped += (_, _) => { if (list.SelectedItem is RunnerProfile picked) win.Close(picked); };
        win.Content = DialogLayout([Txt("1. Choose the runner for Quick Play:", 14, "#FFFFFF"), list], next, cancel);
        if (await win.ShowDialog<RunnerProfile?>(this) is { } chosen)
            await ShowRunnerSettingsPopupAsync(chosen, finishSetup: true);
    }

    /// <summary>
    /// Shows the runner's own settings (the Custom Runner card, or the Launch Options editor) in a pop-up: the controls move
    /// into it and go back when it closes. "Save" saves them, closes the pop-up and, for a new setup, finishes it.
    /// </summary>
    private async Task ShowRunnerSettingsPopupAsync(RunnerProfile profile, bool finishSetup)
    {
        Border host;
        string title;
        if (profile.IsCustom)
        {
            host = CustomRunnerCard;
            title = $"{profile.Name}: Custom Runner settings";
        }
        else
        {
            host = LaunchOptionsCard;
            title = $"{profile.Name}: Launch options";
            _launchOptionsTarget = profile;
            LoadLaunchOptionsEditor();
        }
        if (host.Child is not Control content) return;
        host.Child = null;

        var scroller = new ScrollViewer { VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, Content = content };
        var save = DialogButton(finishSetup ? "Save and finish setup" : "Save and close", primary: true);
        var cancel = DialogButton("Cancel", primary: false);
        var win = NewDialog(title, 900, 720);
        win.MinWidth = 640;
        var grid = new Grid { Margin = new Thickness(20), RowDefinitions = new RowDefinitions("*,Auto") };
        grid.Children.Add(scroller);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        bar.Children.Add(save);
        bar.Children.Add(cancel);
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        win.Content = grid;

        save.Click += async (_, _) =>
        {
            if (await SaveRunnerSettingsAsync(win, profile)) win.Close(true);
        };
        cancel.Click += (_, _) => win.Close(false);
        win.Closed += (_, _) =>
        {
            scroller.Content = null;   // the controls go back where they were
            host.Child = content;
        };
        var saved = await win.ShowDialog<bool>(this);

        if (saved && finishSetup)
        {
            _config.OneClickRunnerId = profile.Id;
            _configService.Save(_config);
            _oneClickUpdateReady = false;
            RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == profile.Id);
            UpdateOneClickState();
            OneClickStatusText.Text = "Setup saved. Press Check Update.";
        }
    }

    /// <summary>Saves what the pop-up shows; false (pop-up stays open) when something is missing.</summary>
    private async Task<bool> SaveRunnerSettingsAsync(Window popup, RunnerProfile profile)
    {
        if (profile.IsCustom)
        {
            var (box, _) = CustomUi(profile.Id);
            if (string.IsNullOrWhiteSpace(box.Text))
            {
                await MessageDialog.ShowAsync(popup, "Custom Runner", "Enter the GitHub URL of this Custom Runner first.");
                return false;
            }
            SaveCustomUrl(profile.Id);
            return true;
        }
        FlushLaunchOptionsSave();
        return true;
    }

    // Check Update / Update ------------------------------------------------------------------------------------

    private async void OneClickCheck_Click(object? sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p) return;

        if (_oneClickUpdateReady)
        {
            _oneClickUpdateReady = false;
            UpdateOneClickState();
            RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == p.Id);
            LaunchNavButton.IsChecked = true;   // the log is on the Launch page
            if (_config.ReviewBeforeBuild) UpdateSource_Click(this, new RoutedEventArgs());
            else Install_Click(this, new RoutedEventArgs());
            return;
        }

        OneClickCheckButton.IsEnabled = false;
        OneClickStatusText.Text = "Checking...";
        try
        {
            if (IsMissingCustomUrl(p))
            {
                OneClickStatusText.Text = "This Custom Runner has no GitHub URL yet. Use the gear > Change Settings.";
            }
            else
            {
                var st = await _runners.CheckForUpdateAsync(p, sourceOnly: true);
                switch (st)
                {
                    case UpdateStatus.UpToDate: OneClickStatusText.Text = "Up to date."; break;
                    case UpdateStatus.UpdateAvailable: _oneClickUpdateReady = true; OneClickStatusText.Text = "A new version is available. Press Update."; break;
                    case UpdateStatus.NotInstalled: _oneClickUpdateReady = true; OneClickStatusText.Text = "Not installed yet. Press Update to download it, then Build."; break;
                    default: OneClickStatusText.Text = "Could not check (offline or git missing)."; break;
                }
            }
        }
        catch (Exception ex)
        {
            OneClickStatusText.Text = "Could not check: " + ex.Message;
        }
        finally
        {
            OneClickCheckButton.IsEnabled = true;
            UpdateOneClickState();
        }
    }

    private void OneClickBuild_Click(object? sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p || _launchCts != null) return;   // Play is locked while a game runs
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == p.Id);
        LaunchNavButton.IsChecked = true;
        Install_Click(this, new RoutedEventArgs());   // Build with Review Before Build on, else download and build
    }

    private void OneClickPlay_Click(object? sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p || _launchCts != null) return;   // Play is locked while a game runs
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == p.Id);
        LaunchNavButton.IsChecked = true;
        Launch_Click(this, new RoutedEventArgs());
    }
}

