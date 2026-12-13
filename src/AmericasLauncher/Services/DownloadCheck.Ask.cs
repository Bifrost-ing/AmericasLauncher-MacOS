using System.Windows;

namespace AmericasLauncher.Services;

// The WPF question for a download that cannot be checked (the Mac build has its own, Mac/DownloadCheck.Ask.cs).
internal static partial class DownloadCheck
{
    private static bool AskPlayer(string file, string sha256)
    {
        if (Application.Current is not { } app) return false;
        return app.Dispatcher.Invoke(() => LocBox.Show(
            $"{file}\n\n{Localizer.T("This download cannot be checked: its publisher lists no SHA-256, or the list could not be read.")}"
            + $"\n\nSHA-256: {sha256}\n\n{Localizer.T("You can look this value up on virustotal.com. Install the file?")}",
            "Unverified download", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes);
    }
}
