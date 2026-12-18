// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Mac;

/// <summary>
/// A runner's output sizes (the "display" block of runners.mac.json): the variable that sets the game's output size,
/// the sizes its engine draws (only those: a size it does not know gives a wrong or no picture), and, for a runner
/// whose window fits a 16:9 picture by default, the switch and value that show a picture of another shape whole
/// (WinMac's WINMAC_METAL_ASPECT_16_9=0). <see cref="AnySize"/>: the engine draws any size in its range, not only
/// the listed ones, which is what Fit my screen needs. The Aspect ratio and Resolution buttons offer these sizes,
/// grouped by shape.
/// </summary>
public sealed record MacRunnerDisplay(
    string Env, IReadOnlyList<string> Sizes, string FillEnv = "", string FillValue = "", bool AnySize = false);

/// <summary>The Aspect ratio and Resolution buttons: shapes and sizes of a runner's <see cref="MacRunnerDisplay"/>,
/// saved as the runner's own launch variable (the same one the Resolution row of Game settings sets).</summary>
public static class MacDisplay
{
    /// <summary>No size chosen: the runner's own (usually 1920x1080).</summary>
    public const string Default = "default";

    /// <summary>
    /// Fit my screen: the launcher works the size out at each start from the display the launcher is on, in that
    /// display's shape, so the picture fills it (and follows when the Mac is used with another display). Saved as
    /// "fit" (at <see cref="DefaultHeight"/> or the screen's height when smaller) or "fit:&lt;height&gt;".
    /// </summary>
    public const string Fit = "fit";

    /// <summary>The height a new shape starts at when no size is chosen yet (the runners' default output).</summary>
    private const int DefaultHeight = 1080;

    /// <summary>The heights Fit my screen offers, up to the screen's own.</summary>
    private static readonly int[] FitHeights = [720, 1080, 1440, 2160];

    /// <summary>The sizes an any-size engine takes (WinMac's ultrawide patches: 640-7680 by 360-4320).</summary>
    private const int MinWidth = 640, MaxWidth = 7680, MinHeight = 360, MaxHeight = 4320;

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

    /// <summary>True for a Fit my screen choice ("fit" or "fit:1440").</summary>
    public static bool IsFit(string? value) =>
        value is { } v && (v.Trim().Equals(Fit, StringComparison.OrdinalIgnoreCase)
                           || v.Trim().StartsWith(Fit + ":", StringComparison.OrdinalIgnoreCase));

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

    /// <summary>The choice the Aspect ratio button shows: <see cref="Default"/>, <see cref="Fit"/> or a shape.</summary>
    public static string CurrentAspect(string? size) =>
        string.IsNullOrWhiteSpace(size) ? Default : IsFit(size) ? Fit : AspectOf(size);

    // ---- Fit my screen --------------------------------------------------------------------------------------

    /// <summary>The heights Fit my screen offers on a screen <paramref name="screenHeight"/> pixels tall (the screen's
    /// own when it is shorter than all of them; every height without a screen).</summary>
    public static IReadOnlyList<int> FitHeightsFor(int? screenHeight)
    {
        if (screenHeight is not { } h) return FitHeights;
        var fit = FitHeights.Where(x => x <= h).ToList();
        return fit.Count > 0 ? fit : [Math.Clamp(h, MinHeight, MaxHeight)];
    }

    /// <summary>The height of a Fit my screen choice: "fit:1440" is 1440; "fit" is 1080, or the screen's tallest
    /// offered height when the screen is shorter.</summary>
    public static int FitHeight(string? value, int? screenHeight)
    {
        var heights = FitHeightsFor(screenHeight);
        if (value is { } v && v.Split(':') is [_, var n] && int.TryParse(n, out var asked) && heights.Contains(asked))
            return asked;
        return heights.Contains(DefaultHeight) ? DefaultHeight : heights[^1];
    }

    /// <summary>The size Fit my screen gives at <paramref name="height"/> on a screen of
    /// <paramref name="screen"/> pixels: the screen's shape, the width a multiple of 8, in the engine's range.
    /// Without a screen, 16:9.</summary>
    public static string FitSize((int Width, int Height)? screen, int height)
    {
        var ratio = screen is { } s ? (double)s.Width / s.Height : 16.0 / 9;
        var h = Math.Clamp(height, MinHeight, MaxHeight);
        var w = Math.Clamp((int)Math.Round(h * ratio / 8) * 8, MinWidth, MaxWidth);
        return $"{w}x{h}";
    }

    /// <summary>The size a saved choice stands for on this screen: a Fit my screen choice worked out, a size as it is.</summary>
    public static string? Resolve(string? value, (int Width, int Height)? screen) =>
        IsFit(value) ? FitSize(screen, FitHeight(value, screen?.Height)) : value;

    // ---- The buttons ------------------------------------------------------------------------------------------

    /// <summary>The Aspect ratio button's text: with Fit my screen on, the screen's shape ("32:9 (screen)").</summary>
    public static string AspectLabel(string? value, (int Width, int Height)? screen) =>
        IsFit(value) ? $"{AspectOf(Resolve(value, screen)!)} (screen)" : CurrentAspect(value);

    /// <summary>The Resolution button's text: "auto (3840x1080)" for Fit my screen.</summary>
    public static string SizeLabel(string? value, (int Width, int Height)? screen) =>
        string.IsNullOrWhiteSpace(value) ? Default : IsFit(value) ? $"auto ({Resolve(value, screen)})" : value;

    /// <summary>
    /// The value after a click on Aspect ratio: default, then each shape the runner draws, at the height closest to
    /// the chosen size's (1080 when none is chosen), so the picture keeps its sharpness: 1920x1080 goes to 2560x1080
    /// and then to 3840x1080. Null is default. (Fit my screen has a button of its own.)
    /// </summary>
    public static string? NextAspect(MacRunnerDisplay d, string? value, (int Width, int Height)? screen = null)
    {
        var cycle = new List<string> { Default };
        cycle.AddRange(Aspects(d));
        var next = cycle[(cycle.IndexOf(CurrentAspect(value)) + 1) % cycle.Count];
        if (next == Default) return null;
        var height = Parse(Resolve(value, screen))?.Height ?? DefaultHeight;
        return SizesOf(d, next).OrderBy(s => Math.Abs(Parse(s)!.Value.Height - height)).ThenBy(s => Parse(s)!.Value.Height).First();
    }

    /// <summary>The value after a click on Resolution: the next size of the chosen shape (16:9 or the runner's first
    /// shape when none is chosen, starting from default), round again after the largest; with Fit my screen, the
    /// next height it offers on this screen.</summary>
    public static string? NextSize(MacRunnerDisplay d, string? value, (int Width, int Height)? screen = null)
    {
        if (IsFit(value))
        {
            var heights = FitHeightsFor(screen?.Height);
            var next = heights[(heights.ToList().IndexOf(FitHeight(value, screen?.Height)) + 1) % heights.Count];
            return next == FitHeight(Fit, screen?.Height) ? Fit : $"{Fit}:{next}";
        }
        var aspect = CurrentAspect(value);
        if (aspect == Default || !Aspects(d).Contains(aspect))
        {
            var first = Aspects(d).Contains("16:9") ? "16:9" : Aspects(d).FirstOrDefault();
            var cycle = new List<string?> { null };
            if (first != null) cycle.AddRange(SizesOf(d, first));
            var at = cycle.FindIndex(s => string.Equals(s, string.IsNullOrWhiteSpace(value) ? null : value, StringComparison.OrdinalIgnoreCase));
            return cycle[(at + 1) % cycle.Count];
        }
        var sizes = SizesOf(d, aspect);
        var i = sizes.ToList().FindIndex(s => string.Equals(s, value, StringComparison.OrdinalIgnoreCase));
        return sizes[(i + 1) % sizes.Count];
    }

    // ---- At launch ------------------------------------------------------------------------------------------

    /// <summary>
    /// At launch, before anything reads the size: a Fit my screen choice becomes the size for this screen (the
    /// engine never sees "fit"). Without a screen it fits 16:9, the shape every runner draws.
    /// </summary>
    public static void ResolveFit(MacRunnerDisplay? d, IDictionary<string, string?> env, (int Width, int Height)? screen, Action<string> log)
    {
        if (d is null || !env.TryGetValue(d.Env, out var value) || !IsFit(value)) return;
        var size = Resolve(value, screen)!;
        env[d.Env] = size;
        log(screen is { } s
            ? $"Fit my screen: {size} for this {s.Width}x{s.Height} display ({AspectOf(size)})"
            : $"Fit my screen: {size} (the display's size was not available)");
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
