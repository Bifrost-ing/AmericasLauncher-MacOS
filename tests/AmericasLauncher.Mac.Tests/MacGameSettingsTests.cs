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
            Assert.Equal(["Resolution", "Frame-rate cap", "Upscaler mode"], launch.Take(3).Select(e => e.Label));
            Assert.All(launch, e => Assert.Equal(("Picture", MacGameSettings.LaunchVariablesSection), MacGameSettings.Place(e)));
        }
        var winmac = MacGameSettings.LaunchVariables(catalog.Profiles.First(x => x.Id == "winmac"));
        Assert.Equal(["WINMAC_OUTPUT", "WINMAC_FRAME_HZ", "WINMAC_UPSCALER_MODE"], winmac.Select(e => e.Key));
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
}
