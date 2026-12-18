// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using AmericasLauncher.Mac;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Tests;

public class MacDisplayTests
{
    private static readonly MacRunnerDisplay Wide = new("WINMAC_OUTPUT",
        ["1280x720", "1664x936", "1920x1080", "2560x1440", "3840x2160", "2560x1080", "3440x1440", "3840x1080", "5120x1440"],
        "WINMAC_METAL_ASPECT_16_9", "0", AnySize: true);

    [Theory]
    [InlineData("1920x1080", "16:9")]
    [InlineData("2560x1600", "16:10")]
    [InlineData("2560x1080", "21:9")]
    [InlineData("3440x1440", "21:9")]
    [InlineData("3840x1080", "32:9")]
    [InlineData("5120x1440", "32:9")]
    [InlineData("1280x1024", "5:4")]
    [InlineData("nonsense", "default")]
    public void Shapes_Have_The_Names_Players_Use(string size, string aspect) =>
        Assert.Equal(aspect, MacDisplay.AspectOf(size));

    [Fact]
    public void Aspect_Cycles_Through_The_Runners_Shapes_At_The_Same_Height_Then_Back_To_Default()
    {
        Assert.Equal(["16:9", "21:9", "32:9"], MacDisplay.Aspects(Wide));
        Assert.Equal("1920x1080", MacDisplay.NextAspect(Wide, null));
        Assert.Equal("2560x1080", MacDisplay.NextAspect(Wide, "1920x1080"));
        Assert.Equal("3840x1080", MacDisplay.NextAspect(Wide, "2560x1080"));
        Assert.Null(MacDisplay.NextAspect(Wide, "3840x1080"));
        // A 1440p picture stays 1440p across shapes.
        Assert.Equal("3440x1440", MacDisplay.NextAspect(Wide, "2560x1440"));
        Assert.Equal("5120x1440", MacDisplay.NextAspect(Wide, "3440x1440"));
    }

    [Fact]
    public void Resolution_Cycles_Within_The_Chosen_Shape()
    {
        Assert.Equal("5120x1440", MacDisplay.NextSize(Wide, "3840x1080"));
        Assert.Equal("3840x1080", MacDisplay.NextSize(Wide, "5120x1440"));
        // From default: the 16:9 sizes, then default again.
        Assert.Equal("1280x720", MacDisplay.NextSize(Wide, null));
        Assert.Equal("2560x1440", MacDisplay.NextSize(Wide, "1920x1080"));
        Assert.Equal("3840x2160", MacDisplay.NextSize(Wide, "2560x1440"));
        Assert.Equal("1280x720", MacDisplay.NextSize(Wide, "3840x2160"));
    }

    [Fact]
    public void A_Wide_Output_Is_Shown_Whole_Unless_The_Player_Chose_The_Fit()
    {
        var logs = new List<string>();
        var env = new Dictionary<string, string?> { ["WINMAC_OUTPUT"] = "5120x1440" };
        MacDisplay.FillShape(Wide, env, logs.Add);
        Assert.Equal("0", env["WINMAC_METAL_ASPECT_16_9"]);
        Assert.Contains(logs, l => l.Contains("32:9"));

        var chosen = new Dictionary<string, string?> { ["WINMAC_OUTPUT"] = "5120x1440", ["WINMAC_METAL_ASPECT_16_9"] = "1" };
        MacDisplay.FillShape(Wide, chosen, _ => { });
        Assert.Equal("1", chosen["WINMAC_METAL_ASPECT_16_9"]);

        var standard = new Dictionary<string, string?> { ["WINMAC_OUTPUT"] = "2560x1440" };
        MacDisplay.FillShape(Wide, standard, _ => { });
        Assert.False(standard.ContainsKey("WINMAC_METAL_ASPECT_16_9"));

        var unset = new Dictionary<string, string?>();
        MacDisplay.FillShape(Wide, unset, _ => { });
        MacDisplay.FillShape(null, unset, _ => { });
        Assert.Empty(unset);
    }

    [Fact]
    public void Runners_List_Only_The_Sizes_Their_Engines_Draw()
    {
        var catalog = MacRunnerCatalog.Load();
        MacRunnerDisplay? Of(string id) => catalog.Extras(catalog.Profiles.First(p => p.Id == id)).Display;

        var winmac = Of("winmac")!;
        Assert.Equal("WINMAC_OUTPUT", winmac.Env);
        Assert.Equal(["16:9", "21:9", "32:9"], MacDisplay.Aspects(winmac));
        Assert.Contains("5120x1440", winmac.Sizes);
        Assert.Equal(("WINMAC_METAL_ASPECT_16_9", "0"), (winmac.FillEnv, winmac.FillValue));
        Assert.True(winmac.AnySize);
        Assert.False(Of("winmac-16gb")!.AnySize);   // its UI pool patch knows three sizes only
        Assert.False(Of("baremetalvi")!.AnySize);

        // 16:9 only: the WinMac 16 GB fork's UI pool sizes and BareMetal's display modes.
        Assert.Equal("WINMAC_OUTPUT_SIZE", Of("winmac-16gb")!.Env);
        Assert.Equal(["16:9"], MacDisplay.Aspects(Of("winmac-16gb")!));
        Assert.Equal("BAREMETAL_OUTPUT", Of("baremetalvi")!.Env);
        Assert.Equal(["16:9"], MacDisplay.Aspects(Of("baremetalvi")!));

        // Runners whose engines take no output size from the launcher show no buttons.
        Assert.Null(Of("macbox"));
        Assert.Null(Of("palmera"));
    }

    [Fact]
    public void WinMac_Resolution_Row_Offers_The_Same_Sizes_As_The_Buttons()
    {
        var catalog = MacRunnerCatalog.Load();
        var winmac = catalog.Profiles.First(p => p.Id == "winmac");
        var row = MacGameSettings.LaunchVariables(winmac).First(e => e.Key == "WINMAC_OUTPUT");
        Assert.Equal(catalog.Extras(winmac).Display!.Sizes.OrderBy(s => s), row.Choices.Where(c => c != "fit my screen").OrderBy(s => s));
        Assert.Equal("fit", MacGameSettings.LaunchValue(row, "fit my screen"));
        Assert.Equal("fit my screen", MacGameSettings.LaunchChoice(row, "fit"));
    }

    [Theory]
    [InlineData(5120, 1440, "fit", "3840x1080")]        // a 49" super-ultrawide at 1080 by default
    [InlineData(5120, 1440, "fit:1440", "5120x1440")]   // ... and at its own height
    [InlineData(3440, 1440, "fit", "2576x1080")]        // 21:9 (3440x1440 is 2580 wide at 1080; widths are kept to multiples of 8)
    [InlineData(3456, 2160, "fit", "1728x1080")]        // a 16" MacBook Pro below the notch: 16:10
    [InlineData(3840, 2160, "fit:2160", "3840x2160")]   // 4K
    [InlineData(1366, 768, "fit", "1280x720")]          // shorter than 1080: the tallest height that fits
    public void Fit_My_Screen_Gives_The_Screens_Shape(int w, int h, string value, string size) =>
        Assert.Equal(size, MacDisplay.Resolve(value, (w, h)));

    [Fact]
    public void Fit_My_Screen_Heights_Go_Up_To_The_Screens_Own()
    {
        (int, int) uw = (5120, 1440);
        Assert.Equal([720, 1080, 1440], MacDisplay.FitHeightsFor(1440));
        Assert.Equal("fit:1440", MacDisplay.NextSize(Wide, "fit", uw));
        Assert.Equal("fit:720", MacDisplay.NextSize(Wide, "fit:1440", uw));
        Assert.Equal("fit", MacDisplay.NextSize(Wide, "fit:720", uw));
        Assert.Equal("32:9 (screen)", MacDisplay.AspectLabel("fit", uw));
        Assert.Equal("auto (3840x1080)", MacDisplay.SizeLabel("fit", uw));
        Assert.Equal("fit", MacDisplay.CurrentAspect("fit:1440"));
        // Without a screen it falls back to 16:9, which every runner draws.
        Assert.Equal("1920x1080", MacDisplay.Resolve("fit", null));
        Assert.Null(MacScreen.Usable(0, 0, 1));
    }

    [Fact]
    public void Fit_My_Screen_Becomes_A_Size_Before_The_Runner_Reads_It()
    {
        var logs = new List<string>();
        var env = new Dictionary<string, string?> { ["WINMAC_OUTPUT"] = "fit:1440" };
        MacDisplay.ResolveFit(Wide, env, (5120, 1440), logs.Add);
        MacDisplay.FillShape(Wide, env, logs.Add);
        Assert.Equal("5120x1440", env["WINMAC_OUTPUT"]);
        Assert.Equal("0", env["WINMAC_METAL_ASPECT_16_9"]);
        Assert.Contains(logs, l => l.StartsWith("Fit my screen: 5120x1440"));

        var sixteenNine = new Dictionary<string, string?> { ["WINMAC_OUTPUT"] = "fit" };
        MacDisplay.ResolveFit(Wide, sixteenNine, (2560, 1440), _ => { });
        MacDisplay.FillShape(Wide, sixteenNine, _ => { });
        Assert.Equal("1920x1080", sixteenNine["WINMAC_OUTPUT"]);
        Assert.False(sixteenNine.ContainsKey("WINMAC_METAL_ASPECT_16_9"));
    }

    [Fact]
    public void Buttons_And_Hints_Are_Translated()
    {
        Assert.Equal("Relación de aspecto: 32:9", MacLocalizer.T("Aspect ratio: 32:9", MacLocalizer.Spanish));
        Assert.Equal("Résolution : 5120x1440", MacLocalizer.T("Resolution: 5120x1440", MacLocalizer.French));
        Assert.Equal("Разрешение: 3440x1440", MacLocalizer.T("Resolution: 3440x1440", MacLocalizer.Russian));
        Assert.Equal("Співвідношення сторін: 21:9", MacLocalizer.T("Aspect ratio: 21:9", MacLocalizer.Ukrainian));
        Assert.Equal("Ajustar a mi pantalla: ON", MacLocalizer.T("Fit my screen: ON", MacLocalizer.Spanish));
        Assert.Equal("Format d'image : 32:9 (écran)", MacLocalizer.T("Aspect ratio: 32:9 (screen)", MacLocalizer.French));
        Assert.Equal("Разрешение: авто (3840x1080)", MacLocalizer.T("Resolution: auto (3840x1080)", MacLocalizer.Russian));
        var winmac = MacRunnerCatalog.Load().Profiles.First(p => p.Id == "winmac");
        var hints = MacGameSettings.LaunchVariables(winmac)
            .Where(e => e.Key is "WINMAC_OUTPUT" or "WINMAC_METAL_ASPECT_16_9").Select(e => e.Hint).ToList();
        Assert.Equal(2, hints.Count);
        foreach (var language in new[] { MacLocalizer.Spanish, MacLocalizer.French, MacLocalizer.Russian, MacLocalizer.Ukrainian })
            foreach (var hint in hints)
                Assert.NotEqual(hint, MacLocalizer.T(hint, language));
    }

    private static void Click(Button b) => b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    [AvaloniaFact]
    public void Aspect_And_Resolution_Buttons_Save_The_Runners_Output_Size()
    {
        TestAppBuilder.ResetConfig();
        if (File.Exists(LaunchOptionsStore.FilePath)) File.Delete(LaunchOptionsStore.FilePath);
        var w = new MainWindow();
        w.Show();
        var runners = w.FindControl<ListBox>("RunnerBox")!;
        var aspect = w.FindControl<Button>("AspectButton")!;
        var resolution = w.FindControl<Button>("ResolutionButton")!;
        string? Saved(string name) =>
            LaunchOptionsStore.Load().Get("winmac") is { } o && o.Env.TryGetValue(name, out var v) ? v : null;

        runners.SelectedItem = w.VisibleRunners.First(p => p.Id == "macbox");
        Assert.False(aspect.IsVisible);
        Assert.False(resolution.IsVisible);

        runners.SelectedItem = w.VisibleRunners.First(p => p.Id == "winmac");
        Assert.True(aspect.IsVisible);
        Assert.Equal("Aspect ratio: default", aspect.Content);
        Assert.Equal("Resolution: default", resolution.Content);

        Click(aspect);   // 16:9
        Click(aspect);   // 21:9
        Click(aspect);   // 32:9
        Assert.Equal("Aspect ratio: 32:9", aspect.Content);
        Assert.Equal("Resolution: 3840x1080", resolution.Content);
        Click(resolution);
        Assert.Equal("Resolution: 5120x1440", resolution.Content);
        Assert.Equal("5120x1440", Saved("WINMAC_OUTPUT"));

        Click(aspect);   // back to the runner's own
        Assert.Equal("Aspect ratio: default", aspect.Content);
        Assert.Null(Saved("WINMAC_OUTPUT"));

        // Fit my screen: the screen decides the shape, Resolution the height.
        var fit = w.FindControl<Button>("FitScreenButton")!;
        Assert.True(fit.IsVisible);
        Assert.Equal("Fit my screen: OFF", fit.Content);
        Click(fit);
        Assert.Equal("Fit my screen: ON", fit.Content);
        Assert.Equal("fit", Saved("WINMAC_OUTPUT"));
        Assert.False(aspect.IsEnabled);
        Assert.StartsWith("Resolution: auto (", (string)resolution.Content!);
        Click(fit);
        Assert.Equal("Fit my screen: OFF", fit.Content);
        Assert.Null(Saved("WINMAC_OUTPUT"));
        Assert.True(aspect.IsEnabled);

        // A 16:9-only runner gets a Resolution button and no Aspect ratio or Fit my screen button.
        runners.SelectedItem = w.VisibleRunners.First(p => p.Id == "winmac-16gb");
        Assert.False(aspect.IsVisible);
        Assert.False(fit.IsVisible);
        Assert.True(resolution.IsVisible);
        w.Close();
    }
}
