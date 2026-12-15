// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Text.Json;

namespace AmericasLauncher.Mac;

/// <summary>A Mac release of the launcher: its version, tag ("mac-1.9.12"), zip (null while the release has no
/// zip yet), page and notes.</summary>
public sealed record MacUpdate(Version Version, string Tag, string? ZipUrl, string ReleaseUrl, string Notes);

/// <summary>
/// Launcher updates on the Mac. The Mac builds are released on JzM1ckey/AmericasLauncher-MacOS under "mac-X.Y.Z"
/// tags, each with AmericasLauncher-macOS-X.Y.Z-arm64.zip holding "Americas Launcher.app". An update downloads
/// that zip, checks the app's version, and leaves the swap to a small script that waits for the launcher to quit,
/// puts the new app where the old one was (putting the old one back if that fails) and opens it.
/// </summary>
public static class MacLauncherUpdater
{
    public const string Repo = "JzM1ckey/AmericasLauncher-MacOS";
    public const string ReleasesApi = "https://api.github.com/repos/" + Repo + "/releases?per_page=30";
    /// <summary>The release GitHub marks Latest. The releases list can leave a new release out for a while after
    /// it is published (mac-2.0.9 was missing from it, while /releases/latest already returned it), so the
    /// check reads both.</summary>
    public const string LatestApi = "https://api.github.com/repos/" + Repo + "/releases/latest";
    public const string AppName = "Americas Launcher.app";

    public static string AssetName(Version v) => $"AmericasLauncher-macOS-{v.ToString(3)}-arm64.zip";

    /// <summary>The newest published Mac release in a GitHub releases list (drafts, pre-releases and tags other
    /// than mac-X.Y.Z left out), or null.</summary>
    public static MacUpdate? Newest(string releasesJson, string? latestJson = null)
    {
        using var doc = JsonDocument.Parse(releasesJson);
        using var latest = string.IsNullOrWhiteSpace(latestJson) ? null : JsonDocument.Parse(latestJson);
        var releases = new List<JsonElement>();
        if (doc.RootElement.ValueKind == JsonValueKind.Array) releases.AddRange(doc.RootElement.EnumerateArray());
        if (latest?.RootElement.ValueKind == JsonValueKind.Object) releases.Add(latest.RootElement);
        MacUpdate? best = null;
        foreach (var r in releases)
        {
            if (Bool(r, "draft") || Bool(r, "prerelease")) continue;
            var tag = Str(r, "tag_name");
            if (!tag.StartsWith("mac-", StringComparison.OrdinalIgnoreCase) || !Version.TryParse(tag[4..], out var v)) continue;
            v = new Version(v.Major, v.Minor, Math.Max(v.Build, 0));
            if (best != null && v <= best.Version) continue;
            string? zip = null;
            if (r.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
                foreach (var a in assets.EnumerateArray())
                    if (string.Equals(Str(a, "name"), AssetName(v), StringComparison.OrdinalIgnoreCase))
                        zip = Str(a, "browser_download_url");
            best = new MacUpdate(v, tag, string.IsNullOrEmpty(zip) ? null : zip, Str(r, "html_url"), Str(r, "body"));
        }
        return best;
    }

    /// <summary>The newest Mac release when it is newer than <paramref name="current"/>, else null.</summary>
    public static MacUpdate? Pick(string releasesJson, Version current, string? latestJson = null) =>
        Newest(releasesJson, latestJson) is { } u && u.Version > Normal(current) ? u : null;

    public static async Task<MacUpdate?> CheckAsync(HttpClient http, Version current, CancellationToken ct = default)
    {
        var list = await GetAsync(http, ReleasesApi, current, ct);
        string? latest = null;
        try { latest = await GetAsync(http, LatestApi, current, ct); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            // The list alone still works (a repository without a Latest release answers 404).
        }
        return Pick(list, current, latest);
    }

    private static async Task<string> GetAsync(HttpClient http, string url, Version current, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.UserAgent.ParseAdd($"AmericasLauncher-macOS/{current.ToString(3)}");
        req.Headers.Accept.ParseAdd("application/vnd.github+json");
        using var res = await http.SendAsync(req, ct);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadAsStringAsync(ct);
    }

    /// <summary>The .app bundle a running executable is in (".../X.app/Contents/MacOS/exe"), or null when it does
    /// not run from one (dotnet run, tests): then there is nothing to replace.</summary>
    public static string? BundleOf(string? processPath)
    {
        if (string.IsNullOrEmpty(processPath)) return null;
        var macos = Path.GetDirectoryName(processPath);
        var contents = macos == null ? null : Path.GetDirectoryName(macos);
        var bundle = contents == null ? null : Path.GetDirectoryName(contents);
        return bundle != null && Path.GetFileName(macos) == "MacOS" && Path.GetFileName(contents) == "Contents" &&
               bundle.EndsWith(".app", StringComparison.OrdinalIgnoreCase)
            ? bundle
            : null;
    }

    /// <summary>
    /// The swap, run by zsh with: the launcher's pid, the new app, the app to replace, and the command that opens
    /// it ("/usr/bin/open" for real). It waits for the pid to end, moves the old app aside, moves the new one in
    /// (or the old one back if that fails), drops a quarantine mark and opens the app.
    /// </summary>
    public const string SwapScript = """
        pid=$1 new=$2 app=$3 reopen=$4
        old="$app.update-old"
        for i in {1..240}; do kill -0 $pid 2>/dev/null || break; sleep 0.25; done
        rm -rf "$old"
        if mv "$app" "$old"; then
          if mv "$new" "$app"; then rm -rf "$old"; else mv "$old" "$app"; fi
        fi
        xattr -dr com.apple.quarantine "$app" 2>/dev/null
        "$reopen" "$app"
        """;

    public static ProcessStartInfo SwapStartInfo(int pid, string newApp, string bundle, string reopen = "/usr/bin/open") =>
        new("/bin/zsh") { ArgumentList = { "-c", SwapScript, "swap", pid.ToString(), newApp, bundle, reopen }, UseShellExecute = false };

    /// <summary>
    /// Downloads <paramref name="update"/>'s zip, unpacks it with ditto, checks the app's version and starts the
    /// swap for <paramref name="bundle"/> once process <paramref name="pid"/> quits. The caller then quits (the
    /// returned swap process outlives it).
    /// </summary>
    public static async Task<Process?> ApplyAsync(HttpClient http, MacUpdate update, string bundle, int pid, Action<string> status,
        CancellationToken ct = default, string reopen = "/usr/bin/open", Action<double>? progress = null)
    {
        if (update.ZipUrl == null) throw new InvalidOperationException($"{update.Tag} has no download yet.");
        var work = Path.Combine(Path.GetTempPath(), "americaslauncher-update-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(work);
        var zip = Path.Combine(work, AssetName(update.Version));
        status($"Downloading {update.Tag}...");
        using (var res = await http.GetAsync(update.ZipUrl, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            res.EnsureSuccessStatusCode();
            await using var from = await res.Content.ReadAsStreamAsync(ct);
            await using var to = File.Create(zip);
            var total = res.Content.Headers.ContentLength ?? 0;
            var buffer = new byte[81920];
            long done = 0;
            int read;
            while ((read = await from.ReadAsync(buffer, ct)) > 0)
            {
                await to.WriteAsync(buffer.AsMemory(0, read), ct);
                done += read;
                if (total > 0) progress?.Invoke((double)done / total);
            }
        }
        status("Unpacking...");
        var unpacked = Path.Combine(work, "app");
        if (await RunAsync("/usr/bin/ditto", ["-x", "-k", zip, unpacked], ct) != 0)
            throw new InvalidOperationException("The downloaded zip could not be unpacked.");
        var newApp = Path.Combine(unpacked, AppName);
        var plist = Path.Combine(newApp, "Contents", "Info.plist");
        if (!File.Exists(plist)) throw new InvalidOperationException($"{AppName} is not in the downloaded zip.");
        var version = await ReadAsync("/usr/bin/plutil", ["-extract", "CFBundleShortVersionString", "raw", "-o", "-", plist], ct);
        if (!Version.TryParse(version.Trim(), out var got) || Normal(got) != update.Version)
            throw new InvalidOperationException($"The downloaded app is version '{version.Trim()}', not {update.Version.ToString(3)}.");
        status($"Installing {update.Tag}: the launcher restarts by itself.");
        return Process.Start(SwapStartInfo(pid, newApp, bundle, reopen));
    }

    private static Version Normal(Version v) => new(v.Major, v.Minor, Math.Max(v.Build, 0));

    private static async Task<int> RunAsync(string file, string[] args, CancellationToken ct)
    {
        var psi = new ProcessStartInfo(file) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var a in args) psi.ArgumentList.Add(a);
        using var p = Process.Start(psi)!;
        await p.WaitForExitAsync(ct);
        return p.ExitCode;
    }

    private static async Task<string> ReadAsync(string file, string[] args, CancellationToken ct)
    {
        var psi = new ProcessStartInfo(file) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var a in args) psi.ArgumentList.Add(a);
        using var p = Process.Start(psi)!;
        var text = await p.StandardOutput.ReadToEndAsync(ct);
        await p.WaitForExitAsync(ct);
        return p.ExitCode == 0 ? text : "";
    }

    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static bool Bool(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;
}
