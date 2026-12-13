// SPDX-License-Identifier: GPL-2.0-only
using System.Runtime.InteropServices;
using AmericasLauncher.Models;

namespace AmericasLauncher.Mac;

/// <summary>
/// The Mac's memory: which recommended settings fit it, and how full it is while a game runs
/// (the same numbers as macOS's memory_pressure and swap usage).
/// </summary>
public static partial class MacMemory
{
    /// <summary>Macs up to this size (16 and 18 GB) get the tighter "apple-16gb" settings.</summary>
    public const long SmallMacBytes = 20L << 30;

    /// <summary>The memory profiles a runner can recommend settings for, smallest first: the key in its
    /// "recommended" block, the label, the largest Mac it is picked for, and the Xbox profile its project pairs with
    /// it. The sizes follow MacBox's own presets (macbox.sh: low-ram to 18 GiB, balanced to 36, high to 48, quality
    /// above).</summary>
    public static readonly IReadOnlyList<(string Key, string Label, long MaxBytes, string Console)> Profiles =
    [
        ("apple-16gb", "16 GB", SmallMacBytes, "s"),
        ("apple-36gb", "24-36 GB", 40L << 30, "s"),
        ("apple-48gb", "48 GB", 52L << 30, "s"),
        ("apple-64gb", "64 GB+", long.MaxValue, "x")
    ];

    public static long PhysicalBytes => GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;

    /// <summary>The memory-profile key for a Mac with <paramref name="bytes"/> of memory.</summary>
    public static string PresetKey(long bytes) => Profiles.First(t => bytes <= t.MaxBytes).Key;

    /// <summary>The label of a memory-profile key ("16 GB"), or the key itself.</summary>
    public static string ProfileLabel(string key) => Profiles.FirstOrDefault(t => t.Key == key).Label ?? key;

    /// <summary>The memory profiles <paramref name="p"/> has settings of its own for, smallest first.</summary>
    public static IReadOnlyList<string> ProfilesOf(RunnerProfile p) =>
        Profiles.Where(t => p.Recommended.ContainsKey(t.Key)).Select(t => t.Key).ToList();

    /// <summary>The runner's recommended settings for this Mac: those for its memory profile when it has them, else
    /// its "apple" ones (else "both").</summary>
    public static RecommendedPreset? PresetFor(RunnerProfile p, long? bytes = null) =>
        PresetFor(p, PresetKey(bytes ?? PhysicalBytes));

    /// <summary>The runner's recommended settings for the memory profile <paramref name="key"/>, else its "apple"
    /// ones (else "both").</summary>
    public static RecommendedPreset? PresetFor(RunnerProfile p, string key) =>
        p.Recommended.TryGetValue(key, out var preset) ? preset : p.PresetFor("apple");

    /// <summary>The warning shown before launching such a runner on a small Mac.</summary>
    public const string SmallMacWarning =
        "• Warning: BareMetalVI on a Mac with 16 GB does not fit the open world in memory yet. The GPU runs out of " +
        "memory as the world loads, and macOS can restart the whole Mac (kernel panic). Save your work in other apps first.";

    /// <summary>Runners that run out of GPU memory loading the world on a 16 or 18 GB Mac. BareMetalVI ef37a6cc on a
    /// 16 GB M1 Pro, Series S: kIOGPUCommandBufferCallbackErrorOutOfMemory at about frame 1,600 with 2048 or 1024 MB
    /// texture budgets, and twice a kernel panic minutes after a GPU page fault.</summary>
    private static readonly HashSet<string> RunOutOfMemoryOnSmallMac = ["baremetalvi"];

    /// <summary>True when the dialog before a launch warns that <paramref name="p"/> runs out of memory on this Mac.</summary>
    public static bool WarnsOnSmallMac(RunnerProfile p, long bytes) =>
        bytes <= SmallMacBytes && RunOutOfMemoryOnSmallMac.Contains(p.Id);

    /// <summary>Free memory in percent and swap in use, or null where macOS does not say.</summary>
    public static (int FreePercent, double SwapGb)? Pressure()
    {
        try
        {
            int level = 0;
            var size = (nint)sizeof(int);
            if (sysctlbyname("kern.memorystatus_level", ref level, ref size, 0, 0) != 0) return null;
            var swap = new XswUsage();
            size = Marshal.SizeOf<XswUsage>();
            if (sysctlbyname("vm.swapusage", ref swap, ref size, 0, 0) != 0) return null;
            return (level, swap.Used / (double)(1L << 30));
        }
        catch { return null; }   // not on macOS
    }

    /// <summary>A note for the status line, and how serious it is: 0 fine, 1 getting full, 2 about to slow to a crawl.
    /// On a 16 GB M1 Pro the game ran steadily with 4 GB of swap and crawled past 5.5 GB.</summary>
    public static (string Text, int Level) Describe(int freePercent, double swapGb)
    {
        var text = $"free {freePercent}% · swap {swapGb:0.0} GB";
        var level = swapGb >= 5.5 || freePercent < 4 ? 2 : swapGb >= 4.5 || freePercent < 7 ? 1 : 0;
        return (text, level);
    }

    /// <summary>A text sysctl such as hw.model ("MacBookPro18,3"), or "" where there is none.</summary>
    public static string SysctlString(string name)
    {
        try
        {
            nint size = 0;
            if (sysctlbyname(name, null, ref size, 0, 0) != 0 || size <= 0) return "";
            var buffer = new byte[size];
            if (sysctlbyname(name, buffer, ref size, 0, 0) != 0) return "";
            return System.Text.Encoding.UTF8.GetString(buffer, 0, (int)size).TrimEnd('\0');
        }
        catch { return ""; }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct XswUsage
    {
        public ulong Total, Avail, Used;
        public uint PageSize;
        public byte Encrypted;
    }

    [LibraryImport("libc", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int sysctlbyname(string name, ref int value, ref nint size, nint newValue, nint newSize);

    [LibraryImport("libc", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int sysctlbyname(string name, byte[]? value, ref nint size, nint newValue, nint newSize);

    [LibraryImport("libc", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int sysctlbyname(string name, ref XswUsage value, ref nint size, nint newValue, nint newSize);
}
