// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Tests;

public class RunnerSourceUpdateTests
{
    private static void Git(string dir, params string[] words)
    {
        var psi = new ProcessStartInfo("git") { WorkingDirectory = dir, UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var w in new[] { "-c", "user.name=T", "-c", "user.email=t@example.invalid", "-c", "protocol.file.allow=always" }) psi.ArgumentList.Add(w);
        foreach (var w in words) psi.ArgumentList.Add(w);
        using var p = Process.Start(psi)!;
        p.StandardOutput.ReadToEnd(); p.StandardError.ReadToEnd();
        p.WaitForExit();
        Assert.Equal(0, p.ExitCode);
    }

    // The srt fork is cloned from its beta branch only (no origin/HEAD), and the work on it sits on a
    // local branch without an upstream: updating the source used to stop at "origin/HEAD".
    [Fact]
    public async Task A_Single_Branch_Clone_With_A_Local_Branch_Updates_From_Its_Own_Branch()
    {
        var root = Directory.CreateTempSubdirectory("srt-update-");
        var oldRoot = RunnerService.CustomRunnersRoot;
        try
        {
            var origin = root.CreateSubdirectory("origin").FullName;
            Git(origin, "init", "-q", "-b", "main");
            File.WriteAllText(Path.Combine(origin, "a.txt"), "main");
            Git(origin, "add", "."); Git(origin, "commit", "-qm", "main");
            Git(origin, "checkout", "-q", "-b", "beta");
            File.WriteAllText(Path.Combine(origin, "a.txt"), "beta 1");
            Git(origin, "commit", "-qam", "beta 1");

            RunnerService.CustomRunnersRoot = root.CreateSubdirectory("runners").FullName;
            var p = new RunnerProfile { Id = "srt", Name = "srt", Branch = "beta", GitUrl = new Uri(origin).AbsoluteUri };
            var service = new RunnerService();
            var log = new List<string>();
            Assert.True(await service.UpdateSourceAsync(p, log.Add), string.Join("\n", log));

            // Local work on a branch of its own (what a 16 GB patch branch looks like), no upstream.
            var dir = RunnerService.SourceDir(p);
            Git(dir, "checkout", "-q", "-b", "al-16gb-memory");
            File.WriteAllText(Path.Combine(dir, "b.txt"), "local");
            Git(dir, "add", "."); Git(dir, "commit", "-qm", "local");

            // origin/HEAD is not there (the user's clone had none).
            Git(dir, "remote", "set-head", "origin", "-d");
            File.WriteAllText(Path.Combine(origin, "a.txt"), "beta 2");
            Git(origin, "commit", "-qam", "beta 2");
            log.Clear();
            Assert.True(await service.UpdateSourceAsync(p, log.Add), string.Join("\n", log));
            Assert.Equal("beta 2", File.ReadAllText(Path.Combine(dir, "a.txt")));
        }
        finally
        {
            RunnerService.CustomRunnersRoot = oldRoot;
            try { RunnerService.DeleteDirectorySafe(root.FullName); } catch (IOException) { }
        }
    }

    // Vodka macOS moved from JzM1ckey/vodka-macos to mathiash98/vodka-macos: the old checkout is kept aside
    // and the new repository downloaded, instead of fetching from the old (deleted) origin.
    [Fact]
    public async Task A_Runner_Whose_Repository_Moved_Keeps_The_Old_Copy_And_Downloads_The_New()
    {
        var root = Directory.CreateTempSubdirectory("moved-repo-");
        var oldRoot = RunnerService.CustomRunnersRoot;
        try
        {
            string Repo(string name, string text)
            {
                var dir = root.CreateSubdirectory(name).FullName;
                Git(dir, "init", "-q", "-b", "main");
                File.WriteAllText(Path.Combine(dir, "a.txt"), text);
                Git(dir, "add", "."); Git(dir, "commit", "-qm", text);
                return new Uri(dir).AbsoluteUri;
            }
            var oldUrl = Repo("old", "old");
            var newUrl = Repo("new", "new");

            RunnerService.CustomRunnersRoot = root.CreateSubdirectory("runners").FullName;
            var service = new RunnerService();
            var log = new List<string>();
            var p = new RunnerProfile { Id = "vodka-macos", Name = "Vodka macOS", GitUrl = oldUrl };
            Assert.True(await service.UpdateSourceAsync(p, log.Add), string.Join("\n", log));

            p.GitUrl = newUrl;
            log.Clear();
            Assert.True(await service.UpdateSourceAsync(p, log.Add), string.Join("\n", log));
            var dir = RunnerService.SourceDir(p);
            Assert.Equal("new", File.ReadAllText(Path.Combine(dir, "a.txt")));
            var aside = Assert.Single(Directory.GetDirectories(Path.GetDirectoryName(dir)!, "vodka-macos.old-*"));
            Assert.Equal("old", File.ReadAllText(Path.Combine(aside, "a.txt")));
        }
        finally
        {
            RunnerService.CustomRunnersRoot = oldRoot;
            try { RunnerService.DeleteDirectorySafe(root.FullName); } catch (IOException) { }
        }
    }
}
