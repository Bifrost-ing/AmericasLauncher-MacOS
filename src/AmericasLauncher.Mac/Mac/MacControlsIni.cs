// SPDX-License-Identifier: GPL-3.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// WinMac's button mappings (controls.ini beside the title's data in its Wine prefix), as WinMac.app's own editor
/// (tools/macos/launcher/Bindings.swift) reads and writes them: the actions and their defaults come from the runner's
/// crates/winmac-hle/src/modules/controls-defaults.txt; a save changes only the edited lines and keeps every comment.
/// Keyboard actions take keys separated by commas (or NONE); pad_* actions take one logical pad button.
/// </summary>
public sealed class MacControlsIni
{
    public string File { get; }
    public IReadOnlyList<string> Actions { get; }
    public IReadOnlyDictionary<string, string> Defaults { get; }
    public Dictionary<string, string> Values { get; }
    private readonly Dictionary<string, string> _saved;
    private readonly string _original;

    private MacControlsIni(string file, List<(string Key, string Value)> defaults, string original)
    {
        File = file;
        Actions = defaults.Select(d => d.Key).ToList();
        Defaults = defaults.ToDictionary(d => d.Key, d => d.Value);
        _original = original;
        var current = new Dictionary<string, string>(Defaults);
        foreach (var line in original.Split('\n'))
            if (Entry(line) is { } e && current.ContainsKey(e.Key) && e.Value != "") current[e.Key] = e.Value;
        _saved = new Dictionary<string, string>(current);
        Values = current;
    }

    /// <summary>The runner's mappings, or null when it has none (not WinMac, or not downloaded yet).</summary>
    public static MacControlsIni? Load(RunnerProfile p, MacRunnerExtras extras)
    {
        if (!p.Id.Equals("winmac", StringComparison.OrdinalIgnoreCase)) return null;
        var source = Path.Combine(RunnerService.SourceDir(p), "crates", "winmac-hle", "src", "modules", "controls-defaults.txt");
        if (MacGameSettings.FilePath(p, extras) is not { } settings || !System.IO.File.Exists(source)) return null;
        // settings.ini is in data/<title id>/; controls.ini is in data/.
        var file = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(settings)!)!, "controls.ini");
        var defaults = System.IO.File.ReadAllLines(source).Select(Entry).OfType<(string Key, string Value)>().ToList();
        return From(file, defaults, System.IO.File.Exists(file) ? System.IO.File.ReadAllText(file) : "");
    }

    /// <summary>For tests: the mappings of <paramref name="file"/> over <paramref name="defaults"/>.</summary>
    public static MacControlsIni From(string file, List<(string Key, string Value)> defaults, string original) =>
        new(file, defaults, original);

    /// <summary>"key = VALUE ; comment" as (key, VALUE); null for a comment, a section or a blank line.</summary>
    public static (string Key, string Value)? Entry(string line)
    {
        var text = line.Split(';')[0];
        var eq = text.IndexOf('=');
        if (eq < 0) return null;
        var key = text[..eq].Trim().ToLowerInvariant();
        return key.Length == 0 || key.StartsWith('[') ? null : (key, text[(eq + 1)..].Trim().ToUpperInvariant());
    }

    private static readonly HashSet<string> Keys = BuildKeys();

    private static HashSet<string> BuildKeys()
    {
        var names = ("BACKSPACE TAB ENTER SHIFT CTRL ALT CAPSLOCK ESC SPACE PAGEUP PAGEDOWN END HOME LEFT UP RIGHT DOWN " +
                     "INSERT DELETE LSHIFT RSHIFT LCTRL RCTRL LALT RALT NUMMULTIPLY NUMADD NUMSUBTRACT NUMDECIMAL NUMDIVIDE")
            .Split(' ').ToList();
        names.AddRange(Enumerable.Range(0, 10).Select(n => $"NUM{n}"));
        names.AddRange(Enumerable.Range(1, 5).Select(n => $"MOUSE{n}"));
        names.AddRange(Enumerable.Range(1, 12).Select(n => $"F{n}"));
        names.AddRange("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".Select(c => c.ToString()));
        return names.ToHashSet();
    }

    /// <summary>The logical pad buttons a pad_* action can send.</summary>
    public IReadOnlyList<string> Buttons =>
        Actions.Where(IsPad).Select(a => Defaults[a]).Distinct().ToList();

    public static bool IsPad(string action) => action.StartsWith("pad_", StringComparison.Ordinal);

    public IReadOnlyList<string> Changed => Actions.Where(a => Values[a] != _saved[a]).ToList();

    public bool Valid(string action)
    {
        var value = (Values.TryGetValue(action, out var v) ? v : "").Trim().ToUpperInvariant();
        if (value == "NONE") return true;
        if (IsPad(action)) return Buttons.Contains(value);
        return value.Split(',').All(k => Keys.Contains(k.Trim()));
    }

    /// <summary>Writes the changed lines; refuses when a value is not valid or the file changed since it was read.</summary>
    public void Save()
    {
        if (!Changed.All(Valid)) throw new InvalidOperationException("A binding is not valid.");
        var now = System.IO.File.Exists(File) ? System.IO.File.ReadAllText(File) : "";
        if (now != _original) throw new IOException("The file changed. Open the editor again to reload it.");
        var newline = _original.Contains("\r\n") ? "\r\n" : "\n";
        var lines = _original.Length == 0 ? new List<string>() : _original.Split(newline).ToList();
        foreach (var key in Changed)
        {
            var line = key + " = " + Values[key].Trim().ToUpperInvariant();
            var at = lines.FindLastIndex(l => Entry(l)?.Key == key);
            if (at >= 0)
            {
                var semi = lines[at].IndexOf(';');
                lines[at] = line + (semi >= 0 ? " " + lines[at][semi..] : "");
            }
            else lines.Insert(lines.Count > 0 && lines[^1] == "" ? lines.Count - 1 : lines.Count, line);
        }
        Directory.CreateDirectory(Path.GetDirectoryName(File)!);
        System.IO.File.WriteAllText(File, string.Join(newline, lines) + (_original.Length == 0 ? newline : ""));
        foreach (var key in Changed) _saved[key] = Values[key];
    }

    // ---- Names, as WinMac.app shows them ----

    private static readonly Dictionary<string, string> Labels = new()
    {
        ["sprint"] = "Jump (A)", ["jump"] = "Melee / climb (X)", ["crouch"] = "Sprint (L3)",
        ["reload"] = "Crouch / reload (B)", ["enter_vehicle"] = "Enter / exit vehicle (Y)",
        ["focus"] = "Both stick buttons", ["spin"] = "Hotwire", ["shoot_key"] = "Shoot", ["aim_key"] = "Aim",
        ["right_stick_mouse"] = "Mouse as right stick", ["interact"] = "Interact (D-pad right)",
        ["drive_gas"] = "Extra gas key", ["drive_brake"] = "Extra brake key",
        ["drive_left"] = "Extra steer left key", ["drive_right"] = "Extra steer right key",
        ["menu"] = "Pause / back", ["cancel"] = "Back / cancel (B)", ["view"] = "View / map",
    };

    public static readonly IReadOnlyDictionary<string, string> Symbols = new Dictionary<string, string>
    {
        ["A"] = "A / ✕", ["B"] = "B / ◯", ["X"] = "X / □", ["Y"] = "Y / △", ["LB"] = "LB / L1", ["RB"] = "RB / R1",
        ["MENU"] = "Menu / Options", ["VIEW"] = "View / Create", ["UP"] = "D-pad up", ["DOWN"] = "D-pad down",
        ["LEFT"] = "D-pad left", ["RIGHT"] = "D-pad right",
    };

    public static string Label(string action)
    {
        if (IsPad(action))
        {
            var button = action[4..].ToUpperInvariant();
            return Symbols.TryGetValue(button, out var s) ? s : button;
        }
        if (Labels.TryGetValue(action, out var label)) return label;
        var words = action.Replace('_', ' ');
        return char.ToUpperInvariant(words[0]) + words[1..];
    }
}
