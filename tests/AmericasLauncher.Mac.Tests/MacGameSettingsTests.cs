using AmericasLauncher.Mac;
using Xunit;

namespace AmericasLauncher.Tests;

public class MacGameSettingsTests
{
    [Fact]
    public void Described_Options_Come_From_The_Files_Comments_In_Tabs()
    {
        var file = Path.Combine(Path.GetTempPath(), $"settings-{Guid.NewGuid():N}.ini");
        File.WriteAllText(file, """
            ; The layer's settings for this title.

            ; Settings whose effect was read in the title's code.
            [picture]

            ; Resolution. Output size the title renders at.
            ; Values: default, 1920x1080, 1280x720. Takes effect at the next start (once, at start). MACBOX_RESOLUTION wins over it.
            resolution = default

            ; Gamma. The picture's gamma.
            ; Values: default, 0 to 3. Takes effect at once.
            gamma = 2

            ; Motion blur scale. Strength of the motion blur.
            ; Values: default, 0.25, 0.5, 1. Takes effect at once.
            motion_blur_scale = default

            no_comment = 1

            [untested]

            ; Ray-traced sun shadows. Ray-traced shadows of the sun.
            ; Values: default, low, medium, high, ultra. Takes effect at once.
            rt_directional_shadows = default

            ; Water quality. Quality of the water.
            ; Values: default, low, high. Takes effect at once.
            water_quality = default
            """);
        try
        {
            var all = MacGameSettings.ReadDescribed(file);
            Assert.Equal(["resolution", "gamma", "motion_blur_scale", "rt_directional_shadows", "water_quality"], all.Select(e => e.Key));
            var resolution = all[0];
            Assert.Equal("Resolution", resolution.Label);
            Assert.Equal(["1920x1080", "1280x720"], resolution.Choices);
            Assert.False(resolution.Now);
            Assert.Contains("Output size the title renders at.", resolution.Hint);
            Assert.Equal(["0", "1", "2", "3"], all[1].Choices);
            Assert.True(all[1].Now);
            Assert.Equal(["0.25", "0.5", "1"], all[2].Choices);

            Assert.Equal(("Picture", "Output"), MacGameSettings.Place(resolution));
            Assert.Equal(("Picture", "Frames"), MacGameSettings.Place(all[2]));
            Assert.Equal(("Ray tracing and shadows", MacGameSettings.Untested), MacGameSettings.Place(all[3]));
            Assert.Equal(("Water and volumetrics", MacGameSettings.Untested), MacGameSettings.Place(all[4]));
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void Vodka_Macos_Settings_Are_In_Its_Cache_Home_And_Show_The_Untested_Too()
    {
        var catalog = MacRunnerCatalog.Load();
        var p = catalog.Profiles.First(x => x.Id == "vodka-macos");
        var path = MacGameSettings.FilePath(p, catalog.Extras(p))!;
        Assert.EndsWith(Path.Combine(".cache", "vodka-macos", "data", "7952987A", "settings.ini"), path);
        Assert.Contains(MacGameSettings.For(p), o => o.Key == "texture_detail");
        Assert.True(MacGameSettings.ShowsUntested(p));
        var winmac = catalog.Profiles.First(x => x.Id == "winmac");
        Assert.False(MacGameSettings.ShowsUntested(winmac));
    }

    [Fact]
    public void WinMac_Resolution_Frame_Rate_And_Upscaler_Mode_Are_Launch_Variables()
    {
        var catalog = MacRunnerCatalog.Load();
        foreach (var id in new[] { "winmac", "winmac-16gb" })
        {
            var p = catalog.Profiles.First(x => x.Id == id);
            // Gone from the F10 menu: the title ignores them in settings.ini.
            Assert.DoesNotContain(MacGameSettings.For(p), o => o.Key is "resolution" or "frame_rate" or "upscaler_mode");
            var launch = MacGameSettings.LaunchVariables(p);
            Assert.Equal(["Resolution", "Frame-rate cap"], launch.Take(2).Select(e => e.Label));
            Assert.All(launch.Take(3), e => Assert.Equal(("Picture", MacGameSettings.LaunchVariablesSection), MacGameSettings.Place(e)));
        }
        var winmac = MacGameSettings.LaunchVariables(catalog.Profiles.First(x => x.Id == "winmac"));
        Assert.Equal(["WINMAC_OUTPUT", "WINMAC_FRAME_HZ", "WINMAC_UPSCALER_MODE"], winmac.Take(3).Select(e => e.Key));
        var fork = MacGameSettings.LaunchVariables(catalog.Profiles.First(x => x.Id == "winmac-16gb"));
        Assert.Equal(["WINMAC_OUTPUT_SIZE", "WINMAC_FRAME_HZ", "WINMAC_RENDER_SCALE", "WINMAC_GRAPHICS_PRESET", "WINMAC_SKIP_PROBE_RESOLVE"],
            fork.Select(e => e.Key));
        var scale = fork[2];
        Assert.Equal("0.58", MacGameSettings.LaunchValue(scale, "balanced"));
        Assert.Equal("ultra performance", MacGameSettings.LaunchChoice(scale, "0.33"));
        Assert.Equal("0.7", MacGameSettings.LaunchChoice(scale, "0.7"));   // the recommended value, shown as it is
        Assert.Equal("1280x720", MacGameSettings.LaunchValue(fork[0], "1280x720"));
        Assert.Empty(MacGameSettings.LaunchVariables(catalog.Profiles.First(x => x.Id == "vodka-macos")));
    }

    [Fact]
    public void WinMac_New_Options_Are_Launch_Tiles_With_Named_Values_In_Their_Own_Tabs()
    {
        var catalog = MacRunnerCatalog.Load();
        var winmac = catalog.Profiles.First(x => x.Id == "winmac");
        var launch = MacGameSettings.LaunchVariables(winmac).ToDictionary(e => e.Key);
        foreach (var key in new[] { "WINMAC_FIDELITYFX_METALFX", "WINMAC_METAL_ASPECT_16_9", "WINMAC_METAL_RETINA",
                     "WINMAC_APPLE78", "WINMAC_CROWD_DENSITY", "WINMAC_TRAFFIC_DENSITY", "WINMAC_DRAW_SCALE",
                     "WINMAC_PREWARM", "WINMAC_PREWARM_JOBS", "WINMAC_SKIP_MOVIES", "WINMAC_KEYMAP", "WINMAC_PAD_RUMBLE" })
            Assert.Contains(key, launch.Keys);

        var aspect = launch["WINMAC_METAL_ASPECT_16_9"];
        Assert.Equal("0", MacGameSettings.LaunchValue(aspect, "stretch to fill"));
        Assert.Equal("fit 16:9", MacGameSettings.LaunchChoice(aspect, "1"));
        Assert.Equal("only", MacGameSettings.LaunchValue(launch["WINMAC_PREWARM"], "prepare only"));
        Assert.Equal("all", MacGameSettings.LaunchValue(launch["WINMAC_SKIP_MOVIES"], "skip"));
        Assert.Equal("1", MacGameSettings.LaunchValue(launch["WINMAC_METAL_RETINA"], "on"));
        Assert.Equal("4", MacGameSettings.LaunchValue(launch["WINMAC_PREWARM_JOBS"], "4"));   // no names: as it is

        Assert.Equal("World", MacGameSettings.Place(launch["WINMAC_DRAW_SCALE"]).Tab);
        Assert.Equal("Start-up", MacGameSettings.Place(launch["WINMAC_PREWARM"]).Tab);
        Assert.Equal("Controls", MacGameSettings.Place(launch["WINMAC_KEYMAP"]).Tab);
        Assert.Equal(("Picture", "Upscaler: launch variables"), MacGameSettings.Place(launch["WINMAC_FIDELITYFX_METALFX"]));

        // World density as WinMac.app shows it: percentages.
        Assert.Equal("0.5", MacGameSettings.LaunchValue(launch["WINMAC_CROWD_DENSITY"], "50%"));
        Assert.Equal("70%", MacGameSettings.LaunchChoice(launch["WINMAC_DRAW_SCALE"], "0.7"));
        Assert.Equal("150%", launch["WINMAC_TRAFFIC_DENSITY"].Choices[^1]);

        // Play with: keyboard and mouse, or an Xbox / DualSense / Nintendo controller (prompts and pads together).
        var play = launch["WINMAC_PROMPTS"];
        Assert.Equal("Controls", MacGameSettings.Place(play).Tab);
        Assert.Equal("keyboard", MacGameSettings.LaunchValue(play, "keyboard and mouse"));
        Assert.Equal("0", MacGameSettings.LinkedValues(play, "keyboard and mouse")["WINMAC_HOST_PADS"]);
        Assert.Equal("playstation", MacGameSettings.LaunchValue(play, "DualSense / PlayStation controller"));
        Assert.Null(MacGameSettings.LinkedValues(play, "DualSense / PlayStation controller")["WINMAC_HOST_PADS"]);
        Assert.Equal("Xbox controller", MacGameSettings.LaunchChoice(play, "xbox"));
        Assert.Null(MacGameSettings.LinkedValues(play, "default")["WINMAC_HOST_PADS"]);

        // The 16 GB fork (12.12) has none of them.
        Assert.DoesNotContain(MacGameSettings.LaunchVariables(catalog.Profiles.First(x => x.Id == "winmac-16gb")),
            e => e.Key is "WINMAC_FIDELITYFX_METALFX" or "WINMAC_PREWARM");
    }

    [Fact]
    public void WinMac_Upscaler_Is_One_List_With_FSR_4_And_MetalFX_As_WinMac_App()
    {
        var winmac = MacRunnerCatalog.Load().Profiles.First(x => x.Id == "winmac");
        var up = MacGameSettings.LaunchVariables(winmac).First(e => e.Key == "WINMAC_FIDELITYFX_METALFX");
        var set = new Dictionary<string, string?>();
        string? Get(string k) => set.TryGetValue(k, out var v) ? v : null;
        void Pick(string choice)
        {
            set[up.Key] = MacGameSettings.LaunchValue(up, choice);
            foreach (var (k, v) in MacGameSettings.LinkedValues(up, choice))
                if (!k.StartsWith(MacGameSettings.IniPrefix)) set[k] = v;
        }
        Pick("FSR 4.1.1 full model");
        Assert.Equal("temporal", Get("WINMAC_FIDELITYFX_METALFX"));
        Assert.Equal("412", Get("WINMAC_FSR4"));
        Assert.Equal("full", Get("WINMAC_FSR4_MODE"));
        Assert.Equal("FSR 4.1.1 full model", MacGameSettings.CurrentChoice(up, Get));
        Pick("MetalFX temporal");
        Assert.Null(Get("WINMAC_FSR4"));
        Assert.Equal("MetalFX temporal", MacGameSettings.CurrentChoice(up, Get));
        Assert.Equal("default", MacGameSettings.CurrentChoice(up, _ => null));
        Assert.Equal("default", MacGameSettings.LinkedValues(up, "MetalFX spatial")[MacGameSettings.IniPrefix + "upscaler"]);
        Assert.Contains("upscaler", MacGameSettings.HiddenIniKeys(winmac));
        // Every WinMac.app option group has a tab.
        foreach (var tab in new[] { "Memory", "Ray tracing", "World", "Start-up", "Controls" })
            Assert.Contains(MacGameSettings.LaunchVariables(winmac), e => MacGameSettings.Place(e).Tab == tab);
    }

    [Fact]
    public void WinMac_Quick_Sets_Name_Only_Its_Launch_Variables()
    {
        var winmac = MacRunnerCatalog.Load().Profiles.First(x => x.Id == "winmac");
        var sets = MacGameSettings.QuickSets(winmac);
        Assert.Equal(["Fastest", "Balanced", "Best picture", "Reset all"], sets.Select(s => s.Name));
        var known = MacGameSettings.LaunchVariables(winmac)
            .SelectMany(e => new[] { e.Key }.Concat(e.Also?.SelectMany(a => a.Value.Keys) ?? [])).ToHashSet();
        Assert.All(sets.SelectMany(s => s.Values.Keys), k => Assert.Contains(k, known));
        Assert.Empty(sets[^1].Values);
        Assert.Empty(MacGameSettings.QuickSets(MacRunnerCatalog.Load().Profiles.First(x => x.Id == "winmac-16gb")));
    }
}
