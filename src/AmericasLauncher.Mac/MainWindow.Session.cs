// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Controls;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// The game screen (the Windows launcher's 3.4.0, on the Mac): it covers the launcher while a game runs and holds what is
// needed during play: the session's numbers, shortcuts, the folders and the live log. "Back to launcher" leaves it for
// the pages, with a bar at the bottom that brings it back or stops the game; Play stays locked until the game closes.
// It follows the play time tracking (PlayTimeStart/PlayTimeStop), so every game the launcher starts shows up here.
public partial class MainWindow
{
    private string? _sessionKey;
    private DateTime _sessionStarted;
    private string? _sessionConsole;   // "x", "s" or "off" when the runner has the choice, set at Launch
    private bool _sessionLeft;         // the player went back to the launcher; a new game brings the screen back
    private bool _sessionStopping;
    private bool _sessionLogFollows = true;
    private DispatcherTimer? _sessionTimer;

    /// <summary>Called once from the constructor: the game screen's log follows new lines while it is at its end.</summary>
    private void InitSession()
    {
        SessionLogBox.PropertyChanged += (_, e) =>
        {
            if (e.Property == TextBox.TextProperty && _sessionLogFollows) SessionLogBox.CaretIndex = SessionLogBox.Text?.Length ?? 0;
        };
        UpdatePlayTimeViews();
        Opened += (_, _) => StartSaveBackupTimers();
    }

    /// <summary>True while a game started here runs (the game screen or the bar is shown).</summary>
    internal bool SessionRunning => _sessionKey != null;

    private void SessionStarted(string key)
    {
        _sessionKey = key;
        _sessionStarted = DateTime.UtcNow;
        _sessionLeft = false;
        _sessionStopping = false;
        SessionStatusText.Text = "";
        SetSessionArt();
        UpdateSessionDetails();
        UpdateSessionVisibility();
        if (_sessionTimer == null)
        {
            _sessionTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _sessionTimer.Tick += (_, _) => UpdateSessionClock();
        }
        _sessionTimer.Start();
        UpdateSessionClock();
        Dispatcher.UIThread.Post(() => SessionLogBox.CaretIndex = SessionLogBox.Text?.Length ?? 0, DispatcherPriority.Loaded);
    }

    private void SessionEnded(string key)
    {
        if (_sessionKey != key) return;
        _sessionKey = null;
        _sessionLeft = false;
        _sessionStopping = false;
        _sessionConsole = null;
        _sessionTimer?.Stop();
        UpdateSessionVisibility();
    }

    private void UpdateSessionVisibility()
    {
        var running = _sessionKey != null;
        var shown = running && !_sessionLeft;
        SessionView.IsVisible = shown;
        MainArea.IsVisible = !shown;   // hidden, not disabled: the pages keep their state and cannot be tabbed into
        NowPlayingBar.IsVisible = running && _sessionLeft;
        UpdatePlayLocks();
        // The focus goes to the harmless button: a Return meant for the game must never stop it.
        if (shown) Dispatcher.UIThread.Post(() => SessionLeaveButton.Focus(), DispatcherPriority.Loaded);
    }

    // ---- What is running ------------------------------------------------------------------------------------------

    private RunnerProfile? SessionProfile(string key) =>
        _launchProfile?.Id == key ? _launchProfile : _profiles.FirstOrDefault(p => string.Equals(p.Id, key, StringComparison.OrdinalIgnoreCase));

    private string SessionName(string key) =>
        _playRuns.TryGetValue(key, out var run) ? run.Name : SessionProfile(key)?.Name ?? key;

    private string SessionRunnerFolder(string key) =>
        SessionProfile(key) is { } profile ? RunnerService.SourceDir(profile) : "";

    private string? SessionVersion(string key) => SessionProfile(key) is { } profile ? BuiltVersion(profile) : null;

    private string? SessionConsoleText() => _sessionConsole switch
    {
        "x" => "Xbox Series X",
        "s" => "Xbox Series S",
        _ => null
    };

    /// <summary>The saves folder of the running runner (in its Wine prefix), or null before the game made one.</summary>
    private string? SessionSaves(string key) =>
        SessionProfile(key) is { } profile ? SavesFolderOf(profile) : null;

    private void UpdateSessionDetails()
    {
        if (_sessionKey is not { } key) return;
        SessionNameText.Text = SessionName(key);
        var version = SessionVersion(key);
        SessionInfoText.Text = string.Join("  ·  ", new[] { version, SessionConsoleText() }.Where(s => !string.IsNullOrEmpty(s)));
        SessionInfoText.IsVisible = SessionInfoText.Text.Length > 0;
        SessionStopButton.IsEnabled = !_sessionStopping;
        NowPlayingStopButton.IsEnabled = !_sessionStopping;
        SessionStopButton.Content = _sessionStopping ? "Stopping…" : "Stop game";

        var folder = SessionRunnerFolder(key);
        var saves = SessionSaves(key);
        SessionSettingsTile.IsVisible = Selected?.Id == key && GameSettingsCard.IsVisible;
        SessionRunnerTile.IsVisible = Directory.Exists(folder);
        SessionGameTile.IsVisible = Directory.Exists(_config.GameFolder);
        SessionSavesTile.IsVisible = saves != null && Directory.Exists(saves);
        SessionBackupTile.IsVisible = SessionSavesTile.IsVisible;
        BuildSessionDetails(version, folder, saves);
        _ = UpdateSessionBackupAsync();
        SessionTipText.Text = "Tip: WinMac has its own menu inside the game (F10). Settings changed here apply the next time the game starts.";
    }

    private void UpdateSessionClock()
    {
        if (_sessionKey is not { } key) return;
        var elapsed = DateTime.UtcNow - _sessionStarted;
        SessionElapsedText.Text = $"{(int)elapsed.TotalHours:0}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
        var total = _config.PlayTime.TryGetValue(key, out var entry) ? entry.Seconds : 0;
        SessionTotalText.Text = MacLocalizer.T(FormatPlayTime(Math.Max(total, (long)elapsed.TotalSeconds)));
        SessionStartedText.Text = _sessionStarted.ToLocalTime().ToString("t");
        NowPlayingNameText.Text = SessionName(key);
        NowPlayingTimeText.Text = SessionElapsedText.Text;
        // The folders a first run creates are picked up within a few seconds.
        if ((int)elapsed.TotalSeconds % 10 == 5) UpdateSessionDetails();
    }

    private void BuildSessionDetails(string? version, string folder, string? saves)
    {
        SessionDetailsPanel.Children.Clear();
        void Row(string label, string? value, bool isPath = false)
        {
            if (string.IsNullOrEmpty(value)) return;
            var row = new StackPanel { Margin = new Avalonia.Thickness(0, 10, 0, 0) };
            row.Children.Add(new TextBlock { Text = MacLocalizer.T(label), Classes = { "stat-label" } });
            if (isPath) row.Children.Add(new PathChip { Path = value, Margin = new Avalonia.Thickness(0, 4, 0, 0) });
            else row.Children.Add(new TextBlock
            {
                Text = value, FontSize = 13, Margin = new Avalonia.Thickness(0, 2, 0, 0), TextWrapping = TextWrapping.Wrap,
                Foreground = (IBrush)this.FindResource("Text.Heading")!
            });
            SessionDetailsPanel.Children.Add(row);
        }
        Row("Version", version);
        Row("Console", SessionConsoleText());
        Row("Runner folder", Directory.Exists(folder) ? folder : null, isPath: true);
        Row("Game folder", Directory.Exists(_config.GameFolder) ? _config.GameFolder : null, isPath: true);
        Row("Saves folder", saves, isPath: true);
    }

    /// <summary>When the saves were last backed up, read off the newest backup.</summary>
    private async Task UpdateSessionBackupAsync()
    {
        DateTime? newest = null;
        try { newest = await Task.Run(() => BackupStore.List().Select(e => (DateTime?)e.CreatedUtc).Max()); }
        catch { /* shown as none */ }
        SessionBackupText.Text = newest is { } when
            ? when.ToLocalTime().ToString(when.ToLocalTime().Date == DateTime.Today ? "t" : "d")
            : MacLocalizer.T("None yet");
    }

    /// <summary>The game's picture (xbs_splash.png in the Game Folder), else the launcher's own art.</summary>
    private void SetSessionArt()
    {
        var art = QuickPlayImage.Source;
        SessionArt.Source = art;
        NowPlayingArt.Source = art;
    }

    // ---- One game at a time ---------------------------------------------------------------------------------------

    /// <summary>While a game runs every Play is locked. The Launch button stays live when it is the running game's own Stop.</summary>
    private void UpdatePlayLocks()
    {
        var running = _launchCts != null;
        OneClickPlayButton.IsEnabled = !running;
        ToolTip.SetTip(OneClickPlayButton, running ? "Stop the running game before starting another one." : null);
    }

    // ---- Log ------------------------------------------------------------------------------------------------------

    private void SessionInput_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        SessionSend();
    }

    private void SessionSend_Click(object? sender, RoutedEventArgs e) => SessionSend();

    private void SessionSend()
    {
        var text = SessionInputBox.Text ?? "";
        SessionInputBox.Text = "";
        if (_sendLogInput != null)
        {
            SessionStatusText.Text = "";
            Log($"> {text}");
            _sendLogInput(text);
        }
        else SessionStatusText.Text = "The game is not waiting for any input.";
    }

    /// <summary>Copies the log; with Option held, saves it to a file in Downloads instead.</summary>
    private async void SessionExport_Click(object? sender, RoutedEventArgs e)
    {
        var text = LogBox.Text ?? "";
        try
        {
            if (Clipboard is { } clipboard) await clipboard.SetTextAsync(text);
            var file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads",
                $"americas-launcher-log-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
            await File.WriteAllTextAsync(file, text);
            SessionStatusText.Text = MacLocalizer.T($"Log copied and saved to {file}");
        }
        catch (Exception ex) { SessionStatusText.Text = MacLocalizer.T($"Could not save the log: {ex.Message}"); }
    }

    // ---- Actions --------------------------------------------------------------------------------------------------

    private void SessionStop_Click(object? sender, RoutedEventArgs e)
    {
        if (_sessionKey == null || _sessionStopping) return;
        _sessionStopping = true;
        UpdateSessionDetails();
        StopGame();
    }

    private void SessionLeave_Click(object? sender, RoutedEventArgs e)
    {
        _sessionLeft = true;
        UpdateSessionVisibility();
    }

    private void SessionReturn_Click(object? sender, RoutedEventArgs e)
    {
        _sessionLeft = false;
        UpdateSessionDetails();
        UpdateSessionVisibility();
    }

    private void SessionSettings_Click(object? sender, RoutedEventArgs e)
    {
        if (_sessionKey is not { } key) return;
        // The card is on the runner's page, which the game screen covers: leave the game screen (the game keeps
        // running, the bar brings it back), open that page and scroll to the card once it is laid out.
        _sessionLeft = true;
        UpdateSessionVisibility();
        try { ShowPage("RunnerView:" + key); }
        catch (ArgumentException) { return; }
        Dispatcher.UIThread.Post(() => GameSettingsCard.BringIntoView(), DispatcherPriority.Loaded);
    }

    private async void SessionBackup_Click(object? sender, RoutedEventArgs e)
    {
        if (_sessionKey is not { } key || SessionProfile(key) is not { } profile || SourceOf(profile) is not { } source) return;
        SessionBackupTile.IsEnabled = false;
        await RunSaveBackupActionAsync("Backing up " + source.Label + "...", () => BackupSourceCoreAsync(source, manual: true));
        SessionStatusText.Text = MacLocalizer.T(_saveBackupStatus);
        SessionBackupTile.IsEnabled = true;
        _ = UpdateSessionBackupAsync();
    }

    private void SessionSaves_Click(object? sender, RoutedEventArgs e) => OpenSessionFolder(_sessionKey is { } k ? SessionSaves(k) : null);
    private void SessionRunnerFolder_Click(object? sender, RoutedEventArgs e) => OpenSessionFolder(_sessionKey is { } k ? SessionRunnerFolder(k) : null);
    private void SessionGameFolder_Click(object? sender, RoutedEventArgs e) => OpenSessionFolder(_config.GameFolder);

    private void OpenSessionFolder(string? folder)
    {
        if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder)) OpenInFinder(Path.GetFullPath(folder));
        else SessionStatusText.Text = "That folder does not exist yet.";
    }
}
