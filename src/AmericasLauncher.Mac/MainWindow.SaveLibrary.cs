// SPDX-License-Identifier: GPL-2.0-only
using System.Net.Http;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using AmericasLauncher.Dialogs;
using AmericasLauncher.Mac;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Save page, Library tab (the Windows launcher's Auto Save list, on the Mac in 3.4.0): ready-made saves from the saves
/// folder of this launcher's GitHub repository, and the saves made on this Mac with Export or Import. Install puts the
/// chosen save into a runner's saves folder; the save that was there is backed up first and kept as saves.replaced.
/// </summary>
public partial class MainWindow
{
    internal const string SaveIndexUrl = "https://raw.githubusercontent.com/JzM1ckey/AmericasLauncher-MacOS/main/saves/index.json";
    internal const string SaveRawBaseUrl = "https://raw.githubusercontent.com/JzM1ckey/AmericasLauncher-MacOS/main/saves/";
    private const string LocalSavePrefix = "saves.";
    private const string LocalSaveUrlPrefix = "file:";

    /// <summary>One save in the list: its name and where it comes from (a GitHub URL, or file: and a zip on this Mac).</summary>
    public sealed record LibrarySave(string Name, string Url)
    {
        public bool IsLocal => Url.StartsWith(LocalSaveUrlPrefix, StringComparison.Ordinal);
        public string Origin => IsLocal ? "On this Mac" : "GitHub";
    }

    internal static string LocalSavesRoot => Path.Combine(Paths.Root, "saves");

    private static readonly HttpClient SaveHttp = new() { Timeout = TimeSpan.FromSeconds(20) };
    private List<LibrarySave> _githubSaves = new();
    private bool _libraryLoaded;

    /// <summary>The GitHub list loader: the names in saves/index.json. A seam for tests.</summary>
    internal Func<Task<List<string>>> LoadGithubSaveNames { get; set; } = async () =>
    {
        var json = await SaveHttp.GetStringAsync(SaveIndexUrl);
        return JsonSerializer.Deserialize<List<string>>(json) ?? new();
    };

    private List<LibrarySave> LocalSaves()
    {
        try
        {
            if (!Directory.Exists(LocalSavesRoot)) return new();
            return Directory.EnumerateFiles(LocalSavesRoot, LocalSavePrefix + "*.zip")
                .Select(f => new LibrarySave(Path.GetFileNameWithoutExtension(f)[LocalSavePrefix.Length..], LocalSaveUrlPrefix + f))
                .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }
        catch { return new(); }
    }

    private async Task RefreshSaveLibraryAsync(bool reload = false)
    {
        if (!_libraryLoaded || reload)
        {
            SaveLibraryStatusText.Text = "Loading the saves list...";
            try
            {
                var names = await LoadGithubSaveNames();
                _githubSaves = names.Where(n => n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    .Select(n => new LibrarySave(Path.GetFileNameWithoutExtension(n), SaveRawBaseUrl + Uri.EscapeDataString(n))).ToList();
                _libraryLoaded = true;
                SaveLibraryStatusText.Text = "";
            }
            catch (Exception ex)
            {
                SaveLibraryStatusText.Text = MacLocalizer.T("Could not load the saves list: " + ex.Message + " The last loaded list is still shown.");
            }
        }
        FillSaveLibrary();
    }

    private void FillSaveLibrary()
    {
        var keep = SaveLibraryList.SelectedItem as LibrarySave;
        var filter = SaveLibrarySearch.Text?.Trim() ?? "";
        var all = _githubSaves.Concat(LocalSaves()).ToList();
        var shown = all.Where(s => filter.Length == 0 || s.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
        SaveLibraryList.ItemsSource = shown;
        SaveLibraryCount.Text = all.Count.ToString();
        SaveLibraryList.SelectedItem = shown.FirstOrDefault(s => s == keep);
        UpdateSaveLibrarySelection();
    }

    private void SaveLibrarySearch_Changed(object? sender, TextChangedEventArgs e) => FillSaveLibrary();

    private void SaveLibraryList_SelectionChanged(object? sender, SelectionChangedEventArgs e) => UpdateSaveLibrarySelection();

    private void UpdateSaveLibrarySelection()
    {
        var save = SaveLibraryList.SelectedItem as LibrarySave;
        SaveLibraryTitle.Text = save?.Name ?? "Pick a save from the list";
        SaveLibraryOrigin.Text = save?.Origin ?? "";
        SaveLibraryInstallButton.IsEnabled = save != null;
        SaveLibraryDeleteButton.IsEnabled = save?.IsLocal == true;
    }

    private async void SaveLibraryRefresh_Click(object? sender, RoutedEventArgs e) => await RefreshSaveLibraryAsync(reload: true);

    private async void SaveLibraryInstall_Click(object? sender, RoutedEventArgs e)
    {
        if (SaveLibraryList.SelectedItem is not LibrarySave save) return;
        if (SaveChangeBlocked)
        {
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Install"), MacLocalizer.T(CloseGameFirst));
            return;
        }
        var targets = SaveBackupSources().Where(s => !s.Custom && s.Saves != null && Directory.Exists(s.Saves)).ToList();
        if (targets.Count == 0)
        {
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Install"), MacLocalizer.T(
                "No runner has a saves folder yet. Start a runner and save once, so its saves folder (data/TITLE_ID/saves) is made."));
            return;
        }
        var target = await PickSaveTargetAsync(MacLocalizer.T("Install"), MacLocalizer.T("Install \"" + save.Name + "\" into:"), targets);
        if (target == null) return;
        if (!await MessageDialog.ShowAsync(this, MacLocalizer.T("Install"),
                MacLocalizer.T("Install this save into " + target.Label + "?") + "\n\n"
                + MacLocalizer.T("The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install."),
                yesNo: true))
            return;

        SaveLibraryInstallButton.IsEnabled = false;
        var zip = save.IsLocal ? save.Url[LocalSaveUrlPrefix.Length..] : Path.Combine(Path.GetTempPath(), "AmericasLauncher-save-" + Guid.NewGuid().ToString("N") + ".zip");
        _saveRestoring = true;
        try
        {
            if (!save.IsLocal)
            {
                SaveLibraryStatusText.Text = MacLocalizer.T("Downloading " + save.Name + "...");
                using var download = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
                await File.WriteAllBytesAsync(zip, await download.GetByteArrayAsync(save.Url));
            }
            if (_launchCts != null || _installCts != null)
            {
                SaveLibraryStatusText.Text = MacLocalizer.T(CloseGameFirst);
                return;
            }
            SaveLibraryStatusText.Text = MacLocalizer.T("Backing up " + target.Label + "...");
            string safety;
            await _saveBackupGate.WaitAsync();
            try { safety = await BackupSourceCoreAsync(target, manual: true, note: "Before install"); }
            finally { _saveBackupGate.Release(); }
            await Task.Run(() => ReplaceSavesFolder(zip, target.Saves!));
            _saveBackupSeen.TryRemove(target.Saves!, out _);
            SaveLibraryStatusText.Text = MacLocalizer.T("Installed \"" + save.Name + "\" into " + target.Label + ". " + safety);
        }
        catch (Exception ex)
        {
            SaveLibraryStatusText.Text = MacLocalizer.T("Install failed: " + ex.Message);
        }
        finally
        {
            _saveRestoring = false;
            if (!save.IsLocal) try { File.Delete(zip); } catch { /* macOS clears its temp folder */ }
            UpdateSaveLibrarySelection();
        }
    }

    /// <summary>Export: zips the saves folder of a runner into the saves on this Mac.</summary>
    private async void SaveLibraryExport_Click(object? sender, RoutedEventArgs e)
    {
        var sources = SaveBackupSources().Where(s => s.Saves != null && Directory.Exists(s.Saves)).ToList();
        if (sources.Count == 0)
        {
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Export"), MacLocalizer.T("No installed runner has a saves folder yet."));
            return;
        }
        var source = await PickSaveTargetAsync(MacLocalizer.T("Export"), MacLocalizer.T("Export the saves of:"), sources);
        if (source == null) return;
        var name = await AskSaveNameAsync(source.Label + " " + DateTime.Now.ToString("yyyy-MM-dd HH.mm"));
        if (name == null) return;
        await StoreLocalSaveAsync(source.Saves!, name);
    }

    /// <summary>Import: a saves folder from anywhere (a backup, another Mac or PC) becomes a save on this Mac.</summary>
    private async void SaveLibraryImport_Click(object? sender, RoutedEventArgs e)
    {
        var folder = (await PickFolderPath(MacLocalizer.T("Choose the saves folder")))?.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(folder)) return;
        if (!string.Equals(Path.GetFileName(folder), "saves", StringComparison.OrdinalIgnoreCase))
        {
            await MessageDialog.ShowAsync(this, MacLocalizer.T("Import"), MacLocalizer.T("The folder must be named \"saves\". Choose the saves folder itself."));
            return;
        }
        var name = await AskSaveNameAsync(Path.GetFileName(Path.GetDirectoryName(folder)) ?? "Imported save");
        if (name == null) return;
        await StoreLocalSaveAsync(folder, name);
    }

    private async Task StoreLocalSaveAsync(string saves, string name)
    {
        try
        {
            Directory.CreateDirectory(LocalSavesRoot);
            var zip = Path.Combine(LocalSavesRoot, LocalSavePrefix + name + ".zip");
            await Task.Run(() => SaveBackupStore.WriteZip(saves, zip));
            SaveLibraryStatusText.Text = MacLocalizer.T("Saved \"" + name + "\" on this Mac.");
            FillSaveLibrary();
            SaveLibraryList.SelectedItem = (SaveLibraryList.ItemsSource as IEnumerable<LibrarySave>)?.FirstOrDefault(s => s.IsLocal && s.Name == name);
        }
        catch (Exception ex)
        {
            SaveLibraryStatusText.Text = MacLocalizer.T("Could not save it: " + ex.Message);
        }
    }

    /// <summary>Asks for a save's name; null when cancelled. Characters a file name cannot hold are left out.</summary>
    private async Task<string?> AskSaveNameAsync(string suggested)
    {
        string? result = null;
        var win = NewDialog(MacLocalizer.T("Name"), 440, double.NaN);
        win.SizeToContent = SizeToContent.Height;
        var box = new TextBox { Text = suggested, Classes = { "modern-text-box" } };
        var ok = DialogButton(MacLocalizer.T("Save"), primary: true);
        var cancel = DialogButton(MacLocalizer.T("Cancel"), primary: false);
        ok.Click += (_, _) => { result = box.Text; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout([new TextBlock { Text = MacLocalizer.T("A name for this save:"), Margin = new Avalonia.Thickness(0, 0, 0, 8) }, box], cancel, ok);
        await win.ShowDialog(this);
        var clean = string.Concat((result ?? "").Where(c => c != '/' && c != ':' && !char.IsControl(c))).Trim().Trim('.');
        return clean.Length == 0 ? null : clean;
    }

    private async void SaveLibraryDelete_Click(object? sender, RoutedEventArgs e)
    {
        if (SaveLibraryList.SelectedItem is not LibrarySave { IsLocal: true } save) return;
        if (!await MessageDialog.ShowAsync(this, MacLocalizer.T("Delete"),
                MacLocalizer.T("Delete the save \"" + save.Name + "\" from this Mac? This cannot be undone."), yesNo: true))
            return;
        try
        {
            File.Delete(save.Url[LocalSaveUrlPrefix.Length..]);
            SaveLibraryStatusText.Text = MacLocalizer.T("Deleted \"" + save.Name + "\".");
        }
        catch (Exception ex) { SaveLibraryStatusText.Text = MacLocalizer.T("Could not delete it: " + ex.Message); }
        FillSaveLibrary();
    }
}
