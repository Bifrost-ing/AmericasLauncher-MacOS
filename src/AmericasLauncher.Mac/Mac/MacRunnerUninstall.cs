// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Mac;

/// <summary>
/// Uninstall for an installed runner: removes the launcher's own copy of it (its source and build) and keeps the
/// player's files (saves, data, settings, backups: <see cref="RunnerCleanup"/> decides what those are). A copy the
/// player added themselves is never touched, and a layer that lives outside the source (Vodka macOS's, with its
/// saves, caches and logs) is not part of the source, so it stays.
/// </summary>
public static class MacRunnerUninstall
{
    /// <summary>Whether the runner has a copy of its own to remove: not the player's own copy, and a source folder there.</summary>
    public static bool CanUninstall(RunnerProfile p) =>
        RunnerService.LinkedExe(p) is null && Directory.Exists(RunnerService.SourceDir(p));

    /// <summary>Removes the runner's source folder, except the files that hold the player's data. Throws an
    /// <see cref="IOException"/> when the folder cannot be removed safely (a linked folder, a drive, a failure).</summary>
    public static void Uninstall(RunnerProfile p)
    {
        if (!CanUninstall(p)) throw new IOException($"{p.Name} has no copy of its own here to remove.");
        RunnerCleanup.RemoveBuild(RunnerService.SourceDir(p));
    }
}
