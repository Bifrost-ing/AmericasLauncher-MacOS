// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Models;

namespace AmericasLauncher.Mac;

/// <summary>
/// Settings only the Mac build has, kept in mac-settings.json next to the shared config.json (the shared
/// AppConfig is not changed): the upscaler per runner and the AMD FidelityFX (FSR) folder.
/// </summary>
public sealed class MacSettings
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    /// <summary>Runner id -> "game", "fsr" or "off".</summary>
    public Dictionary<string, string> Upscaler { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Runner id -> the memory profile picked for its recommended settings ("apple-16gb" ...); a runner
    /// that is not here, or "auto", follows this Mac's memory.</summary>
    public Dictionary<string, string> MemoryProfile { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Runners whose ray tracing is turned off with the Ray tracing button (it is on for every other).</summary>
    public HashSet<string> RayTracingOff { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Runner id -> the WinMac lighting choice ("auto", "0", "1", "compute" or "hybrid"); a runner that is not
    /// here follows this Mac ("auto").</summary>
    public Dictionary<string, string> Lighting { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The folder with amd_fidelityfx_upscaler_dx12.dll, or "" when not set.</summary>
    public string FidelityFxDir { get; set; } = "";

    /// <summary>Apple's Game Porting Toolkit .dmg when the user keeps it outside Downloads, or "".</summary>
    public string ToolkitDmg { get; set; } = "";

    /// <summary>The sidebar is folded into an icon rail (v3.0.0).</summary>
    public bool SidebarCollapsed { get; set; }

    /// <summary>Launch's runner pages are folded away in the sidebar (v3.0.0).</summary>
    public bool LaunchGroupFolded { get; set; }

    /// <summary>Never throws: a missing or unreadable file gives the defaults.</summary>
    public static MacSettings Load()
    {
        try
        {
            if (File.Exists(MacPaths.SettingsFile))
            {
                var s = JsonSerializer.Deserialize<MacSettings>(File.ReadAllText(MacPaths.SettingsFile)) ?? new();
                s.Upscaler = new Dictionary<string, string>(s.Upscaler ?? new(), StringComparer.OrdinalIgnoreCase);
                s.MemoryProfile = new Dictionary<string, string>(s.MemoryProfile ?? new(), StringComparer.OrdinalIgnoreCase);
                s.RayTracingOff = new HashSet<string>(s.RayTracingOff ?? new(), StringComparer.OrdinalIgnoreCase);
                s.Lighting = new Dictionary<string, string>(s.Lighting ?? new(), StringComparer.OrdinalIgnoreCase);
                s.FidelityFxDir ??= "";
                s.ToolkitDmg ??= "";
                return s;
            }
        }
        catch (Exception) { /* unreadable: defaults */ }
        return new MacSettings();
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(MacPaths.SettingsFile)!);
        File.WriteAllText(MacPaths.SettingsFile, JsonSerializer.Serialize(this, Options));
    }

    /// <summary>The runner's upscaler: the saved choice if the runner supports it, else its first supported one,
    /// else "off".</summary>
    public string UpscalerFor(RunnerProfile p, MacRunnerExtras extras)
    {
        if (Upscaler.TryGetValue(p.Id, out var saved) && (saved == "off" || extras.Upscalers.Contains(saved)))
            return extras.Upscalers.Count == 0 ? "off" : saved;
        return extras.Upscalers.Count > 0 ? extras.Upscalers[0] : "off";
    }

    /// <summary>The memory profile picked for <paramref name="p"/>: one it has settings for, else "auto".</summary>
    public string MemoryChoiceFor(RunnerProfile p) =>
        MemoryProfile.TryGetValue(p.Id, out var key) && MacMemory.ProfilesOf(p).Contains(key) ? key : "auto";

    /// <summary>The lighting choice saved for <paramref name="p"/>: "auto" unless it picked one of WinMac's modes.</summary>
    public string LightingChoiceFor(RunnerProfile p) =>
        MacLighting.Normalize(Lighting.GetValueOrDefault(p.Id));

    /// <summary>The memory profile whose recommended settings <paramref name="p"/> starts with on a Mac with
    /// <paramref name="bytes"/>: the one picked, else the one for this Mac's memory.</summary>
    public string MemoryKeyFor(RunnerProfile p, long bytes) =>
        MemoryChoiceFor(p) is var key && key != "auto" ? key : MacMemory.PresetKey(bytes);

    public static string Label(string upscaler) => upscaler switch
    {
        "game" => "Upscaler: Game",
        "fsr" => "Upscaler: FSR",
        _ => "Upscaler: Off"
    };
}
