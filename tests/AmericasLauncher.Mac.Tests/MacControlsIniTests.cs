// SPDX-License-Identifier: GPL-3.0-only
using AmericasLauncher.Mac;

namespace AmericasLauncher.Tests;

public class MacControlsIniTests
{
    private static readonly List<(string Key, string Value)> Defaults =
        [("move_up", "W"), ("jump", "SPACE"), ("cover", "Q, MOUSE3"), ("pad_a", "A"), ("pad_b", "B")];

    [Fact]
    public void Reads_The_File_Over_The_Defaults_And_Saves_Only_What_Changed()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        var file = Path.Combine(dir, "controls.ini");
        var original = "; my comment\nmove_up = UP ; arrow\npad_a = A\n";
        File.WriteAllText(file, original);
        var map = MacControlsIni.From(file, Defaults, original);
        Assert.Equal("UP", map.Values["move_up"]);
        Assert.Equal("SPACE", map.Values["jump"]);
        Assert.Equal(["A", "B"], map.Buttons);

        map.Values["move_up"] = "w, up";
        map.Values["pad_a"] = "B";
        map.Values["jump"] = "MOUSE9";
        Assert.False(map.Valid("jump"));
        Assert.Throws<InvalidOperationException>(map.Save);
        map.Values["jump"] = "none";
        Assert.True(map.Valid("jump"));
        map.Save();

        var text = File.ReadAllText(file);
        Assert.Contains("; my comment", text);
        Assert.Contains("move_up = W, UP ; arrow", text);
        Assert.Contains("pad_a = B", text);
        Assert.Contains("jump = NONE", text);
        Assert.Empty(map.Changed);
    }

    [Fact]
    public void A_File_Changed_Since_It_Was_Read_Is_Not_Overwritten()
    {
        var file = Path.Combine(Directory.CreateTempSubdirectory().FullName, "controls.ini");
        var map = MacControlsIni.From(file, Defaults, "");
        File.WriteAllText(file, "move_up = UP\n");
        map.Values["move_up"] = "I";
        Assert.Throws<IOException>(map.Save);
        Assert.Equal("move_up = UP\n", File.ReadAllText(file));
    }

    [Fact]
    public void Labels_Are_WinMac_Apps()
    {
        Assert.Equal("Jump (A)", MacControlsIni.Label("sprint"));
        Assert.Equal("A / ✕", MacControlsIni.Label("pad_a"));
        Assert.Equal("Look behind", MacControlsIni.Label("look_behind"));
    }
}
