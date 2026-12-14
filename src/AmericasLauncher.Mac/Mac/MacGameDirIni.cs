// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// Gives a runner that reads the game's folder from an ini file (larp-macos: config/macos.ini, game_dir) the folder the
/// launcher has chosen. Only the game_dir line is replaced or added; every other line stays as it is.
/// </summary>
public static class MacGameDirIni
{
    public static void Write(RunnerProfile p, string iniRelative, string? gameFolder, Action<string> log)
    {
        if (iniRelative == "" || string.IsNullOrWhiteSpace(gameFolder)) return;
        var path = Path.Combine(RunnerService.SourceDir(p), iniRelative);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, WithGameDir(File.Exists(path) ? File.ReadAllText(path) : "", gameFolder));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log($"[!] Could not write the game folder to {iniRelative}: {ex.Message}");
        }
    }

    /// <summary>The ini text with its (uncommented) game_dir line set to <paramref name="gameFolder"/>.</summary>
    public static string WithGameDir(string text, string gameFolder) => WithValue(text, "game_dir", gameFolder);

    /// <summary>The ini text with its (uncommented) <paramref name="key"/> line set to <paramref name="value"/> (taken
    /// as it is to the end of the line, as a path is); the line is added when there is none. Other lines stay.</summary>
    public static string WithValue(string text, string key, string value)
    {
        var lines = text.Replace("\r\n", "\n").Split('\n').ToList();
        if (lines.Count > 0 && lines[^1] == "") lines.RemoveAt(lines.Count - 1);
        var line = key + " = " + value;
        var at = lines.FindIndex(l => IsKey(l, key));
        if (at >= 0) lines[at] = line; else lines.Add(line);
        return string.Join('\n', lines) + "\n";
    }

    /// <summary>The (uncommented) <paramref name="key"/> line's value in the ini text, or "" when there is none.</summary>
    public static string ValueOf(string text, string key)
    {
        foreach (var l in text.Replace("\r\n", "\n").Split('\n'))
            if (IsKey(l, key)) return l[(l.IndexOf('=') + 1)..].Trim();
        return "";
    }

    private static bool IsKey(string line, string key)
    {
        var t = line.TrimStart();
        return !t.StartsWith(';') && !t.StartsWith('#') && t.Contains('=') && t.Split('=')[0].Trim() == key;
    }

    /// <summary>The runner's ini file, or null when it has none.</summary>
    public static string? PathOf(RunnerProfile p, string iniRelative) =>
        iniRelative == "" ? null : Path.Combine(RunnerService.SourceDir(p), iniRelative);

    /// <summary>The console the runner starts the game as ("series-s" when the file says nothing).</summary>
    public static string ConsoleOf(RunnerProfile p, string iniRelative)
    {
        var path = PathOf(p, iniRelative);
        var v = path != null && File.Exists(path) ? ValueOf(File.ReadAllText(path), "console") : "";
        return v == "series-x" ? "series-x" : "series-s";
    }

    /// <summary>Sets the console ("series-s" or "series-x") in the runner's ini file.</summary>
    public static void SetConsole(RunnerProfile p, string iniRelative, string console)
    {
        var path = PathOf(p, iniRelative) ?? throw new IOException("This runner has no settings file.");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, WithValue(File.Exists(path) ? File.ReadAllText(path) : "", "console", console));
    }
}
