// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

/// <summary>
/// A runner's output sizes (the "display" block of runners.mac.json): the variable that sets the game's output size,
/// the sizes its engine draws (only those: a size it does not know gives a wrong or no picture), and, for a runner
/// whose window fits a 16:9 picture by default, the switch and value that show a picture of another shape whole
/// (WinMac's WINMAC_METAL_ASPECT_16_9=0). The Aspect ratio and Resolution buttons offer these sizes, grouped by shape.
/// </summary>
public sealed record MacRunnerDisplay(string Env, IReadOnlyList<string> Sizes, string FillEnv = "", string FillValue = "");

/// <summary>The Aspect ratio and Resolution buttons: shapes and sizes of a runner's <see cref="MacRunnerDisplay"/>,
/// saved as the runner's own launch variable (the same one the Resolution row of Game settings sets).</summary>
public static class MacDisplay
{
    /// <summary>No size chosen: the runner's own (usually 1920x1080).</summary>
    public const string Default = "default";

    /// <summary>The height a new shape starts at when no size is chosen yet (the runners' default output).</summary>
    private const int DefaultHeight = 1080;

    /// <summary>A "&lt;width&gt;x&lt;height&gt;" size, or null.</summary>
    public static (int Width, int Height)? Parse(string? text)
    {
        var parts = (text ?? "").Trim().Split('x', 'X');
        return parts.Length == 2 && int.TryParse(parts[0], out var w) && int.TryParse(parts[1], out var h) && w > 0 && h > 0
            ? (w, h) : null;
    }

    /// <summary>True for a 16:9 size (or one that is not a size: nothing to fix then).</summary>
    public static bool Is16By9(string? size) =>
        Parse(size) is not { } s || (long)s.Width * 9 == (long)s.Height * 16;

    /// <summary>The shape of a size as players name it: 16:9, 16:10, 21:9 (2560x1080 and 3440x1440 are both sold as
    /// 21:9), 32:9, else the reduced ratio.</summary>
    public static string AspectOf(string size)
    {
        if (Parse(size) is not { } s) return Default;
        var r = (double)s.Width / s.Height;
        if (Math.Abs(r - 16.0 / 9) < 0.01) return "16:9";
        if (Math.Abs(r - 16.0 / 10) < 0.01) return "16:10";
        if (r >= 2.3 && r <= 2.45) return "21:9";
        if (Math.Abs(r - 32.0 / 9) < 0.02) return "32:9";
        var g = Gcd(s.Width, s.Height);
        return $"{s.Width / g}:{s.Height / g}";

        static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);
    }

    /// <summary>The shapes the runner draws, in the order its sizes are listed.</summary>
    public static IReadOnlyList<string> Aspects(MacRunnerDisplay d) => d.Sizes.Select(AspectOf).Distinct().ToList();

    /// <summary>The runner's sizes of one shape, smallest first as listed.</summary>
    public static IReadOnlyList<string> SizesOf(MacRunnerDisplay d, string aspect) =>
        d.Sizes.Where(s => AspectOf(s) == aspect).ToList();

    /// <summary>The shape shown for the chosen size: <see cref="Default"/> when none is chosen.</summary>
    public static string CurrentAspect(string? size) => string.IsNullOrWhiteSpace(size) ? Default : AspectOf(size);

    /// <summary>
    /// The size after a click on Aspect ratio: the next shape (after the last one, back to default, which is null),
    /// at the height closest to the chosen size's (1080 when none is chosen), so the picture keeps its sharpness:
    /// 1920x1080 goes to 2560x1080 and then to 3840x1080.
    /// </summary>
    public static string? NextAspect(MacRunnerDisplay d, string? size)
    {
        var cycle = new List<string> { Default };
        cycle.AddRange(Aspects(d));
        var next = cycle[(cycle.IndexOf(CurrentAspect(size)) + 1) % cycle.Count];
        if (next == Default) return null;
        var height = Parse(size)?.Height ?? DefaultHeight;
        return SizesOf(d, next).OrderBy(s => Math.Abs(Parse(s)!.Value.Height - height)).ThenBy(s => Parse(s)!.Value.Height).First();
    }

    /// <summary>The size after a click on Resolution: the next size of the chosen shape (16:9 or the runner's first
    /// shape when none is chosen, starting from default), round again after the largest.</summary>
    public static string? NextSize(MacRunnerDisplay d, string? size)
    {
        var aspect = CurrentAspect(size);
        if (aspect == Default || !Aspects(d).Contains(aspect))
        {
            var first = Aspects(d).Contains("16:9") ? "16:9" : Aspects(d).FirstOrDefault();
            var cycle = new List<string?> { null };
            if (first != null) cycle.AddRange(SizesOf(d, first));
            var at = cycle.FindIndex(s => string.Equals(s, string.IsNullOrWhiteSpace(size) ? null : size, StringComparison.OrdinalIgnoreCase));
            return cycle[(at + 1) % cycle.Count];
        }
        var sizes = SizesOf(d, aspect);
        var i = sizes.ToList().FindIndex(s => string.Equals(s, size, StringComparison.OrdinalIgnoreCase));
        return sizes[(i + 1) % sizes.Count];
    }

    /// <summary>
    /// At launch: when the output size is not 16:9 and the runner fits a 16:9 picture by default, the fill switch
    /// is set (unless the player set it), so the picture the game draws in that shape is shown whole instead of
    /// squeezed into a 16:9 box. The game draws the picture in that shape, so on a screen of that shape nothing is
    /// stretched.
    /// </summary>
    public static void FillShape(MacRunnerDisplay? d, IDictionary<string, string?> env, Action<string> log)
    {
        if (d is null || d.FillEnv == "" || env.ContainsKey(d.FillEnv)
            || !env.TryGetValue(d.Env, out var size) || size is null || Parse(size) is null || Is16By9(size))
            return;
        env[d.FillEnv] = d.FillValue;
        log($"Aspect ratio: {AspectOf(size)} ({d.Env}={size}, {d.FillEnv}={d.FillValue}: the picture is drawn in that shape)");
    }
}
