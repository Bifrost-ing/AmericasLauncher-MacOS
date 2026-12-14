// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using AmericasLauncher.Mac;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Launcher updates on the Mac (the original launcher's Check for Updates and Auto Update, v1.9.12): releases
/// come from JzM1ckey/AmericasLauncher-MacOS (see <see cref="MacLauncherUpdater"/>). With Auto Update on, a new
/// version is installed as soon as the launcher opens; off, the title bar and Settings show that one is ready.
/// </summary>
public partial class MainWindow
{
    /// <summary>The client update checks and downloads use (tests route every client to a refusing proxy).</summary>
    internal static HttpClient UpdateHttp { get; } = new() { Timeout = TimeSpan.FromMinutes(5) };

    private MacUpdate? _launcherUpdate;

    private static Version CurrentVersion =>
        Version.TryParse(LauncherUpdateService.CurrentVersionString, out var v) ? v : new Version(0, 0, 0);

    private void InitLauncherUpdates()
    {
        _loadingSettings = true;
        AutoUpdateToggle.IsChecked = _config.AutoUpdate;
        _loadingSettings = false;
        AutoUpdateToggle.Content = _config.AutoUpdate ? "Auto Update: ON" : "Auto Update: OFF";
        Opened += async (_, _) => await StartupUpdateCheckAsync();
    }

    private void AutoUpdate_Changed(object? sender, RoutedEventArgs e)
    {
        if (_loadingSettings) return;
        _config.AutoUpdate = AutoUpdateToggle.IsChecked == true;
        _configService.Save(_config);
        AutoUpdateToggle.Content = _config.AutoUpdate ? "Auto Update: ON" : "Auto Update: OFF";
    }

    private void ShowLauncherUpdate(MacUpdate? update)
    {
        _launcherUpdate = update;
        TitleUpdateText.IsVisible = update != null;
        SettingsUpdateDot.IsVisible = update != null && !_sidebarCollapsed;
        SettingsRailDot.IsVisible = update != null && _sidebarCollapsed;
        OpenReleaseButton.IsVisible = update != null;
        OpenReleaseButton.Content = update?.ZipUrl != null ? "Update Now" : "Open Release";
        // Two or more feature releases behind (3.2 -> 3.4), or a whole major version: a red warning (3.4.0).
        var veryOld = update != null && LauncherAge.IsVeryOld(LauncherUpdateService.CurrentVersionString, MacTagVersion(update.Tag));
        LauncherVeryOldNotice.IsVisible = veryOld;
        TitleUpdateText.Foreground = (Avalonia.Media.IBrush)this.FindResource(veryOld ? "Status.Danger" : "Accent.Gold")!;
    }

    /// <summary>"mac-3.4.0" -> "3.4.0": the Mac release tags carry a prefix.</summary>
    internal static string MacTagVersion(string tag) =>
        tag.StartsWith("mac-", StringComparison.OrdinalIgnoreCase) ? tag[4..] : tag;

    /// <summary>On opening: looks for a new version (twice, a few seconds apart, as the network may not be up
    /// yet); with Auto Update on, installs it. Problems go to the status line and update.log only.</summary>
    private async Task StartupUpdateCheckAsync()
    {
        for (var attempt = 1; attempt <= 2; attempt++)
        {
            try
            {
                var update = await MacLauncherUpdater.CheckAsync(UpdateHttp, CurrentVersion);
                ShowLauncherUpdate(update);
                if (update == null) return;
                LauncherUpdateStatusText.Text = $"Update available: {update.Tag} (current: v{LauncherUpdateService.CurrentVersionString}).";
                if (_config.AutoUpdate) await InstallLauncherUpdateAsync(update, banner: true);
                return;
            }
            catch (Exception ex)
            {
                LauncherUpdateService.LogProblem($"startup update check failed (attempt {attempt}): " + ex.Message);
                if (attempt == 2) { LauncherUpdateStatusText.Text = "Could not check for updates: " + ex.Message; return; }
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }

    private async void CheckLauncherUpdate_Click(object? sender, RoutedEventArgs e)
    {
        CheckLauncherUpdateButton.IsEnabled = false;
        LauncherUpdateStatusText.Text = "Checking for updates...";
        try
        {
            var update = await MacLauncherUpdater.CheckAsync(UpdateHttp, CurrentVersion);
            ShowLauncherUpdate(update);
            LauncherUpdateStatusText.Text = update == null
                ? $"You are up to date (v{LauncherUpdateService.CurrentVersionString})."
                : $"Update available: {update.Tag} (current: v{LauncherUpdateService.CurrentVersionString}).";
        }
        catch (Exception ex)
        {
            LauncherUpdateService.LogProblem("update check failed: " + ex.Message);
            LauncherUpdateStatusText.Text = "Could not check for updates: " + ex.Message;
        }
        finally { CheckLauncherUpdateButton.IsEnabled = true; }
    }

    private async void OpenRelease_Click(object? sender, RoutedEventArgs e)
    {
        if (_launcherUpdate is not { } update) return;
        if (update.ZipUrl == null)
        {
            OpenUrl(update.ReleaseUrl);
            return;
        }
        await InstallLauncherUpdateAsync(update, banner: false);
    }

    /// <summary>Downloads and installs <paramref name="update"/>, then quits so the swap can run. Outside an app
    /// bundle (dotnet run) it only says so.</summary>
    private async Task InstallLauncherUpdateAsync(MacUpdate update, bool banner)
    {
        var bundle = MacLauncherUpdater.BundleOf(Environment.ProcessPath);
        if (bundle == null)
        {
            LauncherUpdateStatusText.Text = $"Update {update.Tag} found, but the launcher is not running from its app, so it cannot replace itself.";
            return;
        }
        if (update.ZipUrl == null)
        {
            LauncherUpdateStatusText.Text = $"Update {update.Tag} found, but its download is not ready yet.";
            LauncherUpdateService.LogProblem($"auto update: {update.Tag} has no zip asset yet");
            return;
        }
        OpenReleaseButton.IsEnabled = false;
        CheckLauncherUpdateButton.IsEnabled = false;
        if (banner)
        {
            AutoUpdateBannerText.Text = $"Updating to {update.Tag}... the launcher restarts by itself.";
            AutoUpdateBanner.IsVisible = true;
        }
        try
        {
            using var swap = await MacLauncherUpdater.ApplyAsync(UpdateHttp, update, bundle, Environment.ProcessId, msg =>
            {
                LauncherUpdateStatusText.Text = msg;
                if (banner) AutoUpdateBannerText.Text = $"Updating to {update.Tag}: {msg}";
            });
            if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime life) life.Shutdown();
            else Close();
        }
        catch (Exception ex)
        {
            LauncherUpdateService.LogProblem($"update to {update.Tag} failed: " + ex.Message);
            LauncherUpdateStatusText.Text = "Update failed: " + ex.Message;
            AutoUpdateBanner.IsVisible = false;
            OpenReleaseButton.IsEnabled = true;
            CheckLauncherUpdateButton.IsEnabled = true;
        }
    }

    private static void OpenUrl(string url)
    {
        if (string.IsNullOrEmpty(url)) return;
        try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("/usr/bin/open") { ArgumentList = { url }, UseShellExecute = false }); }
        catch { /* the link is also on the Github Page */ }
    }
}
