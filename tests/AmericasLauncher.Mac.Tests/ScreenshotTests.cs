// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.LogicalTree;

namespace AmericasLauncher.Tests;

/// <summary>
/// Renders every page to a PNG for a visual check against docs/images. Runs only when
/// SCREENSHOT_DIR is set (dotnet test -e SCREENSHOT_DIR=/some/folder); otherwise it does nothing.
/// </summary>
public class ScreenshotTests
{
    [AvaloniaFact]
    public async Task Render_Every_Page()
    {
        var dir = Environment.GetEnvironmentVariable("SCREENSHOT_DIR");
        if (string.IsNullOrEmpty(dir)) return;
        Directory.CreateDirectory(dir);

        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        foreach (var page in new[] { "LaunchView", "HomeView", "ReleaseNotesView", "SaveView", "FoldersView", "PortStatusView", "RunnersView", "SettingsView" })
        {
            w.ShowPage(page);
            if (page == "PortStatusView")   // wait for its data (built-in in tests) before taking the picture
            {
                var end = DateTime.UtcNow.AddSeconds(15);
                while (w.FindControl<TextBlock>("PortUpdatedText")!.Text == "Loading..." && DateTime.UtcNow < end)
                {
                    Dispatcher.UIThread.RunJobs();
                    await Task.Delay(20);
                }
            }
            for (var i = 0; i < 5; i++) Dispatcher.UIThread.RunJobs();
            using var png = File.Create(Path.Combine(dir, page + ".png"));
#pragma warning disable CS0618   // Save(Stream): the new overload only adds encoder options, PNG defaults are fine
            w.CaptureRenderedFrame()!.Save(png);
#pragma warning restore CS0618
        }
        // The sidebar folded into its icon rail
        w.ShowPage("LaunchView");
        w.ApplySidebarCollapsed(true);
        for (var i = 0; i < 5; i++) Dispatcher.UIThread.RunJobs();
        using (var rail = File.Create(Path.Combine(dir, "SidebarRail.png")))
        {
#pragma warning disable CS0618
            w.CaptureRenderedFrame()!.Save(rail);
#pragma warning restore CS0618
        }
        w.ApplySidebarCollapsed(false);

        // WinMac's runner page: the runner counts as installed once its built file is there.
        var catalog = AmericasLauncher.Mac.MacRunnerCatalog.Load();
        var winmac = catalog.Profiles.First(p => p.Id == "winmac");
        var built = Path.Combine(AmericasLauncher.Services.RunnerService.SourceDir(winmac), catalog.Extras(winmac).BuiltFile);
        Directory.CreateDirectory(Path.GetDirectoryName(built)!);
        File.WriteAllText(built, "");
        // The Game Settings card of WinMac, with the settings.ini a Mac run wrote (SCREENSHOT_SETTINGS_INI), each tab.
        var ini = Environment.GetEnvironmentVariable("SCREENSHOT_SETTINGS_INI");
        var hasIni = !string.IsNullOrEmpty(ini) && File.Exists(ini);
        // The end of the runner page: Advanced open (launch options, recommended settings) and the log.
        w.FindControl<Expander>("RunnerPageAdvanced")!.IsExpanded = true;
        for (var i = 0; i < 5; i++) Dispatcher.UIThread.RunJobs();
        w.FindControl<ScrollViewer>("RunnerView")!.ScrollToEnd();
        for (var i = 0; i < 5; i++) Dispatcher.UIThread.RunJobs();
        using (var end = File.Create(Path.Combine(dir, "RunnerViewEnd.png")))
        {
#pragma warning disable CS0618
            w.CaptureRenderedFrame()!.Save(end);
#pragma warning restore CS0618
        }
        if (hasIni)
        {
            var target = AmericasLauncher.Mac.MacGameSettings.FilePath(winmac, catalog.Extras(winmac))!;
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(ini!, target, overwrite: true);
        }
        w.RebuildRunnerNav();
        w.ShowPage("RunnerView:winmac");
        for (var i = 0; i < 5; i++) Dispatcher.UIThread.RunJobs();
        using (var runnerPage = File.Create(Path.Combine(dir, "RunnerView.png")))
        {
#pragma warning disable CS0618
            w.CaptureRenderedFrame()!.Save(runnerPage);
#pragma warning restore CS0618
        }
        if (hasIni)
        {
            var panel = w.FindControl<StackPanel>("GameSettingsPanel")!;
            var tabs = panel.GetLogicalDescendants().OfType<RadioButton>().Where(r => r.Classes.Contains("segment")).ToList();
            for (var t = 0; t < tabs.Count; t++)
            {
                tabs[t].IsChecked = true;
                for (var i = 0; i < 5; i++) Dispatcher.UIThread.RunJobs();
                panel.BringIntoView();
                for (var i = 0; i < 5; i++) Dispatcher.UIThread.RunJobs();
                using var png = File.Create(Path.Combine(dir, $"GameSettings-{t}.png"));
#pragma warning disable CS0618
                w.CaptureRenderedFrame()!.Save(png);
#pragma warning restore CS0618
            }
        }
        w.Close();
    }
}
