// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>v1.9.9-v1.9.12 on the Mac: the launcher opens on Home (Quick Play beside open Release Notes), no
/// release-notes pop-up, a background picture, and the Save page (the save folder in a VIctory runner's Wine prefix).</summary>
public class HomeAndSaveTests
{
    private static MainWindow Open(string? configJson = null)
    {
        TestAppBuilder.ResetConfig(configJson);
        var w = new MainWindow();
        w.Show();
        return w;
    }

    private static RunnerProfile Victory(MainWindow w) =>
        w.FindControl<ListBox>("RunnerBox")!.Items.OfType<RunnerProfile>().First(p => p.Id == "custom");

    /// <summary>Makes Custom Runner 1 (a VIctory build) look installed and gives its prefix a VIctory home; returns that home.</summary>
    private static string InstallVictory(MainWindow w)
    {
        var p = Victory(w);
        var src = RunnerService.SourceDir(p);
        var built = Path.Combine(src, MacRunnerCatalog.Load().Extras(p).BuiltFile);
        Directory.CreateDirectory(Path.GetDirectoryName(built)!);
        File.WriteAllText(built, "exe");
        var home = Path.Combine(src, "target", "wineprefix-play", "drive_c", "users", "crossover", "AppData", "Local", "victory");
        Directory.CreateDirectory(home);
        return home;
    }

    private static void Uninstall(MainWindow w)
    {
        var src = RunnerService.SourceDir(Victory(w));
        if (Directory.Exists(src)) Directory.Delete(src, recursive: true);
    }

    [AvaloniaFact]
    public void The_Launcher_Opens_On_Home()
    {
        var w = Open();
        Assert.True(w.FindControl<RadioButton>("HomeNavButton")!.IsChecked);
        Assert.True(w.FindControl<Control>("HomeView")!.IsVisible);
        Assert.False(w.FindControl<Control>("LaunchView")!.IsVisible);
        w.Close();
    }

    [AvaloniaFact]
    public void Home_Is_A_Quick_Play_Banner_With_Recommended_Runners_And_Planned_Updates()
    {
        var w = Open();
        var texts = w.FindControl<Control>("HomeView")!.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
        Assert.Contains("Quick Play", texts);
        Assert.Contains("Planned / Future Updates", texts);
        Assert.Contains("Recommended Runners for now", texts);
        Assert.DoesNotContain(texts, t => t.Contains("1-Click-Play"));   // older release notes still say it; they live on their own page
        Assert.NotNull(w.FindControl<Image>("QuickPlayImage")!.Source);
        Assert.Null(w.FindControl<Control>("ReleaseNotesExpander"));
        w.Close();
    }

    [AvaloniaFact]
    public void There_Is_No_Release_Notes_Pop_Up_After_An_Update()
    {
        var w = Open("""{ "PendingUpdateVersion": "v9.9.9", "PendingUpdateNotes": "New things" }""");
        Assert.Null(w.FindControl<Border>("ReleaseNoteToast"));
        Assert.DoesNotContain(w.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "New things");
        w.Close();
    }

    [AvaloniaFact]
    public void The_Banners_Show_The_Launchers_Art_Without_A_Game_Folder()
    {
        var w = Open();
        Assert.Null(w.FindControl<Image>("BackgroundImage"));   // v3.0.0: no picture behind the pages, it is on the banners
        Assert.NotNull(w.FindControl<Image>("LaunchBannerArt")!.Source);
        Assert.NotNull(w.FindControl<Image>("RunnerBannerArt")!.Source);
        Assert.True(w.FindControl<TextBlock>("QuickPlayImageHint")!.IsVisible);
        w.Close();
    }

    [AvaloniaFact]
    public void Save_Opens_From_The_Sidebar_While_Mods_Stays_Soon()
    {
        var w = Open();
        var save = w.FindControl<RadioButton>("SaveNavButton")!;
        Assert.True(save.IsEnabled);
        Assert.DoesNotContain(save.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Soon");
        save.IsChecked = true;
        Assert.True(w.FindControl<Control>("SaveView")!.IsVisible);
        Assert.False(w.FindControl<Control>("HomeView")!.IsVisible);
        var mods = w.FindControl<RadioButton>("ModsNavButton")!;
        Assert.False(mods.IsEnabled);
        Assert.False(mods.IsVisible);   // a place one cannot go yet is not in the sidebar; Home's Planned card says so
        w.Close();
    }

    [AvaloniaFact]
    public void Save_Page_Shows_The_Newest_Saves_Folder_Of_An_Installed_VIctory_Runner()
    {
        var w = Open();
        try
        {
            var home = InstallVictory(w);
            var older = Path.Combine(home, "data", "11111111", "saves");
            var newer = Path.Combine(home, "data", "7952987A", "saves");
            Directory.CreateDirectory(older);
            Directory.CreateDirectory(newer);
            Directory.SetLastWriteTimeUtc(older, DateTime.UtcNow.AddDays(-2));
            Directory.CreateDirectory(Path.Combine(home, "data", "22222222"));   // no saves folder: skipped

            w.FindControl<RadioButton>("SaveNavButton")!.IsChecked = true;
            Assert.Equal(newer, w.FindControl<TextBox>("SavePathBox")!.Text);
            Assert.True(w.FindControl<Button>("SaveOpenButton")!.IsEnabled);
            Assert.Contains(Victory(w).Name, w.FindControl<TextBlock>("SaveRunnerText")!.Text);
        }
        finally { Uninstall(w); w.Close(); }
    }

    [AvaloniaFact]
    public void Save_Page_Without_A_Saves_Folder_Says_How_One_Appears()
    {
        var w = Open();
        Uninstall(w);
        w.FindControl<RadioButton>("SaveNavButton")!.IsChecked = true;
        Assert.False(w.FindControl<Button>("SaveOpenButton")!.IsEnabled);
        var info = w.FindControl<TextBlock>("SaveInfoText")!;
        Assert.True(info.IsVisible);
        Assert.Contains("run the game once", info.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void Save_Page_Follows_The_Quick_Play_Runner()
    {
        var w = Open("""{ "OneClickRunnerId": "custom" }""");
        try
        {
            var home = InstallVictory(w);
            var saves = Path.Combine(home, "data", "7952987A", "saves");
            Directory.CreateDirectory(saves);
            w.FindControl<RadioButton>("SaveNavButton")!.IsChecked = true;
            Assert.Equal(saves, w.FindControl<TextBox>("SavePathBox")!.Text);
        }
        finally { Uninstall(w); w.Close(); }
    }
}
