// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Text;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>Starts a Mac runner's launch script for the game, and stops it together with its Wine.</summary>
public sealed class MacLaunchService(MacRunnerCatalog catalog)
{
    /// <summary>Card key for recommended settings on Apple Silicon (falls back to the runner's "both" preset).</summary>
    public const string PresetKey = "apple";

    /// <summary>
    /// Starts the game. Settings are layered, later ones win: the runner's recommended preset, the user's Launch
    /// Options, the console choice (argument), the upscaler, then VICTORY_GAME_DIR (always the game folder).
    /// The game's output goes to logs/game.log (a file never blocks the game) and is passed to <paramref name="log"/>.
    /// Its standard input stays open: the Launch log's input box writes to it. The runner's statistics lines go to
    /// <paramref name="status"/> as one short line (see <see cref="MacGameLog"/>) instead of the log.
    /// </summary>
    public Process Launch(
        RunnerProfile p, string gameFolder, string gameExe, Action<string> log, Action? onExited,
        RunnerLaunchOptions? options, string consoleMode, string upscaler, string fidelityFxDir, bool useRecommended,
        Action<string>? status = null, IReadOnlyDictionary<string, string>? extraEnv = null, string? memoryKey = null,
        bool rayTracing = true, IReadOnlyDictionary<string, string>? lightingEnv = null, (int Width, int Height)? screen = null)
    {
        if (!catalog.IsInstalled(p)) throw new InvalidOperationException($"{p.Name} is not installed yet.");
        if (!Directory.Exists(gameFolder)) throw new InvalidOperationException("Game folder not found: " + gameFolder);
        if (!File.Exists(gameExe)) throw new InvalidOperationException("Game exe not found: " + gameExe);

        var sourceDir = RunnerService.SourceDir(p);
        var script = Path.Combine(sourceDir, p.Exe);

        // 1-2. Recommended preset, then the user's own launch options on top.
        memoryKey ??= MacMemory.PresetKey(MacMemory.PhysicalBytes);
        var preset = useRecommended ? MacMemory.PresetFor(p, memoryKey) : null;
        var merged = new RunnerLaunchOptions();
        if (preset != null)
        {
            foreach (var e in preset.Env) merged.Env[e.Name] = e.Value;
            merged.ExtraArgs = preset.Args ?? "";
        }
        // WinMac's lighting choice (RAYS): over the recommended preset, under the user's own Launch Options.
        if (lightingEnv != null)
            foreach (var (name, value) in lightingEnv) merged.Env[name] = value;
        if (options != null)
        {
            foreach (var (name, value) in options.Env) merged.Env[name] = value;
            var extra = MoveVariablesOutOfArgs(options.ExtraArgs ?? "", merged.Env, log);
            if (!string.IsNullOrWhiteSpace(extra))
                merged.ExtraArgs = (merged.ExtraArgs + " " + extra).Trim();
        }
        var env = LaunchOptionsService.ResolveEnv(merged, sourceDir, gameFolder, gameExe, log);

        // 3. Console (an argument for VIctory forks).
        var args = SplitArgs(LaunchOptionsService.ComposeArgs(p.LaunchArgs, merged)
            .Replace("{gameFolder}", gameFolder).Replace("{gameExe}", gameExe));
        if (catalog.SupportsConsole(p)) args = WithConsole(args, consoleMode, catalog.Extras(p).ConsoleFirst);

        // 4. Upscaler.
        switch (upscaler)
        {
            case "game":
                env["VICTORY_UPSCALER"] = "6";
                break;
            case "fsr":
                env["VICTORY_UPSCALER"] = "7";
                if (!string.IsNullOrWhiteSpace(fidelityFxDir)) env["VICTORY_FIDELITYFX_DIR"] = fidelityFxDir;
                break;
        }

        // Apple's Metal Shader Converter for a native runner.
        if (catalog.Extras(p).ShaderConverterEnv is { Length: > 0 } mscVar && !env.ContainsKey(mscVar) && MacShaderConverter.Find() is { } msc)
            env[mscVar] = msc;

        // 5. Where the game is, and the launcher's defaults.
        env["VICTORY_GAME_DIR"] = gameFolder;
        env.TryAdd("VICTORY_NO_HANG_WATCHDOG", "1");   // world loads on a Mac outlast the game's own hang watchdog
        env.TryAdd("NO_COLOR", "1");
        foreach (var (name, value) in catalog.Extras(p).AlwaysEnv) env.TryAdd(name, value);   // the runner's own (mac.env)
        MacGameSettings.DefaultUpscaler(p, sourceDir, catalog.Extras(p).Tool?.Done, env, log);
        MacDisplay.ResolveFit(catalog.Extras(p).Display, env, screen, log);   // the size for this screen, before it is read
        MacDisplay.FillShape(catalog.Extras(p).Display, env, log);
        if (!string.IsNullOrWhiteSpace(RunnerService.CustomCacheRoot)) env.TryAdd("VICTORY_CACHE_DIR", RunnerService.CustomCacheRoot);
        // Ray tracing turned off with its button: the runner's switch, over the preset and the launch options.
        var rtEnv = catalog.Extras(p).RayTracingEnv;
        if (!rayTracing && rtEnv.Length > 0) env[rtEnv] = "0";
        if (extraEnv != null)   // a benchmark run's switches, over everything else
            foreach (var (name, value) in extraEnv) env[name] = value;

        if (preset != null)
            log($"Recommended settings: {p.Name} / Apple Silicon, {MacMemory.PhysicalBytes >> 30} GB" +
                (p.Recommended.ContainsKey(memoryKey) ? $", memory profile {MacMemory.ProfileLabel(memoryKey)}" : "") +
                $" ({preset.Env.Count} variable(s))");
        else if (!useRecommended)
            log("Recommended settings are turned off (Settings).");
        if (options is { IsEmpty: false })
            log($"Your launch options for {p.Name}: {options.Env.Count} environment variable(s)" +
                (string.IsNullOrWhiteSpace(options.ExtraArgs) ? "" : $", extra arguments: {options.ExtraArgs.Trim()}"));
        if (lightingEnv != null && lightingEnv.TryGetValue("RAYS", out var rays))
            log($"Lighting: RAYS={rays}");
        if (rtEnv.Length > 0)
            log(rayTracing ? "Ray tracing: ON" : $"Ray tracing: OFF ({rtEnv}=0)");
        if (catalog.SupportsConsole(p))
            log($"Console: {(consoleMode == "off" ? "OFF" : consoleMode == "s" ? "Xbox Series S" : "Xbox Series X")}");
        log("> " + string.Join(' ', args.Select(a => a.Contains(' ') ? $"\"{a}\"" : a)));

        if (catalog.Extras(p).WinePrefix is { Length: > 0 } winePrefix)
            MacWinePrefix.EnsureSonyPadsAsXbox(Path.Combine(sourceDir, winePrefix), log);

        MacGameDirIni.Write(p, catalog.Extras(p).GameDirIni, gameFolder, log);

        var gameLog = LaunchService.GameLogPath;
        Directory.CreateDirectory(Path.GetDirectoryName(gameLog)!);
        File.WriteAllText(gameLog, "");

        // zsh runs the script with each argument as its own word ($0 "$@"), its output appended to the log file.
        var psi = new ProcessStartInfo("/bin/zsh")
        {
            WorkingDirectory = sourceDir,
            UseShellExecute = false,
            RedirectStandardInput = true
        };
        psi.ArgumentList.Add("-c");
        psi.ArgumentList.Add("exec \"$0\" \"$@\" >>\"$AL_LOG\" 2>&1");
        psi.ArgumentList.Add(script);
        foreach (var a in args) psi.ArgumentList.Add(a);
        psi.Environment["PATH"] = MacShell.CurrentPath();   // Finder gives apps no Homebrew on PATH
        LaunchOptionsService.Apply(psi.Environment, env);
        psi.Environment["AL_LOG"] = gameLog;

        var process = new Process { StartInfo = psi, EnableRaisingEvents = true };
        var tailDone = new CancellationTokenSource();
        Task? tail = null;
        process.Exited += (_, _) =>
        {
            try
            {
                tailDone.Cancel();
                tail?.Wait(2000);
                log($"Process exited with code {process.ExitCode}.");
            }
            catch { /* the window may be gone */ }
            try { onExited?.Invoke(); } catch { /* the window may be gone */ }
        };
        if (!process.Start()) throw new InvalidOperationException("Failed to start the process.");
        try { Process.Start(KeepAwake(process.Id))?.Dispose(); }
        catch { /* the game runs without it, macOS may only nap it */ }
        tail = Task.Run(() => TailAsync(gameLog, log, status, tailDone.Token));
        return process;
    }

    /// <summary>
    /// Keeps the Mac, its display and its disk awake until the game process <paramref name="pid"/> exits, as
    /// VIctory-macOS's own victory.sh does (loads stopped on the loading artwork without it, #554). Forks whose
    /// script does not, such as Halfwave's play-main-mac.sh, get it from here. VICTORY_CAFFEINATE=0 in the
    /// launch options is the runner's own switch and is not looked at here.
    /// </summary>
    public static ProcessStartInfo KeepAwake(int pid) =>
        new("/usr/bin/caffeinate") { ArgumentList = { "-dim", "-w", pid.ToString() }, UseShellExecute = false };

    /// <summary>Stops the game and everything it started, then shuts down the runner's Wine for its prefix.</summary>
    public void Stop(RunnerProfile p, Process process, Action<string> log)
    {
        log("Stopping...");
        try { process.Kill(entireProcessTree: true); } catch { /* already exited */ }

        var sourceDir = RunnerService.SourceDir(p);
        var wineserver = Path.Combine(sourceDir, "target", "wine-cx", "bin", "wineserver");
        var prefix = catalog.Extras(p).WinePrefix;
        if (File.Exists(wineserver) && prefix != "")
        {
            try
            {
                var psi = new ProcessStartInfo(wineserver, "-k") { UseShellExecute = false, CreateNoWindow = true };
                psi.Environment["WINEPREFIX"] = Path.Combine(sourceDir, prefix);
                using var ws = Process.Start(psi)!;
                ws.WaitForExit(10_000);
            }
            catch (Exception ex) { log("[!] Could not stop Wine: " + ex.Message); }
        }
        log("Stopped.");
    }

    /// <summary>
    /// Takes NAME=value words out of the extra arguments and adds them to <paramref name="env"/> (unless already set
    /// there): runners read such settings from the environment, and as arguments they stop the runner.
    /// </summary>
    internal static string MoveVariablesOutOfArgs(string extraArgs, Dictionary<string, string> env, Action<string> log)
    {
        var kept = new List<string>();
        foreach (var word in SplitArgs(extraArgs))
        {
            var eq = word.IndexOf('=');
            if (eq > 0 && System.Text.RegularExpressions.Regex.IsMatch(word[..eq], "^[A-Za-z_][A-Za-z0-9_]*$"))
            {
                env.TryAdd(word[..eq], word[(eq + 1)..]);
                log($"{word[..eq]} is an environment variable, not an argument: passed as a variable. " +
                    "Settings > Launch Options > Environment variables is the place for it.");
            }
            else kept.Add(word.Contains(' ') ? $"\"{word}\"" : word);
        }
        return string.Join(' ', kept);
    }

    /// <summary>Splits an argument string on spaces, keeping "quoted parts" together (quotes removed).</summary>
    internal static List<string> SplitArgs(string text)
    {
        var result = new List<string>();
        var current = new StringBuilder();
        var quoted = false;
        var any = false;
        foreach (var c in text)
        {
            if (c == '"') { quoted = !quoted; any = true; }
            else if (char.IsWhiteSpace(c) && !quoted)
            {
                if (any) { result.Add(current.ToString()); current.Clear(); any = false; }
            }
            else { current.Append(c); any = true; }
        }
        if (any) result.Add(current.ToString());
        return result;
    }

    /// <summary>Follows the game's log file and passes new lines on; drains what is left when stopped.</summary>
    private static async Task TailAsync(string path, Action<string> log, Action<string>? status, CancellationToken stop)
    {
        var reading = new MacGameLog();
        string? shown = null;
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(stream);
            while (true)
            {
                var line = await reader.ReadLineAsync();
                if (line != null)
                {
                    if (reading.Read(line) is { } kept) log(kept);
                    if (reading.Status != shown && reading.Status is { } now) { shown = now; status?.Invoke(now); }
                    continue;
                }
                if (stop.IsCancellationRequested) break;
                try { await Task.Delay(100, stop); } catch (OperationCanceledException) { }
            }
        }
        catch (Exception ex) { log("[!] Game log could not be read: " + ex.Message); }
    }

    /// <summary><paramref name="args"/> with --console series-s|series-x for <paramref name="mode"/> ("s", "x";
    /// "off" adds nothing), after the other arguments or, with <paramref name="first"/>, before them.</summary>
    public static List<string> WithConsole(List<string> args, string mode, bool first)
    {
        if (mode == "off") return args;
        string[] console = ["--console", mode == "s" ? "series-s" : "series-x"];
        return first ? [.. console, .. args] : [.. args, .. console];
    }
}
