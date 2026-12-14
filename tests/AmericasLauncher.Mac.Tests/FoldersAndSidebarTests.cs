// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Controls.Primitives;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>v2.1, ported from the Windows launcher 2.6: the grouped sidebar, the page name in the title bar, the Folders
/// page and the Settings page's right-hand column.</summary>
public class FoldersAndSidebarTests
{
    private static MainWindow Open(string? configJson = null)
    {
        TestAppBuilder.ResetConfig(configJson);
        var w = new MainWindow();
        w.Show();
        return w;
    }

    private static RunnerProfile Profile(MainWindow w, string id) =>
        w.FindControl<ListBox>("RunnerBox")!.Items.OfType<RunnerProfile>().First(p => p.Id == id);

    [AvaloniaFact]
    public void The_Title_Bar_Names_The_Open_Page()
    {
        var w = Open();
        Assert.EndsWith("Home", w.FindControl<TextBlock>("TitleSectionText")!.Text);
        w.ShowPage("SettingsView");
        Assert.EndsWith("Settings", w.FindControl<TextBlock>("TitleSectionText")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void The_Sidebar_Has_Folders_Coffee_And_Quit()
    {
        var w = Open();
        Assert.NotNull(w.FindControl<RadioButton>("FoldersNavButton"));
        Assert.NotNull(w.FindControl<Button>("CoffeeButton"));
        Assert.NotNull(w.FindControl<Button>("QuitButton"));
        Assert.Equal("https://donatello.to/JzM1ckey", MainWindow.CoffeeUrl);
        w.Close();
    }

    [AvaloniaFact]
    public void Folders_Shows_A_Card_For_Every_Runner_MacBox_First()
    {
        var w = Open();
        w.ShowPage("FoldersView");
        var panel = w.FindControl<StackPanel>("FoldersPanel")!;
        var titles = panel.Children.OfType<Border>()
            .Select(b => Avalonia.LogicalTree.LogicalExtensions.GetLogicalDescendants(b).OfType<TextBlock>()
                .First(t => t.Classes.Contains("folder-title")).Text).ToList();
        Assert.Equal(Profile(w, "macbox").Name, titles[0]);
        Assert.Equal(w.FindControl<ListBox>("RunnerBox")!.ItemCount, titles.Count);
        Assert.Equal(titles.Count.ToString(), w.FindControl<TextBlock>("FoldersCountText")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public async Task Add_Local_Folder_Links_The_Runner_To_It()
    {
        var w = Open();
        var p = Profile(w, "custom3");
        var local = Path.Combine(TestAppBuilder.Home, "my-checkout-" + Guid.NewGuid().ToString("N")[..6]);
        Directory.CreateDirectory(Path.Combine(local, ".git", "refs", "heads"));
        File.WriteAllText(Path.Combine(local, ".git", "HEAD"), "ref: refs/heads/main\n");
        File.WriteAllText(Path.Combine(local, ".git", "refs", "heads", "main"), "0123456789abcdef0123456789abcdef01234567\n");
        w.PickFolderPath = _ => Task.FromResult<string?>(local);
        try
        {
            await w.AddLocalFolderAsync(p);
            Assert.Equal(local, MainWindow.RunnerFolder(p));
            Assert.NotNull(new DirectoryInfo(RunnerService.SourceDir(p)).LinkTarget);
            Assert.Equal("main @ 0123456", MainWindow.GitHead(local));
            Assert.Equal("Downloaded, not built", w.FolderBuildInfo(p));
        }
        finally
        {
            var link = new DirectoryInfo(RunnerService.SourceDir(p));
            if (link.LinkTarget != null) link.Delete();
            Directory.Delete(local, true);
            w.Close();
        }
    }

    [AvaloniaFact]
    public void Settings_Keeps_Language_And_Switches_In_The_Launcher_Group()
    {
        var w = Open("""{ "ShowPreLaunchTips": false }""");
        var group = w.FindControl<Control>("SettingsLauncherGroup")!;
        var names = group.GetLogicalDescendantsNames();
        Assert.Contains("LanguageBox", names);
        Assert.Contains("ReviewBeforeBuildToggle", names);
        Assert.Contains("ShowPreLaunchTipsToggle", names);
        Assert.False(w.FindControl<ToggleButton>("ShowPreLaunchTipsToggle")!.IsChecked);
        w.Close();
    }

    [AvaloniaFact]
    public void Settings_Has_A_Category_List_With_One_Page_Each()
    {
        var w = Open();
        var groups = new[] { "SettingsUpdatesGroup", "SettingsGameGroup", "SettingsRunnersGroup", "SettingsLaunchOptionsGroup", "SettingsStorageGroup", "SettingsLauncherGroup" };
        var cats = w.FindControl<Panel>("SettingsCategories")!.Children.OfType<RadioButton>().ToList();
        Assert.Equal(groups, cats.Select(c => c.Tag as string));
        Assert.Equal(["SettingsUpdatesGroup"], groups.Where(g => w.FindControl<Control>(g)!.IsVisible));
        cats[3].IsChecked = true;
        Assert.Equal(["SettingsLaunchOptionsGroup"], groups.Where(g => w.FindControl<Control>(g)!.IsVisible));
        w.ShowSettingsGroup("SettingsStorageGroup");
        Assert.True(cats[4].IsChecked);
        Assert.Equal(["SettingsStorageGroup"], groups.Where(g => w.FindControl<Control>(g)!.IsVisible));
        Assert.Null(w.FindControl<Control>("SettingsJumpLinks"));
        w.Close();
    }

    [AvaloniaFact]
    public void The_Sidebar_Folds_Into_An_Icon_Rail_And_Remembers_It()
    {
        var w = Open();
        Assert.False(w.SidebarCollapsed);
        w.ApplySidebarCollapsed(true);
        // The width animates (0.18 s, as in the Windows launcher), so the test checks the state and the transition
        // rather than the width of the first frame.
        Assert.True(w.SidebarCollapsed);
        Assert.Contains(w.FindControl<Border>("SidebarPanel")!.Transitions!, t => t is Avalonia.Animation.DoubleTransition { Property.Name: "Width" });
        var label = Avalonia.LogicalTree.LogicalExtensions.GetLogicalDescendants(w.FindControl<RadioButton>("HomeNavButton")!)
            .OfType<TextBlock>().First(t => t.Classes.Contains("nav-label"));
        Assert.False(label.IsVisible);
        w.ApplySidebarCollapsed(false);
        Assert.True(label.IsVisible);
        Assert.Equal("MG", MainWindow.Monogram("MacBox GDK"));
        Assert.Equal("WI", MainWindow.Monogram("WinMac"));
        w.Close();
    }

    [AvaloniaFact]
    public void Folding_Launch_Hides_The_Runner_Pages()
    {
        var w = Open();
        w.ApplyLaunchGroupFolded(true);
        Assert.False(w.FindControl<Grid>("LaunchSubItems")!.IsVisible);
        w.ApplyLaunchGroupFolded(false);
        Assert.True(w.FindControl<Grid>("LaunchSubItems")!.IsVisible);
        w.Close();
    }

    [AvaloniaFact]
    public async Task Quit_Asks_First()
    {
        var w = Open();
        var asked = 0;
        w.ConfirmQuitAsync = () => { asked++; return Task.FromResult(false); };
        w.FindControl<Button>("QuitButton")!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        await Task.Delay(10);
        Assert.Equal(1, asked);
        Assert.True(w.IsVisible);
        w.Close();
    }
}

internal static class LogicalNames
{
    public static List<string> GetLogicalDescendantsNames(this Avalonia.LogicalTree.ILogical root) =>
        Avalonia.LogicalTree.LogicalExtensions.GetLogicalDescendants(root).OfType<Control>()
            .Select(c => c.Name).OfType<string>().ToList();
}
