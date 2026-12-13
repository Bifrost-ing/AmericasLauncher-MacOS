// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>On a Mac a release download that cannot be checked against a published SHA-256 is not installed:
/// there is no dialog to ask from the download's thread, and refusing is the safe choice.</summary>
internal static partial class DownloadCheck
{
    private static bool AskPlayer(string file, string sha256) => false;
}
