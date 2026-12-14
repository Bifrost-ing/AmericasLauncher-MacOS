// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.IO.Compression;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Controls;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Save page, Backups tab (the Windows launcher's Save Backup, on the Mac in 3.4.0). Looks in the saves folder of every
/// installed runner (in its Wine prefix) and in folders the player added, reads each save's header
/// (<see cref="SaveScanner"/>) and picks the best save: the most story progress, then the newest (or the other way
/// round). The automatic backup copies that save into one of 10 backup slots (<see cref="SaveBackupStore"/>): when the
/// launcher starts, every few minutes while it is open, and a few seconds after a game closes. A save that has not
/// changed is not backed up again. Back up, Restore, Lock and Delete do the same by hand.
/// </summary>
public partial class MainWindow
{
    /// <summary>A place saves are looked for: a runner's saves folder, or a folder the player added.</summary>
    private sealed record BackupSource(string Label, string? Saves, string Hint, bool Custom, string? CustomPath = null);

    private sealed record ScannedSource(BackupSource Source, SaveScanner.SaveSummary? Summary, string? Error)
    {
        public bool HasSaves => Summary?.HasSaves == true;
    }

    private static readonly int[] SaveBackupIntervals = { 5, 10, 15, 30, 60, 0 };
    private static readonly TimeSpan SaveBackupStartDelay = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan SaveBackupAfterGameDelay = TimeSpan.FromSeconds(8);

    internal static string SaveBackupRoot => Path.Combine(Paths.Root, "save-backups");

    private SaveBackupStore? _saveBackupStore;
    private SaveBackupStore BackupStore => _saveBackupStore ??= new SaveBackupStore(SaveBackupRoot);

    /// <summary>One backup or restore at a time: the automatic backup waits for nothing, a button waits its turn.</summary>
    private readonly SemaphoreSlim _saveBackupGate = new(1, 1);
    private DispatcherTimer? _saveBackupTimer;
    private DispatcherTimer? _saveBackupSoon;
    private List<ScannedSource> _saveBackupScanned = new();
    private string _saveBackupStatus = "";
    private DateTime? _saveBackupLastCheck;
    private bool _saveRestoring;

    /// <summary>Saves folder -> its fingerprint when it was last backed up (or found unchanged), so an idle check reads nothing.</summary>
    private readonly ConcurrentDictionary<string, SaveScanner.Fingerprint> _saveBackupSeen = new(StringComparer.Ordinal);

    // ---- Sources ------------------------------------------------------------------------------------------------

    /// <summary>The VIctory home of a runner in its Wine prefix (where data/TITLE_ID/saves is made).</summary>
    private string VictoryHomeOf(RunnerProfile p) =>
        MacVictoryFolders.VictoryHome(Path.Combine(RunnerService.SourceDir(p), _catalog.Extras(p).WinePrefix), MacVictoryFolders.DataName(p.Id));

    /// <summary>A runner's saves folder, or null before its game has made one.</summary>
    private string? SavesFolderOf(RunnerProfile p) =>
        _catalog.Extras(p).WinePrefix is { Length: > 0 } ? MacVictoryFolders.FindSaves(VictoryHomeOf(p)) : null;

    private BackupSource SourceOf(RunnerProfile p) =>
        new(p.Name, SavesFolderOf(p), Path.Combine(VictoryHomeOf(p), "data"), false);

    private List<BackupSource> SaveBackupSources()
    {
        var list = SaveRunners().Select(SourceOf).ToList();
        foreach (var folder in _config.SaveBackupFolders)
            list.Add(new BackupSource(CustomFolderLabel(folder), ResolveSavesFolder(folder), folder, true, folder));
        // Two entries can share a folder (an added folder that is a runner's): each saves folder is listed once.
        var seen = new HashSet<string>(StringComparer.Ordinal);
        return list.Where(s => s.Saves == null || seen.Add(Path.GetFullPath(s.Saves))).ToList();
    }

    private static string CustomFolderLabel(string folder)
    {
        var name = Path.GetFileName(folder.TrimEnd('/'));
        return string.IsNullOrEmpty(name) ? folder : name;
    }

    /// <summary>
    /// The saves folder inside a folder the player picked: the folder itself when it is called "saves", its "saves"
    /// subfolder, data/TITLE_ID/saves inside it, or a VIctory home in a runner folder's Wine prefix. Null when none.
    /// </summary>
    internal static string? ResolveSavesFolder(string folder)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) return null;
            if (string.Equals(Path.GetFileName(folder.TrimEnd('/')), "saves", StringComparison.OrdinalIgnoreCase)) return folder;
            var direct = Path.Combine(folder, "saves");
            if (Directory.Exists(direct)) return direct;
            if (MacVictoryFolders.FindSaves(folder) is { } inData) return inData;
            foreach (var name in new[] { "victory", "macbox", "winmac" })
                foreach (var prefix in Directory.EnumerateDirectories(folder, "wineprefix*", SearchOption.AllDirectories).Take(8))
                    if (MacVictoryFolders.FindSaves(MacVictoryFolders.VictoryHome(prefix, name)) is { } inPrefix) return inPrefix;
            return null;
        }
        catch { return null; }
    }

    private static Task<List<ScannedSource>> ScanSourcesAsync(List<BackupSource> sources) => Task.Run(() =>
        sources.Select(s =>
        {
            if (s.Saves == null || !Directory.Exists(s.Saves)) return new ScannedSource(s, null, null);
            try { return new ScannedSource(s, SaveScanner.Scan(s.Saves), null); }
            catch (Exception ex) { return new ScannedSource(s, null, ex.Message); }
        }).ToList());

    /// <summary>The best save: most progress then newest ("progress"), or newest then most progress ("latest").</summary>
    private ScannedSource? PickBestSave(IEnumerable<ScannedSource> scanned)
    {
        var withSaves = scanned.Where(s => s.HasSaves).ToList();
        if (withSaves.Count == 0) return null;
        return _config.SaveBackupPick == "latest"
            ? withSaves.OrderByDescending(s => s.Summary!.SavedAtUtc).ThenByDescending(s => s.Summary!.Progress).First()
            : withSaves.OrderByDescending(s => s.Summary!.Progress).ThenByDescending(s => s.Summary!.SavedAtUtc).First();
    }

    // ---- Backing up ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Backs up one saves folder. The folder is first copied to a snapshot (again if a file changed while it was being
    /// copied), so a save the game writes at that moment is never zipped half-written. Returns a line for the status.
    /// Call it with the gate held.
    /// </summary>
    private Task<string> BackupSourceCoreAsync(BackupSource source, bool manual, string note = "") => Task.Run(() =>
    {
        var saves = source.Saves;
        if (saves == null || !Directory.Exists(saves)) return source.Label + ": no saves folder found.";

        var now = SaveScanner.Quick(saves);
        if (!manual && _saveBackupSeen.TryGetValue(saves, out var seen) && seen == now)
            return source.Label + " has not changed since the last backup.";

        var snapshot = Path.Combine(Path.GetTempPath(), "AmericasLauncher-backup-" + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            SaveScanner.Fingerprint before = default;
            var steady = false;
            for (var attempt = 0; attempt < 3 && !steady; attempt++)
            {
                if (attempt > 0) Thread.Sleep(1500);
                if (Directory.Exists(snapshot)) Directory.Delete(snapshot, true);
                before = SaveScanner.Quick(saves);
                CopyFolder(saves, snapshot);
                steady = SaveScanner.Quick(saves) == before;
            }
            if (!steady) return source.Label + " is being written by the game. The next check tries again.";

            var summary = SaveScanner.Scan(snapshot);
            if (!summary.HasSaves && summary.FileCount == 0) return source.Label + ": the saves folder is empty.";
            var hash = SaveScanner.ContentHash(snapshot);
            var result = BackupStore.Create(snapshot, source.Label, hash, summary, manual, note, saves);
            if (result.Outcome != SaveBackupStore.Outcome.AllLocked)
                _saveBackupSeen[saves] = before;
            return result.Outcome switch
            {
                SaveBackupStore.Outcome.Created => "Backed up " + source.Label + DescribeSave(summary)
                    + (result.Removed.Count > 0 ? " The oldest backup made room." : ""),
                SaveBackupStore.Outcome.Unchanged => source.Label + " is already backed up (" + result.Entry!.CreatedUtc.ToLocalTime().ToString("g") + ").",
                _ => "All " + SaveBackupStore.SlotCount + " slots are locked. Unlock or delete a backup to make room.",
            };
        }
        finally
        {
            try { if (Directory.Exists(snapshot)) Directory.Delete(snapshot, true); } catch { /* macOS clears its temp folder */ }
        }
    });

    private static string DescribeSave(SaveScanner.SaveSummary summary) => summary.HasSaves
        ? ": " + (string.IsNullOrEmpty(summary.Title) ? "save" : summary.Title) + ", " + SaveScanner.FormatProgress(summary.Progress) + "."
        : ".";

    private static void CopyFolder(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var dir in Directory.EnumerateDirectories(from, "*", SearchOption.AllDirectories))
            Directory.CreateDirectory(Path.Combine(to, Path.GetRelativePath(from, dir)));
        foreach (var file in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(to, Path.GetRelativePath(from, file));
            File.Copy(file, target, true);
            File.SetLastWriteTimeUtc(target, File.GetLastWriteTimeUtc(file));
        }
    }

    /// <summary>The automatic backup: scans every source, picks the best save and backs it up. Skipped when busy.</summary>
    private async Task AutoSaveBackupAsync(string reason)
    {
        if (!_config.SaveBackupAuto || _saveRestoring) return;
        if (!await _saveBackupGate.WaitAsync(0)) return;   // a backup is running already
        try
        {
            _saveBackupScanned = await ScanSourcesAsync(SaveBackupSources());
            _saveBackupLastCheck = DateTime.Now;
            var best = PickBestSave(_saveBackupScanned);
            var line = best == null ? "No saves found yet." : await BackupSourceCoreAsync(best.Source, manual: false);
            SetSaveBackupStatus(DateTime.Now.ToString("t") + " (" + reason + "): " + line);
        }
        catch (Exception ex)
        {
            SetSaveBackupStatus(DateTime.Now.ToString("t") + ": automatic backup failed: " + ex.Message);
        }
        finally
        {
            _saveBackupGate.Release();
        }
        if (SaveView.IsVisible && SaveBackupsTab.IsChecked == true) await RefreshSaveBackupPageAsync();
        if (SessionRunning) _ = UpdateSessionBackupAsync();
    }

    private void SetSaveBackupStatus(string text)
    {
        _saveBackupStatus = text;
        if (_saveBackupStatusText != null) _saveBackupStatusText.Text = text;
    }

    /// <summary>Runs a button's work with the gate held; says so when a backup is already running.</summary>
    private async Task RunSaveBackupActionAsync(string working, Func<Task<string>> action)
    {
        if (!await _saveBackupGate.WaitAsync(0))
        {
            SetSaveBackupStatus("A backup is running. Try again in a moment.");
            return;
        }
        try
        {
            SetSaveBackupStatus(working);
            SetSaveBackupStatus(await action());
        }
        catch (Exception ex)
        {
            SetSaveBackupStatus("Failed: " + ex.Message);
        }
        finally
        {
            _saveBackupGate.Release();
        }
        if (SaveView.IsVisible) await RefreshSaveBackupPageAsync();
    }

    // ---- Timers -------------------------------------------------------------------------------------------------

    /// <summary>Called once when the window opens: the first check soon after start, then every few minutes.</summary>
    private void StartSaveBackupTimers()
    {
        ScheduleSaveBackupSoon(SaveBackupStartDelay, "launcher started");
        RestartSaveBackupTimer();
    }

    private void RestartSaveBackupTimer()
    {
        _saveBackupTimer?.Stop();
        var minutes = _config.SaveBackupIntervalMinutes;
        if (!_config.SaveBackupAuto || minutes <= 0) return;
        if (_saveBackupTimer == null)
        {
            _saveBackupTimer = new DispatcherTimer();
            _saveBackupTimer.Tick += async (_, _) => await AutoSaveBackupAsync("every " + _config.SaveBackupIntervalMinutes + " min");
        }
        _saveBackupTimer.Interval = TimeSpan.FromMinutes(minutes);
        _saveBackupTimer.Start();
    }

    /// <summary>One check after a short wait; a second call before it fires moves it back.</summary>
    private void ScheduleSaveBackupSoon(TimeSpan delay, string reason)
    {
        _saveBackupSoon?.Stop();
        var timer = new DispatcherTimer { Interval = delay };
        timer.Tick += async (_, _) =>
        {
            timer.Stop();
            await AutoSaveBackupAsync(reason);
        };
        _saveBackupSoon = timer;
        timer.Start();
    }

    /// <summary>A game has closed (from <see cref="PlayTimeStop"/>): its last save is backed up a few seconds later.</summary>
    private void SaveBackupAfterGame() => ScheduleSaveBackupSoon(SaveBackupAfterGameDelay, "game closed");

    // ---- Page ---------------------------------------------------------------------------------------------------

    private TextBlock? _saveBackupStatusText;

    private async Task RefreshSaveBackupPageAsync()
    {
        if (_saveBackupGate.CurrentCount > 0 && !_saveRestoring)
            _saveBackupScanned = await ScanSourcesAsync(SaveBackupSources());
        var backups = await Task.Run(() => BackupStore.List());
        var best = PickBestSave(_saveBackupScanned);
        SaveAutoCardHost.Child = AutoBackupCard(best);
        SaveHistoryHost.Child = BackupsCard(backups);
        SaveSourcesHost.Child = SourcesCard(best);
    }

    private IBrush Res(string key) => (IBrush)this.FindResource(key)!;

    private static Border Card(Control content) => new() { Classes = { "settings-card" }, Child = content };

    private TextBlock CardTitle(string text) => new()
    {
        Text = text, FontSize = 16, FontWeight = FontWeight.SemiBold, Foreground = Res("Text.Heading"), VerticalAlignment = VerticalAlignment.Center,
    };

    private static Border Pill(string text, bool info = false) => new()
    {
        Classes = { "badge", info ? "info" : "muted" },
        Child = new TextBlock { Text = text },
    };

    private static Button RowButton(string text, string icon, bool enabled, Func<Task> onClick, string? tip = null)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        row.Children.Add(new Avalonia.Controls.Shapes.Path
        {
            Classes = { "icon" }, Data = Avalonia.Application.Current!.FindResource(icon) as Geometry, Width = 13, Height = 13,
            Stretch = Stretch.Uniform, VerticalAlignment = VerticalAlignment.Center
        });
        row.Children.Add(new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center });
        var b = new Button { Content = row, Classes = { "row-action" }, IsEnabled = enabled };
        if (tip != null) ToolTip.SetTip(b, tip);
        b.Click += async (_, _) => await onClick();
        return b;
    }

    private Border Divider() => new() { Height = 1, Background = Res("Border.Divider") };

    private StackPanel Labeled(string label, Control control)
    {
        var s = new StackPanel();
        s.Children.Add(new TextBlock { Text = label, Classes = { "stat-label" } });
        control.Margin = new Avalonia.Thickness(0, 6, 0, 0);
        s.Children.Add(control);
        return s;
    }

    private Control AutoBackupCard(ScannedSource? best)
    {
        var stack = new StackPanel();

        // The switch and what it does on the left, the two actions on the right
        var head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), Margin = new Avalonia.Thickness(20, 16, 20, 16) };
        var title = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        title.Children.Add(new TextBlock
        {
            Text = "Automatic backup: " + (_config.SaveBackupAuto ? "ON" : "OFF"), FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Res("Text.Heading")
        });
        title.Children.Add(new TextBlock { Text = $"Keeps your best save in {SaveBackupStore.SlotCount} backup slots.", Classes = { "card-note" }, Margin = new Avalonia.Thickness(0, 2, 0, 0) });
        head.Children.Add(title);
        var toggle = new ToggleButton
        {
            Classes = { "switch-toggle" }, IsChecked = _config.SaveBackupAuto, Content = "", VerticalAlignment = VerticalAlignment.Center,
            Margin = new Avalonia.Thickness(12, 0, 16, 0)
        };
        AutomationProperties.SetName(toggle, "Automatic backup");
        toggle.IsCheckedChanged += async (_, _) =>
        {
            if (_config.SaveBackupAuto == (toggle.IsChecked == true)) return;
            _config.SaveBackupAuto = toggle.IsChecked == true;
            _configService.Save(_config);
            RestartSaveBackupTimer();
            if (_config.SaveBackupAuto) await AutoSaveBackupAsync("turned on");
            await RefreshSaveBackupPageAsync();
        };
        Grid.SetColumn(toggle, 1);
        head.Children.Add(toggle);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        var open = new Button { Content = "Open backups folder", Classes = { "patriot-blue-button" }, Padding = new Avalonia.Thickness(16, 9) };
        open.Click += (_, _) => { Directory.CreateDirectory(SaveBackupRoot); OpenInFinder(SaveBackupRoot); };
        var now = new Button { Content = "Back up best save now", Classes = { "patriot-blue-button", "patriot-red-button" }, Padding = new Avalonia.Thickness(18, 9), IsEnabled = best != null };
        now.Click += async (_, _) =>
        {
            if (best == null) return;
            await RunSaveBackupActionAsync("Backing up " + best.Source.Label + "...", () => BackupSourceCoreAsync(best.Source, manual: true));
        };
        buttons.Children.Add(open);
        buttons.Children.Add(now);
        Grid.SetColumn(buttons, 2);
        head.Children.Add(buttons);
        stack.Children.Add(head);
        stack.Children.Add(Divider());

        // The best save right now, and the two rules
        var body = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), Margin = new Avalonia.Thickness(20, 14, 20, 10) };
        var bestStack = new StackPanel { Margin = new Avalonia.Thickness(0, 0, 20, 0), VerticalAlignment = VerticalAlignment.Center };
        bestStack.Children.Add(new TextBlock { Text = "Best save now", Classes = { "stat-label" } });
        var bestLine = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 14, FontWeight = FontWeight.SemiBold, Margin = new Avalonia.Thickness(0, 6, 0, 0), Foreground = Res("Text.Heading") };
        if (best == null)
            bestLine.Text = "No saves found yet. Start a runner and save the game once, or add a folder below.";
        else
        {
            var s = best.Summary!;
            bestLine.Text = best.Source.Label + " · " + (string.IsNullOrEmpty(s.Title) ? "untitled" : s.Title)
                + " · " + SaveScanner.FormatProgress(s.Progress) + " · saved " + s.SavedAtUtc!.Value.ToLocalTime().ToString("g");
        }
        bestStack.Children.Add(bestLine);
        body.Children.Add(bestStack);

        var pick = new ComboBox { Classes = { "modern-combo-box" }, Width = 230 };
        pick.Items.Add(new ComboBoxItem { Content = "Most progress, then newest", Tag = "progress" });
        pick.Items.Add(new ComboBoxItem { Content = "Newest, then most progress", Tag = "latest" });
        pick.SelectedIndex = _config.SaveBackupPick == "latest" ? 1 : 0;
        pick.SelectionChanged += async (_, _) =>
        {
            if (pick.SelectedItem is not ComboBoxItem { Tag: string tag } || tag == _config.SaveBackupPick) return;
            _config.SaveBackupPick = tag;
            _configService.Save(_config);
            await RefreshSaveBackupPageAsync();
        };
        var every = new ComboBox { Classes = { "modern-combo-box" }, Width = 230, IsEnabled = _config.SaveBackupAuto };
        foreach (var m in SaveBackupIntervals)
            every.Items.Add(new ComboBoxItem { Content = m == 0 ? "Only on start and after a game" : $"Every {m} minutes", Tag = m });
        every.SelectedIndex = Math.Max(0, Array.IndexOf(SaveBackupIntervals, _config.SaveBackupIntervalMinutes));
        every.SelectionChanged += (_, _) =>
        {
            if (every.SelectedItem is not ComboBoxItem { Tag: int m }) return;
            _config.SaveBackupIntervalMinutes = m;
            _configService.Save(_config);
            RestartSaveBackupTimer();
        };
        var pickBox = Labeled("Best save", pick);
        var everyBox = Labeled("Check", every);
        everyBox.Margin = new Avalonia.Thickness(12, 0, 0, 0);
        Grid.SetColumn(pickBox, 1);
        Grid.SetColumn(everyBox, 2);
        body.Children.Add(pickBox);
        body.Children.Add(everyBox);
        stack.Children.Add(body);

        var status = _saveBackupStatus;
        if (string.IsNullOrEmpty(status) && _saveBackupLastCheck is { } last) status = "Last check: " + last.ToString("t");
        _saveBackupStatusText = new TextBlock { Text = status, Classes = { "card-note" }, TextWrapping = TextWrapping.Wrap, Margin = new Avalonia.Thickness(20, 0, 20, 14) };
        stack.Children.Add(_saveBackupStatusText);
        return Card(stack);
    }

    private Control SourcesCard(ScannedSource? best)
    {
        var stack = new StackPanel();
        var head = new DockPanel { Margin = new Avalonia.Thickness(20, 16, 14, 12) };
        var add = RowButton("Add folder", "Icon.Folder", true, AddSaveBackupFolderAsync,
            "Add a saves folder the launcher does not know, e.g. a copy on another disk");
        DockPanel.SetDock(add, Dock.Right);
        head.Children.Add(add);
        head.Children.Add(CardTitle("Saves found"));
        stack.Children.Add(head);

        foreach (var s in _saveBackupScanned.Where(s => s.Source.Saves != null || s.Source.Custom))
        {
            stack.Children.Add(Divider());
            stack.Children.Add(SourceRow(s, ReferenceEquals(s, best)));
        }

        var missing = _saveBackupScanned.Where(s => s.Source.Saves == null && !s.Source.Custom).Select(s => s.Source.Label).ToList();
        if (missing.Count > 0 || _saveBackupScanned.Count == 0)
        {
            stack.Children.Add(Divider());
            var note = new TextBlock
            {
                Text = _saveBackupScanned.Count == 0 ? "No runner is installed yet." : "No saves folder yet: " + string.Join(", ", missing) + ".",
                Classes = { "card-note" }, TextWrapping = TextWrapping.Wrap, Margin = new Avalonia.Thickness(20, 12, 20, 14),
            };
            ToolTip.SetTip(note, "A runner makes its saves folder (data/TITLE_ID/saves in its Wine prefix) the first time the game saves.");
            stack.Children.Add(note);
        }
        return Card(stack);
    }

    private Control SourceRow(ScannedSource s, bool isBest)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Avalonia.Thickness(20, 12, 14, 12) };
        grid.Children.Add(new Avalonia.Controls.Shapes.Ellipse
        {
            Width = 8, Height = 8, Margin = new Avalonia.Thickness(0, 6, 14, 0), VerticalAlignment = VerticalAlignment.Top,
            Fill = Res(s.HasSaves ? "Status.Success" : s.Source.Saves == null ? "Status.Warning" : "Text.Muted"),
        });

        var text = new StackPanel();
        var line = new WrapPanel();
        line.Children.Add(new TextBlock { Text = s.Source.Label, FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Res("Text.Heading"), Margin = new Avalonia.Thickness(0, 0, 4, 0) });
        if (isBest) line.Children.Add(Pill("Best", info: true));
        if (s.Source.Custom) line.Children.Add(Pill("Added folder"));
        if (s.HasSaves)
        {
            line.Children.Add(Pill(SaveScanner.FormatProgress(s.Summary!.Progress)));
            line.Children.Add(Pill(s.Summary.SavedAtUtc!.Value.ToLocalTime().ToString("g")));
        }
        text.Children.Add(line);

        var detail = s.Error != null ? "Could not read: " + s.Error
            : s.Source.Saves == null ? "No saves folder found in " + s.Source.Hint
            : !s.HasSaves ? "No save slots in this folder yet."
            : "Last: " + (string.IsNullOrEmpty(s.Summary!.Title) ? "untitled" : s.Summary.Title) + " · "
                + s.Summary.Slots.Count + " save slot" + (s.Summary.Slots.Count == 1 ? "" : "s");
        text.Children.Add(new TextBlock
        {
            Text = detail, FontSize = 12, Margin = new Avalonia.Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap,
            Foreground = Res(s.Error != null || s.Source.Saves == null ? "Status.Warning" : "Text.Body"),
        });
        if (s.Source.Saves != null)
            text.Children.Add(new PathChip { Path = s.Source.Saves, Margin = new Avalonia.Thickness(0, 6, 0, 0) });

        var actions = new WrapPanel { Margin = new Avalonia.Thickness(-8, 6, 0, 0) };
        var saves = s.Source.Saves;
        var exists = saves != null && Directory.Exists(saves);
        actions.Children.Add(RowButton("Back up", "Icon.Save", exists,
            () => RunSaveBackupActionAsync("Backing up " + s.Source.Label + "...", () => BackupSourceCoreAsync(s.Source, manual: true))));
        actions.Children.Add(RowButton("Open folder", "Icon.Folder", exists, () => { OpenInFinder(saves!); return Task.CompletedTask; }));
        if (s.Source.Custom)
            actions.Children.Add(RowButton("Remove", "Icon.Power", true, async () =>
            {
                _config.SaveBackupFolders.RemoveAll(f => string.Equals(f, s.Source.CustomPath, StringComparison.Ordinal));
                _configService.Save(_config);
                SetSaveBackupStatus("Removed " + s.Source.Label + " from the list. Its files and backups are not touched.");
                await RefreshSaveBackupPageAsync();
            }, "Take this folder off the list. Nothing is deleted."));
        text.Children.Add(actions);
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);
        return grid;
    }

    private Control BackupsCard(List<SaveBackupStore.Entry> backups)
    {
        var stack = new StackPanel();
        var head = new DockPanel { Margin = new Avalonia.Thickness(20, 16, 20, 10) };
        var count = new TextBlock { Text = $"{backups.Count} of {SaveBackupStore.SlotCount}", Classes = { "stat-label" }, VerticalAlignment = VerticalAlignment.Center };
        DockPanel.SetDock(count, Dock.Right);
        head.Children.Add(count);
        head.Children.Add(CardTitle("Backup history"));
        stack.Children.Add(head);

        // One segment per slot: how full the rotation is, at a glance
        var meter = new UniformGrid { Rows = 1, Height = 4, Margin = new Avalonia.Thickness(18, 0, 18, 14) };
        for (var i = 0; i < SaveBackupStore.SlotCount; i++)
            meter.Children.Add(new Border { Margin = new Avalonia.Thickness(2, 0), CornerRadius = new Avalonia.CornerRadius(2), Background = Res(i < backups.Count ? "Accent.Light" : "Surface.Elevated") });
        stack.Children.Add(meter);

        if (backups.Count == 0)
        {
            var empty = new StackPanel { Margin = new Avalonia.Thickness(24, 24, 24, 32), HorizontalAlignment = HorizontalAlignment.Center };
            var t = CardTitle("No backups yet");
            t.HorizontalAlignment = HorizontalAlignment.Center;
            empty.Children.Add(t);
            empty.Children.Add(new TextBlock
            {
                Text = "The first one appears here after a runner has saved the game.", Classes = { "card-note" },
                TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, Margin = new Avalonia.Thickness(0, 4, 0, 0)
            });
            stack.Children.Add(empty);
        }
        for (var i = 0; i < backups.Count; i++)
        {
            stack.Children.Add(Divider());
            stack.Children.Add(BackupRow(i + 1, backups[i]));
        }
        return Card(stack);
    }

    private Control BackupRow(int n, SaveBackupStore.Entry e)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Avalonia.Thickness(20, 12, 14, 12) };
        grid.Children.Add(new TextBlock
        {
            Text = n.ToString(), Width = 26, FontSize = 13, FontWeight = FontWeight.SemiBold, Margin = new Avalonia.Thickness(0, 1, 6, 0),
            Foreground = Res("Text.BodyMuted"), VerticalAlignment = VerticalAlignment.Top
        });

        var text = new StackPanel();
        var line = new WrapPanel();
        line.Children.Add(new TextBlock { Text = string.IsNullOrEmpty(e.Title) ? "Untitled save" : e.Title, FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Res("Text.Heading"), Margin = new Avalonia.Thickness(0, 0, 4, 0) });
        if (e.SlotsInSave > 0) line.Children.Add(Pill(SaveScanner.FormatProgress(e.Progress)));
        line.Children.Add(Pill(e.Source));
        line.Children.Add(Pill(e.Manual ? "Manual" : "Auto"));
        if (e.Locked) line.Children.Add(Pill("Locked", info: true));
        text.Children.Add(line);

        var parts = new List<string>();
        if (e.SavedAtUtc is { } saved) parts.Add("Saved in game " + saved.ToLocalTime().ToString("g"));
        parts.Add("backed up " + e.CreatedUtc.ToLocalTime().ToString("g"));
        parts.Add(FormatBytes(e.Bytes));
        if (!string.IsNullOrEmpty(e.Note)) parts.Add(e.Note);
        text.Children.Add(new TextBlock { Text = string.Join(" · ", parts), FontSize = 12, Foreground = Res("Text.Muted"), Margin = new Avalonia.Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap });

        var actions = new WrapPanel { Margin = new Avalonia.Thickness(-8, 6, 0, 0) };
        actions.Children.Add(RowButton("Restore", "Icon.Refresh", true, () => RestoreBackupAsync(e), "Put this save back into a runner's saves folder"));
        actions.Children.Add(RowButton(e.Locked ? "Unlock" : "Lock", "Icon.Check", true, async () =>
        {
            await Task.Run(() => BackupStore.SetLocked(e, !e.Locked));
            SetSaveBackupStatus(e.Locked ? "Locked: this backup is kept when the slots fill up." : "Unlocked: this backup can make room for newer ones.");
            await RefreshSaveBackupPageAsync();
        }, e.Locked ? "Let the rotation delete this backup when the slots are full" : "Keep this backup: the rotation never deletes a locked backup"));
        actions.Children.Add(RowButton("Delete", "Icon.Warning", true, () => DeleteBackupAsync(e)));
        text.Children.Add(actions);
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);
        return grid;
    }

    private static string FormatBytes(long bytes) =>
        bytes >= 1024 * 1024 ? (bytes / 1024.0 / 1024.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " MB" : Math.Max(1, bytes / 1024) + " KB";

    // ---- Manual actions -----------------------------------------------------------------------------------------

    private async Task AddSaveBackupFolderAsync()
    {
        var folder = (await PickFolderPath(MacLocalizer.T("Choose a saves folder, a runner's data folder, or the runner folder")))?.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(folder)) return;
        if (ResolveSavesFolder(folder) == null)
        {
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Save"), MacLocalizer.T(
                "No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID/saves, or the runner folder."));
            return;
        }
        if (!_config.SaveBackupFolders.Contains(folder, StringComparer.Ordinal))
        {
            _config.SaveBackupFolders.Add(folder);
            _configService.Save(_config);
        }
        SetSaveBackupStatus("Added " + folder + ".");
        await RefreshSaveBackupPageAsync();
    }

    private async Task DeleteBackupAsync(SaveBackupStore.Entry e)
    {
        var text = MacLocalizer.T("Delete the backup \"" + (string.IsNullOrEmpty(e.Title) ? "Untitled save" : e.Title) + "\" from "
            + e.CreatedUtc.ToLocalTime().ToString("g") + "? This cannot be undone.");
        if (e.Locked) text += "\n\n" + MacLocalizer.T("This backup is locked.");
        if (!await MessageDialog.ShowAsync(this, MacLocalizer.T("Save"), text, yesNo: true)) return;
        await RunSaveBackupActionAsync("Deleting...", async () =>
        {
            await Task.Run(() => BackupStore.Delete(e));
            return "Deleted the backup from " + e.CreatedUtc.ToLocalTime().ToString("g") + ".";
        });
    }

    /// <summary>Restoring or installing a save needs the game closed and no install running.</summary>
    private bool SaveChangeBlocked => _launchCts != null || _installCts != null || _saveRestoring;

    private const string CloseGameFirst = "Close the running game and wait for an install to finish before changing saves.";

    private async Task RestoreBackupAsync(SaveBackupStore.Entry e)
    {
        if (SaveChangeBlocked)
        {
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Restore"), MacLocalizer.T(CloseGameFirst));
            return;
        }
        var zip = BackupStore.PathOf(e);
        if (!File.Exists(zip))
        {
            await RefreshSaveBackupPageAsync();
            return;
        }

        // Where to: every place that has a saves folder; the place the backup came from first.
        var targets = SaveBackupSources().Where(s => s.Saves != null && Directory.Exists(s.Saves)).ToList();
        if (targets.Count == 0)
        {
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Restore"), MacLocalizer.T(
                "No runner has a saves folder yet. Start a runner and save once, so its saves folder (data/TITLE_ID/saves) is made."));
            return;
        }
        targets = targets.OrderByDescending(s => s.Saves == e.SourcePath || s.Label == e.Source).ToList();
        var target = await PickSaveTargetAsync(MacLocalizer.T("Restore"),
            MacLocalizer.T("Restore \"" + (string.IsNullOrEmpty(e.Title) ? "Untitled save" : e.Title) + "\" into:"), targets);
        if (target == null) return;
        if (!await MessageDialog.ShowAsync(this, MacLocalizer.T("Restore"),
                MacLocalizer.T("Restore this save into " + target.Label + "?") + "\n\n"
                + MacLocalizer.T("The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install."),
                yesNo: true))
            return;
        if (SaveChangeBlocked)
        {
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Restore"), MacLocalizer.T(CloseGameFirst));
            return;
        }

        await RunSaveBackupActionAsync("Restoring into " + target.Label + "...", async () =>
        {
            // The safety backup may rotate the backup being restored away: restore from a copy of it.
            var copy = Path.Combine(Path.GetTempPath(), "AmericasLauncher-restore-" + Guid.NewGuid().ToString("N") + ".zip");
            _saveRestoring = true;
            try
            {
                File.Copy(zip, copy, true);
                var safety = await BackupSourceCoreAsync(target, manual: true, note: "Before restore");
                if (_launchCts != null || _installCts != null) return "Restore cancelled: a game or an install started. " + safety;
                await Task.Run(() => ReplaceSavesFolder(copy, target.Saves!));
                _saveBackupSeen.TryRemove(target.Saves!, out _);
                return "Restored \"" + (string.IsNullOrEmpty(e.Title) ? "save" : e.Title) + "\" into " + target.Label + ". " + safety;
            }
            finally
            {
                _saveRestoring = false;
                try { if (File.Exists(copy)) File.Delete(copy); } catch { /* macOS clears its temp folder */ }
            }
        });
    }

    /// <summary>Asks which saves folder to put a save into: one button for each, the first one first.</summary>
    private async Task<BackupSource?> PickSaveTargetAsync(string title, string question, List<BackupSource> targets)
    {
        BackupSource? picked = null;
        var win = NewDialog(title, 460, double.NaN);
        win.SizeToContent = SizeToContent.Height;
        var body = new List<Control> { new TextBlock { Text = question, FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Res("Text.Heading"), TextWrapping = TextWrapping.Wrap } };
        foreach (var t in targets)
        {
            var b = new Button
            {
                Classes = { "patriot-blue-button" }, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Avalonia.Thickness(14, 10), Margin = new Avalonia.Thickness(0, 8, 0, 0),
            };
            var content = new StackPanel();
            content.Children.Add(new TextBlock { Text = t.Label, FontWeight = FontWeight.SemiBold });
            content.Children.Add(new TextBlock { Text = t.Saves, FontSize = 11, Foreground = Res("Text.Muted"), TextTrimming = TextTrimming.CharacterEllipsis });
            b.Content = content;
            b.Click += (_, _) => { picked = t; win.Close(); };
            body.Add(b);
        }
        var cancel = DialogButton(MacLocalizer.T("Cancel"), primary: false);
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(body, cancel);
        await win.ShowDialog(this);
        return picked;
    }

    /// <summary>
    /// Puts the "saves/" folder of a save zip in place of <paramref name="saves"/>. The zip is unpacked beside it first;
    /// the current folder is kept as saves.replaced and is only swapped once the whole zip has been unpacked.
    /// </summary>
    internal static void ReplaceSavesFolder(string zipPath, string saves)
    {
        var staging = saves + "." + Guid.NewGuid().ToString("N") + ".new";
        Directory.CreateDirectory(staging);
        try
        {
            var root = Path.GetFullPath(staging) + Path.DirectorySeparatorChar;
            var files = 0;
            var buffer = new byte[81920];
            using (var zip = ZipFile.OpenRead(zipPath))
            {
                foreach (var entry in zip.Entries)
                {
                    // Some zips were made on Windows and use backslashes.
                    var name = entry.FullName.Replace('\\', '/');
                    if (!name.StartsWith("saves/", StringComparison.OrdinalIgnoreCase)) continue;
                    var relative = name["saves/".Length..];
                    if (relative.Length == 0) continue;
                    var target = Path.GetFullPath(Path.Combine(staging, relative));
                    if (!target.StartsWith(root, StringComparison.Ordinal))
                        throw new InvalidDataException("Unsafe path in the save: " + entry.FullName);
                    if (name.EndsWith('/'))
                    {
                        Directory.CreateDirectory(target);
                        continue;
                    }
                    VerifiedZip.Extract(entry, target, buffer);
                    files++;
                }
            }
            // Never delete the current saves for an empty or wrongly packed zip.
            if (files == 0) throw new InvalidDataException("The save zip has no saves folder.");
            FolderSwap.Replace(staging, saves, ".replaced", keepAside: true);
        }
        catch
        {
            if (Directory.Exists(staging)) Directory.Delete(staging, true);
            throw;
        }
    }
}
