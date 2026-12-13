// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

public class HomeAndPortStatusTests
{
    private static MainWindow Open(string? configJson = null)
    {
        TestAppBuilder.ResetConfig(configJson);
        var w = new MainWindow();
        w.Show();
        return w;
    }

    private static async Task Until(Func<bool> done, int seconds = 30)
    {
        var end = DateTime.UtcNow.AddSeconds(seconds);
        while (!done() && DateTime.UtcNow < end)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(20);
        }
    }

    [AvaloniaFact]
    public void ReleaseNotes_List_All_Embedded_Versions_Newest_First()
    {
        var w = Open();
        w.ShowPage("ReleaseNotesView");
        var versions = typeof(MainWindow).Assembly.GetManifestResourceNames()
            .Where(n => n.StartsWith("relnotes/")).Select(n => Version.Parse(n["relnotes/v".Length..^".md".Length])).ToList();
        Assert.True(versions.Count >= 21);   // the original's notes, one more with each of its releases
        var list = w.FindControl<ListBox>("ReleaseNotesList")!;
        var tags = list.Items.OfType<MainWindow.ReleaseNote>().Select(n => n.Tag).ToList();
        Assert.Equal(versions.Count, tags.Count);
        Assert.Equal("v" + versions.Max(), tags[0]);
        Assert.Equal("v1.5.3", tags[^1]);
        // The newest opens in the reading pane, and a click on another version shows that one
        Assert.Equal(0, list.SelectedIndex);
        string Title() => w.FindControl<StackPanel>("ReleaseNotesPanel")!.Children.OfType<TextBlock>()
            .First(t => t.Classes.Contains("release-title")).Text!;
        Assert.Equal(tags[0], Title());
        list.SelectedIndex = tags.Count - 1;
        Assert.Equal("v1.5.3", Title());
        w.Close();
    }

    [AvaloniaFact]
    public void ReleaseNotes_Strip_Markdown_Into_Bullets()
    {
        var bodies = MainWindow.ReadReleaseNotes().Select(n => n.Body).ToList();
        Assert.DoesNotContain(bodies, b => b.Contains("**"));
        Assert.Contains(bodies, b => b.Contains("•  "));
    }

    [AvaloniaFact]
    public async Task Port_Status_Scrolls_As_One_Page_So_What_Changed_Is_Never_Squeezed()
    {
        var w = Open();
        w.ShowPage("PortStatusView");
        var runners = w.FindControl<ItemsControl>("PortRunnersList")!;
        await Until(() => runners.ItemCount > 0);
        w.UpdateLayout();
        var page = Assert.IsType<ScrollViewer>(w.FindControl<Control>("PortStatusView"));
        var changes = w.FindControl<ItemsControl>("PortChangesList")!;
        Assert.True(changes.ItemCount > 3);
        Assert.True(page.Extent.Height > page.Viewport.Height, "the page is taller than the window, so it scrolls");
        // Each change row has its full height: nothing inside the list is cut off.
        Assert.True(changes.Bounds.Height >= changes.ItemCount * 20, $"What changed is {changes.Bounds.Height} px for {changes.ItemCount} rows");
        page.Offset = new Avalonia.Vector(0, page.Extent.Height);
        w.UpdateLayout();
        Assert.True(page.Offset.Y > 0);
        w.Close();
    }

    [AvaloniaFact]
    public async Task Every_Milestone_Has_Its_Own_Column()
    {
        var w = Open();
        w.ShowPage("PortStatusView");
        var milestones = w.FindControl<ItemsControl>("PortMilestonesList")!;
        await Until(() => milestones.ItemCount > 0);
        Assert.Equal(AmericasLauncher.Mac.MacPortStatusService.Stages.Length, milestones.ItemCount);
        var panel = milestones.ItemsPanelRoot as Avalonia.Controls.Primitives.UniformGrid;
        Assert.Equal(milestones.ItemCount, panel!.Columns);
        w.Close();
    }
}
