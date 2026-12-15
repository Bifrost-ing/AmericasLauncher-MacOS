// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Folders page (v2.1, ported from the Windows launcher 2.6): one card per runner with the folder it uses, its build,
// and Add local folder / Move folder / Open folder. The runner always lives at <runners>/sources/<id>, so a folder
// elsewhere is reached through a symbolic link there: the installer, git and the runner's scripts see no difference.
public partial class MainWindow
{
    private bool _foldersBusy;

    internal void RefreshFoldersPage()
    {
        if (FoldersPanel == null) return;
        FoldersPanel.Children.Clear();
        foreach (var p in _launchProfiles)
            FoldersPanel.Children.Add(FolderCard(p));
        FoldersCountText.Text = _launchProfiles.Count.ToString();
    }

    private void FoldersRefresh_Click(object? sender, RoutedEventArgs e) => RefreshFoldersPage();

    /// <summary>Where the runner's files are: the link's target when its folder is a link, else the folder itself.</summary>
    internal static string RunnerFolder(RunnerProfile p)
    {
        var dir = RunnerService.SourceDir(p);
        try
        {
            if (new DirectoryInfo(dir).LinkTarget is { } target)
                return Path.GetFullPath(target, Path.GetDirectoryName(dir)!);
        }
        catch (IOException) { }
        return dir;
    }

    /// <summary>"Build: branch @ abc1234" when the runner is built, "Downloaded, not built" or "Not installed".</summary>
    internal string FolderBuildInfo(RunnerProfile p)
    {
        var dir = RunnerFolder(p);
        if (!Directory.Exists(dir)) return "Not installed";
        var head = GitHead(dir);
        if (!_catalog.IsInstalled(p)) return head == null ? "Not installed" : "Downloaded, not built";
        return "Build: " + (head ?? "unknown");
    }

    /// <summary>The checked-out branch and commit read from .git (no git process), or null.</summary>
    internal static string? GitHead(string dir)
    {
        try
        {
            var git = Path.Combine(dir, ".git");
            var head = File.ReadAllText(Path.Combine(git, "HEAD")).Trim();
            if (!head.StartsWith("ref: ", StringComparison.Ordinal)) return head.Length >= 7 ? head[..7] : head;
            var refName = head[5..];
            var branch = refName.StartsWith("refs/heads/", StringComparison.Ordinal) ? refName[11..] : refName;
            var loose = Path.Combine(git, refName);
            string? sha = File.Exists(loose) ? File.ReadAllText(loose).Trim() : null;
            if (sha == null && File.Exists(Path.Combine(git, "packed-refs")))
                sha = File.ReadLines(Path.Combine(git, "packed-refs"))
                    .FirstOrDefault(l => l.EndsWith(" " + refName, StringComparison.Ordinal))?.Split(' ')[0];
            return sha is { Length: >= 7 } ? $"{branch} @ {sha[..7]}" : branch;
        }
        catch (Exception) { return null; }
    }

    /// <summary>One compact row (v3.0.0): a status dot (green: on disk, gold: not downloaded yet), the runner's name
    /// and folder, what is built there, and its three actions on the right.</summary>
    private Border FolderCard(RunnerProfile p)
    {
        var folder = RunnerFolder(p);
        var exists = Directory.Exists(folder);
        var linked = folder != RunnerService.SourceDir(p);
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        var dot = new Avalonia.Controls.Shapes.Ellipse
        {
            Width = 8, Height = 8, Fill = Brush.Parse(exists ? "#30D158" : "#636366"),
            VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(4, 7, 14, 0)
        };
        row.Children.Add(dot);

        var text = new StackPanel { Spacing = 3 };
        Grid.SetColumn(text, 1);
        var title = new TextBlock { Text = p.Name, FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Brush.Parse("#FFFFFF") };
        title.Classes.Add("folder-title");
        text.Children.Add(title);
        // Not downloaded is not a fault (Apple HIG: no warning colour for a normal state): its row only says so.
        if (exists)
            text.Children.Add(new TextBlock
            {
                Text = MacLocalizer.T("Folder: " + folder), Foreground = Brush.Parse("#A3A3AD"),
                FontSize = 12, FontFamily = new FontFamily("SF Mono, Menlo, monospace"), TextWrapping = TextWrapping.Wrap
            });
        var info = MacLocalizer.T(FolderBuildInfo(p));
        if (linked) info += "  ·  " + MacLocalizer.T("Local folder (linked from the runners folder)");
        text.Children.Add(new TextBlock { Text = info, FontSize = 12, Foreground = Brush.Parse("#C7C7CF"), TextWrapping = TextWrapping.Wrap });
        row.Children.Add(text);

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0) };
        Grid.SetColumn(buttons, 2);
        void B(string label, bool enabled, Func<Task> act)
        {
            var b = new Button
            {
                Content = MacLocalizer.T(label), IsEnabled = enabled && !_foldersBusy, Padding = new Thickness(12, 6), FontSize = 12.5
            };
            b.Classes.AddRange(["patriot-blue-button", "secondary-button"]);
            b.Click += async (_, _) => await act();
            buttons.Children.Add(b);
        }
        B("Add local folder", true, () => AddLocalFolderAsync(p));
        // Only what can be done: a runner that is not there has nothing to move or open.
        if (exists)
        {
            B("Move folder", true, () => MoveRunnerFolderAsync(p));
            B("Open folder", true, () => { OpenInFinder(folder); return Task.CompletedTask; });
        }
        row.Children.Add(buttons);

        var border = new Border { Padding = new Thickness(12, 12), CornerRadius = new CornerRadius(8), Child = row };
        border.Classes.Add("folder-row");
        return border;
    }

    private static void OpenInFinder(string path)
    {
        try { Process.Start(new ProcessStartInfo("/usr/bin/open") { ArgumentList = { path }, UseShellExecute = false })?.Dispose(); }
        catch (Exception) { /* nothing to open with */ }
    }

    /// <summary>Why the runner's folder cannot change now, or null.</summary>
    private string? FolderChangeBlocked(RunnerProfile p)
    {
        if (_foldersBusy) return "A folder is being moved.";
        if (_installCts != null) return "Wait until the install or update ends.";
        if (_launchCts != null) return "Stop the game first.";
        return null;
    }

    /// <summary>Uses a folder the user already has (a git checkout of the runner) from now on.</summary>
    internal async Task AddLocalFolderAsync(RunnerProfile p)
    {
        if (FolderChangeBlocked(p) is { } why) { await MessageDialog.ShowAsync(this, "Folders", MacLocalizer.T(why)); return; }
        var picked = await PickFolderPath(MacLocalizer.T("Choose the folder with " + p.Name));
        if (picked == null) return;
        picked = Path.TrimEndingDirectorySeparator(Path.GetFullPath(picked));
        if (picked.Contains(' ')) { await MessageDialog.ShowAsync(this, "Folders", MacLocalizer.T("The path has a space. Wine's build breaks on paths with spaces: pick or rename a folder without them.")); return; }
        var dir = RunnerService.SourceDir(p);
        if (string.Equals(picked, Path.TrimEndingDirectorySeparator(RunnerFolder(p)), StringComparison.Ordinal)) return;
        if (!Directory.Exists(Path.Combine(picked, ".git")) &&
            !await MessageDialog.ShowAsync(this, "Folders", MacLocalizer.T("This folder is not a git checkout, so Update cannot check it. Use it anyway?"), yesNo: true))
            return;

        var info = new DirectoryInfo(dir);
        string? keptAs = null;
        if (info.Exists && info.LinkTarget == null)
        {
            keptAs = $"{dir}-old-{DateTime.Now:yyyyMMdd-HHmmss}";
            if (!await MessageDialog.ShowAsync(this, "Folders",
                    MacLocalizer.T("The runner's current folder is kept, renamed to " + Path.GetFileName(keptAs) + ". Continue?"), yesNo: true))
                return;
        }
        try
        {
            if (keptAs != null) Directory.Move(dir, keptAs);
            else if (info.LinkTarget != null) info.Delete();   // the link only, never its target
            Directory.CreateDirectory(Path.GetDirectoryName(dir)!);
            Directory.CreateSymbolicLink(dir, picked);
        }
        catch (Exception ex)
        {
            await MessageDialog.ShowAsync(this, "Folders", MacLocalizer.T("Could not use the folder: " + ex.Message));
        }
        AfterRunnerFolderChanged();
    }

    /// <summary>Moves the runner's folder into a folder the user picks (as &lt;picked&gt;/&lt;id&gt;) and links it.</summary>
    internal async Task MoveRunnerFolderAsync(RunnerProfile p)
    {
        if (FolderChangeBlocked(p) is { } why) { await MessageDialog.ShowAsync(this, "Folders", MacLocalizer.T(why)); return; }
        var source = Path.TrimEndingDirectorySeparator(RunnerFolder(p));
        if (!Directory.Exists(source)) return;
        var picked = await PickFolderPath(MacLocalizer.T("Choose where to move " + p.Name));
        if (picked == null) return;
        var target = Path.Combine(Path.GetFullPath(picked), p.Id);
        if (target.Contains(' ')) { await MessageDialog.ShowAsync(this, "Folders", MacLocalizer.T("The path has a space. Wine's build breaks on paths with spaces: pick or rename a folder without them.")); return; }
        if (string.Equals(target, source, StringComparison.Ordinal)) return;
        if (Directory.Exists(target) || File.Exists(target))
        {
            await MessageDialog.ShowAsync(this, "Folders", MacLocalizer.T(target + " already exists. Remove it or pick another folder."));
            return;
        }

        _foldersBusy = true;
        RefreshFoldersPage();
        string? error = null;
        try
        {
            // mv also moves across disks, which Directory.Move cannot.
            using var mv = Process.Start(new ProcessStartInfo("/bin/mv") { ArgumentList = { source, target }, UseShellExecute = false, RedirectStandardError = true })!;
            var err = await mv.StandardError.ReadToEndAsync();
            await mv.WaitForExitAsync();
            if (mv.ExitCode != 0) error = err.Trim();
            else
            {
                var dir = RunnerService.SourceDir(p);
                var info = new DirectoryInfo(dir);
                if (info.LinkTarget != null) info.Delete();
                if (!Directory.Exists(dir)) Directory.CreateSymbolicLink(dir, target);
            }
        }
        catch (Exception ex) { error = ex.Message; }
        _foldersBusy = false;
        if (error != null) await MessageDialog.ShowAsync(this, "Folders", MacLocalizer.T("Could not move the folder: " + error));
        AfterRunnerFolderChanged();
    }

    private async void AfterRunnerFolderChanged()
    {
        RefreshFoldersPage();
        foreach (var x in _launchProfiles)
            x.HealthState = _catalog.IsInstalled(x) ? RunnerHealthState.UpToDate : RunnerHealthState.NotInstalled;
        UpdateRunnerLegendAndButtons(Selected);
        await CheckAllRunnersHealthAsync();
    }
}
