// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.LogicalTree;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using AmericasLauncher.Mac;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class MacSettingsTests
{
    private static MainWindow Open()
    {
        TestAppBuilder.ResetConfig();
        if (File.Exists(MacPaths.SettingsFile)) File.Delete(MacPaths.SettingsFile);
        var w = new MainWindow();
        w.Show();
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "custom");
        return w;
    }

    private static void Click(Button b) => b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    [AvaloniaFact]
    public void Upscaler_Cycles_And_Is_Saved_Per_Runner()
    {
        var w = Open();
        var button = w.FindControl<Button>("UpscalerButton")!;
        Assert.Equal("Upscaler: Game", button.Content);
        Click(button);
        Assert.Equal("Upscaler: FSR", button.Content);
        Click(button);
        Assert.Equal("Upscaler: Off", button.Content);
        Assert.Equal("off", MacSettings.Load().Upscaler["custom"]);
        Click(button);
        Assert.Equal("Upscaler: Game", button.Content);
        Assert.Equal("game", MacSettings.Load().Upscaler["custom"]);
        w.Close();
    }

    [AvaloniaFact]
    public void Memory_Profile_Cycles_For_The_Srt_Fork_And_Sets_Its_Console()
    {
        var w = Open();
        var button = w.FindControl<Button>("MemoryButton")!;
        Assert.False(button.IsVisible);   // a Custom Runner has no memory profiles
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "macbox-srt");
        Assert.True(button.IsVisible);
        Assert.StartsWith("Memory: auto (", (string)button.Content!);
        Click(button);
        Assert.Equal("Memory: 16 GB", button.Content);
        Assert.Equal("apple-16gb", MacSettings.Load().MemoryProfile["macbox-srt"]);
        Assert.Equal("apple-16gb", w.GpuKey);
        Click(button);
        Click(button);
        Click(button);
        Assert.Equal("Memory: 64 GB+", button.Content);
        Assert.Equal("Xbox Series X", w.FindControl<Button>("ConsoleButton")!.Content);
        Assert.Contains("64 GB+", w.FindControl<TextBlock>("RecommendedTitleText")!.Text);
        Click(button);
        Assert.StartsWith("Memory: auto (", (string)button.Content!);
        Assert.False(MacSettings.Load().MemoryProfile.ContainsKey("macbox-srt"));
        w.Close();
    }

    [AvaloniaFact]
    public void Ray_Tracing_Is_On_And_Can_Be_Turned_Off_Per_Runner()
    {
        var w = Open();
        var button = w.FindControl<Button>("RayTracingButton")!;
        Assert.False(button.IsVisible);   // a Custom Runner has no ray-tracing switch
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "macbox-srt");
        Assert.True(button.IsVisible);
        Assert.Equal("Ray tracing: ON", button.Content);
        Click(button);
        Assert.Equal("Ray tracing: OFF", button.Content);
        Assert.Contains("macbox-srt", MacSettings.Load().RayTracingOff);
        Click(button);
        Assert.Equal("Ray tracing: ON", button.Content);
        Assert.DoesNotContain("macbox-srt", MacSettings.Load().RayTracingOff);
        w.Close();
    }

    [AvaloniaFact]
    public void Fsr_Without_Folder_Warns()
    {
        var w = Open();
        Click(w.FindControl<Button>("UpscalerButton")!);   // Game -> FSR
        w.FlushLog();
        Assert.Contains("[!] FSR needs the folder with amd_fidelityfx_upscaler_dx12.dll (Settings > Custom Directories).",
            w.FindControl<TextBox>("LogBox")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public async Task FidelityFx_Folder_Is_Picked_And_Reset()
    {
        var w = Open();
        w.PickFolderPath = _ => Task.FromResult<string?>("/Users/me/FidelityFX");
        await w.PickFidelityFxFolderAsync();
        Assert.Equal("/Users/me/FidelityFX", w.FindControl<TextBox>("FidelityFxDirBox")!.Text);
        Assert.Equal("/Users/me/FidelityFX", MacSettings.Load().FidelityFxDir);
        Click(w.FindControl<Button>("ResetFidelityFxDirButton")!);
        Assert.Equal("", MacSettings.Load().FidelityFxDir);
        Assert.Equal("Not set", w.FindControl<TextBox>("FidelityFxDirBox")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void Corrupt_Settings_File_Gives_Defaults()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(MacPaths.SettingsFile)!);
        File.WriteAllText(MacPaths.SettingsFile, "{ not json");
        var s = MacSettings.Load();
        Assert.Empty(s.Upscaler);
        Assert.Equal("", s.FidelityFxDir);
    }

    [AvaloniaFact]
    public void Runner_Without_Upscalers_Is_Off()
    {
        var catalog = MacRunnerCatalog.Load();
        var p = catalog.Profiles.Single(x => x.Id == "custom");
        var s = new MacSettings();
        Assert.Equal("off", s.UpscalerFor(p, MacRunnerExtras.None));
        s.Upscaler[p.Id] = "fsr";
        Assert.Equal("off", s.UpscalerFor(p, MacRunnerExtras.None));          // not supported: ignored
        Assert.Equal("fsr", s.UpscalerFor(p, catalog.Extras(p)));
    }
}

public class MacSettingsCoolStartTests
{
    [AvaloniaFact]
    public void Cool_Start_Resets_Mac_Settings_Too()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        w.FindControl<ListBox>("RunnerBox")!.SelectedItem = w.VisibleRunners.First(p => p.Id == "custom");
        w.FindControl<Button>("UpscalerButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));   // -> FSR, saved
        w.CoolStartReset();
        w.FindControl<Button>("ConsoleButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));   // saves config again
        Assert.Equal("Upscaler: Game", w.FindControl<Button>("UpscalerButton")!.Content);
        Assert.False(MacSettings.Load().Upscaler.ContainsKey("custom"));
        w.Close();
    }
}

public class MacCachesTests
{
    [Fact]
    public void Clear_All_Caches_Deletes_Runner_Caches_And_Keeps_Saves_And_Other_Programs()
    {
        string Make(string dir)
        {
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "f.bin"), "12345");
            return dir;
        }
        var bareMetal = MacCaches.BareMetalCacheDir();
        Assert.StartsWith(TestAppBuilder.Home, bareMetal);
        var caches = new[]
        {
            Make(AmericasLauncher.Services.RunnerService.PipelineCacheDir),
            Make(bareMetal),
            Make(Path.Combine(MacShaderCache.Root, "victory.exe")),
            Make(Path.Combine(MacShaderCache.Root, "xcl.exe")),
            Make(Path.Combine(Path.GetDirectoryName(MacShaderCache.Root)!, "dev.baremetal.native")),
        };
        var saves = Make(Path.Combine(Path.GetDirectoryName(bareMetal)!, "data"));
        var otherGame = Make(Path.Combine(MacShaderCache.Root, "steam.exe"));

        Assert.Equal(caches.Order(), MacCaches.Existing().Select(e => e.Path).Order());
        var failed = new List<string>();
        // Other tests may write into the same runner caches meanwhile: the bytes there now, at least our 25.
        var bytes = caches.Sum(c => new DirectoryInfo(c).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length));
        Assert.True(bytes >= 25);
        Assert.Equal(bytes, MacCaches.ClearAll(failed));

        Assert.Empty(failed);
        Assert.All(caches, c => Assert.False(Directory.Exists(c)));
        Assert.True(Directory.Exists(saves));
        Assert.True(Directory.Exists(otherGame));
        Assert.Empty(MacCaches.Existing());
        Directory.Delete(saves, true);
        Directory.Delete(otherGame, true);
    }
}
