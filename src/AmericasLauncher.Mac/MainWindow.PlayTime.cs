// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Play time (the Windows launcher's issue #740, on the Mac in 3.4.0): how long each runner has run, counted from Launch
// until the game has exited. The time is saved every minute while a runner runs, so a crash or a closed launcher loses
// at most a minute. A gap longer than two minutes between two counts (the Mac slept) counts as two minutes.
public partial class MainWindow
{
    private readonly Dictionary<string, PlayRun> _playRuns = new(StringComparer.OrdinalIgnoreCase);
    private DispatcherTimer? _playTimer;
    private Process? _caffeinate;
    private static readonly TimeSpan PlayTick = TimeSpan.FromMinutes(1);

    /// <summary>Starts counting for a runner. <paramref name="name"/> is shown on Home. <paramref name="gamePid"/> keeps the
    /// Mac awake while that process runs: a controller does not always count as activity for macOS.</summary>
    private void PlayTimeStart(string key, string name, int? gamePid)
    {
        var now = Stopwatch.GetTimestamp();
        _playRuns.TryAdd(key, new PlayRun(name, now));
        PlayTimeCount(key, now);
        KeepAwake(gamePid);
        UpdatePlayTimeViews();
        SessionStarted(key);
        if (_playTimer == null)
        {
            _playTimer = new DispatcherTimer { Interval = PlayTick };
            _playTimer.Tick += (_, _) => PlayTimeCheckpoint();
        }
        _playTimer.Start();
    }

    /// <summary>Stops counting and saves. Returns a line for the log, or null when nothing was being counted.</summary>
    private string? PlayTimeStop(string key)
    {
        if (!_playRuns.TryGetValue(key, out var run)) return null;
        PlayTimeCount(key, Stopwatch.GetTimestamp());
        _playRuns.Remove(key);
        if (_playRuns.Count == 0)
        {
            _playTimer?.Stop();
            KeepAwake(null);
        }
        SavePlayTime();
        SessionEnded(key);
        SaveBackupAfterGame();   // the game's last save is backed up a few seconds later (MainWindow.SaveBackup.cs)
        var total = _config.PlayTime.TryGetValue(key, out var entry) ? entry.Seconds : 0;
        return $"Played {FormatPlayTime(run.Seconds)} this time, {FormatPlayTime(total)} in all.";
    }

    /// <summary>caffeinate -di -w: no display or idle sleep until the game exits (or until it is stopped here).</summary>
    private void KeepAwake(int? pid)
    {
        try { if (_caffeinate is { HasExited: false }) _caffeinate.Kill(); } catch { /* already gone */ }
        _caffeinate?.Dispose();
        _caffeinate = null;
        if (pid is not { } id || !File.Exists("/usr/bin/caffeinate")) return;
        try
        {
            _caffeinate = Process.Start(new ProcessStartInfo("/usr/bin/caffeinate")
            {
                ArgumentList = { "-d", "-i", "-w", id.ToString(CultureInfo.InvariantCulture) },
                UseShellExecute = false, CreateNoWindow = true
            });
        }
        catch { /* the Mac may sleep as usual */ }
    }

    /// <summary>Adds the time since the last count to the runner's total (a long gap counts as two minutes).</summary>
    private void PlayTimeCount(string key, long now)
    {
        if (!_playRuns.TryGetValue(key, out var run)) return;
        if (!_config.PlayTime.TryGetValue(key, out var entry) || entry == null)
            _config.PlayTime[key] = entry = new PlayTimeEntry();
        entry.Seconds += run.Count(now);
        entry.Name = run.Name;
        entry.LastPlayed = DateTime.Now;
    }

    /// <summary>Every minute while a runner runs: the time so far is saved.</summary>
    private void PlayTimeCheckpoint()
    {
        if (_playRuns.Count == 0) return;
        var now = Stopwatch.GetTimestamp();
        foreach (var key in _playRuns.Keys.ToList()) PlayTimeCount(key, now);
        SavePlayTime();
    }

    private void SavePlayTime()
    {
        try { _configService.Save(_config); } catch { /* the next checkpoint tries again */ }
        UpdatePlayTimeViews();
    }

    /// <summary>"3 h 25 min", "25 min" or "less than a minute" (MacLocalizer translates the shown text).</summary>
    internal static string FormatPlayTime(long seconds)
    {
        var minutes = seconds / 60;
        var hours = minutes / 60;
        minutes %= 60;
        return hours > 0 && minutes > 0 ? string.Format(CultureInfo.InvariantCulture, "{0} h {1} min", hours, minutes)
            : hours > 0 ? string.Format(CultureInfo.InvariantCulture, "{0} h", hours)
            : minutes > 0 ? string.Format(CultureInfo.InvariantCulture, "{0} min", minutes)
            : "less than a minute";
    }

    /// <summary>The Play time card on Home: every runner that has run, the most played first.</summary>
    private void UpdatePlayTimeViews()
    {
        if (PlayTimeList == null) return;
        PlayTimeList.Children.Clear();
        var entries = _config.PlayTime.Where(p => p.Value != null && (p.Value.Seconds > 0 || _playRuns.ContainsKey(p.Key)))
            .OrderByDescending(p => p.Value.Seconds).ToList();
        PlayTimeEmptyText.IsVisible = entries.Count == 0;
        PlayTimeTotalText.Text = entries.Count == 0 ? "" : MacLocalizer.T($"In all: {FormatPlayTime(entries.Sum(p => p.Value.Seconds))}");
        var first = true;
        foreach (var (key, entry) in entries)
        {
            if (!first) PlayTimeList.Children.Add(new Border { Height = 1, Background = (IBrush)this.FindResource("Border.Divider")!, Margin = new Avalonia.Thickness(0, 10, 0, 0) });
            first = false;
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Avalonia.Thickness(0, 10, 0, 0) };
            var running = _playRuns.ContainsKey(key);
            row.Children.Add(new TextBlock
            {
                Text = string.IsNullOrWhiteSpace(entry.Name) ? key : entry.Name, FontSize = 13, FontWeight = FontWeight.SemiBold,
                Foreground = (IBrush)this.FindResource("Text.Heading")!, TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center
            });
            var last = running ? MacLocalizer.T("Running now")
                : entry.LastPlayed is { } when ? MacLocalizer.T($"Last played {when.ToString("d", CultureInfo.CurrentCulture)}") : "";
            var time = new TextBlock
            {
                Text = MacLocalizer.T(FormatPlayTime(entry.Seconds)) + (last.Length > 0 ? "  ·  " + last : ""), FontSize = 12,
                Foreground = (IBrush)this.FindResource("Text.BodyMuted")!, VerticalAlignment = VerticalAlignment.Center,
                Margin = new Avalonia.Thickness(16, 0, 0, 0)
            };
            Grid.SetColumn(time, 1);
            row.Children.Add(time);
            PlayTimeList.Children.Add(row);
        }
    }
}
