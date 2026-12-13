// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// Port Status for the Mac. The runners and their scores come from MetalWatch-VI (metalwatch-vi.github.io), from
/// its JSON API; when it cannot be read, from
/// data/mac-status.json in this repository (downloaded, else the copy built into the app). "What changed" is that file's notes plus each runner's latest commit from GitHub.
/// Portwatch VI tracks no Mac runners, so it is not used here.
/// </summary>
public sealed class MacPortStatusService(HttpClient http, Func<string> builtInJson)
{
    public const string StatusUrl = "https://raw.githubusercontent.com/JzM1ckey/AmericasLauncher-MacOS/main/data/mac-status.json";
    public const string MetalWatchUrl = "https://metalwatch-vi.github.io/api/v1/latest.json";
    public const string MetalWatchSite = "https://metalwatch-vi.github.io/";

    /// <summary>GitHub's unsigned limit is 60 requests an hour, so only the best runners get their latest commit.</summary>
    private const int CommitsFor = 8;

    /// <summary>The milestones Port Status shows and the score each starts at.</summary>
    public static readonly (string Label, int Base)[] Stages =
    [
        ("Groundwork", 0), ("Exe runs", 10), ("First frame", 20), ("Menus", 30),
        ("In the world", 40), ("Player control", 50), ("Playable", 70), ("Complete", 100)
    ];

    public MacPortStatusService() : this(CreateClient(), BuiltInJson) { }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher-Mac/{LauncherUpdateService.CurrentVersionString}");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    /// <summary>The copy of data/mac-status.json embedded in the app.</summary>
    public static string BuiltInJson()
    {
        using var stream = typeof(MacPortStatusService).Assembly.GetManifestResourceStream("mac-status.json")!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>One Mac runner's progress, as data/mac-status.json gives it.</summary>
    public sealed record RunnerStatus(string Name, string Repo, double Score, string Reached, string Story, string Render, double Fps, string Stability)
    {
        /// <summary>The place on the Port Status leaderboard, 1 for the best score.</summary>
        public int Rank { get; init; }
        public string ScoreLabel => $"{Score:0}%";
        public string FpsLabel => Fps > 0 ? $"{Fps:0.#} FPS" : "-";
    }

    /// <summary>Every runner from the last <see cref="FetchAsync"/>, best score first.</summary>
    public IReadOnlyList<RunnerStatus> Runners { get; private set; } = [];

    /// <summary>The runners, the time of the data and MetalWatch's own changelog from its api/v1/latest.json, or
    /// null when the file has no projects. "Reached" is the milestone up to its first "(", the fps the highest
    /// number before "FPS" in it, "Render" the track (native, hybrid, fast_track) and "Stability" the
    /// verification.</summary>
    public static (List<RunnerStatus> Runners, string Date, List<PortChangeItem> Changes)? ParseMetalWatch(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (!root.TryGetProperty("projects", out var projects) || projects.ValueKind != JsonValueKind.Array) return null;
        var runners = new List<RunnerStatus>();
        foreach (var p in projects.EnumerateArray())
        {
            var milestone = Str(p, "milestone");
            var reached = milestone.Split('(')[0].Trim();
            var fps = 0.0;
            foreach (Match f in Regex.Matches(milestone, @"([0-9]+(?:\.[0-9]+)?)(?:\s*[\u2013-]\s*([0-9]+(?:\.[0-9]+)?))?\s*FPS", RegexOptions.IgnoreCase))
                fps = Math.Max(fps, double.Parse(f.Groups[f.Groups[2].Success ? 2 : 1].Value, CultureInfo.InvariantCulture));
            runners.Add(new RunnerStatus(Str(p, "name"), Str(p, "repo"), Num(p, "score"), reached == "" ? "-" : reached,
                Str(p, "upstream") is { Length: > 0 } up ? up : "-", Str(p, "track"), fps, Str(p, "verification")));
        }
        if (runners.Count == 0) return null;
        var changes = new List<PortChangeItem>();
        if (root.TryGetProperty("recent_changelog", out var log) && log.ValueKind == JsonValueKind.Array)
            foreach (var c in log.EnumerateArray())
                if (Str(c, "title") is { Length: > 0 } title)
                    changes.Add(new PortChangeItem(Day(Str(c, "timestamp")), (Str(c, "tag") is { Length: > 0 } t ? t : "update").ToUpperInvariant(), title));
        var updated = DateTime.TryParse(Str(root, "last_updated_utc"), CultureInfo.InvariantCulture,
            DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var at)
            ? at.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + " UTC" : "";
        return (runners, updated, changes);
    }

    private static string Day(string timestamp) => timestamp.Length >= 10 ? timestamp[..10] : timestamp;

    private async Task<(List<RunnerStatus> Runners, string Date, List<PortChangeItem> Changes)?> FetchMetalWatchAsync(CancellationToken ct)
    {
        try { return ParseMetalWatch(await http.GetStringAsync(MetalWatchUrl, ct)); }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested) { return null; }
    }

    public async Task<PortStatusReport> FetchAsync(CancellationToken ct = default)
    {
        var metalWatch = await FetchMetalWatchAsync(ct);
        string json;
        var builtIn = false;
        try
        {
            json = await http.GetStringAsync(StatusUrl, ct);
            using var _ = JsonDocument.Parse(json);   // a broken download falls back too
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            json = builtInJson();
            builtIn = true;
        }

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var updated = Str(root, "updated");

        var runners = new List<RunnerStatus>();
        if (metalWatch != null)
            runners.AddRange(metalWatch.Value.Runners);
        else if (root.TryGetProperty("runners", out var list) && list.ValueKind == JsonValueKind.Array)
            foreach (var r in list.EnumerateArray())
                runners.Add(new RunnerStatus(Str(r, "name"), Str(r, "repo"), Num(r, "score"), Str(r, "reached"),
                    Str(r, "story"), Str(r, "render"), Num(r, "fps"), Str(r, "stability")));
        runners.Sort((a, b) => b.Score.CompareTo(a.Score));
        Runners = runners;
        var leader = runners.FirstOrDefault() ?? new RunnerStatus("-", "-", 0, "-", "-", "-", 0, "-");
        var top3 = runners.Count > 0 ? Math.Round(runners.Take(3).Average(r => r.Score), 1) : 0;

        // Milestones the leader has reached (Playable means 10 fps or more).
        var milestones = Stages
            .Select(st => new PortMilestone(st.Label.ToLowerInvariant().Replace(' ', '-'), st.Label, st.Base, leader.Score >= st.Base))
            .ToList();

        var changes = new List<PortChangeItem>();
        if (root.TryGetProperty("changes", out var ch) && ch.ValueKind == JsonValueKind.Array)
            foreach (var c in ch.EnumerateArray())
                if (Str(c, "text") is { Length: > 0 } text)
                    changes.Add(new PortChangeItem(Str(c, "date"), (Str(c, "kind") is { Length: > 0 } k ? k : "update").ToUpperInvariant(), text));

        if (metalWatch != null) changes.AddRange(metalWatch.Value.Changes);
        // The best runners' latest commits; anything GitHub does not answer is simply left out.
        var commits = await Task.WhenAll(runners.Where(r => r.Repo.Contains('/')).Take(CommitsFor).Select(r => LatestCommitAsync(r, ct)));
        changes.AddRange(commits.OfType<PortChangeItem>());
        changes = changes.OrderByDescending(c => c.Date, StringComparer.Ordinal).ToList();   // stable: file order kept per day

        return new PortStatusReport(
            UpdatedAt: metalWatch != null ? $"{metalWatch.Value.Date} (MetalWatch)".TrimStart()
                : builtIn ? $"{updated} (built-in data)" : updated,
            LeaderName: leader.Name,
            LeaderRepo: leader.Repo,
            LeaderScore: leader.Score,
            Top3Average: top3,
            ReachedLabel: leader.Reached,
            StoryLabel: leader.Story,
            RenderLabel: leader.Render,
            Fps: leader.Fps,
            StabilityLabel: leader.Stability,
            Milestones: milestones,
            Changes: changes);
    }

    private async Task<PortChangeItem?> LatestCommitAsync(RunnerStatus r, CancellationToken ct)
    {
        try
        {
            var json = await http.GetStringAsync($"https://api.github.com/repos/{r.Repo}/commits?per_page=1", ct);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0) return null;
            var commit = doc.RootElement[0].GetProperty("commit");
            var message = commit.GetProperty("message").GetString() ?? "";
            var date = commit.GetProperty("committer").GetProperty("date").GetDateTime();
            var firstLine = message.Split('\n')[0].Trim();
            return firstLine == "" ? null
                : new PortChangeItem(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), "COMMIT", $"{r.Name}: {firstLine}");
        }
        catch (Exception)
        {
            return null;   // offline, rate limited, renamed repository ...
        }
    }

    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static double Num(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : 0;
}
