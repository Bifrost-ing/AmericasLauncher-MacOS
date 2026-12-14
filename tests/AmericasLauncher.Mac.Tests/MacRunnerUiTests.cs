// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Tests;

/// <summary>The Launch page driving the fake runner through Custom Runner 1.</summary>
public class MacRunnerUiTests : IDisposable
{
    private readonly FakeRunner _fake = FakeRunner.Create();
    private readonly MainWindow _w;
    private readonly string _gameExe;

    public MacRunnerUiTests()
    {
        var game = Path.Combine(_fake.Dir, "Game");
        Directory.CreateDirectory(game);
        _gameExe = Path.Combine(game, "game.exe");
        File.WriteAllText(_gameExe, "");
        TestAppBuilder.ResetConfig($$"""
            { "CustomRunnersDir": "{{Path.Combine(_fake.Dir, "runners")}}", "CustomRunnerGitUrl": "{{_fake.GitUrl}}",
              "GameFolder": "{{game}}", "GameExe": "{{_gameExe}}", "SelectedRunnerId": "custom", "ReviewBeforeBuild": false }
            """);
        _w = new MainWindow { Prerequisites = FakeRunner.ReadyMac(), ConfirmLaunchAsync = () => Task.FromResult(true) };
        _w.Show();
    }

    public void Dispose()
    {
        try { _w.StopRunningGame(); } catch { }
        _w.Close();
        RunnerService.CustomRunnersRoot = "";
    }

    private T Get<T>(string name) where T : Control => _w.FindControl<T>(name)!;
    private RunnerProfile Custom => _w.VisibleRunners.First(p => p.Id == "custom");
    private string LogText { get { _w.FlushLog(); return Get<TextBox>("LogBox").Text ?? ""; } }

    private void Click(string button) => Get<Button>(button).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private async Task OperationDoneAsync()
    {
        var end = DateTime.UtcNow.AddSeconds(60);
        while (_w.CurrentOperation is { IsCompleted: false } && DateTime.UtcNow < end)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(20);
        }
        Dispatcher.UIThread.RunJobs();
    }

    private async Task UntilAsync(Func<bool> done, int seconds = 20)
    {
        var end = DateTime.UtcNow.AddSeconds(seconds);
        while (!done() && DateTime.UtcNow < end) { Dispatcher.UIThread.RunJobs(); await Task.Delay(20); }
    }

    private async Task InstallAsync()
    {
        Click("InstallButton");
        await OperationDoneAsync();
    }

    [AvaloniaFact]
    public async Task Install_Button_Installs_The_Fake_Runner()
    {
        await InstallAsync();
        Assert.Contains("fake setup done", LogText);
        Assert.Contains("Done. You can launch the game now.", LogText);
        await UntilAsync(() => Custom.HealthState == RunnerHealthState.UpToDate);
        Assert.Equal(RunnerHealthState.UpToDate, Custom.HealthState);
        await UntilAsync(() => Get<TextBlock>("StatusText").Text == "Up to date");
        Assert.Equal("Up to date", Get<TextBlock>("StatusText").Text);
        Assert.True(Get<Button>("LaunchButton").IsEnabled);
        Assert.True(Get<ListBox>("RunnerBox").IsEnabled);
    }

    [AvaloniaFact]
    public async Task Failed_Install_Unlocks_The_Page()
    {
        File.WriteAllText(Path.Combine(_fake.Control, "setup-exit-code"), "1");
        await InstallAsync();
        Assert.Contains("Setup did not finish. Check the messages above.", LogText);
        Assert.Equal(RunnerHealthState.NotInstalled, Custom.HealthState);
        Assert.True(Get<ListBox>("RunnerBox").IsEnabled);
        Assert.True(Get<Button>("InstallButton").IsEnabled);
        Assert.Equal("Install / Update", Get<Button>("InstallButton").Content);
        Assert.False(Get<ProgressBar>("Progress").IsIndeterminate);
    }

    [AvaloniaFact]
    public async Task Install_Can_Be_Cancelled()
    {
        File.WriteAllText(Path.Combine(_fake.Control, "setup-sleep"), "30");
        Click("InstallButton");
        await UntilAsync(() => LogText.Contains("fake setup"));
        Assert.Equal("■  Cancel", Get<Button>("InstallButton").Content);
        Click("InstallButton");
        await OperationDoneAsync();
        Assert.Contains("Cancelled.", LogText);
        Assert.Equal("Install / Update", Get<Button>("InstallButton").Content);
        Assert.Equal(RunnerHealthState.NotInstalled, Custom.HealthState);
    }

    [AvaloniaFact]
    public async Task Benchmark_Runs_And_Shows_Its_Result()
    {
        if (Directory.Exists(MacBenchmark.Folder)) Directory.Delete(MacBenchmark.Folder, recursive: true);
        Assert.False(Get<Button>("BenchButton").IsVisible);   // not installed yet
        await InstallAsync();
        Assert.True(Get<Button>("BenchButton").IsVisible);

        Click("BenchButton");
        await UntilAsync(() => LogText.Contains("Benchmark result:"));
        Assert.Contains("Benchmark result: 0.68 fps median (1481 ms a frame), p95 2100 ms, 1% low 0.41 fps, 4,322 draws/frame, " +
                        "peak memory 9.6 GB, 0 black frames (180 frames)", LogText);
        Assert.DoesNotContain("incomplete", LogText);
        var launched = File.ReadAllText(_fake.LastLaunch);
        Assert.Contains("VICTORY_BENCH_EXIT_FRAMES=120", launched);
        Assert.Contains("VICTORY_KEYS=2-150/1:Enter", launched);
        Assert.Contains("VICTORY_INPUT_REPLAY=" + Path.Combine(RunnerService.SourceDir(Custom), "tools/macos/bench/stand-still.json"), launched);
        var settings = Directory.GetFiles(MacBenchmark.Folder, "*.settings.json").Single();
        Assert.Contains("\"benchmark\": \"VICTORY_BENCH_WARMUP=60", File.ReadAllText(settings));
        Assert.True(Get<Button>("BenchButton").IsEnabled);
        Assert.Equal("▶  Launch Game", Get<Button>("LaunchButton").Content);
    }

    [AvaloniaFact]
    public async Task A_Benchmark_Cut_Short_Says_So()
    {
        await InstallAsync();
        File.WriteAllText(Path.Combine(_fake.Control, "bench-frames"), "60");
        Click("BenchButton");
        await UntilAsync(() => LogText.Contains("Benchmark incomplete"));
        Assert.Contains("[!] Benchmark incomplete: the game closed after 60 of 120 measured frames", LogText);
        Assert.DoesNotContain("Benchmark result:", LogText);
    }

    [AvaloniaFact]
    public async Task Launch_Then_Stop_Returns_To_Launch_Game()
    {
        await InstallAsync();
        Click("LaunchButton");
        await UntilAsync(() => LogText.Contains("fake game started"));
        Assert.Contains("Started.", LogText);
        Assert.Equal("■  Stop Game", Get<Button>("LaunchButton").Content);
        Assert.True(Get<ListBox>("RunnerBox").IsEnabled);   // 3.4.0: the other runners can be looked through

        Click("LaunchButton");
        await UntilAsync(() => (string?)Get<Button>("LaunchButton").Content == "▶  Launch Game");
        Assert.Equal("▶  Launch Game", Get<Button>("LaunchButton").Content);
        Assert.Contains("Stopped.", LogText);
        Assert.Contains("this time,", LogText);   // the play time line
        Assert.True(Get<ListBox>("RunnerBox").IsEnabled);
    }

    [AvaloniaFact]
    public async Task A_Running_Game_Shows_The_Game_Screen_And_The_Bar_Until_It_Stops()
    {
        await InstallAsync();
        Click("LaunchButton");
        await UntilAsync(() => LogText.Contains("fake game started"));
        Assert.True(Get<Control>("SessionView").IsVisible);
        Assert.False(Get<Control>("MainArea").IsVisible);
        Assert.Equal(Custom.Name, Get<TextBlock>("SessionNameText").Text);
        Assert.Matches(@"^0:00:\d\d$", Get<TextBlock>("SessionElapsedText").Text);
        Assert.False(Get<Button>("OneClickPlayButton").IsEnabled);   // Play is locked

        Click("SessionLeaveButton");
        Assert.False(Get<Control>("SessionView").IsVisible);
        Assert.True(Get<Control>("MainArea").IsVisible);
        Assert.True(Get<Control>("NowPlayingBar").IsVisible);
        Assert.Equal(Custom.Name, Get<TextBlock>("NowPlayingNameText").Text);

        Click("SessionReturnButton");
        Assert.True(Get<Control>("SessionView").IsVisible);

        Click("SessionStopButton");
        await UntilAsync(() => !Get<Control>("SessionView").IsVisible);
        Assert.False(Get<Control>("SessionView").IsVisible);
        Assert.False(Get<Control>("NowPlayingBar").IsVisible);
        Assert.True(Get<Control>("MainArea").IsVisible);
        Assert.True(Get<Button>("OneClickPlayButton").IsEnabled);
        var config = new ConfigService().Load();
        Assert.True(config.PlayTime.ContainsKey("custom"));
        Assert.Equal(Custom.Name, config.PlayTime["custom"].Name);
    }

    [AvaloniaFact]
    public async Task Another_Runner_Cannot_Be_Started_While_A_Game_Runs()
    {
        await InstallAsync();
        Click("LaunchButton");
        await UntilAsync(() => LogText.Contains("fake game started"));
        Get<ListBox>("RunnerBox").SelectedItem = _w.VisibleRunners.First(p => p.Id == "winmac");
        Assert.Equal("▶  Launch Game", Get<Button>("LaunchButton").Content);
        Assert.False(Get<Button>("LaunchButton").IsEnabled);
        Get<ListBox>("RunnerBox").SelectedItem = Custom;
        Assert.Equal("■  Stop Game", Get<Button>("LaunchButton").Content);
        Assert.True(Get<Button>("LaunchButton").IsEnabled);
    }

    [AvaloniaFact]
    public async Task The_Game_Screen_Sends_Input_To_The_Runner()
    {
        await InstallAsync();
        Click("LaunchButton");
        await UntilAsync(() => LogText.Contains("fake game started"));
        Get<TextBox>("SessionInputBox").Text = "from the screen";
        _w.FindControl<Button>("SessionLeaveButton")!.Focus();
        var send = Get<Control>("SessionView").GetLogicalDescendants().OfType<Button>().First(b => (b.Content as string) == "Send");
        send.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await UntilAsync(() => LogText.Contains("game got: from the screen"));
        Assert.Contains("game got: from the screen", LogText);
    }

    [AvaloniaFact]
    public async Task Log_Input_Reaches_The_Running_Game()
    {
        await InstallAsync();
        Click("LaunchButton");
        await UntilAsync(() => LogText.Contains("fake game started"));
        Get<TextBox>("LogInputBox").Text = "hi there";
        Click("LogInputSendButton");
        await UntilAsync(() => LogText.Contains("game got: hi there"));
        Assert.Contains("game got: hi there", LogText);
    }

    [AvaloniaFact]
    public async Task Launch_Without_Install_Says_What_To_Do()
    {
        Click("LaunchButton");
        await OperationDoneAsync();
        Assert.Contains("Click 'Install / Update' first.", LogText);
        Assert.Equal("▶  Launch Game", Get<Button>("LaunchButton").Content);
    }
}
