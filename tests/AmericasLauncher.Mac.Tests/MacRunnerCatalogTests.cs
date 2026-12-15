// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Headless.XUnit;
using AmericasLauncher.Mac;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class MacRunnerCatalogTests
{
    [AvaloniaFact]
    public void The_Srt_Fork_Is_Offered_Clean_On_Its_Beta_Branch()
    {
        var catalog = MacRunnerCatalog.Load();
        var srt = catalog.Profiles.Single(p => p.Id == "macbox-srt");
        Assert.Equal("https://github.com/srt54558/macbox-gdk", srt.GitUrl);
        Assert.Equal("beta", srt.Branch);
        Assert.Equal(catalog.Extras(catalog.Profiles.Single(p => p.Id == "macbox")).BuiltFile, catalog.Extras(srt).BuiltFile);
    }

    [AvaloniaFact]
    public void Catalog_Lists_The_Runners_First_And_The_Custom_Slots_Last()
    {
        var catalog = MacRunnerCatalog.Load();
        Assert.Equal(["macbox", "macbox-srt", "winmac", "winmac-16gb", "larp-macos", "vodka-macos", "palmera", "baremetalvi", "custom", "custom2", "custom3"], catalog.Profiles.Select(p => p.Id));
        var victory = catalog.Profiles.Single(p => p.Id == "custom");   // a Custom Runner is set up as a VIctory build
        Assert.Equal("", victory.GitUrl);
        Assert.Equal(["./setup.sh"], victory.BuildCommands);
        Assert.Equal("tools/macos/victory.sh", victory.Exe);
        Assert.True(victory.SupportsConsole);
        var extras = catalog.Extras(victory);
        Assert.Equal("target/x86_64-pc-windows-gnullvm/release/victory.exe", extras.BuiltFile);
        Assert.Equal("target/wineprefix-play", extras.WinePrefix);
        Assert.Equal(["game", "fsr"], extras.Upscalers);
        Assert.Contains("gptk", extras.Checks);
    }

    [AvaloniaFact]
    public void MacBox_Builds_Gdk_Run_And_Keeps_Its_Wine_Prefix_Outside_Its_Checkout()
    {
        var catalog = MacRunnerCatalog.Load();
        var macbox = catalog.Profiles.Single(p => p.Id == "macbox");
        Assert.Equal("https://github.com/0xjohnnydev/macbox-gdk", macbox.GitUrl);
        Assert.Equal(["./setup.sh"], macbox.BuildCommands);
        Assert.Equal("tools/macos/run.sh", macbox.Exe);
        Assert.True(catalog.SupportsConsole(macbox));
        var extras = catalog.Extras(macbox);
        Assert.Equal("target/x86_64-pc-windows-gnullvm/release/gdk-run.exe", extras.BuiltFile);
        Assert.Equal(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Library/Caches/macbox-gdk/wineprefix"), extras.WinePrefix);
        Assert.Empty(extras.Upscalers);
        Assert.Equal("s", extras.Console);
        Assert.Contains("gptk", extras.Checks);
    }

    [AvaloniaFact]
    public void Removed_Runners_Are_Out_Of_The_Catalog()
    {
        Assert.DoesNotContain(MacRunnerCatalog.Load().Profiles, p => MainWindow.RemovedRunnerIds.Contains(p.Id));
    }

    [AvaloniaFact]
    public void Cloned_But_Not_Built_Is_Not_Installed()
    {
        TestAppBuilder.ResetConfig();
        RunnerService.CustomRunnersRoot = Path.Combine(TestAppBuilder.Home, "catalog-test");
        try
        {
            var catalog = MacRunnerCatalog.Load();
            var victory = catalog.Profiles.Single(p => p.Id == "custom");
            var src = RunnerService.SourceDir(victory);
            Directory.CreateDirectory(Path.Combine(src, "tools", "macos"));
            File.WriteAllText(Path.Combine(src, "tools", "macos", "victory.sh"), "#!/bin/zsh");
            Assert.False(catalog.IsInstalled(victory));

            var built = Path.Combine(src, catalog.Extras(victory).BuiltFile);
            Directory.CreateDirectory(Path.GetDirectoryName(built)!);
            File.WriteAllText(built, "exe");
            Assert.True(catalog.IsInstalled(victory));
        }
        finally { RunnerService.CustomRunnersRoot = ""; }
    }

    [AvaloniaFact]
    public void Default_Runners_Root_Has_No_Spaces_And_Is_Used()
    {
        Assert.DoesNotContain(' ', MacPaths.DefaultRunnersRoot);
        Assert.EndsWith("AmericasLauncher/runners", MacPaths.DefaultRunnersRoot);
        Assert.StartsWith(TestAppBuilder.Home, MacPaths.DefaultRunnersRoot);

        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        Assert.Equal(MacPaths.DefaultRunnersRoot, RunnerService.EffectiveRunnersRoot);
        w.Close();
    }

    [AvaloniaFact]
    public void Window_Shows_The_Mac_Runners()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        Assert.Equal(MacRunnerCatalog.Load().Profiles.Select(p => p.Id), w.VisibleRunners.Select(p => p.Id));
        w.Close();
    }

    [AvaloniaFact]
    public void Larp_Macos_Reads_Its_Game_Folder_From_Its_Ini()
    {
        var catalog = MacRunnerCatalog.Load();
        var p = catalog.Profiles.Single(p => p.Id == "larp-macos");
        Assert.Equal("https://github.com/zzoko/larp-macos", p.GitUrl);
        Assert.Equal("engine/macos/run.sh", p.Exe);
        Assert.Equal("config/macos.ini", catalog.Extras(p).GameDirIni);
        Assert.False(catalog.SupportsConsole(p));
    }

    [Fact]
    public void Game_Dir_Line_Is_Replaced_Or_Added_And_The_Rest_Kept()
    {
        Assert.Equal("game_dir = /g\n", MacGameDirIni.WithGameDir("", "/g"));
        Assert.Equal("; note\ngame_dir = /new path\nconsole=series-x\n",
            MacGameDirIni.WithGameDir("; note\r\ngame_dir=/old\r\nconsole=series-x\r\n", "/new path"));
        Assert.Equal("; game_dir = /x\ngame_dir = /g\n", MacGameDirIni.WithGameDir("; game_dir = /x\n", "/g"));
    }

    [AvaloniaFact]
    public void Vodka_Macos_Is_Mathiash98s_Self_Contained_Port()
    {
        var catalog = MacRunnerCatalog.Load();
        var p = catalog.Profiles.Single(p => p.Id == "vodka-macos");
        Assert.Equal("Vodka macOS", p.Name);
        Assert.Equal("https://github.com/mathiash98/vodka-macos", p.GitUrl);
        Assert.Empty(p.Patches);
        Assert.Equal("start-macos.sh", p.Exe);
        Assert.Equal(["./start-macos.sh --setup \"{gameFolder}\""], p.BuildCommands);
        Assert.Equal("", catalog.Extras(p).GameDirIni);
        Assert.True(catalog.SupportsConsole(p));   // --console series-s|series-x before the game folder
        Assert.Equal("target/x86_64-pc-windows-gnullvm/macdev/vodka.exe", catalog.Extras(p).BuiltFile);
        Assert.False(catalog.IsInstalled(p));
    }
}
