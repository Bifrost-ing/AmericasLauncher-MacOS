// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Launch page actions for Mac runners: install / update / build, launch / stop, versions and colours.</summary>
public partial class MainWindow
{
    /// <summary>The checks run before an install. A seam for tests.</summary>
    internal MacPrerequisites Prerequisites { get; set; } = MacPrerequisites.ForThisMac();

    /// <summary>Asks the player to go ahead before the game starts (false = Cancel). A seam for tests.</summary>
    internal Func<Task<bool>> ConfirmLaunchAsync { get; set; }

    /// <summary>The install, update or launch that is running, if any (tests wait for it).</summary>
    internal Task? CurrentOperation { get; private set; }

    private MacRunnerInstaller Installer
    {
        get
        {
            Prerequisites.ToolkitDmg = _macSettings.ToolkitDmg;
            return new(_catalog, Prerequisites, _macSettings.ToolkitDmg);
        }
    }
    private MacLaunchService GameLauncher => new(_catalog);

    private CancellationTokenSource? _installCts;
    private CancellationTokenSource? _launchCts;   // non-null from the moment Launch is clicked until the game ends
    private RunnerProfile? _launchProfile;
    private Process? _runningProcess;
    private int _refreshCounter;
    private Task<bool>? _gitAvailability;

    private Task<bool> AskBeforeLaunchAsync() =>
        !_config.ShowPreLaunchTips
            ? Task.FromResult(true)   // turned off in Settings
            : MessageDialog.ShowAsync(this, "Before you launch", BeforeLaunchText(Selected, MacMemory.PhysicalBytes, ChipBrand.Value), yesNo: true);

    /// <summary>The text of the dialog before a launch; on a 16 GB Mac it warns about runners that run out of memory,
    /// and on a Mac below larp-macos's own (M3, 24 GB) about larp-macos and Vodka macOS, which start there anyway.</summary>
    internal static string BeforeLaunchText(RunnerProfile? profile, long memoryBytes, string chipBrand = "") =>
        "Before the game starts:\n\n" +
        (profile != null && MacMemory.WarnsOnSmallMac(profile, memoryBytes) ? MacMemory.SmallMacWarning + "\n\n" : "") +
        (profile != null && BelowLarpMac(profile, memoryBytes, chipBrand) ? LarpUnsupportedWarning + "\n\n" : "") +
        "• The first start compiles the game's shaders and can take several minutes. Later starts are faster.\n\n" +
        "• Using each runner's recommended settings is advised. You can see them and what they do in Settings.\n\n" +
        "Start the game now?";

    internal const string LarpUnsupportedWarning =
        "• Warning: this runner is made for an Apple M3 or newer with 24 GB or more. On this Mac it starts anyway, " +
        "untested: it may crash, show a black screen or run very slowly.";

    /// <summary>True for larp-macos and Vodka macOS on a Mac below what they are made for (M3 or newer, 24 GB).</summary>
    internal static bool BelowLarpMac(RunnerProfile p, long memoryBytes, string chipBrand) =>
        p.Id is "larp-macos" or "vodka-macos" &&
        (memoryBytes < 24L << 30 || MacLighting.ChipGeneration(chipBrand) is not { } gen || gen < 3);

    // ---- Install / Update Source / Build -----------------------------------------------------------------------

    private void UpdateSource_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || _installCts != null) return;
        CurrentOperation = RunInstallAsync(profile, sourceOnly: true);
    }

    /// <summary>"Install / Update" (download and setup), or "Build" (setup only) with Review Before Build on.
    /// While it runs, the same button cancels it.</summary>
    private void Install_Click(object? sender, RoutedEventArgs e)
    {
        if (_installCts != null)
        {
            Log("Cancelling...");
            _installCts.Cancel();
            return;
        }
        if (Selected is not { } profile) return;
        CurrentOperation = RunInstallAsync(profile, sourceOnly: false);
    }

    private async Task RunInstallAsync(RunnerProfile profile, bool sourceOnly)
    {
        using var cts = new CancellationTokenSource();
        _installCts = cts;
        SetBusy(true);
        try
        {
            var installer = Installer;
            bool ok;
            if (sourceOnly) ok = await installer.UpdateSourceAsync(profile, Log, reviewStep: true, cts.Token);
            else if (_config.ReviewBeforeBuild) ok = await installer.BuildAsync(profile, _config, Log, cts.Token);
            else ok = await installer.InstallOrUpdateAsync(profile, _config, Log, cts.Token);

            _config.SelectedRunnerId = profile.Id;
            _configService.Save(_config);

            if (sourceOnly)
            {
                if (!ok) Log("Source update did not finish. Check the messages above.");
            }
            else if (ok)
            {
                Log("Done. You can launch the game now.");
                if (!string.IsNullOrWhiteSpace(profile.Notes)) Log("NOTE: " + profile.Notes);
            }
            else
            {
                Log("Setup did not finish. Check the messages above.");
            }
        }
        catch (Exception ex)
        {
            Log("ERROR: " + ex.Message);
        }
        finally
        {
            _installCts = null;
            SetBusy(false);
        }
        profile.HealthState = _catalog.IsInstalled(profile) ? RunnerHealthState.UpToDate : RunnerHealthState.NotInstalled;
        UpdateRunnerLegendAndButtons(Selected);
        await RefreshVersionAsync();
        await CheckAllRunnersHealthAsync();   // recolours the cards (yellow -> green after an update)
    }

    private void SetBusy(bool busy)
    {
        var isBroken = Selected?.HealthState == RunnerHealthState.Broken;
        var missingCustom = IsMissingCustomUrl(Selected);
        UpdateSourceButton.IsEnabled = !busy && !isBroken && !missingCustom;
        InstallButton.IsEnabled = busy || (!isBroken && !missingCustom);   // busy: it is the Cancel button
        InstallButton.Content = busy ? "■  Cancel" : _config.ReviewBeforeBuild ? "⚙  Build" : "Install / Update";
        LaunchButton.IsEnabled = !busy && !missingCustom;
        BenchButton.IsEnabled = !busy && !missingCustom;
        if (!busy) UpdateBenchButton();   // an install may have just made the runner benchmarkable
        RunnerBox.IsEnabled = !busy;
        Progress.IsIndeterminate = busy;
        if (busy && _busyActivity == null)
            _busyActivity = BeginActivity((Selected?.Name ?? "Runner") + ": " + MacLocalizer.T("working…"));
        else if (!busy) { _busyActivity?.Dispose(); _busyActivity = null; }
    }

    private IDisposable? _busyActivity;

    // ---- Launch / Stop -----------------------------------------------------------------------------------------

    private void Launch_Click(object? sender, RoutedEventArgs e)
    {
        // The button is "Stop Game" from the first moment of the launch.
        if (_launchCts != null)
        {
            StopGame();
            return;
        }
        CurrentOperation = LaunchAsync();
    }

    /// <summary>The report a running benchmark writes, or null when the game runs normally.</summary>
    private string? _benchReport;

    private void Bench_Click(object? sender, RoutedEventArgs e)
    {
        if (_launchCts != null) return;
        CurrentOperation = LaunchAsync(benchmark: true);
    }

    /// <summary>Shows the Benchmark button for runners that have VIctory's benchmark mode.</summary>
    private void UpdateBenchButton() =>
        BenchButton.IsVisible = Selected is { } p && _catalog.IsInstalled(p) && MacBenchmark.Supported(RunnerService.SourceDir(p));

    /// <param name="oneOff">Variables for this start only (WinMac's Prepare recent pipelines), over everything else.</param>
    private async Task LaunchAsync(bool benchmark = false, IReadOnlyDictionary<string, string>? oneOff = null)
    {
        if (Selected is not { } profile) return;
        FlushLaunchOptionsSave();

        if (!_catalog.IsInstalled(profile))
        {
            Log(_config.ReviewBeforeBuild ? "Click 'Update Source', then 'Build' first." : "Click 'Install / Update' first.");
            return;
        }
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || string.IsNullOrWhiteSpace(_config.GameExe))
        {
            UpdateMissingPathsBanner();
            Log("Game Folder and Game Exe are not selected. Please select them in Settings.");
            return;
        }
        var folder = Path.GetFullPath(_config.GameFolder).TrimEnd('/') + "/";
        if (!Path.GetFullPath(_config.GameExe).StartsWith(folder, StringComparison.Ordinal))
        {
            Log("The game exe must be inside the selected game folder.");
            return;
        }
        if (!await ConfirmLaunchAsync()) return;

        Dictionary<string, string>? benchEnv = null;
        if (benchmark)
        {
            var report = MacBenchmark.NewReportPath(DateTime.Now);
            benchEnv = MacBenchmark.Env(RunnerService.SourceDir(profile), report);
            var options = _launchStore.Get(profile.Id);
            MacBenchmark.SaveSettings(report, new Dictionary<string, string>
            {
                ["date"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                ["mac"] = $"{MacMemory.SysctlString("hw.model")}, {MacMemory.SysctlString("machdep.cpu.brand_string")}, {MacMemory.PhysicalBytes >> 30} GB",
                ["macos"] = Environment.OSVersion.VersionString,
                ["runner"] = $"{profile.Name} {(_config.InstalledVersions.TryGetValue(profile.Id, out var v) ? v : "?")}",
                ["console"] = SelectedConsoleMode,
                ["recommended"] = _config.UseRecommended ? GpuKey : "off",
                ["launch options"] = options == null ? "" : string.Join(' ', options.Env.Select(kv => $"{kv.Key}={kv.Value}")),
                ["benchmark"] = string.Join(' ', benchEnv.Where(kv => kv.Key != "VICTORY_BENCH_OUT").Select(kv => $"{kv.Key}={kv.Value}"))
            });
            _benchReport = report;
            Log($"Benchmark: the game passes its menus by itself and stands still; {MacBenchmark.WarmupFrames} warm-up and " +
                $"{MacBenchmark.MeasuredFrames} measured world frames, then it closes. Leave the Mac alone meanwhile.");
        }

        var cts = new CancellationTokenSource();
        _launchCts = cts;
        _memoryWarned = 0;
        _launchProfile = profile;
        SetLaunchUi(true);
        try
        {
            var process = GameLauncher.Launch(profile, _config.GameFolder, _config.GameExe, Log,
                onExited: () => Dispatcher.UIThread.Post(() => EndLaunch(cts)),
                options: _launchStore.Get(profile.Id),
                consoleMode: SelectedConsoleMode,
                upscaler: SelectedUpscaler,
                fidelityFxDir: _macSettings.FidelityFxDir,
                useRecommended: _config.UseRecommended,
                status: text => Dispatcher.UIThread.Post(() =>
                {
                    if (ReferenceEquals(_launchCts, cts)) ShowGameStatus(text);
                }),
                extraEnv: benchEnv ?? oneOff,
                memoryKey: GpuKey,
                rayTracing: !_macSettings.RayTracingOff.Contains(profile.Id),
                lightingEnv: LightingEnvFor(profile),
                screen: CurrentScreen());

            if (!ReferenceEquals(_launchCts, cts))   // Stop was clicked while it was starting
            {
                try { process.Kill(entireProcessTree: true); } catch { /* already exited */ }
                return;
            }
            _runningProcess = process;
            _sendLogInput = text =>
            {
                try
                {
                    if (process.HasExited) return;
                    process.StandardInput.WriteLine(text);
                    process.StandardInput.Flush();
                }
                catch { /* the game has exited */ }
            };
            Log("Started.");
            _sessionConsole = _catalog.SupportsConsole(profile) ? SelectedConsoleMode : null;
            int? pid = null;
            try { pid = process.Id; } catch { /* no id: the Mac may sleep as usual */ }
            PlayTimeStart(profile.Id, profile.Name, pid);   // opens the game screen (MainWindow.Session.cs)
        }
        catch (Exception ex)
        {
            if (ReferenceEquals(_launchCts, cts)) Log("ERROR: " + ex.Message);
            EndLaunch(cts);
        }
    }

    private int _memoryWarned;

    /// <summary>The game's status line with the Mac's memory: amber when swap grows, red (and once in the log)
    /// when the game is about to slow to a crawl.</summary>
    private void ShowGameStatus(string game)
    {
        if (MacMemory.Pressure() is not var (free, swap))
        {
            SetStatus(game, Brush.Parse("#30D158"));
            return;
        }
        var (memory, level) = MacMemory.Describe(free, swap);
        SetStatus($"{game} · {memory}", level switch { 2 => Brush.Parse("#FF453A"), 1 => Brush.Parse("#FFD60A"), _ => Brush.Parse("#30D158") });
        if (level == 2 && _memoryWarned < 2)
        {
            _memoryWarned = 2;
            Log($"[!] The Mac is nearly out of memory ({memory}): the game will slow to a crawl and the Mac may stall. " +
                "Save if you can and stop the game. Closing other apps helps.");
        }
    }

    /// <summary>Switches the Launch button between "Launch Game" and "Stop Game" and locks the rest of the page.</summary>
    /// <summary>
    /// Switches the Launch button between "Launch Game" and "Stop Game" and locks what must not change while a game
    /// runs. Since 3.4.0 the other runners can be looked through while a game runs: on the running runner the button
    /// is its Stop, on any other one Play is locked until the game closes.
    /// </summary>
    private void SetLaunchUi(bool active)
    {
        var isBroken = Selected?.HealthState == RunnerHealthState.Broken;
        var missingCustom = IsMissingCustomUrl(Selected);
        var own = active && (_launchProfile == null || ReferenceEquals(_launchProfile, Selected));
        LaunchButton.Content = own ? "■  Stop Game" : "▶  Launch Game";
        LaunchButton.IsEnabled = own || (!active && !missingCustom);
        ToolTip.SetTip(LaunchButton, active && !own ? "Stop the running game before starting another one." : null);
        BenchButton.IsEnabled = !active && !missingCustom;
        UpdateSourceButton.IsEnabled = !active && !isBroken && !missingCustom;
        InstallButton.IsEnabled = !active && !isBroken && !missingCustom;
        Progress.IsIndeterminate = active;
        UpdatePlayLocks();
    }

    private void EndLaunch(CancellationTokenSource cts)
    {
        if (!ReferenceEquals(_launchCts, cts)) return;   // already ended
        _launchCts = null;
        if (_launchProfile is { } ended && PlayTimeStop(ended.Id) is { } played) Log(played);
        _launchProfile = null;
        _runningProcess = null;
        _sendLogInput = null;
        cts.Dispose();
        SetLaunchUi(false);
        _ = RefreshVersionAsync();   // the status box showed the game's fps; back to the runner's state
        if (_benchReport is { } report)
        {
            _benchReport = null;
            try
            {
                if (!File.Exists(report))
                    Log("No benchmark result: the game closed before it started measuring.");
                else if (MacBenchmark.Read(report) is { Complete: false } part)
                    Log($"[!] Benchmark incomplete: the game closed after {part.WorldFrames} of {MacBenchmark.MeasuredFrames} measured " +
                        $"frames (see the log above for a crash). What it measured: {part.Summary} (saved in {report})");
                else
                    Log("Benchmark result: " + MacBenchmark.Read(report).Summary + $" (saved in {report})");
            }
            catch (Exception ex) { Log("[!] The benchmark report could not be read: " + ex.Message); }
        }
    }

    /// <summary>Stop Game: ends the game and its Wine.</summary>
    private void StopGame()
    {
        var cts = _launchCts;
        if (cts == null) return;
        LaunchButton.IsEnabled = false;   // no double clicks until the launch has fully ended
        if (_runningProcess is { } process && _launchProfile is { } profile)
            GameLauncher.Stop(profile, process, Log);
        else
            Log("Stopped.");
        EndLaunch(cts);
    }

    private bool _closeWhenInstallEnds;

    /// <summary>
    /// Closing the window stops the game, and cancels an install: the window stays open until the cancelled
    /// setup has really ended (its processes are killed), then closes, so no Wine build keeps running unseen.
    /// </summary>
    private void OnClosingStopWork(object? sender, WindowClosingEventArgs e)
    {
        if (_installCts != null && CurrentOperation is { IsCompleted: false } running)
        {
            e.Cancel = true;
            if (_closeWhenInstallEnds) return;
            _closeWhenInstallEnds = true;
            Log("Closing: cancelling the install first...");
            _installCts.Cancel();
            running.ContinueWith(_ => Dispatcher.UIThread.Post(Close));
            return;
        }
        StopGame();
    }

    /// <summary>Stops a running game (window closing, tests).</summary>
    internal void StopRunningGame()
    {
        _installCts?.Cancel();
        StopGame();
    }

    // ---- Versions and card colours -----------------------------------------------------------------------------

    private async Task<bool> CanUseGitAsync()
    {
        if (_gitAvailability is null)
            _gitAvailability = Task.Run(async () =>
                (await ProcessRunner.RunAndCaptureAsync("git", "--version", null)).StartsWith("git version", StringComparison.Ordinal));
        var available = await _gitAvailability;
        if (!available) _gitAvailability = null;   // check again next time (the user may install it)
        return available;
    }

    /// <summary>Shows the installed version of the selected runner and whether a newer one exists upstream.</summary>
    private async Task RefreshVersionAsync()
    {
        var ticket = ++_refreshCounter;   // ignore results if the selection changed meanwhile
        if (Selected is not { } profile)
        {
            VersionText.Text = "Emulator version: -";
            SetStatus("", Brush.Parse("#9C9CA6"));
            return;
        }

        try
        {
            if (!_catalog.IsInstalled(profile))
            {
                var source = await _runners.GetSourceVersionAsync(profile);
                if (ticket != _refreshCounter) return;
                if (source != "")
                {
                    VersionText.Text = $"Source: {source} · not built yet";
                    SetStatus("Downloaded, not built", Brush.Parse("#FFD60A"));
                }
                else
                {
                    VersionText.Text = "Emulator version: not installed";
                    SetStatus("Not installed", Brush.Parse("#A3A3AD"));
                }
                return;
            }

            var version = await _runners.GetInstalledVersionAsync(profile);
            if (ticket != _refreshCounter) return;
            var built = BuiltVersion(profile);
            var needsBuild = built != null && version != "" && !string.Equals(built, version, StringComparison.OrdinalIgnoreCase);
            VersionText.Text = needsBuild
                ? $"Source: {version} · built: {built}"
                : "Emulator version: " + (version == "" ? "unknown" : version);

            if (!await CanUseGitAsync())
            {
                SetStatus("Git is unavailable", Brush.Parse("#A3A3AD"));
                return;
            }
            SetStatus("Checking for updates...", Brush.Parse("#A3A3AD"));
            var status = await _runners.CheckForUpdateAsync(profile, sourceOnly: true);
            if (ticket != _refreshCounter) return;
            switch (status)
            {
                case UpdateStatus.UpToDate when needsBuild: SetStatus("Source newer than build", Brush.Parse("#FFD60A")); break;
                case UpdateStatus.UpToDate: SetStatus("Up to date", Brush.Parse("#30D158")); break;
                case UpdateStatus.UpdateAvailable: SetStatus("New update available", Brush.Parse("#FFD60A")); break;
                default: SetStatus("Could not check for updates", Brush.Parse("#A3A3AD")); break;
            }
        }
        catch
        {
            if (ticket == _refreshCounter) SetStatus("Could not check for updates", Brush.Parse("#A3A3AD"));
        }
    }

    /// <summary>Colours every card: black = not installed, green = installed and current, yellow = update.</summary>
    private async Task CheckAllRunnersHealthAsync()
    {
        foreach (var p in _launchProfiles.Where(p => !_catalog.IsInstalled(p)))
            p.HealthState = RunnerHealthState.NotInstalled;
        var installed = _launchProfiles.Where(_catalog.IsInstalled).ToList();
        if (installed.Count == 0 || !await CanUseGitAsync())
        {
            foreach (var p in installed) p.HealthState = RunnerHealthState.UpToDate;
            UpdateRunnerLegendAndButtons(Selected);
            return;
        }

        await Task.WhenAll(installed.Select(async p =>
        {
            var status = await _runners.CheckForUpdateAsync(p, sourceOnly: true);
            var state = status == UpdateStatus.UpdateAvailable ? RunnerHealthState.UpdateAvailable : RunnerHealthState.UpToDate;
            // Source already updated but not built yet: shown like an update (yellow).
            if (state == RunnerHealthState.UpToDate && BuiltVersion(p) is { } built)
            {
                var source = await _runners.GetSourceVersionAsync(p);
                if (source != "" && !string.Equals(source, built, StringComparison.OrdinalIgnoreCase))
                    state = RunnerHealthState.UpdateAvailable;
            }
            Dispatcher.UIThread.Post(() =>
            {
                p.HealthState = state;
                if (Selected?.Id == p.Id) UpdateRunnerLegendAndButtons(p);
            });
        }));
    }
}
