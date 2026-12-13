// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Media;
using AmericasLauncher.Mac;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Home's banner art and the Release Notes page (v3.0.0: a version timeline with a reading pane, as the Windows
/// launcher 3.0.0). There is no pop-up after an update.</summary>
public partial class MainWindow
{
    /// <summary>One version on the timeline.</summary>
    public sealed record ReleaseNote(string Tag, Version Version, string Body, bool IsCurrent);

    private bool _releaseNotesLoaded;

    /// <summary>Every embedded release note, newest first, with the markdown reduced to plain text.</summary>
    internal static List<ReleaseNote> ReadReleaseNotes()
    {
        var asm = typeof(MainWindow).Assembly;
        Version.TryParse(LauncherUpdateService.CurrentVersionString, out var current);
        var notes = new List<ReleaseNote>();
        foreach (var name in asm.GetManifestResourceNames()
                     .Where(n => n.StartsWith("relnotes/", StringComparison.Ordinal) && n.EndsWith(".md", StringComparison.OrdinalIgnoreCase)))
        {
            var tag = Path.GetFileNameWithoutExtension(name["relnotes/".Length..]);
            Version.TryParse(tag.TrimStart('v', 'V'), out var v);
            using var stream = asm.GetManifestResourceStream(name);
            if (stream == null) continue;
            using var reader = new StreamReader(stream);
            var lines = new List<string>();
            foreach (var raw in reader.ReadToEnd().Split('\n'))
            {
                var line = raw.TrimEnd('\r');
                if (line.StartsWith("Installation:", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("Disclaimer:", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("What's new", StringComparison.OrdinalIgnoreCase)) continue;
                line = System.Text.RegularExpressions.Regex.Replace(line.Replace("**", "").Replace("`", ""), @"\[([^\]]+)\]\([^)]+\)", "$1");
                if (line.StartsWith('#')) line = line.TrimStart('#').Trim();
                var trimmed = line.TrimStart();
                if (trimmed.StartsWith("- "))
                    line = new string(' ', line.Length - trimmed.Length) + "•  " + trimmed[2..];
                lines.Add(line);
            }
            var version = v ?? new Version(0, 0);
            notes.Add(new ReleaseNote(tag, version, string.Join(Environment.NewLine, lines).Trim(),
                current != null && version.Major == current.Major && version.Minor == current.Minor && version.Build == current.Build));
        }
        return notes.OrderByDescending(n => n.Version).ToList();
    }

    /// <summary>Fills the timeline once and opens the newest version.</summary>
    private void LoadReleaseNotes()
    {
        if (_releaseNotesLoaded) return;
        _releaseNotesLoaded = true;
        try
        {
            var notes = ReadReleaseNotes();
            ReleaseNotesList.ItemsSource = notes;
            ReleaseNotesList.SelectedIndex = notes.Count > 0 ? 0 : -1;
        }
        catch { /* release notes are optional */ }
    }

    private void ReleaseNotesList_SelectionChanged(object? sender, SelectionChangedEventArgs e) =>
        ShowReleaseNote(ReleaseNotesList.SelectedItem as ReleaseNote);

    /// <summary>The reading pane: the version's title, then its notes.</summary>
    private void ShowReleaseNote(ReleaseNote? note)
    {
        ReleaseNotesPanel.Children.Clear();
        if (note == null) return;
        ReleaseNotesPanel.Children.Add(new TextBlock
        {
            Text = note.Tag, FontSize = 24, FontWeight = FontWeight.Bold, Foreground = Brush.Parse("#FFFFFF"),
            Margin = new Avalonia.Thickness(0, 0, 0, 12), Classes = { "release-title" }
        });
        ReleaseNotesPanel.Children.Add(new SelectableTextBlock
        {
            Text = note.Body, FontSize = 13.5, LineHeight = 21, TextWrapping = TextWrapping.Wrap,
            Foreground = Brush.Parse("#E6E6EA"), Classes = { "release-body" }
        });
        ReleaseNotesScroller.Offset = default;
    }

    // ---- Banner art -----------------------------------------------------------------------------------------------

    private string? _bannerArtFile = "\0";

    /// <summary>Home, Launch and the runner pages show the game's own splash (xbs_splash.png in the Game Folder); without
    /// it, the launcher's own art.</summary>
    internal void UpdateBannerArt()
    {
        var splash = string.IsNullOrEmpty(_config.GameFolder) ? null : Path.Combine(_config.GameFolder, "xbs_splash.png");
        var file = splash != null && File.Exists(splash) ? splash : null;
        if (file == _bannerArtFile) return;
        _bannerArtFile = file;

        Bitmap? art = null;
        try
        {
            art = file != null
                ? new Bitmap(file)
                : new Bitmap(AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/background.jpg")));
        }
        catch (Exception) { /* a broken picture leaves the plain card */ }
        QuickPlayImage.Source = art;
        LaunchBannerArt.Source = art;
        RunnerBannerArt.Source = art;
        QuickPlayImageHint.Text = file != null ? "" : string.IsNullOrEmpty(_config.GameFolder)
            ? MacLocalizer.T("Choose the Game Folder in Settings and the game's own picture shows here.")
            : MacLocalizer.T("xbs_splash.png was not found in the Game Folder.");
        QuickPlayImageHint.IsVisible = QuickPlayImageHint.Text != "";
    }
}
