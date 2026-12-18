// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>What the Mac build needs to know about a runner beyond the shared runner fields
/// (the "mac" block of runners.mac.json). Paths are relative to the runner's source folder. Console is the
/// Xbox profile used until the user picks one: "x", "s" or "off". ConsoleFirst: the runner takes --console
/// before its other arguments (a native runner's script stops reading options at the game folder).
/// ShaderConverterEnv: the variable that gets the path of Apple's Metal Shader Converter, for setup and launch.
/// RayTracingEnv: the runner's switch for the game's ray tracing (MacBox's MACBOX_BVH_BUILDER, on by default); the
/// Ray tracing button sets it to 0. GameDirIni: an ini file (relative to the source folder) whose game_dir line the
/// runner reads instead of an argument (larp-macos's config/macos.ini); the launcher writes the game folder there.
/// Display: the output sizes the runner's engine draws (mac.display), for the Aspect ratio and Resolution buttons.</summary>
public sealed record MacRunnerExtras(
    string BuiltFile,
    IReadOnlyList<string> Checks,
    IReadOnlyList<string> Upscalers,
    string WinePrefix,
    string Console = "x",
    bool ConsoleFirst = false,
    string ShaderConverterEnv = "",
    string RayTracingEnv = "",
    string GameDirIni = "",
    IReadOnlyDictionary<string, string>? Env = null,
    MacRunnerTool? Tool = null,
    MacRunnerDisplay? Display = null)
{
    /// <summary>Variables the launcher sets for this runner's setup and every launch (mac.env); the player's launch
    /// options win over them.</summary>
    public IReadOnlyDictionary<string, string> AlwaysEnv => Env ?? new Dictionary<string, string>();

    public static readonly MacRunnerExtras None = new("", [], [], "");
}

/// <summary>An optional add-on a runner sets up with a script of its own once it is built (mac.tool): WinMac's FSR 4
/// upscaler. <see cref="Done"/> is a file (relative to the runner's source) that is there once it is set up.</summary>
public sealed record MacRunnerTool(string Label, string ReinstallLabel, string Command, string Done, string Hint);

/// <summary>The runners for Apple Silicon (Data/runners.mac.json): the shared runner fields plus Mac extras.</summary>
public sealed class MacRunnerCatalog
{
    private readonly Dictionary<string, MacRunnerExtras> _extras;

    public IReadOnlyList<RunnerProfile> Profiles { get; }

    private MacRunnerCatalog(List<RunnerProfile> profiles, Dictionary<string, MacRunnerExtras> extras)
    {
        Profiles = profiles;
        _extras = extras;
    }

    public static string FilePath => Path.Combine(AppContext.BaseDirectory, "Data", "runners.mac.json");

    /// <summary>The user's own runners, in the same form as runners.mac.json, added after the bundled ones:
    /// a runner of one's own (a local fork, a branch of one's own) that an update of the launcher does not
    /// replace or remove. An id already in the bundled list is skipped.</summary>
    public static string UserFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "runners.local.json");

    public static MacRunnerCatalog Load()
    {
        var profiles = new List<RunnerProfile>();
        var extras = new Dictionary<string, MacRunnerExtras>(StringComparer.OrdinalIgnoreCase);
        Read(File.ReadAllText(FilePath), profiles, extras);
        if (File.Exists(UserFilePath))
        {
            try { Read(File.ReadAllText(UserFilePath), profiles, extras); }
            catch (Exception ex) when (ex is JsonException or IOException)
            {
                Console.Error.WriteLine($"runners.local.json was not read: {ex.Message}");
            }
        }
        return new MacRunnerCatalog(profiles, extras);
    }

    private static void Read(string json, List<RunnerProfile> profiles, Dictionary<string, MacRunnerExtras> extras)
    {
        var known = profiles.Select(p => p.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var added = (JsonSerializer.Deserialize<List<RunnerProfile>>(json) ?? new()).Where(p => !known.Contains(p.Id)).ToList();
        profiles.AddRange(added);
        var ids = added.Select(p => p.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // The shared RunnerProfile ignores the "mac" block, so it is read in a second pass.
        using var doc = JsonDocument.Parse(json);
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            if (item.TryGetProperty("id", out var idProp) && !ids.Contains(idProp.GetString() ?? "")) continue;
            if (!item.TryGetProperty("id", out var id) || !item.TryGetProperty("mac", out var mac)) continue;
            extras[id.GetString() ?? ""] = new MacRunnerExtras(
                Str(mac, "builtFile"), List(mac, "checks"), List(mac, "upscalers"), HomePath(Str(mac, "winePrefix")),
                Str(mac, "console") is "s" or "off" ? Str(mac, "console") : "x",
                mac.TryGetProperty("consoleFirst", out var first) && first.ValueKind == JsonValueKind.True,
                Str(mac, "shaderConverterEnv"),
                Str(mac, "rayTracingEnv"),
                Str(mac, "gameDirIni"),
                mac.TryGetProperty("env", out var envProp) && envProp.ValueKind == JsonValueKind.Object
                    ? envProp.EnumerateObject().ToDictionary(e => e.Name, e => e.Value.GetString() ?? "")
                    : null,
                mac.TryGetProperty("tool", out var tool) && tool.ValueKind == JsonValueKind.Object && Str(tool, "command") != ""
                    ? new MacRunnerTool(Str(tool, "label"), Str(tool, "reinstallLabel"), Str(tool, "command"),
                        Str(tool, "done"), Str(tool, "hint"))
                    : null,
                mac.TryGetProperty("display", out var display) && display.ValueKind == JsonValueKind.Object
                    && Str(display, "env") != "" && List(display, "sizes").Where(s => MacDisplay.Parse(s) != null).ToList() is { Count: > 0 } sizes
                    ? new MacRunnerDisplay(Str(display, "env"), sizes, Str(display, "fillEnv"), Str(display, "fillValue"),
                        display.TryGetProperty("anySize", out var any) && any.ValueKind == JsonValueKind.True)
                    : null);
        }
    }

    public MacRunnerExtras Extras(RunnerProfile p) =>
        _extras.TryGetValue(p.Id, out var e) ? e : MacRunnerExtras.None;

    /// <summary>True when the runner takes --console series-s|series-x: every VIctory fork (it builds victory.exe),
    /// whether its launch script is victory.sh (run --execute) or a script of its own such as Halfwave's
    /// play-main-mac.sh, which the shared <see cref="RunnerProfile.SupportsConsole"/> does not see.</summary>
    public bool SupportsConsole(RunnerProfile p) =>
        p.SupportsConsole || Extras(p).ConsoleFirst || Extras(p).BuiltFile.EndsWith("victory.exe", StringComparison.OrdinalIgnoreCase);

    /// <summary>True once the runner's setup has built it. Its launch script already exists right after
    /// cloning, so the built file is what counts.</summary>
    public bool IsInstalled(RunnerProfile p)
    {
        var built = Extras(p).BuiltFile;
        return built != "" && File.Exists(Path.Combine(RunnerService.SourceDir(p), built));
    }

    /// <summary>True once the runner's add-on (<see cref="MacRunnerTool"/>) is set up.</summary>
    public bool ToolInstalled(RunnerProfile p) =>
        Extras(p).Tool is { Done.Length: > 0 } t && File.Exists(Path.Combine(RunnerService.SourceDir(p), t.Done));

    /// <summary>"~/..." made absolute: a runner may keep its Wine prefix outside its checkout (MacBox's runtime
    /// refuses caches inside its source tree). Other paths stay relative to the runner's source folder.</summary>
    private static string HomePath(string path) =>
        path.StartsWith("~/", StringComparison.Ordinal)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), path[2..])
            : path;

    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static IReadOnlyList<string> List(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array
            ? v.EnumerateArray().Select(x => x.GetString() ?? "").Where(s => s != "").ToList()
            : [];
}
