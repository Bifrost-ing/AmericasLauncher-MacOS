using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Tests;

public class MacRunnerUninstallTests : IDisposable
{
    // The folder as the disk has it: macOS makes /tmp and /var links into /private, and the uninstall (rightly)
    // refuses to remove anything under a linked folder.
    private readonly string _root = Real(Path.Combine(TestAppBuilder.Home, "uninstall-" + Guid.NewGuid().ToString("N")[..8]));

    private static string Real(string path) =>
        path.StartsWith("/tmp/") || path.StartsWith("/var/") ? "/private" + path : path;
    private readonly RunnerProfile _p = new() { Id = "test-runner", Name = "Test runner" };

    public MacRunnerUninstallTests() { Directory.CreateDirectory(_root); RunnerService.CustomRunnersRoot = _root; }

    public void Dispose()
    {
        RunnerService.CustomRunnersRoot = "";
        RunnerService.Linked.Remove(_p.Id);
        Directory.Delete(_root, true);
    }

    [Fact]
    public void Uninstall_Removes_The_Source_And_Keeps_The_Players_Files()
    {
        var dir = RunnerService.SourceDir(_p);
        Directory.CreateDirectory(Path.Combine(dir, "src"));
        Directory.CreateDirectory(Path.Combine(dir, "user", "data", "7952987A", "saves"));
        File.WriteAllText(Path.Combine(dir, "src", "main.rs"), "x");
        File.WriteAllText(Path.Combine(dir, "user", "data", "7952987A", "saves", "Player"), "save");
        File.WriteAllText(Path.Combine(dir, "options.ini"), "kept");

        Assert.True(MacRunnerUninstall.CanUninstall(_p));
        MacRunnerUninstall.Uninstall(_p);

        Assert.False(File.Exists(Path.Combine(dir, "src", "main.rs")));
        Assert.True(File.Exists(Path.Combine(dir, "user", "data", "7952987A", "saves", "Player")));
        Assert.True(File.Exists(Path.Combine(dir, "options.ini")));
    }

    [Fact]
    public void A_Copy_The_Player_Added_Is_Never_Removed()
    {
        var dir = RunnerService.SourceDir(_p);
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "a.txt"), "x");
        RunnerService.Linked[_p.Id] = "/Users/me/MyCopy/game.exe";

        Assert.False(MacRunnerUninstall.CanUninstall(_p));
        Assert.Throws<IOException>(() => MacRunnerUninstall.Uninstall(_p));
        Assert.True(File.Exists(Path.Combine(dir, "a.txt")));
    }

    [Fact]
    public void Nothing_To_Remove_Without_A_Source_Folder() => Assert.False(MacRunnerUninstall.CanUninstall(_p));

    [Fact]
    public void Larp_Settings_Follow_The_Windows_Tabs()
    {
        var shown = new GameSettingEntry("picture", "upscaler_mode", "Upscaler mode", "", ["quality"], true);
        Assert.Equal(("Upscaling", "Upscaler"), MacGameSettings.PlaceLarp(shown));
        Assert.Equal(("Frames", "Latency"), MacGameSettings.PlaceLarp(shown with { Key = "reflex" }));
        Assert.Equal(("Shadows", MacGameSettings.Untested), MacGameSettings.PlaceLarp(shown with { Section = "untested", Key = "local_shadow_quality" }));
        Assert.Equal(("Display", "Other"), MacGameSettings.PlaceLarp(shown with { Key = "something_new" }));
        Assert.Equal("Display", MacGameSettings.LarpTabs[0]);
        Assert.Equal("Water and volumetrics", MacGameSettings.LarpTabs[^1]);
    }

    [Fact]
    public void Console_Is_Series_S_Unless_The_Ini_Says_Series_X()
    {
        const string ini = "config/macos.ini";
        Assert.Equal("series-s", MacGameDirIni.ConsoleOf(_p, ini));
        MacGameDirIni.SetConsole(_p, ini, "series-x");
        Assert.Equal("series-x", MacGameDirIni.ConsoleOf(_p, ini));
        var path = MacGameDirIni.PathOf(_p, ini)!;
        File.WriteAllText(path, "; console = series-x\ngame_dir = /g\nconsole = series-s\n");
        Assert.Equal("series-s", MacGameDirIni.ConsoleOf(_p, ini));
        MacGameDirIni.SetConsole(_p, ini, "series-x");
        Assert.Equal("; console = series-x\ngame_dir = /g\nconsole = series-x\n", File.ReadAllText(path));
    }
}

public class WelcomeTests
{
    [Fact]
    public void Welcome_Is_Due_Only_For_A_Launcher_With_Nothing_Set_Up_And_Not_Decided()
    {
        Assert.True(MainWindow.WelcomeIsDue(new AppConfig()));
        Assert.False(MainWindow.WelcomeIsDue(new AppConfig { WelcomeSetupDone = true }));
        Assert.False(MainWindow.WelcomeIsDue(new AppConfig { GameFolder = "/Games/GTA" }));
        Assert.False(MainWindow.WelcomeIsDue(new AppConfig { OneClickRunnerId = "macbox" }));
    }
}
