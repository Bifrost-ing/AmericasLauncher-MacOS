// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Headless.XUnit;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class MacMemoryTests
{
    private const long GB = 1L << 30;

    [Theory]
    [InlineData(8, "apple-16gb")]
    [InlineData(16, "apple-16gb")]
    [InlineData(18, "apple-16gb")]
    [InlineData(24, "apple-36gb")]
    [InlineData(36, "apple-36gb")]
    [InlineData(48, "apple-48gb")]
    [InlineData(64, "apple-64gb")]
    [InlineData(128, "apple-64gb")]
    public void Preset_Key_Follows_The_Macs_Memory(int gb, string key) => Assert.Equal(key, MacMemory.PresetKey(gb * GB));

    [Fact]
    public void A_Runner_Without_16_GB_Settings_Uses_Its_Apple_Ones()
    {
        var p = new RunnerProfile();
        p.Recommended["apple"] = new RecommendedPreset { Summary = "apple" };
        Assert.Equal("apple", MacMemory.PresetFor(p, 16 * GB)!.Summary);
    }

    [Fact]
    public void A_Runner_Without_A_Profile_For_This_Mac_Uses_Its_Apple_Ones()
    {
        var p = new RunnerProfile();
        p.Recommended["apple"] = new RecommendedPreset { Summary = "apple" };
        p.Recommended["apple-16gb"] = new RecommendedPreset { Summary = "16" };
        Assert.Equal("16", MacMemory.PresetFor(p, 16 * GB)!.Summary);
        Assert.Equal("apple", MacMemory.PresetFor(p, 32 * GB)!.Summary);
        Assert.Equal(["apple-16gb"], MacMemory.ProfilesOf(p));
    }

    [Theory]
    [InlineData(16, "apple-16gb", "128", "0")]
    [InlineData(32, "apple-36gb", "256", "1")]
    [InlineData(48, "apple-48gb", "0", "1")]
    [InlineData(96, "apple-64gb", "0", "1")]
    public void The_Srt_Fork_Gets_Its_Own_Preset_For_The_Macs_Memory(int gb, string key, string texDim, string fg)
    {
        var srt = MacRunnerCatalog.Load().Profiles.Single(p => p.Id == "macbox-srt");
        Assert.Equal(["apple-16gb", "apple-36gb", "apple-48gb", "apple-64gb"], MacMemory.ProfilesOf(srt));
        var env = MacMemory.PresetFor(srt, gb * GB)!.Env.ToDictionary(e => e.Name, e => e.Value);
        Assert.Same(srt.Recommended[key], MacMemory.PresetFor(srt, gb * GB));
        Assert.Equal("metal", env["MACBOX_GPU"]);
        Assert.Equal(texDim, env["MACBOX_METAL_MAX_TEX_DIM"]);
        Assert.Equal(fg, env["MACBOX_METALFX_FG"]);
        Assert.All(srt.Recommended.Values.SelectMany(r => r.Env), e => Assert.NotEqual("", e.Description));
        // Ray tracing stays as the runner has it; only the Ray tracing button turns it off.
        Assert.DoesNotContain(srt.Recommended.Values.SelectMany(r => r.Env), e => e.Name is "MACBOX_METAL_HW_RT" or "MACBOX_BVH_BUILDER");
        Assert.Equal("MACBOX_BVH_BUILDER", MacRunnerCatalog.Load().Extras(srt).RayTracingEnv);
    }

    [Fact]
    public void The_16_GB_Srt_Preset_Has_The_Forks_Low_Ram_Memory_Switches()
    {
        var srt = MacRunnerCatalog.Load().Profiles.Single(p => p.Id == "macbox-srt");
        var env = srt.Recommended["apple-16gb"].Env.ToDictionary(e => e.Name, e => e.Value);
        Assert.Equal("1280x720", env["MACBOX_WINDOW_MAX"]);
        Assert.Equal("0", env["MACBOX_METAL_RETINA"]);
        Assert.Equal("2", env["MACBOX_METAL_BUDGET_GB"]);
        Assert.Equal("0.75", env["MACBOX_RENDER_SCALE"]);
        Assert.Equal("1", env["MACBOX_TIGHT_HEAPS"]);
        Assert.Equal("1", env["MACBOX_METAL_RESIDENCY_DETACH"]);
        Assert.Equal("0", env["MACBOX_MLOCK_XMEM"]);
        // The launcher's 16 GB fixes, tested on a 16 GB M1 Pro: a smaller stream pool (from its patch)
        // and up-front wraps (lazy wraps gave GPU page faults as the world loads).
        Assert.Equal("2200", env["MACBOX_STREAM_BUDGET_MB"]);
        Assert.Equal("0", env["MACBOX_METAL_LAZY_CPU_WRAPS"]);
    }

    [Fact]
    public void The_Srt_Fork_Gets_The_16_GB_Memory_Patch_And_The_App_Ships_It()
    {
        var srt = MacRunnerCatalog.Load().Profiles.Single(p => p.Id == "macbox-srt");
        Assert.Equal(["macbox-srt-16gb-memory.patch"], srt.Patches);
        var patch = Path.Combine(RunnerService.PatchesDir, "macbox-srt-16gb-memory.patch");
        Assert.True(File.Exists(patch), patch);
        Assert.Contains("MACBOX_STREAM_BUDGET_MB", File.ReadAllText(patch));
    }

    [Fact]
    public void A_Picked_Memory_Profile_Wins_Over_The_Macs_Memory()
    {
        var srt = MacRunnerCatalog.Load().Profiles.Single(p => p.Id == "macbox-srt");
        var settings = new MacSettings();
        Assert.Equal("auto", settings.MemoryChoiceFor(srt));
        Assert.Equal("apple-16gb", settings.MemoryKeyFor(srt, 16 * GB));
        settings.MemoryProfile["macbox-srt"] = "apple-36gb";
        Assert.Equal("apple-36gb", settings.MemoryKeyFor(srt, 16 * GB));
        settings.MemoryProfile["macbox-srt"] = "apple-99gb";   // not one the runner has
        Assert.Equal("auto", settings.MemoryChoiceFor(srt));
        Assert.Equal("apple-64gb", settings.MemoryKeyFor(srt, 64 * GB));
    }

    [Theory]
    [InlineData(40, 1.0, 0)]
    [InlineData(9, 4.0, 0)]
    [InlineData(9, 4.6, 1)]
    [InlineData(6, 2.0, 1)]
    [InlineData(7, 5.6, 2)]
    [InlineData(3, 1.0, 2)]
    public void Memory_Levels(int free, double swap, int level)
    {
        var (text, l) = MacMemory.Describe(free, swap);
        Assert.Equal(level, l);
        Assert.Equal($"free {free}% · swap {swap:0.0} GB", text);
    }

    [Fact]
    public void Reads_This_Macs_Memory()
    {
        var pressure = MacMemory.Pressure();
        Assert.NotNull(pressure);
        Assert.InRange(pressure.Value.FreePercent, 1, 100);
        Assert.InRange(pressure.Value.SwapGb, 0, 512);
        Assert.True(MacMemory.PhysicalBytes >= GB);   // CI runs in a small virtual Mac
    }
    [Theory]
    [InlineData("baremetalvi", 16, true)]
    [InlineData("baremetalvi", 18, true)]
    [InlineData("baremetalvi", 32, false)]
    [InlineData("macbox", 16, false)]
    public void Before_Launch_Warns_About_Runners_That_Run_Out_Of_Memory_On_A_16_GB_Mac(string id, int gb, bool warns)
    {
        var text = MainWindow.BeforeLaunchText(new RunnerProfile { Id = id }, gb * GB);
        Assert.Equal(warns, text.Contains(MacMemory.SmallMacWarning));
        Assert.EndsWith("Start the game now?", text);
        // Each line of the dialog is translated on its own.
        var uk = MacLocalizer.T(text, MacLocalizer.Ukrainian);
        Assert.DoesNotContain("Before the game starts", uk);
        Assert.Equal(warns, uk.Contains("kernel panic"));
    }

    [Theory]
    [InlineData("larp-macos", "Apple M1 Pro", 16, true)]
    [InlineData("vodka-macos", "Apple M5", 16, true)]
    [InlineData("vodka-macos", "Apple M3 Max", 36, false)]
    [InlineData("macbox", "Apple M1 Pro", 16, false)]
    public void Before_Launch_Warns_That_Larp_Runners_Start_Untested_Below_An_M3_With_24_GB(string id, string chip, int gb, bool warns)
    {
        var text = MainWindow.BeforeLaunchText(new RunnerProfile { Id = id }, gb * GB, chip);
        Assert.Equal(warns, text.Contains(MainWindow.LarpUnsupportedWarning));
        Assert.DoesNotContain("Xbox", text);
        Assert.Equal(warns, MacLocalizer.T(text, MacLocalizer.Ukrainian).Contains("не перевірений"));
    }
}
