// SPDX-License-Identifier: GPL-2.0-only
using System.Collections.Concurrent;
using System.Text;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Launch page: runner cards, runner settings, the action bar and the log.</summary>
public partial class MainWindow
{
    /// <summary>The runner cards: the Mac runners from runners.mac.json.</summary>
    public IReadOnlyList<RunnerProfile> VisibleRunners => _launchProfiles;

    /// <summary>The memory profile of the selected runner's recommended settings: the one picked on its Memory
    /// button, else the one for this Mac's memory (see <see cref="MacMemory.PresetFor(RunnerProfile, string)"/>).</summary>
    public string GpuKey => Selected is { } p ? _macSettings.MemoryKeyFor(p, MacMemory.PhysicalBytes) : MacMemory.PresetKey(MacMemory.PhysicalBytes);

    /// <summary>The runner whose launch options a card's gear asked for; shown when the editor next loads.</summary>
    private RunnerProfile? _launchOptionsTarget;

    private RunnerProfile? Selected => RunnerBox.SelectedItem as RunnerProfile;

    /// <summary>The three Custom Runners (Settings has one section for each).</summary>
    private static readonly string[] CustomIds = { "custom", "custom2", "custom3" };

    private static bool IsCustomId(string? id) =>
        CustomIds.Any(c => string.Equals(c, id, StringComparison.OrdinalIgnoreCase));

    private string CustomUrl(string id) => id.ToLowerInvariant() switch
    {
        "custom2" => _config.CustomRunner2GitUrl,
        "custom3" => _config.CustomRunner3GitUrl,
        _ => _config.CustomRunnerGitUrl
    };

    /// <summary>The folder runners are installed in: the one picked in Settings, else the Mac default.</summary>
    private static string RunnersRoot(string configured) =>
        string.IsNullOrWhiteSpace(configured) ? MacPaths.DefaultRunnersRoot : configured;

    private bool IsMissingCustomUrl(RunnerProfile? profile) =>
        profile != null && IsCustomId(profile.Id) && string.IsNullOrWhiteSpace(CustomUrl(profile.Id));

    /// <summary>Fills the runner cards and selects the saved runner (the first card if it is gone or hidden).</summary>
    private void InitLaunchPage()
    {
        foreach (var id in CustomIds)
        {
            var customProfile = _profiles.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
            var url = CustomUrl(id);
            if (customProfile != null && !string.IsNullOrWhiteSpace(url))
                customProfile.GitUrl = url;
        }

        RunnerBox.ItemsSource = _launchProfiles;
        RunnerService.CustomRunnersRoot = RunnersRoot(_config.CustomRunnersDir);
        RunnerService.CustomCacheRoot = _config.CustomCacheDir;
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == _config.SelectedRunnerId) ?? _launchProfiles.FirstOrDefault();

        foreach (var p in _launchProfiles)
            p.HealthState = _catalog.IsInstalled(p) ? RunnerHealthState.UpToDate : RunnerHealthState.NotInstalled;
        Opened += (_, _) => _ = CheckAllRunnersHealthAsync();   // update colours need git and the network
        Closing += OnClosingStopWork;

        UpdateMissingPathsBanner();
        UpdateConsoleState();
        UpdateUpscalerState();
        UpdateMemoryState();
        UpdateRayTracingState(); UpdateLightingState();
        UpdateDisplayState();
        UpdateBenchButton();
        UpdateRunnerLegendAndButtons(Selected);
        _ = RefreshVersionAsync();
        EnsureLogTimer();

        // Attached after the initial selection so it does not fire during setup.
        RunnerBox.SelectionChanged += (_, _) =>
        {
            if (Selected is { } profile)
            {
                _config.SelectedRunnerId = profile.Id;
                _configService.Save(_config);
            }
            UpdateConsoleState();
            UpdateUpscalerState();
            UpdateMemoryState();
            UpdateRayTracingState(); UpdateLightingState();
            UpdateDisplayState();
            UpdateBenchButton();
            UpdateRunnerLegendAndButtons(Selected);
            _ = RefreshVersionAsync();
        };
    }

    // ---- Log -------------------------------------------------------------------------------------------------
    // Safe to call from any thread. Messages are queued and written to the box in batches on a timer, so a
    // chatty process can never block on the UI thread, and the box stays small enough to remain fast.
    private readonly ConcurrentQueue<string> _logQueue = new();
    private DispatcherTimer? _logTimer;
    private const int MaxLogChars = 200_000;

    internal void Log(string msg)
    {
        _logQueue.Enqueue(msg);
        if (_logTimer == null) Dispatcher.UIThread.Post(EnsureLogTimer);
    }

    private void EnsureLogTimer()
    {
        if (_logTimer != null) return;
        _logTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _logTimer.Tick += (_, _) => FlushLog();
        _logTimer.Start();
    }

    internal void FlushLog()
    {
        if (_logQueue.IsEmpty) return;
        var sb = new StringBuilder(LogBox.Text ?? "");
        var n = 0;
        while (n < 2000 && _logQueue.TryDequeue(out var line)) { sb.AppendLine(line); n++; }
        var text = sb.ToString();
        if (text.Length > MaxLogChars)
        {
            var cut = text.IndexOf('\n', text.Length - MaxLogChars / 2);
            text = cut >= 0 ? text[(cut + 1)..] : text[^(MaxLogChars / 2)..];
        }
        // The log follows new lines only while it is scrolled to the end; reading further up, it stays put.
        var follow = AtEnd(LogBox);
        _runnerLogFollows = AtEnd(RunnerPageLog);
        _sessionLogFollows = AtEnd(SessionLogBox);
        var keep = LogScroller(LogBox)?.Offset;
        LogBox.Text = text;
        if (follow) LogBox.CaretIndex = text.Length;
        else if (keep is { } offset && LogScroller(LogBox) is { } sv) sv.Offset = offset;
    }

    private bool _runnerLogFollows = true;

    private static ScrollViewer? LogScroller(TextBox box) =>
        Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(box).OfType<ScrollViewer>().FirstOrDefault();

    /// <summary>True when the box shows its last line (or cannot scroll yet).</summary>
    private static bool AtEnd(TextBox box) =>
        LogScroller(box) is not { } sv || sv.Extent.Height <= sv.Viewport.Height + 1 || sv.Offset.Y >= sv.Extent.Height - sv.Viewport.Height - 24;

    // ---- State -----------------------------------------------------------------------------------------------

    private void SetStatus(string text, IBrush color)
    {
        // The colour goes to the pill's dot; the words stay calm on the banner art.
        StatusText.Text = text;
        StatusDot.Fill = color;
        StatusPill.IsVisible = !string.IsNullOrEmpty(text);
    }

    private void UpdateMissingPathsBanner()
    {
        var missing = string.IsNullOrWhiteSpace(_config.GameFolder) || string.IsNullOrWhiteSpace(_config.GameExe);
        MissingPathsBanner.IsVisible = missing;
    }

    private string SelectedConsoleMode
    {
        get
        {
            if (Selected == null) return "x";
            if (_config.ConsoleMode.TryGetValue(Selected.Id, out var m) && (m == "x" || m == "s" || m == "off"))
                return m;
            if (_config.SeriesS.TryGetValue(Selected.Id, out var s) && s)
                return "s";
            return _catalog.Extras(Selected).Console;
        }
    }

    private void UpdateConsoleState()
    {
        var supported = Selected is { } sel && _catalog.SupportsConsole(sel);
        ConsoleButton.IsEnabled = supported;
        ConsoleButton.IsVisible = supported;   // no greyed "N/A" button for a runner without the choice
        ConsoleButton.Content = !supported ? "Console: N/A" : SelectedConsoleMode switch
        {
            "s" => "Xbox Series S",
            "off" => "Console: OFF",
            _ => "Xbox Series X"
        };
        ToolTip.SetTip(ConsoleButton, supported
            ? "Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner."
            : "This runner has no console selection.");
    }

    // ---- Upscaler (Mac settings) -------------------------------------------------------------------------------
    private readonly MacSettings _macSettings = MacSettings.Load();

    private string SelectedUpscaler => Selected is { } p ? _macSettings.UpscalerFor(p, _catalog.Extras(p)) : "off";

    private void UpdateUpscalerState()
    {
        var supported = Selected is { } p && _catalog.Extras(p).Upscalers.Count > 0;
        UpscalerButton.IsEnabled = supported;
        UpscalerButton.IsVisible = supported;
        UpscalerButton.Content = supported ? MacSettings.Label(SelectedUpscaler) : "Upscaler: N/A";
        ToolTip.SetTip(UpscalerButton, supported
            ? "Click to cycle the upscaler this runner offers: the game's own, AMD FSR, or Off. MetalFX is not offered by any Mac runner yet."
            : "This runner has no upscaler choice.");
    }

    private void Upscaler_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile) return;
        var choices = _catalog.Extras(profile).Upscalers.Append("off").ToList();
        if (choices.Count < 2) return;
        var next = choices[(choices.IndexOf(SelectedUpscaler) + 1) % choices.Count];
        _macSettings.Upscaler[profile.Id] = next;
        _macSettings.Save();
        UpdateUpscalerState();
        UpdateMemoryState();
        UpdateRayTracingState(); UpdateLightingState();
        if (next == "fsr" && string.IsNullOrWhiteSpace(_macSettings.FidelityFxDir))
            Log("[!] FSR needs the folder with amd_fidelityfx_upscaler_dx12.dll (Settings > Custom Directories).");
    }

    // ---- Memory profile (Mac settings) --------------------------------------------------------------------------

    /// <summary>The Memory button: shown for a runner whose project recommends settings by the Mac's memory (the
    /// srt fork of MacBox). "auto" follows this Mac's memory; a size picks that profile's settings instead.</summary>
    private void UpdateMemoryState()
    {
        var profiles = Selected is { } p ? MacMemory.ProfilesOf(p) : [];
        var supported = profiles.Count > 1;
        MemoryButton.IsVisible = supported;
        MemoryButton.IsEnabled = supported;
        if (!supported || Selected is not { } profile) return;
        var choice = _macSettings.MemoryChoiceFor(profile);
        MemoryButton.Content = choice == "auto"
            ? $"Memory: auto ({MacMemory.ProfileLabel(MacMemory.PresetKey(MacMemory.PhysicalBytes))})"
            : $"Memory: {MacMemory.ProfileLabel(choice)}";
        ToolTip.SetTip(MemoryButton,
            "Click to cycle the memory profile of this runner's recommended settings: auto (by this Mac's memory) or a " +
            "Mac size. Smaller profiles cap textures and the window and keep the game's memory tighter. Picking a size " +
            "also sets the Xbox profile its project pairs with it.");
    }

    private void Memory_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile) return;
        var choices = new List<string> { "auto" };
        choices.AddRange(MacMemory.ProfilesOf(profile));
        if (choices.Count < 3) return;
        var next = choices[(choices.IndexOf(_macSettings.MemoryChoiceFor(profile)) + 1) % choices.Count];
        if (next == "auto") _macSettings.MemoryProfile.Remove(profile.Id);
        else _macSettings.MemoryProfile[profile.Id] = next;
        _macSettings.Save();
        var key = _macSettings.MemoryKeyFor(profile, MacMemory.PhysicalBytes);
        if (_catalog.SupportsConsole(profile))
        {
            _config.ConsoleMode[profile.Id] = MacMemory.Profiles.First(t => t.Key == key).Console;
            _configService.Save(_config);
            UpdateConsoleState();
        }
        UpdateMemoryState();
        UpdateRayTracingState(); UpdateLightingState();
        UpdateRecommendedText();
        if (!_config.UseRecommended)
            Log("[!] The memory profile is part of the recommended settings, which are off (Settings > Recommended Settings).");
    }

    // ---- Ray tracing (Mac settings) -----------------------------------------------------------------------------

    /// <summary>The Ray tracing button: shown for a runner with a ray-tracing switch (MacBox and its srt fork).
    /// On by default; off sets the switch to 0 at the next start.</summary>
    private void UpdateRayTracingState()
    {
        var supported = Selected is { } p && _catalog.Extras(p).RayTracingEnv.Length > 0;
        RayTracingButton.IsVisible = supported;
        RayTracingButton.IsEnabled = supported;
        if (!supported || Selected is not { } profile) return;
        RayTracingButton.Content = _macSettings.RayTracingOff.Contains(profile.Id) ? "Ray tracing: OFF" : "Ray tracing: ON";
        ToolTip.SetTip(RayTracingButton,
            "Click to turn the game's ray tracing on or off for this runner. Off stops building the ray-tracing " +
            "structures: faster and lighter on memory, without ray-traced shadows and reflections. It applies at the next start.");
    }

    private void RayTracing_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || _catalog.Extras(profile).RayTracingEnv.Length == 0) return;
        if (!_macSettings.RayTracingOff.Remove(profile.Id)) _macSettings.RayTracingOff.Add(profile.Id);
        _macSettings.Save();
        UpdateRayTracingState(); UpdateLightingState();
    }

    // ---- Lighting (WinMac, its RAYS switch) ----------------------------------------------------------------------

    /// <summary>The Apple chip's brand string ("Apple M5 Pro"), read once.</summary>
    private static readonly Lazy<string> ChipBrand = new(() => MacMemory.SysctlString("machdep.cpu.brand_string"));

    /// <summary>The lighting environment for a start of <paramref name="p"/>: null for a runner without the choice.</summary>
    private static IReadOnlyDictionary<string, string>? LightingEnvFor(RunnerProfile p) =>
        !MacLighting.Supports(p) ? null : MacLighting.Env(MacSettings.Load().LightingChoiceFor(p), MacMemory.PhysicalBytes, ChipBrand.Value);

    /// <summary>The Lighting button: shown for WinMac only. "auto" follows this Mac (hardware rays on an M3 or newer
    /// with more than 20 GB, else no rays); the other choices are WinMac's own lighting modes. Applies at the next start.</summary>
    private void UpdateLightingState()
    {
        var supported = Selected is { } p && MacLighting.Supports(p);
        LightingButton.IsVisible = supported;
        LightingButton.IsEnabled = supported;
        if (!supported || Selected is not { } profile) return;
        var choice = _macSettings.LightingChoiceFor(profile);
        LightingButton.Content = $"Lighting: {MacLighting.LabelOf(choice, MacMemory.PhysicalBytes, ChipBrand.Value)}";
        ToolTip.SetTip(LightingButton,
            "Click to cycle WinMac's lighting: auto (by this Mac's chip and memory), No rays, Hardware rays, " +
            "Compute rays or Hybrid (experimental). It sets RAYS at the next start; a RAYS in your Launch Options wins.");
    }

    private void Lighting_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || !MacLighting.Supports(profile)) return;
        var choices = new List<string> { MacLighting.Auto };
        choices.AddRange(MacLighting.Modes.Select(m => m.Key));
        var current = _macSettings.LightingChoiceFor(profile);
        var next = choices[(choices.IndexOf(current) + 1) % choices.Count];
        if (next == MacLighting.Auto) _macSettings.Lighting.Remove(profile.Id);
        else _macSettings.Lighting[profile.Id] = next;
        _macSettings.Save();
        UpdateLightingState();
    }

    // ---- Fit my screen, Aspect ratio and Resolution (a runner's mac.display) -------------------------------------

    /// <summary>The pixels a fullscreen game gets on the display this window is on (the notch band left out), or
    /// null when Avalonia cannot say. Read again at each launch, so the size follows the display in use.</summary>
    private (int Width, int Height)? CurrentScreen()
    {
        try
        {
            var screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
            return screen is null ? null : MacScreen.Usable(screen.Bounds.Width, screen.Bounds.Height, screen.Scaling);
        }
        catch (Exception) { return null; }
    }

    /// <summary>The Fit my screen, Aspect ratio and Resolution buttons: shown for a runner that lists the output
    /// sizes its engine draws (mac.display). Fit my screen only when it draws any size (the screen's shape); Aspect
    /// ratio only when it draws more than one shape. The choice is the runner's own launch variable, the one the
    /// Resolution row of Game settings sets, so the two always agree.</summary>
    private void UpdateDisplayState()
    {
        var display = Selected is { } p ? _catalog.Extras(p).Display : null;
        ResolutionButton.IsVisible = ResolutionButton.IsEnabled = display != null;
        FitScreenButton.IsVisible = FitScreenButton.IsEnabled = display is { AnySize: true };
        AspectButton.IsVisible = display != null && MacDisplay.Aspects(display).Count > 1;
        if (display == null) return;
        var value = LaunchVariable(display.Env);
        var fit = MacDisplay.IsFit(value);
        var screen = fit ? CurrentScreen() : null;
        AspectButton.IsEnabled = AspectButton.IsVisible && !fit;   // the screen decides the shape
        FitScreenButton.Content = fit ? "Fit my screen: ON" : "Fit my screen: OFF";
        AspectButton.Content = $"Aspect ratio: {MacDisplay.AspectLabel(value, screen)}";
        ResolutionButton.Content = $"Resolution: {MacDisplay.SizeLabel(value, screen)}";
        ToolTip.SetTip(FitScreenButton,
            "On: at each start the launcher sizes the game to the display it is on, in that display's shape (32:9 on a " +
            "super-ultrawide, 16:10 on a MacBook below the notch), so the picture fills it with no black bars and " +
            "nothing stretched. Resolution then picks how tall (1080 by default). Off: the runner's own size.");
        ToolTip.SetTip(AspectButton,
            "Click to cycle the picture's shape: default (the runner's own), then each shape this runner draws, such as " +
            "16:9, 21:9 or 32:9. Pick your screen's shape: the game draws its picture and HUD in it, with no black bars " +
            "and nothing stretched. It applies at the next start.");
        ToolTip.SetTip(ResolutionButton,
            "Click to cycle the output sizes of the chosen aspect ratio. A larger size is sharper and costs more GPU " +
            "time. It is the same setting as Resolution in Game settings, and applies at the next start.");
    }

    private void FitScreen_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || _catalog.Extras(profile).Display is not { AnySize: true } display) return;
        SetDisplaySize(display, MacDisplay.IsFit(LaunchVariable(display.Env)) ? null : MacDisplay.Fit);
    }

    private void Aspect_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || _catalog.Extras(profile).Display is not { } display) return;
        SetDisplaySize(display, MacDisplay.NextAspect(display, LaunchVariable(display.Env)));
    }

    private void Resolution_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || _catalog.Extras(profile).Display is not { } display) return;
        var value = LaunchVariable(display.Env);
        SetDisplaySize(display, MacDisplay.NextSize(display, value, MacDisplay.IsFit(value) ? CurrentScreen() : null));
    }

    /// <summary>Saves the choice (null: the runner's own). A shape other than 16:9, or Fit my screen, clears a fit
    /// choice of the runner's window, so the launch shows the picture whole (<see cref="MacDisplay.FillShape"/>).</summary>
    private void SetDisplaySize(MacRunnerDisplay display, string? value)
    {
        var problem = SetLaunchVariable(display.Env, value);
        if (problem == null && display.FillEnv != "" && (MacDisplay.IsFit(value) || !MacDisplay.Is16By9(value))
            && LaunchVariable(display.FillEnv) is { } fill && fill != display.FillValue)
            problem = SetLaunchVariable(display.FillEnv, null);
        if (problem != null) Log("[!] Not saved: " + problem);
        UpdateDisplayState();
        UpdateGameSettings();
    }

    private void Console_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile || !_catalog.SupportsConsole(profile)) return;
        _config.ConsoleMode[profile.Id] = SelectedConsoleMode switch
        {
            "x" => "s",
            "s" => "off",
            _ => "x"
        };
        _configService.Save(_config);
        UpdateConsoleState();
    }

    /// <summary>The short revision this runner was last built from, or null if the launcher does not know.</summary>
    private string? BuiltVersion(RunnerProfile profile) =>
        _config.InstalledVersions.TryGetValue(profile.Id, out var v) && !string.IsNullOrWhiteSpace(v) ? v : null;

    private void UpdateRunnerLegendAndButtons(RunnerProfile? profile)
    {
        if (profile == null)
        {
            RunnerColorLegendText.Text = "Please select a runner";
            UpdateSourceButton.IsEnabled = false;
            InstallButton.IsEnabled = false;
            return;
        }

        var review = _config.ReviewBeforeBuild;
        RunnerColorLegendText.Text = profile.HealthState switch
        {
            RunnerHealthState.UpToDate => "Green: Runner is installed and up to date.",
            RunnerHealthState.Broken => "Red: Runner repository was deleted or is no longer working.",
            RunnerHealthState.UpdateAvailable => review
                ? "Yellow: New source upstream (Update Source), or downloaded but not built yet (Build)."
                : "Yellow: Runner is installed, but an update is available.",
            _ => review ? "Black: Runner is not built yet." : "Black: Runner is not installed yet."
        };

        var missingCustom = IsMissingCustomUrl(profile);
        var enabled = profile.HealthState != RunnerHealthState.Broken && !Progress.IsIndeterminate && !missingCustom;
        UpdateSourceButton.IsEnabled = enabled;
        InstallButton.IsEnabled = enabled || _installCts != null;   // while installing it is the Cancel button
        LaunchButton.IsEnabled = _launchCts != null || (!Progress.IsIndeterminate && !missingCustom);   // Stop stays clickable
        if (_launchCts != null) SetLaunchUi(true);   // another runner picked while a game runs: its Play is locked
    }

    /// <summary>A card's gear: opens Settings at that runner's launch options (or at Custom Runners).</summary>
    private void OpenRunnerSettings_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.Tag is not RunnerProfile profile) return;
        e.Handled = true;   // the click must not also select the card

        if (IsCustomId(profile.Id))
        {
            ShowPage("SettingsView");
            ShowSettingsGroup("SettingsRunnersGroup");
            Dispatcher.UIThread.Post(() => CustomRunnerCard.BringIntoView(), DispatcherPriority.Loaded);
            return;
        }

        if (!_catalog.IsInstalled(profile))
        {
            Log($"{profile.Name} is not installed yet. Install it to give it launch options.");
            return;
        }

        FlushLaunchOptionsSave();
        _launchOptionsTarget = profile;   // the editor switches to it when it next loads
        if (SettingsNavButton.IsChecked == true) LoadLaunchOptionsEditor();
        else ShowPage("SettingsView");   // Nav_Checked loads the editor
        ShowSettingsGroup("SettingsLaunchOptionsGroup");
        Dispatcher.UIThread.Post(() => LaunchOptionsCard.BringIntoView(), DispatcherPriority.Loaded);
    }

    // ---- Log input (typing to the running game) ---------------------------------------------------------------
    // Set while a running game reads typed input.
    private Action<string>? _sendLogInput;

    private void LogInputBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            SendCurrentLogInput();
        }
    }

    private void LogInputSend_Click(object? sender, RoutedEventArgs e) => SendCurrentLogInput();

    private void SendCurrentLogInput()
    {
        var text = LogInputBox.Text ?? "";
        LogInputBox.Text = "";
        Log($"> {text}");
        if (_sendLogInput != null) _sendLogInput(text);
        else Log("(Nothing is running that can receive this.)");
    }
}
