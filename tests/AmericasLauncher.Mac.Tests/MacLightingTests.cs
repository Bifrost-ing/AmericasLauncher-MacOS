// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Mac;
using AmericasLauncher.Models;

namespace AmericasLauncher.Tests;

public class MacLightingTests
{
    private const long GB = 1L << 30;

    [Theory]
    [InlineData("Apple M5 Pro", 5)]
    [InlineData("Apple M1", 1)]
    [InlineData("Apple M3 Max", 3)]
    [InlineData("Intel(R) Core(TM) i7", null)]
    [InlineData("", null)]
    public void Chip_Generation_Is_Read_From_The_Brand(string brand, int? generation) =>
        Assert.Equal(generation, MacLighting.ChipGeneration(brand));

    [Theory]
    [InlineData("Apple M5 Pro", 24, "1")]    // M3+ with more than 20 GB: hardware rays
    [InlineData("Apple M3", 36, "1")]
    [InlineData("Apple M5 Pro", 16, "0")]    // 16 and 18 GB: no rays
    [InlineData("Apple M4", 18, "0")]
    [InlineData("Apple M2 Pro", 32, "0")]    // no ray-tracing hardware before M3
    [InlineData("Apple M1 Pro", 16, "0")]
    public void Auto_Follows_The_Chip_And_Memory(string brand, int gb, string rays) =>
        Assert.Equal(rays, MacLighting.AutoFor(gb * GB, brand));

    [Fact]
    public void Auto_Never_Picks_Compute_Or_Hybrid()
    {
        foreach (var brand in new[] { "Apple M1", "Apple M3", "Apple M5 Max" })
            foreach (var gb in new long[] { 8, 16, 24, 48, 128 })
                Assert.Contains(MacLighting.AutoFor(gb * GB, brand), new[] { "0", "1" });
    }

    [Theory]
    [InlineData("0", "0", null)]
    [InlineData("1", "1", "1")]              // hardware rays also load every replacement, as WinMac's menu does
    [InlineData("compute", "compute", null)]
    [InlineData("hybrid", "hybrid", null)]
    public void A_Chosen_Mode_Sets_RAYS(string choice, string rays, string? plus)
    {
        var env = MacLighting.Env(choice, 24 * GB, "Apple M5 Pro");
        Assert.Equal(rays, env["RAYS"]);
        if (plus == null) Assert.False(env.ContainsKey("RAYS_PLUS"));
        else Assert.Equal(plus, env["RAYS_PLUS"]);
    }

    [Fact]
    public void Auto_Sets_What_It_Resolves_To()
    {
        Assert.Equal("1", MacLighting.Env("auto", 24 * GB, "Apple M5 Pro")["RAYS"]);
        Assert.Equal("0", MacLighting.Env("auto", 16 * GB, "Apple M5 Pro")["RAYS"]);
        Assert.Equal("auto (Hardware rays)", MacLighting.LabelOf("auto", 24 * GB, "Apple M5 Pro"));
        Assert.Equal("auto (No rays)", MacLighting.LabelOf("auto", 16 * GB, "Apple M5 Pro"));
    }

    [Fact]
    public void Unknown_Saved_Choices_Fall_Back_To_Auto()
    {
        Assert.Equal("auto", MacLighting.Normalize(null));
        Assert.Equal("auto", MacLighting.Normalize("ultra"));
        Assert.Equal("compute", MacLighting.Normalize("compute"));
    }

    [Fact]
    public void Only_WinMac_Has_A_Lighting_Choice()
    {
        Assert.True(MacLighting.Supports(new RunnerProfile { Id = "winmac" }));
        Assert.False(MacLighting.Supports(new RunnerProfile { Id = "macbox-srt" }));
    }

    [Fact]
    public void The_Modes_Are_WinMacs_Own_Values()
    {
        Assert.Equal(["0", "1", "compute", "hybrid"], MacLighting.Modes.Select(m => m.Rays));
    }
}
