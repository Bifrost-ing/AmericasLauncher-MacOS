// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Settings and Runners pages.</summary>
public partial class MainWindow
{
    // ---- Pickers --------------------------------------------------------------------------------------------
    // Seams for tests: each returns the chosen path, or null when the picker was cancelled.

    /// <summary>Shows a folder picker with the given title.</summary>
    internal Func<string, Task<string?>> PickFolderPath { get; set; } = null!;   // set in InitSettingsPage

    /// <summary>Shows a file picker with the given title, starting in the given folder (or null).</summary>
    internal Func<string, string?, Task<string?>> PickFilePath { get; set; } = null!;   // set in InitSettingsPage

    private async Task<string?> ShowFolderPickerAsync(string title)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = title });
        return folders.Count > 0 ? folders[0].TryGetLocalPath() : null;
    }

    private async Task<string?> ShowFilePickerAsync(string title, string? startFolder)
    {
        var options = new FilePickerOpenOptions { Title = title, AllowMultiple = false };
        if (startFolder != null)
            options.SuggestedStartLocation = await StorageProvider.TryGetFolderFromPathAsync(new Uri(startFolder));
        var files = await StorageProvider.OpenFilePickerAsync(options);
        return files.Count > 0 ? files[0].TryGetLocalPath() : null;
    }

    private void InitSettingsPage()
    {
        PickFolderPath = ShowFolderPickerAsync;
        PickFilePath = ShowFilePickerAsync;

        RunnersDirectoryList.ItemsSource = _launchProfiles;
        foreach (var id in CustomIds)
        {
            var (box, _) = CustomUi(id);
            box.Text = CustomUrl(id);
        }

        GameFolderBox.Text = _config.GameFolder;
        GameExeBox.Text = _config.GameExe;
        LauncherUpdateStatusText.Text = $"Current version: v{LauncherUpdateService.CurrentVersionString}";
        _loadingSettings = true;
        UseRecommendedToggle.IsChecked = _config.UseRecommended;
        ReviewBeforeBuildToggle.IsChecked = _config.ReviewBeforeBuild;
        ShowPreLaunchTipsToggle.IsChecked = _config.ShowPreLaunchTips;
        _loadingSettings = false;
        ApplyReviewBeforeBuild();
        UpdateCustomDirBoxes();
        UpdateFidelityFxDirBox();
        UpdateToolkitDmgBox();
        UpdateRecommendedText();

        LaunchEnvRows.ItemsSource = _envRows;
        if (_launchStore.LoadProblem != null) Log("[!] " + _launchStore.LoadProblem);
        RunnerBox.SelectionChanged += (_, _) => { UpdateRecommendedText(); UpdateGameSettings(); };
        UpdateGameSettings();
        InitRunnerPages();
        Closing += (_, _) => FlushLaunchOptionsSave();   // a launch-options edit made just before closing is saved
    }

    private bool _loadingSettings;

    // ---- Game folder / executable ---------------------------------------------------------------------------

    internal void SetGameFolder(string path)
    {
        GameFolderBox.Text = _config.GameFolder = path;
        _configService.Save(_config);
        UpdateMissingPathsBanner();
    }

    internal void SetGameExe(string path)
    {
        GameExeBox.Text = _config.GameExe = path;
        // Convenience: if no folder was chosen yet, use the exe's folder.
        if (string.IsNullOrWhiteSpace(_config.GameFolder))
            GameFolderBox.Text = _config.GameFolder = Path.GetDirectoryName(path) ?? "";
        _configService.Save(_config);
        UpdateMissingPathsBanner();
    }

    internal async Task PickGameFolderAsync()
    {
        if (await PickFolderPath("Select the game folder") is { } folder)
            SetGameFolder(folder);
    }

    internal async Task PickGameExeAsync()
    {
        var start = !string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder) ? _config.GameFolder : null;
        // No *.exe filter: a Mac has no .exe file type, and the game's executable is picked like any file.
        if (await PickFilePath("Select the game exe (Game.exe)", start) is { } file)
            SetGameExe(file);
    }

    private async void BrowseFolder_Click(object? sender, RoutedEventArgs e) => await PickGameFolderAsync();

    private async void BrowseExe_Click(object? sender, RoutedEventArgs e) => await PickGameExeAsync();

    // ---- Recommended settings ---------------------------------------------------------------------------------

    private void UseRecommended_Changed(object? sender, RoutedEventArgs e)
    {
        if (_loadingSettings) return;
        _config.UseRecommended = UseRecommendedToggle.IsChecked == true;
        _configService.Save(_config);
    }

    /// <summary>What the selected runner's project recommends for Apple Silicon, and what each setting does.</summary>
    private void UpdateRecommendedText()
    {
        if (Selected is not { } profile)
        {
            RecommendedTitleText.Text = "";
            RecommendedBodyText.Text = "";
            return;
        }

        var memoryKey = _macSettings.MemoryKeyFor(profile, MacMemory.PhysicalBytes);
        var byMemory = profile.Recommended.ContainsKey(memoryKey);
        RecommendedTitleText.Text = byMemory
            ? $"{profile.Name} — Apple Silicon, {MacMemory.ProfileLabel(memoryKey)}"
            : $"{profile.Name} — Apple Silicon";
        var preset = MacMemory.PresetFor(profile, memoryKey);
        if (preset == null)
        {
            RecommendedBodyText.Text = "This runner has no recommended settings.";
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine(preset.Summary);
        if (!string.IsNullOrWhiteSpace(preset.Args)) sb.AppendLine().AppendLine($"Arguments: {preset.Args}");
        if (preset.Env.Count == 0)
        {
            sb.AppendLine().Append("Environment variables: none.");
        }
        else
        {
            sb.AppendLine().AppendLine("Environment variables:");
            foreach (var env in preset.Env)
                sb.AppendLine($"  {env.Name} = {env.Value}").AppendLine($"      {env.Description}");
        }
        RecommendedBodyText.Text = sb.ToString().TrimEnd();
    }

    // ---- Game settings (the runner's F10 menu) ----------------------------------------------------------------

    /// <summary>The tab of the Game Settings card last picked; kept while the runner changes.</summary>
    private string _gameSettingsTab = "";

    /// <summary>The selected runner's F10 menu options, read from and written to its settings.ini: in tabs and
    /// sections like the Windows launcher's runner settings, a tile each (its name, its values, when it takes
    /// effect). The options and their descriptions come from the file's own comments; before the runner has
    /// written the file, the few main ones it is known to have.</summary>
    private void UpdateGameSettings()
    {
        GameSettingsPanel.Children.Clear();
        GameSettingsStatusText.Text = "";
        GameSettingsCard.IsVisible = false;   // a runner page shows it only for a runner with the F10 menu
        if (Selected is not { } profile) return;
        var known = MacGameSettings.For(profile);
        var path = MacGameSettings.FilePath(profile, _catalog.Extras(profile));
        if (known.Count == 0 || path is null) return;
        GameSettingsCard.IsVisible = true;
        // Only the options tried on a Mac: the title's own [untested] ones could stop it or spoil the picture
        // (Vodka macOS shows them all, as its F10 menu does, under a heading that says they are untested).
        var untested = MacGameSettings.ShowsUntested(profile);
        var hidden = MacGameSettings.HiddenIniKeys(profile);
        IReadOnlyList<GameSettingEntry> entries = MacGameSettings.ReadDescribed(path)
            .Where(e => untested || !e.Section.Equals("untested", StringComparison.OrdinalIgnoreCase))
            .Where(e => !hidden.Contains(e.Key)).ToList();
        if (entries.Count == 0)
            entries = known.Where(o => !hidden.Contains(o.Key))
                .Select(o => new GameSettingEntry("picture", o.Key, o.Label, "", o.Choices, true)).ToList();
        // The options that are launch variables now (resolution, frame-rate cap, upscaler mode...), first.
        entries = MacGameSettings.LaunchVariables(profile).Where(e => e.Key != PlayWithKey).Concat(entries).ToList();
        var values = MacGameSettings.Read(path);
        var place = MacGameSettings.PlacerFor(profile);
        var byTab = entries.GroupBy(e => place(e).Tab).ToDictionary(g => g.Key, g => g.ToList());
        var order = MacGameSettings.TabsFor(profile);
        var tabs = order.Where(byTab.ContainsKey).Concat(byTab.Keys.Except(order)).ToList();
        if (!tabs.Contains(_gameSettingsTab)) _gameSettingsTab = tabs[0];

        if (MacGameSettings.QuickSets(profile) is { Count: > 0 } sets)
            GameSettingsPanel.Children.Add(QuickSetsRow(profile, sets));
        var bar = new WrapPanel();
        var host = new ContentControl { Margin = new Thickness(0, 4, 0, 0) };
        foreach (var tab in tabs)
        {
            var segment = new RadioButton
            {
                Content = MacLocalizer.T(tab), GroupName = "game-settings-tab", IsChecked = tab == _gameSettingsTab
            };
            segment.Classes.Add("segment");
            segment.IsCheckedChanged += (_, _) =>
            {
                if (segment.IsChecked != true) return;
                _gameSettingsTab = tab;
                host.Content = GameSettingsTab(byTab[tab], values, path, place);
            };
            bar.Children.Add(segment);
        }
        var barBorder = new Border { Child = bar, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 6) };
        barBorder.Classes.Add("segment-bar");
        GameSettingsPanel.Children.Add(barBorder);
        host.Content = GameSettingsTab(byTab[_gameSettingsTab], values, path, place);
        GameSettingsPanel.Children.Add(host);
        // Where the file is matters only to someone who looks for it: the path is the tooltip, not a line of text
        GameSettingsStatusText.Text = File.Exists(path)
            ? MacLocalizer.T("Saved in the runner's settings.ini.")
            : MacLocalizer.T("Start the game once with this runner: it writes the file with every option.");
        ToolTip.SetTip(GameSettingsStatusText, path);
    }

    /// <summary>One tab of the Game Settings card: its sections, each a header over a group of rows, as in
    /// System Settings.</summary>
    private Control GameSettingsTab(List<GameSettingEntry> entries, Dictionary<string, string> values, string path,
        Func<GameSettingEntry, (string Tab, string Section)> place)
    {
        var content = new StackPanel();
        foreach (var section in entries.GroupBy(e => place(e).Section))
        {
            content.Children.Add(new TextBlock
            {
                // "Size and frame rate: launch variables, saved in…" shows as "Size and frame rate": where it is
                // saved is the launcher's business, not the player's.
                Text = MacLocalizer.T(section.Key).Split(':')[0].Trim(), FontSize = 13, FontWeight = FontWeight.SemiBold,
                Foreground = Brush.Parse("#FFFFFF"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(4, 12, 0, 6)
            });
            var rows = new StackPanel();
            foreach (var entry in section)
            {
                if (rows.Children.Count > 0)
                    rows.Children.Add(new Border { Height = 1, Background = Brush.Parse("#14FFFFFF"), Margin = new Thickness(0) });
                rows.Children.Add(GameSettingTile(entry, values, path));
            }
            content.Children.Add(new Border
            {
                Child = rows, Background = Brush.Parse("#0AFFFFFF"), BorderBrush = Brush.Parse("#12FFFFFF"),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 0)
            });
        }
        return content;
    }

    /// <summary>A row: the option's name and, under it, what it does in full; its values ("default" first) in a
    /// pop-up at the right. A pick is written at once.</summary>
    private Control GameSettingTile(GameSettingEntry entry, Dictionary<string, string> values, string path)
    {
        var tile = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(0, 10) };
        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
        tile.Children.Add(text);
        text.Children.Add(new TextBlock
        {
            Text = MacLocalizer.T(entry.Label), FontSize = 13, FontWeight = FontWeight.Medium,
            Foreground = Brush.Parse("#F2F2F7"), TextWrapping = TextWrapping.Wrap
        });
        var launch = entry.Section == MacGameSettings.LaunchSection;
        var items = new List<string> { "default" };
        items.AddRange(entry.Choices);
        var current = launch
            ? MacGameSettings.CurrentChoice(entry, LaunchVariable)
            : values.TryGetValue(entry.Key, out var v) ? v : "default";
        if (!items.Contains(current, StringComparer.OrdinalIgnoreCase)) items.Add(current);
        var box = new ComboBox
        {
            ItemsSource = items, Width = 200, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center,
            SelectedItem = items.First(i => i.Equals(current, StringComparison.OrdinalIgnoreCase))
        };
        box.Classes.Add("modern-combo-box");
        // The values by name in the chosen language ("default", "on", "fit 16:9"...); the saved value stays English.
        box.ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<string>(
            (choice, _) => new TextBlock { Text = MacLocalizer.T(choice ?? "") });
        box.SelectionChanged += (_, _) =>
        {
            if (box.SelectedItem is not string value) return;
            if (launch)
            {
                if (value.Equals(current, StringComparison.OrdinalIgnoreCase)) return;
                current = value;
                var problem = ApplyLaunchChoice(entry, value, path);
                GameSettingsStatusText.Text = problem is not null
                    ? MacLocalizer.T("Not saved: " + problem)
                    : MacLocalizer.T($"Saved: {entry.Label} = {value}");
                return;
            }
            try
            {
                MacGameSettings.Write(path, entry.Key, value);
                values[entry.Key] = value;
                GameSettingsStatusText.Text = MacLocalizer.T($"Saved: {entry.Label} = {value}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                GameSettingsStatusText.Text = MacLocalizer.T("Not saved: " + ex.Message);
            }
        };
        Grid.SetColumn(box, 1);
        tile.Children.Add(box);
        if (entry.Hint.Length > 0)   // what it does, in full: nothing cut off with "…"
            text.Children.Add(new TextBlock
            {
                Text = MacLocalizer.T(entry.Hint), FontSize = 11.5, Foreground = Brush.Parse("#98989F"),
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0)
            });
        // The page says once that changes apply at the next start; a row says so only when it is the exception.
        if (entry.Now)
            text.Children.Add(new TextBlock
            {
                Text = MacLocalizer.T("Takes effect at once"), FontSize = 11,
                Foreground = Brush.Parse("#30D158"), Margin = new Thickness(0, 3, 0, 0)
            });
        return tile;
    }

    /// <summary>Sets a launch tile's variable to <paramref name="value"/> ("default" removes it) and the variables
    /// linked to it; an F10 option it overrides goes back to default. Returns the problem when not saved.</summary>
    private string? ApplyLaunchChoice(GameSettingEntry entry, string value, string? path)
    {
        var problem = SetLaunchVariable(entry.Key, value == "default" ? null : MacGameSettings.LaunchValue(entry, value));
        foreach (var (name, linked) in MacGameSettings.LinkedValues(entry, value))
        {
            if (!name.StartsWith(MacGameSettings.IniPrefix, StringComparison.Ordinal))
                problem ??= SetLaunchVariable(name, linked);
            else if (linked != null && path != null)   // an F10 option the tile overrides (the upscaler): back to default
                try { MacGameSettings.Write(path, name[MacGameSettings.IniPrefix.Length..], linked); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { problem ??= ex.Message; }
        }
        return problem;
    }

    /// <summary>One click sets: Fastest, Balanced, Best picture and Reset, over the launch variables they name.</summary>
    private Control QuickSetsRow(RunnerProfile profile, IReadOnlyList<MacGameSettings.QuickSet> sets)
    {
        var row = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
        row.Children.Add(new TextBlock
        {
            Text = MacLocalizer.T("Quick set-up: one click picks the main options for you. You can change any of them below."),
            FontSize = 12.5, Foreground = Brush.Parse("#C7C7CF"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6)
        });
        var buttons = new WrapPanel();
        foreach (var set in sets)
        {
            var b = new Button { Content = MacLocalizer.T(set.Name), Padding = new Thickness(16, 8), Margin = new Thickness(0, 0, 8, 6) };
            b.Classes.Add("patriot-blue-button");
            ToolTip.SetTip(b, MacLocalizer.T(set.Hint));
            b.Click += async (_, _) =>
            {
                if (set.Values.Count == 0 && !await MessageDialog.ShowAsync(this, MacLocalizer.T(set.Name),
                        MacLocalizer.T("Set every option on this page back to default?"), yesNo: true))
                    return;
                string? problem = null;
                var names = set.Values.Count == 0 ? MacGameSettings.LaunchVariables(profile).SelectMany(VariablesOf) : set.Values.Keys;
                foreach (var name in names.Distinct().ToList())
                    problem ??= SetLaunchVariable(name, set.Values.TryGetValue(name, out var value) ? value : null);
                UpdateGameSettings();
                GameSettingsStatusText.Text = problem is null
                    ? MacLocalizer.T($"Saved: {MacLocalizer.T(set.Name)}") + " · " + MacLocalizer.T("Takes effect at the next start")
                    : MacLocalizer.T("Not saved: " + problem);
            };
            buttons.Children.Add(b);
        }
        row.Children.Add(buttons);
        return row;

        static IEnumerable<string> VariablesOf(GameSettingEntry e) =>
            new[] { e.Key }.Concat((e.Also ?? new Dictionary<string, IReadOnlyDictionary<string, string?>>())
                .SelectMany(a => a.Value.Keys).Where(k => !k.StartsWith(MacGameSettings.IniPrefix, StringComparison.Ordinal)));
    }

    /// <summary>The selected runner's own launch-options value of <paramref name="name"/>, or null when unset.</summary>
    private string? LaunchVariable(string name) =>
        Selected is { } p && _launchStore.Get(p.Id) is { } o && o.Env.TryGetValue(name, out var v) ? v : null;

    /// <summary>Sets (or, with null, removes) a variable of the selected runner's launch options and saves them;
    /// the Launch Options editor shows the change if it shows that runner. Returns the problem when not saved.</summary>
    private string? SetLaunchVariable(string name, string? value)
    {
        if (Selected is not { } profile) return "no runner is selected";
        FlushLaunchOptionsSave();   // an edit pending in the editor is saved first, so it is not lost
        var old = _launchStore.Get(profile.Id);
        var options = new RunnerLaunchOptions
        {
            Env = new Dictionary<string, string>(old?.Env ?? [], StringComparer.OrdinalIgnoreCase),
            ExtraArgs = old?.ExtraArgs ?? "",
        };
        if (value is null) options.Env.Remove(name);
        else options.Env[name] = value;
        _launchStore.Set(profile.Id, options);
        if (_launchStore.Save() is { } problem) return problem;
        if (_launchOptionsRunner?.Id == profile.Id) ShowLaunchOptions(profile);
        UpdateDisplayState();
        return null;
    }

    // ---- Custom runners ---------------------------------------------------------------------------------------

    private void SetCustomUrl(string id, string url)
    {
        switch (id.ToLowerInvariant())
        {
            case "custom2": _config.CustomRunner2GitUrl = url; break;
            case "custom3": _config.CustomRunner3GitUrl = url; break;
            default: _config.CustomRunnerGitUrl = url; break;
        }
    }

    private (TextBox Box, TextBlock Status) CustomUi(string id) => id.ToLowerInvariant() switch
    {
        "custom2" => (CustomRunner2UrlBox, CustomRunner2UrlStatusText),
        "custom3" => (CustomRunner3UrlBox, CustomRunner3UrlStatusText),
        _ => (CustomRunnerUrlBox, CustomRunnerUrlStatusText)
    };

    private void CustomRunnerUrlSave_Click(object? sender, RoutedEventArgs e) =>
        SaveCustomUrl((sender as Control)?.Tag as string ?? "custom");

    /// <summary>Saves the URL typed for Custom Runner <paramref name="id"/> (Settings, or the Quick Play pop-up).</summary>
    private void SaveCustomUrl(string id)
    {
        var (box, status) = CustomUi(id);
        var url = (box.Text ?? "").Trim().TrimEnd('/');
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            url = url[..^4];

        SetCustomUrl(id, url);
        _configService.Save(_config);

        var custom = _profiles.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
        if (custom != null) custom.GitUrl = url;

        status.Text = string.IsNullOrWhiteSpace(url)
            ? "Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set."
            : $"Saved: {url}";
        status.Foreground = string.IsNullOrWhiteSpace(url) ? Brush.Parse("#FFD60A") : Brush.Parse("#30D158");

        UpdateRunnerLegendAndButtons(Selected);
    }

    // ---- Runner builds ----------------------------------------------------------------------------------------

    private static readonly string[] SettingsGroups =
        { "SettingsUpdatesGroup", "SettingsGameGroup", "SettingsRunnersGroup", "SettingsLaunchOptionsGroup", "SettingsStorageGroup", "SettingsLauncherGroup" };

    /// <summary>A category in the list on the left of Settings (3.4.0): shows its page and hides the others.</summary>
    private void SettingsCategory_Checked(object? sender, RoutedEventArgs e)
    {
        if (sender is RadioButton { IsChecked: true, Tag: string name } && SettingsScroll != null) ShowSettingsGroup(name);
    }

    /// <summary>Shows one Settings page by its group name (e.g. "SettingsLaunchOptionsGroup") and ticks its category.</summary>
    internal void ShowSettingsGroup(string name)
    {
        foreach (var group in SettingsGroups)
            if (this.FindControl<Control>(group) is { } panel) panel.IsVisible = group == name;
        foreach (var cat in SettingsCategories.Children.OfType<RadioButton>())
            if (Equals(cat.Tag, name) && cat.IsChecked != true) cat.IsChecked = true;
        SettingsScroll.Offset = default;
    }

    /// <summary>Off: Launch starts the game without the "Before you launch" dialog.</summary>
    private void ShowPreLaunchTips_Changed(object? sender, RoutedEventArgs e)
    {
        if (_loadingSettings) return;
        var on = ShowPreLaunchTipsToggle.IsChecked == true;
        if (_config.ShowPreLaunchTips == on) return;
        _config.ShowPreLaunchTips = on;
        _configService.Save(_config);
    }

    private void ReviewBeforeBuild_Changed(object? sender, RoutedEventArgs e)
    {
        if (_loadingSettings) return;
        var enabled = ReviewBeforeBuildToggle.IsChecked == true;
        if (_config.ReviewBeforeBuild == enabled) return;
        _config.ReviewBeforeBuild = enabled;
        _configService.Save(_config);
        ApplyReviewBeforeBuild();
        _ = RefreshVersionAsync();
    }

    /// <summary>Off: one "Install / Update" button. On: "Update Source" (download only) and "Build".</summary>
    private void ApplyReviewBeforeBuild()
    {
        var review = _config.ReviewBeforeBuild;
        UpdateSourceButton.IsVisible = review;
        InstallButton.Content = review ? "⚙  Build" : "Install / Update";
        ToolTip.SetTip(InstallButton, review ? "Build the source that is already downloaded. The source is not updated." : null);
        UpdateRunnerLegendAndButtons(Selected);
    }

    // ---- Launch options editor ---------------------------------------------------------------------------------
    private readonly LaunchOptionsStore _launchStore = LaunchOptionsStore.Load();   // never throws
    private RunnerProfile? _launchOptionsRunner;   // the runner whose rows the editor shows
    private readonly ObservableCollection<EnvVarRow> _envRows = new();
    private bool _loadingLaunchOptions;
    private DispatcherTimer? _launchOptionsSaveTimer;

    /// <summary>
    /// Fills the runner dropdown with the installed runners and shows one runner's settings: the one a card's
    /// gear asked for, else the one already shown, else the runner selected on Launch, else the first installed.
    /// </summary>
    private void LoadLaunchOptionsEditor()
    {
        FlushLaunchOptionsSave();

        var installed = _launchProfiles.Where(p => _catalog.IsInstalled(p)).ToList();
        var requested = _launchOptionsTarget;
        _launchOptionsTarget = null;
        var target = installed.FirstOrDefault(p => p.Id == requested?.Id)
                     ?? installed.FirstOrDefault(p => p.Id == _launchOptionsRunner?.Id)
                     ?? installed.FirstOrDefault(p => p.Id == Selected?.Id)
                     ?? installed.FirstOrDefault();

        _loadingLaunchOptions = true;
        LaunchOptionsRunnerBox.ItemsSource = installed;
        LaunchOptionsRunnerBox.SelectedItem = target;
        _loadingLaunchOptions = false;

        var enabled = target != null;
        LaunchOptionsRunnerBox.IsEnabled = LaunchOptionsArgsBox.IsEnabled = enabled;
        AddEnvRowButton.IsEnabled = PasteEnvListButton.IsEnabled = RemoveAllEnvRowsButton.IsEnabled = enabled;

        if (target == null)
        {
            _launchOptionsRunner = null;
            _loadingLaunchOptions = true;
            ClearEnvRows();
            LaunchOptionsArgsBox.Text = "";
            _loadingLaunchOptions = false;
            UpdateEnvRowsEmptyText();
            SetLaunchOptionsStatus("No runners are installed yet. Install one on the Launch page first.", Brush.Parse("#A3A3AD"));
            return;
        }

        ShowLaunchOptions(target);
    }

    /// <summary>Loads one runner's saved launch options into the editor.</summary>
    private void ShowLaunchOptions(RunnerProfile profile)
    {
        _launchOptionsRunner = profile;
        var options = _launchStore.Get(profile.Id);

        _loadingLaunchOptions = true;
        ClearEnvRows();
        if (options != null)
            foreach (var (name, value) in options.Env) AddEnvRow(name, value);
        LaunchOptionsArgsBox.Text = options?.ExtraArgs ?? "";
        _loadingLaunchOptions = false;

        UpdateEnvRowsEmptyText();
        if (_launchStore.LoadProblem is { } problem)
            SetLaunchOptionsStatus(problem, Brush.Parse("#FFD60A"));
        else
            SetLaunchOptionsStatus(DescribeLaunchOptions(options), Brush.Parse("#A3A3AD"));
    }

    private void LaunchOptionsRunner_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_loadingLaunchOptions || LaunchOptionsRunnerBox.SelectedItem is not RunnerProfile profile) return;
        if (profile.Id == _launchOptionsRunner?.Id) return;
        FlushLaunchOptionsSave();   // the previous runner's last edit is saved before switching
        ShowLaunchOptions(profile);
    }

    private EnvVarRow AddEnvRow(string name = "", string value = "")
    {
        var row = new EnvVarRow { Name = name, Value = value };
        row.PropertyChanged += EnvRow_PropertyChanged;
        _envRows.Add(row);
        UpdateEnvRowsEmptyText();
        return row;
    }

    private void ClearEnvRows()
    {
        foreach (var row in _envRows) row.PropertyChanged -= EnvRow_PropertyChanged;
        _envRows.Clear();
    }

    private void UpdateEnvRowsEmptyText()
    {
        var empty = _envRows.Count == 0;
        LaunchEnvEmptyText.IsVisible = empty;
        LaunchEnvHeader.IsVisible = !empty;
    }

    private void EnvRow_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EnvVarRow.Name) or nameof(EnvVarRow.Value)) ScheduleLaunchOptionsSave();
    }

    private void LaunchOptionsArgs_TextChanged(object? sender, TextChangedEventArgs e) => ScheduleLaunchOptionsSave();

    private void AddEnvRow_Click(object? sender, RoutedEventArgs e) => AddEnvRow();

    private void RemoveEnvRow_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.Tag is not EnvVarRow row) return;
        row.PropertyChanged -= EnvRow_PropertyChanged;
        _envRows.Remove(row);
        UpdateEnvRowsEmptyText();
        ScheduleLaunchOptionsSave();
    }

    private async void RemoveAllEnvRows_Click(object? sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner is not { } profile || _envRows.Count == 0) return;
        var yes = await MessageDialog.ShowAsync(this, "Remove all variables",
            $"Remove all {_envRows.Count} environment variable(s) for {profile.Name}?", yesNo: true);
        if (!yes) return;
        ClearEnvRows();
        UpdateEnvRowsEmptyText();
        ScheduleLaunchOptionsSave();
    }

    /// <summary>Adds NAME=value lines from the clipboard; a name that already has a row gets the new value.</summary>
    private async void PasteEnvList_Click(object? sender, RoutedEventArgs e)
    {
        string text;
        try { text = Clipboard is { } clipboard ? await clipboard.TryGetTextAsync() ?? "" : ""; }
        catch { text = ""; }

        var env = LaunchOptionsService.ParseEnv(text, out var errors);
        if (env.Count == 0)
        {
            SetLaunchOptionsStatus("Nothing to paste: copy lines like NAME=value first.", Brush.Parse("#FF453A"));
            return;
        }

        // Drop empty rows left from "Add variable" so the pasted list is not split by blanks.
        foreach (var blank in _envRows.Where(r => r.Name.Trim() == "" && r.Value.Trim() == "").ToList())
        {
            blank.PropertyChanged -= EnvRow_PropertyChanged;
            _envRows.Remove(blank);
        }

        foreach (var (name, value) in env)
        {
            var existing = _envRows.FirstOrDefault(r => string.Equals(r.Name.Trim(), name, StringComparison.OrdinalIgnoreCase));
            if (existing != null) existing.Value = value;
            else AddEnvRow(name, value);
        }

        UpdateEnvRowsEmptyText();
        FlushLaunchOptionsSave(force: true);
        if (errors.Count > 0)
            SetLaunchOptionsStatus(LaunchOptionsStatusText.Text + $" Skipped {errors.Count} line(s). {errors[0]}", Brush.Parse("#FFD60A"));
    }

    /// <summary>Copies the variables as NAME=value lines (what Paste list reads), plus the extra arguments as a comment.</summary>
    private async void CopyEnvList_Click(object? sender, RoutedEventArgs e)
    {
        var rows = _envRows.Where(r => r.Name.Trim() != "").ToList();
        var args = (LaunchOptionsArgsBox.Text ?? "").Trim();
        if (rows.Count == 0 && args == "")
        {
            SetLaunchOptionsStatus("Nothing to copy yet.", Brush.Parse("#A3A3AD"));
            return;
        }

        var sb = new StringBuilder();
        if (_launchOptionsRunner != null) sb.Append("# ").Append(_launchOptionsRunner.Name).AppendLine(" launch options");
        if (args != "") sb.Append("# Extra arguments: ").AppendLine(args);
        foreach (var row in rows) sb.Append(row.Name.Trim()).Append('=').AppendLine(row.Value);

        try
        {
            if (Clipboard is { } clipboard) await clipboard.SetTextAsync(sb.ToString());
            SetLaunchOptionsStatus($"Copied {rows.Count} variable(s) to the clipboard.", Brush.Parse("#30D158"));
        }
        catch (Exception ex)
        {
            SetLaunchOptionsStatus("Could not copy: " + ex.Message, Brush.Parse("#FF453A"));
        }
    }

    /// <summary>Saves shortly after the last change, so typing does not write the file on every key.</summary>
    private void ScheduleLaunchOptionsSave()
    {
        if (_loadingLaunchOptions || _launchOptionsRunner == null) return;
        if (_launchOptionsSaveTimer == null)
        {
            _launchOptionsSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
            _launchOptionsSaveTimer.Tick += (_, _) => FlushLaunchOptionsSave(force: true);
        }
        _launchOptionsSaveTimer.Stop();
        _launchOptionsSaveTimer.Start();
    }

    /// <summary>Saves now if a save is waiting (or always, with <paramref name="force"/>).</summary>
    private void FlushLaunchOptionsSave(bool force = false)
    {
        var pending = _launchOptionsSaveTimer?.IsEnabled == true;
        _launchOptionsSaveTimer?.Stop();
        if (pending || force) SaveLaunchOptions();
    }

    /// <summary>
    /// Saves the rows that are valid. A row with a missing, invalid or repeated name is marked and left out,
    /// and the status line says why. A fully empty row is ignored.
    /// </summary>
    private void SaveLaunchOptions()
    {
        if (_launchOptionsRunner is not { } profile) return;

        var env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var problems = 0;
        string? firstProblem = null;
        for (var i = 0; i < _envRows.Count; i++)
        {
            var row = _envRows[i];
            var name = row.Name.Trim();
            var value = row.Value;   // used exactly as typed: spaces can matter in a value

            if (name == "" && value.Trim() == "") { row.Error = null; continue; }
            if (name == "") row.Error = "Add a name.";
            else if (!LaunchOptionsService.IsValidName(name)) row.Error = "A name cannot contain =.";
            else if (env.ContainsKey(name)) row.Error = "This name is already in a row above.";
            else if (LaunchOptionsService.CheckValue(value) is { } valueProblem) row.Error = valueProblem;
            else { env[name] = value; row.Error = null; continue; }

            problems++;
            firstProblem ??= $"Row {i + 1}: {row.Error}";
        }

        var options = new RunnerLaunchOptions { Env = env, ExtraArgs = (LaunchOptionsArgsBox.Text ?? "").Trim() };
        _launchStore.Set(profile.Id, options);
        if (_launchStore.Save() is { } saveError)
        {
            SetLaunchOptionsStatus("Not saved: " + saveError, Brush.Parse("#FF453A"));
            return;
        }

        UpdateDisplayState();
        var saved = "Saved. " + DescribeLaunchOptions(options);
        if (_launchStore.TakeNotice() is { } notice)
            SetLaunchOptionsStatus($"{saved} {notice}", Brush.Parse("#FFD60A"));
        else if (problems > 0)
            SetLaunchOptionsStatus($"{saved} {problems} row(s) skipped. {firstProblem}", Brush.Parse("#FFD60A"));
        else
            SetLaunchOptionsStatus(saved, Brush.Parse("#30D158"));
    }

    private static string DescribeLaunchOptions(RunnerLaunchOptions? options)
    {
        if (options is not { IsEmpty: false }) return "No launch options. It starts normally.";
        var text = $"{options.Env.Count} variable(s)";
        if (!string.IsNullOrWhiteSpace(options.ExtraArgs)) text += $", arguments: {options.ExtraArgs.Trim()}";
        return text + ".";
    }

    private void SetLaunchOptionsStatus(string text, IBrush color)
    {
        LaunchOptionsStatusText.Text = text;
        LaunchOptionsStatusText.Foreground = color;
    }

    // ---- Storage & cache --------------------------------------------------------------------------------------

    private sealed record RunnerStorageItem(RunnerProfile Profile, string Name, string SizeText, bool CanDelete,
        string CacheText = "", bool HasCache = false);

    private void UpdateCustomDirBoxes()
    {
        CustomRunnersDirBox.Text = RunnersRoot(_config.CustomRunnersDir);
        CustomCacheDirBox.Text = string.IsNullOrWhiteSpace(_config.CustomCacheDir) ? RunnerService.PipelineCacheDir : _config.CustomCacheDir;
    }

    private async void RefreshStorage_Click(object? sender, RoutedEventArgs e) => await RefreshStorageAsync();

    internal async Task RefreshStorageAsync()
    {
        // Every runner's cache, as Clear All Caches deletes them: VIctory's pipeline cache alone is 0 B for WinMac.
        var (cacheBytes, cacheDirs, items) = await Task.Run(() =>
        {
            var dirs = MacCaches.Existing().Select(c => c.Path).ToList();
            var cBytes = dirs.Sum(RunnerService.GetDirectorySize);
            var list = _launchProfiles.Select(p =>
            {
                var dir = RunnerService.SourceDir(p);
                var bytes = RunnerService.GetDirectorySize(dir);
                var exists = Directory.Exists(dir);
                var cache = exists ? MacCaches.OfRunner(dir).Sum(c => RunnerService.GetDirectorySize(c.Path)) : 0;
                return new RunnerStorageItem(p, p.Name, exists ? RunnerService.FormatBytes(bytes) : "Not installed", exists,
                    MacLocalizer.T("Cache") + " " + RunnerService.FormatBytes(cache), cache > 0);
            }).ToList();
            return (cBytes, dirs, list);
        });

        PipelineCachePathText.Text = cacheDirs.Count switch
        {
            0 => RunnerService.PipelineCacheDir,
            1 => cacheDirs[0],
            _ => string.Format(MacLocalizer.T("{0} folders, see Clear All Caches"), cacheDirs.Count)
        };
        PipelineCacheSizeText.Text = RunnerService.FormatBytes(cacheBytes);
        DeletePipelineCacheButton.IsEnabled = cacheDirs.Count > 0;
        var installed = items.Where(i => i.CanDelete).ToList();   // a runner that is not there takes no room
        RunnerStorageList.ItemsSource = installed;
        RunnerStorageEmptyText.Text = MacLocalizer.T("No runners installed yet.");
        RunnerStorageEmptyText.IsVisible = installed.Count == 0;
    }

    private void DeletePipelineCache_Click(object? sender, RoutedEventArgs e) => ClearAllCaches_Click(sender, e);

    private async void ClearAllCaches_Click(object? sender, RoutedEventArgs e)
    {
        var entries = await Task.Run(() => MacCaches.Existing()
            .Select(c => (c.Path, Size: RunnerService.GetDirectorySize(c.Path))).ToList());
        if (entries.Count == 0)
        {
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Clear All Caches"), MacLocalizer.T("There are no caches to clear."));
            return;
        }
        var list = string.Join("\n", entries.Select(c => $"•  {c.Path} ({RunnerService.FormatBytes(c.Size)})"));
        var total = RunnerService.FormatBytes(entries.Sum(c => c.Size));
        var yes = await MessageDialog.ShowAsync(this, MacLocalizer.T("Clear All Caches"),
            MacLocalizer.T($"Delete {total} of caches?\n\n{list}\n\nClose the game first. Runners, the lifted title and saves are kept. " +
                           "The next start compiles the shaders again, so it will be slow for a while."),
            yesNo: true);
        if (!yes) return;

        ClearAllCachesButton.IsEnabled = false;
        try
        {
            var failed = new List<string>();
            long freed;
            using (BeginActivity("Clearing caches"))
                freed = await Task.Run(() => MacCaches.ClearAll(failed));
            await RefreshStorageAsync();
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Clear All Caches"), failed.Count == 0
                ? MacLocalizer.T($"Cleared {RunnerService.FormatBytes(freed)} of caches.")
                : MacLocalizer.T($"Cleared {RunnerService.FormatBytes(freed)} of caches. Could not delete:\n{string.Join("\n", failed)}"));
        }
        finally
        {
            ClearAllCachesButton.IsEnabled = true;
        }
    }

    private async void ClearRunnerCache_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.Tag is not RunnerProfile profile) return;
        var dir = RunnerService.SourceDir(profile);
        var entries = await Task.Run(() => MacCaches.OfRunner(dir)
            .Select(c => (Entry: c, Size: RunnerService.GetDirectorySize(c.Path))).ToList());
        if (entries.Count == 0)
        {
            await MessageDialog.ShowAsync(this, profile.Name, MacLocalizer.T("There are no caches to clear."));
            await RefreshStorageAsync();
            return;
        }
        var list = string.Join("\n", entries.Select(c => $"•  {c.Entry.Path} ({RunnerService.FormatBytes(c.Size)})"));
        var total = RunnerService.FormatBytes(entries.Sum(c => c.Size));
        var yes = await MessageDialog.ShowAsync(this, profile.Name,
            MacLocalizer.T($"Delete {total} of {profile.Name} caches?\n\n{list}\n\nClose the game first. The runner, the game and saves are kept. " +
                           "The next start compiles the shaders again, so it will be slow for a while."),
            yesNo: true);
        if (!yes) return;

        var failed = new List<string>();
        long freed;
        using (BeginActivity(MacLocalizer.T("Clearing caches")))
            freed = await Task.Run(() => MacCaches.Clear(entries.Select(c => c.Entry), failed));
        await RefreshStorageAsync();
        await MessageDialog.ShowAsync(this, profile.Name, failed.Count == 0
            ? MacLocalizer.T($"Cleared {RunnerService.FormatBytes(freed)} of caches.")
            : MacLocalizer.T($"Cleared {RunnerService.FormatBytes(freed)} of caches. Could not delete:\n{string.Join("\n", failed)}"));
    }

    private async void DeleteRunner_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.Tag is not RunnerProfile profile) return;
        try
        {
            using (BeginActivity(MacLocalizer.T("Removing") + " " + profile.Name))
                await Task.Run(() => RunnerService.DeleteDirectorySafe(RunnerService.SourceDir(profile)));
            _config.InstalledVersions.Remove(profile.Id);
            _configService.Save(_config);
            profile.HealthState = RunnerHealthState.NotInstalled;
            if (Selected?.Id == profile.Id) UpdateRunnerLegendAndButtons(profile);
            _ = CheckAllRunnersHealthAsync();
            LoadLaunchOptionsEditor();
            await RefreshStorageAsync();
            _ = RefreshVersionAsync();
        }
        catch (Exception ex)
        {
            await MessageDialog.ShowAsync(this, "Error", $"Failed to delete {profile.Name}: {ex.Message}");
        }
    }

    private async void BrowseCustomRunnersDir_Click(object? sender, RoutedEventArgs e)
    {
        if (await PickFolderPath("Select Custom Runners Directory") is not { } folder) return;
        _config.CustomRunnersDir = folder;
        RunnerService.CustomRunnersRoot = RunnersRoot(folder);
        _configService.Save(_config);
        AfterRunnersRootChanged();
    }

    private void ResetCustomRunnersDir_Click(object? sender, RoutedEventArgs e)
    {
        _config.CustomRunnersDir = "";
        RunnerService.CustomRunnersRoot = RunnersRoot("");
        _configService.Save(_config);
        AfterRunnersRootChanged();
    }

    private void AfterRunnersRootChanged()
    {
        UpdateCustomDirBoxes();
        _ = RefreshStorageAsync();
        foreach (var p in _launchProfiles)
            p.HealthState = _catalog.IsInstalled(p) ? RunnerHealthState.UpToDate : RunnerHealthState.NotInstalled;
        UpdateRunnerLegendAndButtons(Selected);
        _ = RefreshVersionAsync();
    }

    private void UpdateFidelityFxDirBox() =>
        FidelityFxDirBox.Text = string.IsNullOrWhiteSpace(_macSettings.FidelityFxDir) ? "Not set" : _macSettings.FidelityFxDir;

    internal async Task PickFidelityFxFolderAsync()
    {
        if (await PickFolderPath("Select the folder with amd_fidelityfx_upscaler_dx12.dll") is not { } folder) return;
        _macSettings.FidelityFxDir = folder;
        _macSettings.Save();
        UpdateFidelityFxDirBox();
    }

    private async void BrowseFidelityFxDir_Click(object? sender, RoutedEventArgs e) => await PickFidelityFxFolderAsync();

    private void ResetFidelityFxDir_Click(object? sender, RoutedEventArgs e)
    {
        _macSettings.FidelityFxDir = "";
        _macSettings.Save();
        UpdateFidelityFxDirBox();
    }

    private void UpdateToolkitDmgBox()
    {
        ToolkitDmgBox.Text = string.IsNullOrWhiteSpace(_macSettings.ToolkitDmg) ? "Downloads (default)" : _macSettings.ToolkitDmg;
        Prerequisites.ToolkitDmg = _macSettings.ToolkitDmg;
    }

    internal async Task PickToolkitDmgAsync()
    {
        var downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        if (await PickFilePath("Select Apple's Game Porting Toolkit .dmg", Directory.Exists(downloads) ? downloads : null) is not { } file) return;
        if (!file.EndsWith(".dmg", StringComparison.OrdinalIgnoreCase))
        {
            Log("[!] Choose Apple's Game Porting Toolkit .dmg file.");
            return;
        }
        _macSettings.ToolkitDmg = file;
        _macSettings.Save();
        UpdateToolkitDmgBox();
    }

    private async void BrowseToolkitDmg_Click(object? sender, RoutedEventArgs e) => await PickToolkitDmgAsync();

    private void ResetToolkitDmg_Click(object? sender, RoutedEventArgs e)
    {
        _macSettings.ToolkitDmg = "";
        _macSettings.Save();
        UpdateToolkitDmgBox();
    }

    private async void BrowseCustomCacheDir_Click(object? sender, RoutedEventArgs e)
    {
        if (await PickFolderPath("Select Custom Pipeline / Shader Cache Directory") is not { } folder) return;
        _config.CustomCacheDir = folder;
        RunnerService.CustomCacheRoot = folder;
        _configService.Save(_config);
        UpdateCustomDirBoxes();
        await RefreshStorageAsync();
    }

    private async void ResetCustomCacheDir_Click(object? sender, RoutedEventArgs e)
    {
        _config.CustomCacheDir = "";
        RunnerService.CustomCacheRoot = "";
        _configService.Save(_config);
        UpdateCustomDirBoxes();
        await RefreshStorageAsync();
    }

    private async void CoolStart_Click(object? sender, RoutedEventArgs e)
    {
        var yes = await MessageDialog.ShowAsync(this, MacLocalizer.T("Start Over"),
            MacLocalizer.T("This deletes all runners with their game data and saves, the caches, the save backups and the launcher's settings. It cannot be undone.\n\nStart over?"),
            yesNo: true);
        if (!yes) return;

        try
        {
            using (BeginActivity("Starting over"))
                CoolStartReset();
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Start Over"), MacLocalizer.T("Done. The launcher is as on a first start."));
        }
        catch (Exception ex)
        {
            await MessageDialog.ShowAsync(this, "Error", "Cool Start failed: " + ex.Message);
        }
    }

    /// <summary>
    /// Deletes the launcher's own folders, the runners it installed and the default shader cache, and resets
    /// the folder settings. Folders the user picked (custom runners / cache folder) are kept: only the
    /// "sources" folder the launcher created inside a custom runners folder is deleted.
    /// </summary>
    internal void CoolStartReset()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var dirsToDelete = new List<string>
        {
            Paths.Root,
            MacPaths.DefaultRunnersRoot,             // the launcher's own runners folder
            Path.Combine(localAppData, "victory"),   // default pipeline cache (victory/cache) and its settings
            Path.Combine(localAppData, "xcl")
        };
        if (!string.IsNullOrWhiteSpace(_config.CustomRunnersDir))
            dirsToDelete.Add(Path.Combine(_config.CustomRunnersDir, "sources"));

        foreach (var dir in dirsToDelete.Distinct(StringComparer.Ordinal))
            if (Directory.Exists(dir)) RunnerService.DeleteDirectorySafe(dir);

        _config.InstalledVersions.Clear();
        _config.CustomRunnersDir = "";
        _config.CustomCacheDir = "";
        RunnerService.CustomRunnersRoot = RunnersRoot("");
        RunnerService.CustomCacheRoot = "";
        _configService.Save(_config);

        // mac-settings.json was in the deleted folder; forget what this window still holds of it.
        _macSettings.Upscaler.Clear();
        _macSettings.FidelityFxDir = "";
        _macSettings.ToolkitDmg = "";
        UpdateUpscalerState();
        UpdateMemoryState();
        UpdateRayTracingState();
        UpdateFidelityFxDirBox();
        UpdateToolkitDmgBox();

        AfterRunnersRootChanged();
    }

    // ---- Runners page ----------------------------------------------------------------------------------------

    /// <summary>The runner's repository as a web address (without ".git"), or null if it is not a valid
    /// http(s) address, e.g. a Custom Runner URL saved without "https://".</summary>
    internal static Uri? RunnerRepoUri(string? gitUrl)
    {
        var url = (gitUrl ?? "").Trim();
        if (url.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
            url = url[..^4];
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? uri
            : null;
    }

    private async void OpenRunnerGithub_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.Tag is not RunnerProfile profile) return;
        if (string.IsNullOrWhiteSpace(profile.GitUrl))
        {
            await MessageDialog.ShowAsync(this, "Runners", "No GitHub URL is set for this runner yet.");
            return;
        }
        if (RunnerRepoUri(profile.GitUrl) is not { } uri)
        {
            await MessageDialog.ShowAsync(this, "Runners",
                $"\"{profile.GitUrl}\" is not a web address. Set it in Settings > Custom Runners, starting with https://");
            return;
        }
        try
        {
            if (!await Launcher.LaunchUriAsync(uri))
                await MessageDialog.ShowAsync(this, "Error", "Could not open the browser for " + uri);
        }
        catch (Exception ex)
        {
            await MessageDialog.ShowAsync(this, "Error", "Could not open browser: " + ex.Message);
        }
    }
}
