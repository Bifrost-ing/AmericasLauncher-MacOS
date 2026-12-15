// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using AmericasLauncher.Mac;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>Launcher updates on the Mac: picking the newest mac-X.Y.Z release, the app swap, and the Settings card.</summary>
public class MacLauncherUpdaterTests
{
    private static string Release(string tag, bool draft = false, bool pre = false, string? asset = null) => $$"""
        { "tag_name": "{{tag}}", "draft": {{(draft ? "true" : "false")}}, "prerelease": {{(pre ? "true" : "false")}},
          "html_url": "https://github.com/x/releases/tag/{{tag}}", "body": "notes {{tag}}",
          "assets": [ {{(asset == null ? "" : $$"""{ "name": "{{asset}}", "browser_download_url": "https://dl/{{asset}}" }""")}} ] }
        """;

    private static string List(params string[] releases) => "[" + string.Join(",", releases) + "]";

    [Fact]
    public void A_Latest_Release_Missing_From_The_List_Is_Still_Picked()
    {
        // GitHub's releases list can lag behind /releases/latest after a release is published.
        var list = List(Release("mac-2.0.8", asset: "AmericasLauncher-macOS-2.0.8-arm64.zip"));
        var latest = Release("mac-2.0.9", asset: "AmericasLauncher-macOS-2.0.9-arm64.zip");
        Assert.Null(MacLauncherUpdater.Pick(list, new Version(2, 0, 8)));
        var u = MacLauncherUpdater.Pick(list, new Version(2, 0, 8), latest)!;
        Assert.Equal("mac-2.0.9", u.Tag);
        Assert.Equal("https://dl/AmericasLauncher-macOS-2.0.9-arm64.zip", u.ZipUrl);
        // An older Latest does not hide a newer release in the list.
        Assert.Equal("mac-2.0.8", MacLauncherUpdater.Pick(list, new Version(2, 0, 7), Release("mac-2.0.6"))!.Tag);
    }

    [Fact]
    public void The_Newest_Mac_Release_With_Its_Zip_Is_Picked()
    {
        var json = List(
            Release("mac-1.9.12", asset: "AmericasLauncher-macOS-1.9.12-arm64.zip"),
            Release("mac-1.9.14", asset: "AmericasLauncher-macOS-1.9.14-arm64.zip"),
            Release("mac-1.9.13", asset: "AmericasLauncher-macOS-1.9.13-arm64.zip"));
        var u = MacLauncherUpdater.Pick(json, new Version(1, 9, 12))!;
        Assert.Equal(new Version(1, 9, 14), u.Version);
        Assert.Equal("mac-1.9.14", u.Tag);
        Assert.Equal("https://dl/AmericasLauncher-macOS-1.9.14-arm64.zip", u.ZipUrl);
        Assert.Equal("notes mac-1.9.14", u.Notes);
    }

    [Fact]
    public void The_Same_Or_An_Older_Version_Is_No_Update()
    {
        var json = List(Release("mac-1.9.12", asset: "AmericasLauncher-macOS-1.9.12-arm64.zip"));
        Assert.Null(MacLauncherUpdater.Pick(json, new Version(1, 9, 12)));
        Assert.Null(MacLauncherUpdater.Pick(json, new Version(1, 9, 12, 0)));
        Assert.Null(MacLauncherUpdater.Pick(json, new Version(2, 0, 0)));
    }

    [Fact]
    public void Drafts_Pre_Releases_And_Windows_Tags_Are_Left_Out()
    {
        var json = List(
            Release("mac-2.0.0", draft: true, asset: "AmericasLauncher-macOS-2.0.0-arm64.zip"),
            Release("mac-1.9.20", pre: true, asset: "AmericasLauncher-macOS-1.9.20-arm64.zip"),
            Release("v1.9.30", asset: "AmericasLauncher-v1.9.30-win-x64.zip"),
            Release("mac-1.9.13", asset: "AmericasLauncher-macOS-1.9.13-arm64.zip"));
        Assert.Equal(new Version(1, 9, 13), MacLauncherUpdater.Pick(json, new Version(1, 9, 12))!.Version);
    }

    [Fact]
    public void A_Release_Without_Its_Zip_Is_Found_But_Has_No_Download()
    {
        var u = MacLauncherUpdater.Pick(List(Release("mac-1.9.13", asset: "something-else.zip")), new Version(1, 9, 12))!;
        Assert.Null(u.ZipUrl);
        Assert.Equal("https://github.com/x/releases/tag/mac-1.9.13", u.ReleaseUrl);
    }

    [Theory]
    [InlineData("/Applications/Americas Launcher.app/Contents/MacOS/AmericasLauncher", "/Applications/Americas Launcher.app")]
    [InlineData("/Users/me/Apps/Americas Launcher.app/Contents/MacOS/AmericasLauncher", "/Users/me/Apps/Americas Launcher.app")]
    [InlineData("/Users/me/src/bin/Debug/net10.0/AmericasLauncher", null)]
    [InlineData("/usr/local/share/dotnet/dotnet", null)]
    [InlineData(null, null)]
    public void Only_A_Launcher_Running_From_Its_App_Can_Replace_Itself(string? processPath, string? bundle) =>
        Assert.Equal(bundle, MacLauncherUpdater.BundleOf(processPath));

    private static string FakeApp(string root, string name, string version)
    {
        var app = Path.Combine(root, name);
        Directory.CreateDirectory(Path.Combine(app, "Contents", "MacOS"));
        File.WriteAllText(Path.Combine(app, "Contents", "version.txt"), version);
        return app;
    }

    private static string Dir() => Directory.CreateDirectory(Path.Combine(TestAppBuilder.Home, "swap-" + Guid.NewGuid().ToString("N")[..8])).FullName;

    [Fact]
    public async Task The_Swap_Waits_For_The_Launcher_Then_Puts_The_New_App_In_Place_And_Opens_It()
    {
        var root = Dir();
        var app = FakeApp(root, "Americas Launcher.app", "old");
        var newApp = FakeApp(Path.Combine(root, "dl"), "Americas Launcher.app", "new");
        var opened = Path.Combine(root, "opened.txt");
        var reopen = Path.Combine(root, "reopen.sh");
        File.WriteAllText(reopen, $"#!/bin/zsh\necho \"$1\" > '{opened}'\n");
        File.SetUnixFileMode(reopen, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);

        using var launcher = Process.Start("/bin/sleep", "1")!;   // stands in for the launcher that quits
        using var swap = Process.Start(MacLauncherUpdater.SwapStartInfo(launcher.Id, newApp, app, reopen))!;
        await Task.Delay(300, TestContext.Current.CancellationToken);
        Assert.Equal("old", File.ReadAllText(Path.Combine(app, "Contents", "version.txt")));   // still waiting
        await swap.WaitForExitAsync(TestContext.Current.CancellationToken).WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);

        Assert.Equal("new", File.ReadAllText(Path.Combine(app, "Contents", "version.txt")));
        Assert.False(Directory.Exists(newApp));
        Assert.False(Directory.Exists(app + ".update-old"));
        Assert.Equal(app, File.ReadAllText(opened).Trim());
    }

    [Fact]
    public async Task A_Failed_Move_Puts_The_Old_App_Back()
    {
        var root = Dir();
        var app = FakeApp(root, "Americas Launcher.app", "old");
        var missing = Path.Combine(root, "dl", "Americas Launcher.app");   // nothing to move in
        using var swap = Process.Start(MacLauncherUpdater.SwapStartInfo(999999, missing, app, "/usr/bin/true"))!;
        await swap.WaitForExitAsync(TestContext.Current.CancellationToken).WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);
        Assert.Equal("old", File.ReadAllText(Path.Combine(app, "Contents", "version.txt")));
        Assert.False(Directory.Exists(app + ".update-old"));
    }

    [AvaloniaFact]
    public void Auto_Update_Can_Be_Turned_On_And_Is_Kept()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        var toggle = w.FindControl<ToggleButton>("AutoUpdateToggle")!;
        Assert.True(toggle.IsEnabled);
        toggle.IsChecked = true;
        Assert.Null(toggle.Content);   // a bare switch at the right of its row (Apple HIG); the row names it
        Assert.Contains("\"AutoUpdate\": true", File.ReadAllText(Paths.ConfigFile));
        w.Close();
    }

    [AvaloniaFact]
    public async Task Check_For_Updates_Without_A_Network_Says_So()
    {
        TestAppBuilder.ResetConfig();
        var w = new MainWindow();
        w.Show();
        w.FindControl<Button>("CheckLauncherUpdateButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var status = w.FindControl<TextBlock>("LauncherUpdateStatusText")!;
        for (var i = 0; i < 100 && !(status.Text ?? "").StartsWith("Could not check"); i++)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(50, TestContext.Current.CancellationToken);
        }
        Assert.StartsWith("Could not check for updates", status.Text);
        Assert.False(w.FindControl<Button>("OpenReleaseButton")!.IsVisible);
        Assert.True(w.FindControl<Button>("CheckLauncherUpdateButton")!.IsEnabled);
        w.Close();
    }

    /// <summary>A zip like a release's: "Americas Launcher.app" whose Info.plist says <paramref name="version"/>.</summary>
    private static async Task<byte[]> ReleaseZip(string root, string version)
    {
        var app = FakeApp(Path.Combine(root, "build"), MacLauncherUpdater.AppName, "new");
        File.WriteAllText(Path.Combine(app, "Contents", "Info.plist"), $$"""
            <?xml version="1.0" encoding="UTF-8"?>
            <plist version="1.0"><dict><key>CFBundleShortVersionString</key><string>{{version}}</string></dict></plist>
            """);
        var zip = Path.Combine(root, "release.zip");
        using var ditto = Process.Start("/usr/bin/ditto", ["-c", "-k", "--keepParent", app, zip])!;
        await ditto.WaitForExitAsync(TestContext.Current.CancellationToken);
        return await File.ReadAllBytesAsync(zip, TestContext.Current.CancellationToken);
    }

    /// <summary>Serves <paramref name="body"/> once on a free local port; returns its URL.</summary>
    private static string ServeOnce(byte[] body)
    {
        var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        listener.Start();
        var port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        var http = new System.Net.HttpListener();
        http.Prefixes.Add($"http://127.0.0.1:{port}/");
        http.Start();
        _ = Task.Run(async () =>
        {
            var ctx = await http.GetContextAsync();
            ctx.Response.ContentLength64 = body.Length;
            await ctx.Response.OutputStream.WriteAsync(body);
            ctx.Response.Close();
            http.Stop();
        });
        return $"http://127.0.0.1:{port}/update.zip";
    }

    private static HttpClient Direct() => new(new HttpClientHandler { UseProxy = false });

    [Fact]
    public async Task An_Update_Is_Downloaded_Checked_And_Swapped_In()
    {
        var root = Dir();
        var app = FakeApp(root, MacLauncherUpdater.AppName, "old");
        var url = ServeOnce(await ReleaseZip(root, "1.9.13"));
        var update = new MacUpdate(new Version(1, 9, 13), "mac-1.9.13", url, "", "");
        var lines = new List<string>();
        using var http = Direct();
        using var swap = (await MacLauncherUpdater.ApplyAsync(http, update, app, 999999, lines.Add,
            TestContext.Current.CancellationToken, reopen: "/usr/bin/true"))!;
        await swap.WaitForExitAsync(TestContext.Current.CancellationToken).WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);
        Assert.Equal("new", File.ReadAllText(Path.Combine(app, "Contents", "version.txt")));
        Assert.Contains(lines, l => l.StartsWith("Downloading mac-1.9.13"));
    }

    [Fact]
    public async Task A_Download_Of_Another_Version_Is_Refused_And_Nothing_Is_Replaced()
    {
        var root = Dir();
        var app = FakeApp(root, MacLauncherUpdater.AppName, "old");
        var url = ServeOnce(await ReleaseZip(root, "1.9.11"));
        var update = new MacUpdate(new Version(1, 9, 13), "mac-1.9.13", url, "", "");
        using var http = Direct();
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => MacLauncherUpdater.ApplyAsync(http, update, app, 999999, _ => { },
            TestContext.Current.CancellationToken, reopen: "/usr/bin/true"));
        Assert.Contains("1.9.11", ex.Message);
        Assert.Equal("old", File.ReadAllText(Path.Combine(app, "Contents", "version.txt")));
    }
}
