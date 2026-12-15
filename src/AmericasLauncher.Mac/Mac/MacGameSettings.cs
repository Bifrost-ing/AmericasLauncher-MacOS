// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>One option of a runner's in-game settings menu (F10) that the launcher shows too: the settings.ini key,
/// its label and the values the menu offers. "default" leaves the runner's own choice.</summary>
public sealed record GameSetting(string Key, string Label, IReadOnlyList<string> Choices);

/// <summary>One option as the runner's settings.ini describes it (the comment lines above its key): its file
/// section ("picture", "controls", "untested"), label, description, values and whether a change takes effect at
/// once. "default" is not among <see cref="Choices"/>: it is always offered first.</summary>
public sealed record GameSettingEntry(
    string Section, string Key, string Label, string Hint, IReadOnlyList<string> Choices, bool Now);

/// <summary>
/// The settings file of a runner's F10 menu (WinMac's, and MacBox's port of it): settings.ini beside the title's
/// saves in the runner's Wine prefix (drive_c/users/&lt;user&gt;/AppData/Local/&lt;runner&gt;/data/&lt;title id&gt;). The
/// launcher and the menu read and write the same file: a value set here before launch is what the menu shows, and
/// a change made in the menu is what the launcher shows next time.
/// </summary>
public static class MacGameSettings
{
    /// <summary>The supported title's id (its Game/TitleId).</summary>
    private const string TitleId = "7952987A";

    private static readonly string[] Switch = ["off", "on"];

    private static readonly GameSetting[] MacBox =
    [
        new("resolution", "Resolution", ["3840x2160", "2560x1440", "1920x1080", "1664x936", "1600x900", "1280x720"]),
        new("frame_rate", "Frame-rate cap", ["30", "40", "60"]),
        new("upscaler_mode", "Upscaler mode", ["quality", "balanced", "performance", "ultra"]),
        new("frame_generation", "Frame generation", Switch),
        new("frame_counter", "Frame-rate counter", Switch),
    ];

    // WinMac's F10 menu (and WinMac 16 GB's) no longer has resolution, frame_rate or upscaler_mode: the title
    // logs them as "not an option of this version". The output size and frame cap are launch variables there.
    private static readonly GameSetting[] WinMac =
    [
        new("upscaler", "Upscaler (MetalFX)", ["temporal", "spatial", "bilinear"]),
        new("frame_generation", "Frame generation", Switch),
        new("frame_generation_cleanup", "FG motion clean-up", Switch),
        new("present_filter", "Window scaling", ["nearest", "linear", "metalfx"]),
        new("frame_counter", "Frame-rate counter", Switch),
    ];

    private static readonly GameSetting[] VodkaMacos =
    [
        new("frame_rate", "Frame-rate cap", ["20", "30", "40", "60"]),
        new("upscaler", "Upscaler", ["off", "fsr"]),
        new("upscaler_mode", "Upscaler mode", ["quality", "balanced", "performance", "ultra performance"]),
        new("frame_generation", "Frame generation", ["off", "2x"]),
        new("texture_detail", "Texture detail", ["full", "1 level down", "2 levels down"]),
    ];

    /// <summary>The section of the options that are launch variables (saved in the runner's launch options,
    /// not in settings.ini).</summary>
    public const string LaunchSection = "launch";

    private const string ResolutionHint =
        "The title's output size (its display modes on the Series S profile); it renders two thirds of it a side. A new size translates shaders again on its first starts.";
    private const string FrameRateHint =
        "How often the layer hands the title a frame. A graphics preset of cap or lower also holds the title itself to 30.";

    /// <summary>The upscaler modes as WinMac 16 GB's render scale (the part of the output size drawn a side).</summary>
    private static readonly Dictionary<string, string> UpscalerModeScale = new(StringComparer.OrdinalIgnoreCase)
    {
        ["quality"] = "0.67", ["balanced"] = "0.58", ["performance"] = "0.5", ["ultra performance"] = "0.33",
    };

    /// <summary>WinMac's (sahib453) Resolution, Frame-rate cap and Upscaler mode: no longer F10 options, they are
    /// launch variables now (WINMAC_OUTPUT, WINMAC_FRAME_HZ, WINMAC_UPSCALER_MODE).</summary>
    private static readonly GameSettingEntry[] WinMacLaunch =
    [
        new(LaunchSection, "WINMAC_OUTPUT", "Resolution", ResolutionHint, ["1280x720", "1664x936", "1920x1080"], false),
        new(LaunchSection, "WINMAC_FRAME_HZ", "Frame-rate cap", FrameRateHint, ["30", "40", "60"], false),
        new(LaunchSection, "WINMAC_UPSCALER_MODE", "Upscaler mode",
            "The size the title draws before MetalFX scales it up: quality is the title's own (two thirds a side), balanced 58 %.",
            ["quality", "balanced", "60%", "62%", "64%", "66%"], false),
    ];

    /// <summary>WinMac 16 GB's: the same three through its own variables, plus the rest its README documents.</summary>
    private static readonly GameSettingEntry[] WinMac16GbLaunch =
    [
        new(LaunchSection, "WINMAC_OUTPUT_SIZE", "Resolution",
            ResolutionHint + " Also sets the smaller UI memory pool that goes with it. Needs a graphics preset.",
            ["1280x720", "1664x936", "1920x1080"], false),
        new(LaunchSection, "WINMAC_FRAME_HZ", "Frame-rate cap", FrameRateHint, ["30", "40", "60"], false),
        new(LaunchSection, "WINMAC_RENDER_SCALE", "Upscaler mode",
            "The 3D picture's size as a part of the output size, which MetalFX scales up: quality 0.67, balanced 0.58, performance 0.5, ultra performance 0.33 a side.",
            ["quality", "balanced", "performance", "ultra performance"], false),
        new(LaunchSection, "WINMAC_GRAPHICS_PRESET", "Graphics preset",
            "cap: 30 FPS and no motion blur. shadows: cap plus smaller shadows. low: shadows plus lower lighting, reflections, water and detail. ultralow: low plus shorter grass and detail distance. inspect: only logs the title's defaults.",
            ["inspect", "cap", "shadows", "low", "ultralow"], false),
        new(LaunchSection, "WINMAC_SKIP_PROBE_RESOLVE", "Skip probe resolve",
            "1 skips one ambient lighting pass (the screen probes' temporal resolve) for speed.",
            ["0", "1"], false),
    ];

    /// <summary>The runner's options that are launch variables, shown with its game settings; empty for most runners.</summary>
    public static IReadOnlyList<GameSettingEntry> LaunchVariables(RunnerProfile p) =>
        p.Id.Equals("winmac-16gb", StringComparison.OrdinalIgnoreCase) ? WinMac16GbLaunch
        : p.Id.Equals("winmac", StringComparison.OrdinalIgnoreCase) ? WinMacLaunch
        : [];

    /// <summary>The variable's value for a choice shown in a launch tile.</summary>
    public static string LaunchValue(GameSettingEntry e, string choice) =>
        e.Key == "WINMAC_RENDER_SCALE" && UpscalerModeScale.TryGetValue(choice, out var scale) ? scale : choice;

    /// <summary>The choice a launch tile shows for the variable's value (the value itself when no choice has it).</summary>
    public static string LaunchChoice(GameSettingEntry e, string value) =>
        e.Key == "WINMAC_RENDER_SCALE"
            ? UpscalerModeScale.FirstOrDefault(m => m.Value == value.Trim()).Key ?? value
            : value;

    /// <summary>The runner's data folder name under AppData/Local, or null when it has no F10 menu.</summary>
    private static string? DataName(RunnerProfile p) =>
        p.Id.StartsWith("winmac", StringComparison.OrdinalIgnoreCase) ? "winmac"
        : p.Id.Equals("vodka-macos", StringComparison.OrdinalIgnoreCase) ? "vodka-macos"
        : null;

    /// <summary>Whether the launcher also shows the options the title reads but nobody has checked on a Mac (the
    /// file's [untested] section: textures, shadows, water...). Vodka macOS does: its F10 menu has them all.</summary>
    public static bool ShowsUntested(RunnerProfile p) => DataName(p) == "vodka-macos";

    /// <summary>The options the launcher shows for this runner; empty for a runner without the menu.</summary>
    public static IReadOnlyList<GameSetting> For(RunnerProfile p) => DataName(p) switch
    {
        "winmac" => WinMac,
        "macbox" => MacBox,
        "vodka-macos" => VodkaMacos,
        _ => [],
    };

    private static string VodkaMacosHome() =>
        Environment.GetEnvironmentVariable("LARP_MACOS_HOME") is { Length: > 0 } home
            ? home
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache", "vodka-macos");

    /// <summary>The runner's settings.ini: the one that exists, else where the runner will write it.</summary>
    public static string? FilePath(RunnerProfile p, MacRunnerExtras extras)
    {
        if (DataName(p) == "vodka-macos")   // its LARP_DATA_DIR: $LARP_MACOS_HOME/data, ~/.cache/vodka-macos by default
            return Path.Combine(VodkaMacosHome(), "data", TitleId, "settings.ini");
        if (DataName(p) is not { } name || extras.WinePrefix == "") return null;
        var prefix = Path.IsPathRooted(extras.WinePrefix)
            ? extras.WinePrefix
            : Path.Combine(RunnerService.SourceDir(p), extras.WinePrefix);
        var users = Path.Combine(prefix, "drive_c", "users");
        try
        {
            if (Directory.Exists(users))
                foreach (var user in Directory.GetDirectories(users))
                {
                    var file = Path.Combine(user, "AppData", "Local", name, "data", TitleId, "settings.ini");
                    if (File.Exists(file) || Directory.Exists(Path.GetDirectoryName(file))) return file;
                }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return Path.Combine(users, "crossover", "AppData", "Local", name, "data", TitleId, "settings.ini");
    }

    /// <summary>The file's values by key (empty when there is no file).</summary>
    public static Dictionary<string, string> Read(string path)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(path)) return values;
        foreach (var line in File.ReadAllLines(path))
            if (Entry(line) is { } e) values[e.Key] = e.Value;
        return values;
    }

    /// <summary>Sets <paramref name="key"/> to <paramref name="value"/> in place of its line, keeping every other line
    /// and comment; a key the file lacks goes at the end of its [picture] section (made if missing).</summary>
    public static void Write(string path, string key, string value)
    {
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();
        var line = $"{key} = {value}";
        var at = lines.FindLastIndex(l => Entry(l) is { } e && e.Key == key);
        if (at >= 0)
            lines[at] = line;
        else
        {
            var header = lines.FindIndex(l => l.Trim() == "[picture]");
            if (header < 0)
            {
                if (lines.Count > 0 && lines[^1].Trim() != "") lines.Add("");
                lines.Add("[picture]");
                lines.Add(line);
            }
            else
            {
                var end = lines.FindIndex(header + 1, l => l.TrimStart().StartsWith('['));
                var insert = end < 0 ? lines.Count : end;
                while (insert > header + 1 && lines[insert - 1].Trim() == "") insert--;
                lines.Insert(insert, line);
            }
        }
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var tmp = path + ".new";
        File.WriteAllLines(tmp, lines);
        File.Move(tmp, path, overwrite: true);
    }

    /// <summary>Every option the file describes, in file order. A key without its two comment lines (a label line
    /// and a "Values:" line) is left out; an empty list when there is no file.</summary>
    public static IReadOnlyList<GameSettingEntry> ReadDescribed(string path)
    {
        var entries = new List<GameSettingEntry>();
        if (!File.Exists(path)) return entries;
        var section = "";
        var notes = new List<string>();
        foreach (var raw in File.ReadAllLines(path))
        {
            var t = raw.Trim();
            if (t.Length == 0) { notes.Clear(); continue; }
            if (t[0] == '[') { section = t.Trim('[', ']').Trim().ToLowerInvariant(); notes.Clear(); continue; }
            if (t[0] is ';' or '#') { notes.Add(t.TrimStart(';', '#').Trim()); continue; }
            if (Entry(raw) is { } e && Describe(section, e.Key, notes) is { } entry) entries.Add(entry);
            notes.Clear();
        }
        return entries;
    }

    /// <summary>"Label. Description." then "Values: default, a, b. Takes effect at once ..." as an entry.</summary>
    internal static GameSettingEntry? Describe(string section, string key, IReadOnlyList<string> notes)
    {
        var at = notes.ToList().FindIndex(n => n.StartsWith("Values:", StringComparison.Ordinal));
        if (at < 1) return null;
        var text = string.Join(" ", notes.Take(at));
        var dot = text.IndexOf(". ", StringComparison.Ordinal);
        var label = (dot < 0 ? text : text[..dot]).TrimEnd('.');
        var description = dot < 0 ? "" : text[(dot + 2)..];
        var valuesLine = string.Join(" ", notes.Skip(at))["Values:".Length..].Trim();
        var end = valuesLine.IndexOf(". ", StringComparison.Ordinal);
        var list = (end < 0 ? valuesLine : valuesLine[..end]).TrimEnd('.');
        var effect = end < 0 ? "" : valuesLine[(end + 2)..];
        var choices = new List<string>();
        foreach (var item in list.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (item.Equals("default", StringComparison.OrdinalIgnoreCase)) continue;
            var range = item.Split(" to ");
            if (range.Length == 2 && int.TryParse(range[0], out var from) && int.TryParse(range[1], out var to)
                && to >= from && to - from <= 100)
                for (var n = from; n <= to; n++) choices.Add(n.ToString(System.Globalization.CultureInfo.InvariantCulture));
            else
                choices.Add(item);
        }
        if (label.Length == 0 || choices.Count == 0) return null;
        var hint = string.Join(" ", new[] { description, effect }.Where(x => x.Length > 0));
        return new GameSettingEntry(section, key, label, hint, choices,
            effect.StartsWith("Takes effect at once", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>The launcher's tab and section of an option, like the Windows launcher's runner settings:
    /// what was read in the title's code by kind, the untested rest by what it touches.</summary>
    public static (string Tab, string Section) Place(GameSettingEntry e)
    {
        var k = e.Key.ToLowerInvariant();
        if (e.Section == LaunchSection) return ("Picture", LaunchVariablesSection);
        if (e.Section == "controls") return ("Controls", "Keyboard, mouse and trackpad");
        if (e.Section != "untested")
        {
            if (k.Contains("frame_generation") || k.StartsWith("motion_blur", StringComparison.Ordinal)) return ("Picture", "Frames");
            if (k.Contains("upscal") || k is "scaling_mode" or "taa" or "present_filter" or "sharpen_intensity") return ("Picture", "Upscaling");
            return ("Picture", "Output");
        }
        if (k.StartsWith("rt_", StringComparison.Ordinal) || k.Contains("shadow") || k == "bvh_quality")
            return ("Ray tracing and shadows", Untested);
        if (k.StartsWith("tex", StringComparison.Ordinal) || k.Contains("texture") || k.Contains("lod") || k.Contains("mip")
            || k.Contains("cull") || k.Contains("decoration") || k.Contains("tree") || k.Contains("imposter")
            || k.Contains("vehicle") || k.Contains("hair") || k.Contains("fur") || k.Contains("tessellation")
            || k is "pom_quality" or "damage_models_enabled")
            return ("Textures and detail", Untested);
        if (k.StartsWith("water", StringComparison.Ordinal) || k.StartsWith("volumetrics", StringComparison.Ordinal))
            return ("Water and volumetrics", Untested);
        return ("Lighting and effects", Untested);
    }

    // ---- The larp family's layout: the Windows launcher's tabs for LarpCity runners (Controls/LarpCitySettingsTabs.cs) ----

    private static readonly (string Tab, string Section, string Keys)[] LarpLayout =
    [
        ("Display", "Output", "monitor console display_mode resolution frame_rate sync_interval stretch"),
        ("Display", "Picture", "gamma exposure"),
        ("Display", "HDR10", "hdr"),
        ("Display", "Language", "language"),
        ("Display", "Menu", "style see text"),
        ("Display", "Other", ""),
        ("Controls", "Mouse", "enabled sensitivity mouse_sensitivity ads_sensitivity invert_y wheel_invert lmb_melee stick_drag_range walk_scale"),
        ("Controls", "Camera", "first_person vehicle_auto_center"),
        ("Controls", "Vehicle", "keyboard_driving flight_mouse"),
        ("Controls", "Controller", "controls prompts ds_triggers ds_trigger_strength ds_lightbar ds_haptics haptics_gain"),
        ("HUD and stats", "On-screen indicators", "advisor"),
        ("HUD and stats", "Performance panels", "perf_overlay panel_corner panel_scale panel_opacity panel_color"),
        ("HUD and stats", "Small panel", "panel_small_detail"),
        ("Memory", "Memory budgets", "stream_budget card_budget shader_heap nvapi_cvv"),
        ("Memory", "Pipeline cache", ""),
        ("Upscaling", "Upscaler", "upscaler scaling_mode upscaler_mode upscaler_sharpening"),
        ("Upscaling", "Detail", "taa texture_detail"),
        ("Frames", "Frame generation", "frame_generation frame_generator fg_backend"),
        ("Frames", "Latency", "reflex"),
        ("Frames", "Motion blur", "motion_blur motion_blur_limit motion_blur_scale"),
        ("Quality", "", ""), ("Shadows", "", ""), ("Textures", "", ""), ("Water and volumetrics", "", ""),
    ];

    /// <summary>The tabs of the larp family (Vodka macOS), in the Windows launcher's order.</summary>
    public static readonly string[] LarpTabs = LarpLayout.Select(r => r.Tab).Distinct().ToArray();

    /// <summary>Where an option goes for a larp-family runner: the Windows launcher's tab and section.</summary>
    public static (string Tab, string Section) PlaceLarp(GameSettingEntry e)
    {
        var k = e.Key.ToLowerInvariant();
        if (e.Section == "untested")
        {
            if (k.Contains("shadow") || k.StartsWith("rt_", StringComparison.Ordinal) || k == "bvh_quality") return ("Shadows", Untested);
            if (k.StartsWith("water", StringComparison.Ordinal) || k.StartsWith("volumetrics", StringComparison.Ordinal))
                return ("Water and volumetrics", Untested);
            if (k.StartsWith("tex", StringComparison.Ordinal) || k.Contains("lod") || k.Contains("texture") || k.Contains("mip")
                || k.Contains("cull") || k.Contains("decoration") || k == "object_detail_distance")
                return ("Textures", Untested);
            return ("Quality", Untested);
        }
        if (e.Section == "layer") return ("Memory", "Pipeline cache");
        foreach (var (tab, section, keys) in LarpLayout)
            if (keys.Length > 0 && keys.Split(' ').Contains(k)) return (tab, section);
        return ("Display", "Other");
    }

    /// <summary>The placement and tab order for a runner: the larp family's, or the MacBox/WinMac one.</summary>
    public static Func<GameSettingEntry, (string Tab, string Section)> PlacerFor(RunnerProfile p) =>
        UsesLarpLayout(p) ? PlaceLarp : Place;

    public static IReadOnlyList<string> TabsFor(RunnerProfile p) => UsesLarpLayout(p) ? LarpTabs : Tabs;

    /// <summary>Vodka macOS is the larp family: its tabs follow the Windows launcher's LarpCity runner settings.</summary>
    public static bool UsesLarpLayout(RunnerProfile p) => DataName(p) == "vodka-macos";

    /// <summary>The section title of the options the runner has not checked.</summary>
    public const string Untested = "Untested: the title reads these, their effect on a Mac is not known yet";

    /// <summary>The section title of the launch variables.</summary>
    public const string LaunchVariablesSection =
        "Size and frame rate: launch variables, saved in this runner's launch options (over its recommended settings)";

    /// <summary>The tabs in the order they are shown.</summary>
    public static readonly string[] Tabs =
        ["Picture", "Ray tracing and shadows", "Lighting and effects", "Textures and detail", "Water and volumetrics", "Controls"];

    private static (string Key, string Value)? Entry(string line)
    {
        var t = line.Trim();
        if (t.Length == 0 || t[0] is ';' or '#' or '[') return null;
        var eq = t.IndexOf('=');
        if (eq < 0) return null;
        var value = t[(eq + 1)..];
        var cut = value.IndexOfAny([';', '#']);
        if (cut >= 0) value = value[..cut];
        return (t[..eq].Trim(), value.Trim());
    }
}
