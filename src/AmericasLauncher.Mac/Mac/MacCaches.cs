// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// Every cache the runners build up, for "Clear All Caches": the VIctory pipeline cache, BareMetalVI's shader
/// cache, Metal's own cache of the native BareMetalVI app and D3DMetal's shader caches of the runners' exes.
/// Runners, BareMetalVI's lifted title and saves are not caches and are kept; D3DMetal's caches of other
/// programs (Steam, other games) share its folder and are kept too.
/// </summary>
public static class MacCaches
{
    public sealed record Entry(string Name, string Path);

    /// <summary>The cache folders that exist now.</summary>
    public static List<Entry> Existing()
    {
        var list = new List<Entry>
        {
            new("VIctory pipeline cache", RunnerService.PipelineCacheDir),
            new("BareMetalVI shader cache", BareMetalCacheDir()),
        };
        var userCache = System.IO.Path.GetDirectoryName(MacShaderCache.Root);
        if (userCache != null)
            list.Add(new("BareMetalVI Metal cache", System.IO.Path.Combine(userCache, "dev.baremetal.native")));
        if (Directory.Exists(MacShaderCache.Root))
            foreach (var dir in Directory.EnumerateDirectories(MacShaderCache.Root).Order(StringComparer.Ordinal))
                if (IsRunnerExe(System.IO.Path.GetFileName(dir)))
                    list.Add(new("D3DMetal cache of " + System.IO.Path.GetFileName(dir), dir));
        list.AddRange(WinePrefixCaches());
        var caches = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) is { Length: > 0 } home
            ? System.IO.Path.Combine(home, "Library", "Caches") : null;
        if (caches != null)
            foreach (var runner in new[] { "winmac-macos", "macbox-gdk" })
                list.Add(new($"Metal cache of {runner}", System.IO.Path.Combine(caches, runner, "metal-cache")));
        return list.Where(e => Directory.Exists(e.Path)).DistinctBy(e => e.Path).ToList();
    }

    /// <summary>The shader caches WinMac and MacBox keep inside their Wine prefix (they run as Windows programs,
    /// so their cache is %LOCALAPPDATA%\winmac\cache there): sources/&lt;runner&gt;/target/wineprefix*/drive_c/users/
    /// &lt;user&gt;/AppData/Local/&lt;tool&gt;/cache/{shaders,metal,pipelines,shader-containers}. "images" there is the
    /// prepared title, not a shader cache, and is kept like BareMetalVI's lifted title.</summary>
    private static IEnumerable<Entry> WinePrefixCaches()
    {
        var sources = System.IO.Path.Combine(RunnerService.EffectiveRunnersRoot, "sources");
        return SafeDirs(sources).SelectMany(OfRunner);
    }

    /// <summary>The shader caches in one runner's Wine prefix (its source folder), for its own "Clear cache".</summary>
    public static IEnumerable<Entry> OfRunner(string runnerDir)
    {
        var target = System.IO.Path.Combine(runnerDir, "target");
        foreach (var prefix in SafeDirs(target, "wineprefix*"))
        foreach (var user in SafeDirs(System.IO.Path.Combine(prefix, "drive_c", "users")))
        foreach (var tool in SafeDirs(System.IO.Path.Combine(user, "AppData", "Local")))
        foreach (var sub in new[] { "shaders", "metal", "pipelines", "shader-containers" })
        {
            var dir = System.IO.Path.Combine(tool, "cache", sub);
            if (Directory.Exists(dir))
                yield return new($"{System.IO.Path.GetFileName(runnerDir)} {sub} cache", dir);
        }
    }

    /// <summary>Deletes the given caches; returns the bytes freed. A folder that cannot be deleted is skipped and
    /// named in <paramref name="failed"/>.</summary>
    public static long Clear(IEnumerable<Entry> entries, List<string> failed)
    {
        long freed = 0;
        foreach (var e in entries)
        {
            var bytes = RunnerService.GetDirectorySize(e.Path);
            try
            {
                RunnerService.DeleteDirectorySafe(e.Path);
                freed += bytes;
            }
            catch (Exception ex)
            {
                failed.Add($"{e.Path}: {ex.Message}");
            }
        }
        return freed;
    }

    private static IEnumerable<string> SafeDirs(string dir, string pattern = "*")
    {
        try { return Directory.Exists(dir) ? Directory.GetDirectories(dir, pattern).Order(StringComparer.Ordinal).ToArray() : []; }
        catch (Exception) { return []; }
    }

    /// <summary>Deletes every existing cache; returns the bytes freed. A folder that cannot be deleted is
    /// skipped and named in <paramref name="failed"/>.</summary>
    public static long ClearAll(List<string> failed) => Clear(Existing(), failed);

    /// <summary>The exes the runners build (victory.exe, xcl.exe, MacBox's gdk-run.exe, VIctory's test builds
    /// victory_gpu-*.exe).</summary>
    private static bool IsRunnerExe(string name) =>
        name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
        (name.StartsWith("victory", StringComparison.OrdinalIgnoreCase) || name.StartsWith("xcl", StringComparison.OrdinalIgnoreCase) ||
         name.StartsWith("gdk-run", StringComparison.OrdinalIgnoreCase));

    /// <summary>BareMetalVI's cache folder, as baremetal-core's config.rs finds it: BAREMETAL_CACHE_DIR, else
    /// baremetal/cache under LOCALAPPDATA, XDG_CACHE_HOME or ~/.cache. Its sibling "data" holds saves.</summary>
    public static string BareMetalCacheDir()
    {
        var set = Environment.GetEnvironmentVariable("BAREMETAL_CACHE_DIR");
        if (!string.IsNullOrEmpty(set)) return set;
        var baseDir = Environment.GetEnvironmentVariable("LOCALAPPDATA") is { Length: > 0 } local ? local
            : Environment.GetEnvironmentVariable("XDG_CACHE_HOME") is { Length: > 0 } xdg ? xdg
            : System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache");
        return System.IO.Path.Combine(baseDir, "baremetal", "cache");
    }
}
