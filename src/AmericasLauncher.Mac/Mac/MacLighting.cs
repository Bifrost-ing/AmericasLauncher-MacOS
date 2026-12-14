// SPDX-License-Identifier: GPL-2.0-only
using System.Text.RegularExpressions;
using AmericasLauncher.Models;

namespace AmericasLauncher.Mac;

/// <summary>
/// The lighting modes of WinMac (its README, "Lighting modes"): the value of RAYS in front of its launcher. The
/// launcher's own menu (Play > Lighting) offers the same five choices. "auto" picks one by this Mac's hardware and
/// memory; the choice is saved per runner in mac-settings.json.
/// </summary>
public static class MacLighting
{
    /// <summary>The choice that follows this Mac (see <see cref="AutoFor"/>).</summary>
    public const string Auto = "auto";

    /// <summary>The Apple GPU generation that has ray-tracing hardware (M3 and newer).</summary>
    public const int FirstGenerationWithRayHardware = 3;

    /// <summary>One lighting mode: the key saved in settings, its label, the RAYS value and what it does.</summary>
    public sealed record Mode(string Key, string Label, string Rays, string Hint);

    /// <summary>The modes a WinMac user can choose, in the order the button cycles through them (after auto).</summary>
    public static readonly IReadOnlyList<Mode> Modes =
    [
        new("0", "No rays", "0",
            "Even fill light without ray tracing. Usually the fastest overall."),
        new("1", "Hardware rays", "1",
            "The title's ray-traced lighting on the Mac GPU's ray-tracing hardware, with the bundled tracing pack. Needs M3 or newer. Keep the render scale at Balanced (58%): above it the GPU can stall in heavy foliage scenes (known issue on a 24 GB M5 Pro)."),
        new("compute", "Compute rays", "compute",
            "The title's own ray programs as translated compute. Slower, but works without ray-tracing hardware."),
        new("hybrid", "Hybrid (experimental)", "hybrid",
            "One screen-probe pass in compute with the other hardware replacements. Pays for both structure builders."),
    ];

    /// <summary>True for the WinMac runner (its id starts with "winmac"); the other runners have no lighting choice.</summary>
    public static bool Supports(RunnerProfile p) => p.Id.StartsWith("winmac", StringComparison.OrdinalIgnoreCase);

    /// <summary>The Apple GPU generation in an "Apple M5 Pro" brand string (5), or null when it is not one.</summary>
    public static int? ChipGeneration(string brand)
    {
        var m = Regex.Match(brand ?? "", @"\bApple M(\d+)\b");
        return m.Success && int.TryParse(m.Groups[1].Value, out var n) ? n : null;
    }

    /// <summary>
    /// What "auto" picks: hardware rays on an M3 or newer with more memory than the 16 and 18 GB Macs (the bundled
    /// pack was measured on a 24 GB M5 Pro and the smaller Macs are short of memory for it); otherwise no rays, the
    /// launcher's own default. Compute rays and hybrid are never picked by themselves: they are slower.
    /// </summary>
    public static string AutoFor(long bytes, string brand)
    {
        var gen = ChipGeneration(brand);
        return gen >= FirstGenerationWithRayHardware && bytes > MacMemory.SmallMacBytes ? "1" : "0";
    }

    /// <summary>The mode for a saved choice: "auto" or one of <see cref="Modes"/>' keys; anything else is auto.</summary>
    public static string Normalize(string? choice) =>
        Modes.Any(m => m.Key == choice) ? choice! : Auto;

    /// <summary>The label of a saved choice, shown on the button.</summary>
    public static string LabelOf(string choice, long bytes, string brand)
    {
        if (choice == Auto)
        {
            var resolved = Modes.First(m => m.Rays == AutoFor(bytes, brand));
            return $"auto ({resolved.Label})";
        }
        return Modes.First(m => m.Key == choice).Label;
    }

    /// <summary>
    /// The environment the launcher starts with for a choice: RAYS, and RAYS_PLUS=1 with hardware rays, as WinMac's
    /// own menu sets them. Empty for nothing to set. The user's own Launch Options still win over these.
    /// </summary>
    public static Dictionary<string, string> Env(string choice, long bytes, string brand)
    {
        var rays = choice == Auto ? AutoFor(bytes, brand) : Modes.First(m => m.Key == choice).Rays;
        var env = new Dictionary<string, string> { ["RAYS"] = rays };
        if (rays == "1") env["RAYS_PLUS"] = "1";
        return env;
    }
}
