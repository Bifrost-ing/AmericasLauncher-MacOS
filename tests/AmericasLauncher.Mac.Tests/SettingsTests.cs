// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class SettingsTests
{
    private static MainWindow Open(string? configJson = null)
    {
        TestAppBuilder.ResetConfig(configJson);
        var w = new MainWindow();
        w.Show();
        return w;
    }

    private static void Click(Button b) => b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    [AvaloniaFact]
    public void Config_Survives_Restart()
    {
        var w = Open();
        w.SetGameFolder("/Games/MyGame");
        w.SetGameExe("/Games/MyGame/Game.exe");
        w.Close();

        var again = new MainWindow();   // same config file, not reset
        again.Show();
        Assert.Equal("/Games/MyGame", again.FindControl<TextBox>("GameFolderBox")!.Text);
        Assert.Equal("/Games/MyGame/Game.exe", again.FindControl<TextBox>("GameExeBox")!.Text);
        Assert.False(again.FindControl<Border>("MissingPathsBanner")!.IsVisible);
        again.Close();
    }

    [AvaloniaFact]
    public void Exe_Without_Folder_Fills_The_Folder()
    {
        var w = Open();
        w.SetGameExe("/Games/Other/Game.exe");
        Assert.Equal("/Games/Other", w.FindControl<TextBox>("GameFolderBox")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public async Task Cancelled_Picker_Leaves_Config_Unchanged()
    {
        var w = Open("""{ "GameFolder": "/Games/Kept", "GameExe": "/Games/Kept/Game.exe" }""");
        // Pressing Cancel in a picker gives no path.
        w.PickFolderPath = _ => Task.FromResult<string?>(null);
        w.PickFilePath = (_, _) => Task.FromResult<string?>(null);
        await w.PickGameFolderAsync();
        await w.PickGameExeAsync();
        Assert.Equal("/Games/Kept", w.FindControl<TextBox>("GameFolderBox")!.Text);
        Assert.Contains("/Games/Kept/Game.exe", File.ReadAllText(Paths.ConfigFile));
        w.Close();
    }

    [AvaloniaFact]
    public void Recommended_Uses_Apple_Key()
    {
        var w = Open();
        var box = w.FindControl<ListBox>("RunnerBox")!;
        var victory = w.VisibleRunners.First(p => p.Id == "baremetalvi");
        box.SelectedItem = victory;
        w.ShowPage("SettingsView");
        var key = MacMemory.PresetKey(MacMemory.PhysicalBytes);
        Assert.Equal(victory.Recommended.ContainsKey(key)   // BareMetalVI has settings of its own for 16 GB Macs only
                ? $"{victory.Name} — Apple Silicon, {MacMemory.ProfileLabel(key)}"
                : $"{victory.Name} — Apple Silicon",
            w.FindControl<TextBlock>("RecommendedTitleText")!.Text);
        Assert.StartsWith(MacMemory.PresetFor(victory)!.Summary, w.FindControl<TextBox>("RecommendedBodyText")!.Text);
        Assert.Contains("BAREMETAL_", w.FindControl<TextBox>("RecommendedBodyText")!.Text);

        box.SelectedItem = w.VisibleRunners.First(p => p.Id == "custom");   // no preset
        Assert.Equal("This runner has no recommended settings.", w.FindControl<TextBox>("RecommendedBodyText")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void Recommended_Toggle_Saves()
    {
        var w = Open();
        var toggle = w.FindControl<ToggleButton>("UseRecommendedToggle")!;
        toggle.IsChecked = !toggle.IsChecked;
        Assert.Equal(toggle.IsChecked == true ? "Recommended settings: ON" : "Recommended settings: OFF", toggle.Content);
        Assert.Equal(toggle.IsChecked == true, new ConfigService().Load().UseRecommended);
        w.Close();
    }

    [AvaloniaFact]
    public void Custom_Runner_Url_Is_Saved_Without_Dot_Git()
    {
        var w = Open();
        w.FindControl<TextBox>("CustomRunner2UrlBox")!.Text = "https://github.com/someone/runner.git/ ";
        Click(w.FindControl<Button>("CustomRunner2SaveButton")!);
        Assert.Equal("https://github.com/someone/runner", new ConfigService().Load().CustomRunner2GitUrl);
        Assert.Equal("Saved: https://github.com/someone/runner", w.FindControl<TextBlock>("CustomRunner2UrlStatusText")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public void No_Runner_Installed_Disables_Launch_Options()
    {
        var w = Open();
        w.ShowPage("SettingsView");
        Assert.False(w.FindControl<ComboBox>("LaunchOptionsRunnerBox")!.IsEnabled);
        Assert.Equal("No runners are installed yet. Install one on the Launch page first.",
            w.FindControl<TextBlock>("LaunchOptionsStatusText")!.Text);
        w.Close();
    }

    [AvaloniaFact]
    public async Task Storage_Lists_Every_Runner_As_Not_Installed()
    {
        var w = Open();
        w.ShowPage("SettingsView");
        await w.RefreshStorageAsync();
        var list = w.FindControl<ItemsControl>("RunnerStorageList")!;
        Assert.Equal(AmericasLauncher.Mac.MacRunnerCatalog.Load().Profiles.Count, list.ItemCount);
        w.Close();
    }

    [AvaloniaFact]
    public void Updates_Card_Starts_With_Nothing_To_Install()
    {
        var w = Open();
        Assert.True(w.FindControl<ToggleButton>("AutoUpdateToggle")!.IsEnabled);
        Assert.False(w.FindControl<Button>("OpenReleaseButton")!.IsVisible);
        Assert.False(w.FindControl<TextBlock>("TitleUpdateText")!.IsVisible);
        w.Close();
    }

    [AvaloniaFact]
    public void Runners_Page_Lists_Visible_Runners()
    {
        var w = Open();
        Assert.Equal(w.VisibleRunners.Count, w.FindControl<ItemsControl>("RunnersDirectoryList")!.ItemCount);
        w.Close();
    }
}
