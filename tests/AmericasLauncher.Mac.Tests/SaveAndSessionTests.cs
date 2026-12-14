// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>3.4.0 on the Mac (the Windows launcher's redesign): the Save page's Backups, Library and Folders tabs, play
/// time on Home, short folder paths and the red warning for a launcher far behind.</summary>
public class SaveAndSessionTests
{
    private static MainWindow Open(string? configJson = null)
    {
        TestAppBuilder.ResetConfig(configJson);
        var w = new MainWindow();
        w.Show();
        return w;
    }

    private static async Task UntilAsync(Func<bool> done, int seconds = 10)
    {
        var end = DateTime.UtcNow.AddSeconds(seconds);
        while (!done() && DateTime.UtcNow < end) { Dispatcher.UIThread.RunJobs(); await Task.Delay(20); }
    }

    [Fact]
    public void Play_Time_Reads_As_Hours_And_Minutes()
    {
        Assert.Equal("less than a minute", MainWindow.FormatPlayTime(30));
        Assert.Equal("25 min", MainWindow.FormatPlayTime(25 * 60));
        Assert.Equal("3 h", MainWindow.FormatPlayTime(3 * 3600));
        Assert.Equal("3 h 25 min", MainWindow.FormatPlayTime(3 * 3600 + 25 * 60 + 10));
    }

    [Fact]
    public void A_Path_Shows_As_Its_Last_Two_Telling_Folders()
    {
        Assert.Equal(["victory", "saves"], PathChip.Trail("/Users/x/runners/winmac/target/wineprefix-play/drive_c/users/crossover/AppData/Local/victory/data/4D9B3BF1/saves"));
        Assert.Equal(["Games", "GTA"], PathChip.Trail("/Volumes/Games/GTA"));
        Assert.Equal(["Applications"], PathChip.Trail("/Applications"));
    }

    [Fact]
    public void Mac_Tags_Are_Read_For_The_Far_Behind_Warning()
    {
        Assert.Equal("3.4.0", MainWindow.MacTagVersion("mac-3.4.0"));
        Assert.True(LauncherAge.IsVeryOld("3.2.1", MainWindow.MacTagVersion("mac-3.4.0")));
        Assert.False(LauncherAge.IsVeryOld("3.3.0", MainWindow.MacTagVersion("mac-3.4.0")));
    }

    [Fact]
    public void A_Save_Zip_Replaces_The_Saves_Folder_And_Keeps_The_Old_One()
    {
        var root = Path.Combine(Path.GetTempPath(), "al-replace-" + Guid.NewGuid().ToString("N"));
        var saves = Path.Combine(root, "saves");
        Directory.CreateDirectory(saves);
        File.WriteAllText(Path.Combine(saves, "old.bin"), "old");
        var zip = Path.Combine(root, "new.zip");
        using (var z = ZipFile.Open(zip, ZipArchiveMode.Create))
        using (var writer = new StreamWriter(z.CreateEntry("saves/SARC1/new.bin").Open()))
            writer.Write("new");
        MainWindow.ReplaceSavesFolder(zip, saves);
        Assert.Equal("new", File.ReadAllText(Path.Combine(saves, "SARC1", "new.bin")));
        Assert.False(File.Exists(Path.Combine(saves, "old.bin")));
        Assert.Equal("old", File.ReadAllText(Path.Combine(root, "saves.replaced", "old.bin")));
        Directory.Delete(root, true);
    }

    [Fact]
    public void An_Empty_Save_Zip_Never_Touches_The_Saves()
    {
        var root = Path.Combine(Path.GetTempPath(), "al-replace-" + Guid.NewGuid().ToString("N"));
        var saves = Path.Combine(root, "saves");
        Directory.CreateDirectory(saves);
        File.WriteAllText(Path.Combine(saves, "old.bin"), "old");
        var zip = Path.Combine(root, "empty.zip");
        using (ZipFile.Open(zip, ZipArchiveMode.Create)) { }
        Assert.Throws<InvalidDataException>(() => MainWindow.ReplaceSavesFolder(zip, saves));
        Assert.Equal("old", File.ReadAllText(Path.Combine(saves, "old.bin")));
        Directory.Delete(root, true);
    }

    [Fact]
    public void A_Picked_Folder_Leads_To_Its_Saves()
    {
        var root = Path.Combine(Path.GetTempPath(), "al-resolve-" + Guid.NewGuid().ToString("N"));
        var saves = Path.Combine(root, "target", "wineprefix-play", "drive_c", "users", "crossover", "AppData", "Local", "winmac", "data", "4D9B3BF1", "saves");
        Directory.CreateDirectory(saves);
        Assert.Equal(saves, MainWindow.ResolveSavesFolder(root));
        Assert.Equal(saves, MainWindow.ResolveSavesFolder(saves));
        Assert.Null(MainWindow.ResolveSavesFolder(Path.Combine(root, "nothing")));
        Directory.Delete(root, true);
    }

    [AvaloniaFact]
    public void Save_Has_Backups_Library_And_Folders_Tabs()
    {
        var w = Open();
        w.ShowPage("SaveView");
        Assert.True(w.FindControl<RadioButton>("SaveBackupsTab")!.IsChecked);
        Assert.True(w.FindControl<Control>("SaveBackupsPanel")!.IsVisible);
        Assert.False(w.FindControl<Control>("SaveLibraryPanel")!.IsVisible);
        w.FindControl<RadioButton>("SaveFoldersTab")!.IsChecked = true;
        Assert.True(w.FindControl<Control>("SaveFoldersPanel")!.IsVisible);
        Assert.False(w.FindControl<Control>("SaveBackupsPanel")!.IsVisible);
        w.Close();
    }

    [AvaloniaFact]
    public async Task The_Backups_Tab_Shows_The_Automatic_Backup_And_An_Empty_History()
    {
        var w = Open();
        w.ShowPage("SaveView");
        await UntilAsync(() => w.FindControl<Border>("SaveHistoryHost")!.Child != null);
        var texts = w.FindControl<Control>("SaveBackupsPanel")!.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
        Assert.Contains("Automatic backup: ON", texts);
        Assert.Contains("Backup history", texts);
        Assert.Contains("No backups yet", texts);
        Assert.Contains("Saves found", texts);
        w.Close();
    }

    [AvaloniaFact]
    public async Task The_Library_Lists_The_GitHub_Saves_And_Filters_Them()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow { LoadGithubSaveNames = () => Task.FromResult(new List<string> { "Chapter 1 - Start.zip", "%100 Story.zip", "index.json" }) };
        w.Show();
        w.ShowPage("SaveView");
        w.FindControl<RadioButton>("SaveLibraryTab")!.IsChecked = true;
        var list = w.FindControl<ListBox>("SaveLibraryList")!;
        await UntilAsync(() => list.ItemCount == 2);
        Assert.Equal(2, list.ItemCount);
        w.FindControl<TextBox>("SaveLibrarySearch")!.Text = "story";
        await UntilAsync(() => list.ItemCount == 1);
        Assert.Equal(1, list.ItemCount);
        list.SelectedIndex = 0;
        Assert.Equal("%100 Story", w.FindControl<TextBlock>("SaveLibraryTitle")!.Text);
        Assert.True(w.FindControl<Button>("SaveLibraryInstallButton")!.IsEnabled);
        Assert.False(w.FindControl<Button>("SaveLibraryDeleteButton")!.IsEnabled);   // GitHub saves are never deleted
        w.Close();
    }

    [AvaloniaFact]
    public void A_Library_Error_Keeps_The_Last_List()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow { LoadGithubSaveNames = () => throw new HttpRequestException("offline") };
        w.Show();
        w.ShowPage("SaveView");
        w.FindControl<RadioButton>("SaveLibraryTab")!.IsChecked = true;
        Dispatcher.UIThread.RunJobs();
        Assert.Contains("offline", w.FindControl<TextBlock>("SaveLibraryStatusText")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void Home_Lists_The_Play_Time_Of_Each_Runner()
    {
        var w = Open("""{ "PlayTime": { "winmac": { "Name": "WinMac", "Seconds": 3700 }, "macbox": { "Name": "MacBox GDK", "Seconds": 600 } } }""");
        var texts = w.FindControl<Control>("PlayTimeList")!.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
        Assert.Equal("WinMac", texts[0]);
        Assert.Contains(texts, t => t.StartsWith("1 h 1 min"));
        Assert.Contains("MacBox GDK", texts);
        Assert.Equal("In all: 1 h 11 min", w.FindControl<TextBlock>("PlayTimeTotalText")!.Text);
        Assert.False(w.FindControl<Control>("PlayTimeEmptyText")!.IsVisible);
        w.Close();
    }
}
