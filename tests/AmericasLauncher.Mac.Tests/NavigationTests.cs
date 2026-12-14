// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;

namespace AmericasLauncher.Tests;

public class NavigationTests
{
    private static readonly string[] Views = ["HomeView", "LaunchView", "SaveView", "FoldersView", "PortStatusView", "RunnersView", "SettingsView"];

    private static MainWindow Open()
    {
        var w = new MainWindow();
        w.Show();
        return w;
    }

    [AvaloniaTheory]
    [InlineData("HomeNavButton", "HomeView")]
    [InlineData("LaunchNavButton", "LaunchView")]
    [InlineData("SaveNavButton", "SaveView")]
    [InlineData("FoldersNavButton", "FoldersView")]
    [InlineData("PortStatusNavButton", "PortStatusView")]
    [InlineData("RunnersNavButton", "RunnersView")]
    [InlineData("SettingsNavButton", "SettingsView")]
    public void Each_NavButton_Shows_Only_Its_View(string button, string view)
    {
        var w = Open();
        w.FindControl<RadioButton>(button)!.IsChecked = true;
        foreach (var v in Views)
            Assert.Equal(v == view, w.FindControl<Control>(v)!.IsVisible);
        w.Close();
    }

    [AvaloniaFact]
    public void Home_Is_The_Start_Page()
    {
        var w = Open();
        Assert.True(w.FindControl<RadioButton>("HomeNavButton")!.IsChecked);
        Assert.True(w.FindControl<Control>("HomeView")!.IsVisible);
        w.Close();
    }

    [AvaloniaFact]
    public void No_Nvidia_Navigation()
    {
        var w = Open();
        Assert.Null(w.FindControl<RadioButton>("NvidiaNavButton"));
        Assert.Null(w.FindControl<Control>("NvidiaView"));
        w.Close();
    }

    [AvaloniaFact]
    public void TitleBar_Is_Extended()
    {
        var w = Open();
        Assert.True(w.ExtendClientAreaToDecorationsHint);
        w.Close();
    }

    [AvaloniaFact]
    public void Sidebar_Shows_Assembly_Version()
    {
        var w = Open();
        Assert.Equal("v3.0.4", w.FindControl<TextBlock>("SidebarVersionText")!.Text);
        w.Close();
    }
}
