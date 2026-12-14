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
    public static string WithGameDir(string text, string gameFolder)
    {
        var lines = text.Replace("\r\n", "\n").Split('\n').ToList();
        if (lines.Count > 0 && lines[^1] == "") lines.RemoveAt(lines.Count - 1);
        var line = "game_dir = " + gameFolder;   // a path, taken as it is to the end of the line
        var at = lines.FindIndex(l =>
        {
            var t = l.TrimStart();
            return !t.StartsWith(';') && !t.StartsWith('#') && t.Split('=')[0].Trim() == "game_dir" && t.Contains('=');
        });
        if (at >= 0) lines[at] = line; else lines.Add(line);
        return string.Join('\n', lines) + "\n";
    }
}
