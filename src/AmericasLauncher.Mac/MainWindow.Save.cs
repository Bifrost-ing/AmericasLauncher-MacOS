// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using Avalonia.Interactivity;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Save page. Since 3.4.0 (the Windows launcher's layout) it has three tabs: Backups (MainWindow.SaveBackup.cs),
/// Library (MainWindow.SaveLibrary.cs) and Folders: the chosen runner's save folder, shown and opened in Finder.</summary>
public partial class MainWindow
{
    private string? _savesFolder;

    private bool _loadingSaveRunners;

    /// <summary>The runners whose saves can be shown: installed ones that run in a Wine prefix (not VIctory-only).</summary>
    private List<RunnerProfile> SaveRunners() =>
        _launchProfiles.Where(p => _catalog.IsInstalled(p) && _catalog.Extras(p).WinePrefix is { Length: > 0 }).ToList();

    /// <summary>The runner chosen in the list; by default the Quick Play runner, else the one selected on Launch, else the first.</summary>
    private RunnerProfile? SaveRunner() => SaveRunnerBox.SelectedItem as RunnerProfile;

    /// <summary>Opens the Save page's tab that is picked and fills it.</summary>
    /// <param name="tab">The tab just picked; while its event runs the previous tab is still checked.</param>
    private async void RefreshSavePage(Avalonia.Controls.RadioButton? tab = null)
    {
        tab ??= new[] { SaveLibraryTab, SaveFoldersTab }.FirstOrDefault(t => t.IsChecked == true) ?? SaveBackupsTab;
        SaveBackupsPanel.IsVisible = tab == SaveBackupsTab;
        SaveLibraryPanel.IsVisible = tab == SaveLibraryTab;
        SaveFoldersPanel.IsVisible = tab == SaveFoldersTab;
        RefreshSaveFolders();   // cheap, and the tests read it too
        if (tab == SaveLibraryTab) await RefreshSaveLibraryAsync();
        else if (tab == SaveBackupsTab) await RefreshSaveBackupPageAsync();
    }

    private void SaveTab_Checked(object? sender, RoutedEventArgs e)
    {
        if (sender is Avalonia.Controls.RadioButton { IsChecked: true } tab && SaveFoldersPanel != null) RefreshSavePage(tab);
    }

    private void RefreshSaveFolders()
    {
        var runners = SaveRunners();
        var keep = SaveRunner();
        var pick = runners.FirstOrDefault(r => r.Id == keep?.Id)
            ?? runners.FirstOrDefault(r => r.Id == OneClickProfile?.Id)
            ?? runners.FirstOrDefault(r => r.Id == Selected?.Id)
            ?? runners.FirstOrDefault();
        _loadingSaveRunners = true;
        SaveRunnerBox.ItemsSource = runners;
        SaveRunnerBox.SelectedItem = pick;
        SaveRunnerBox.IsEnabled = runners.Count > 0;
        _loadingSaveRunners = false;
        ShowSaves(pick);
    }

    private void SaveRunner_SelectionChanged(object? sender, Avalonia.Controls.SelectionChangedEventArgs e)
    {
        if (!_loadingSaveRunners) ShowSaves(SaveRunner());
    }

    private void ShowSaves(RunnerProfile? p)
    {
        _savesFolder = null;
        string home;
        if (p == null)
        {
            SaveRunnerText.Text = "Runner: none installed yet.";
            home = Path.Combine("<runner>", "wineprefix", "drive_c", "users", "crossover", "AppData", "Local", "<runner>");
        }
        else
        {
            SaveRunnerText.Text = $"Runner: {p.Name}";
            home = MacVictoryFolders.VictoryHome(Path.Combine(RunnerService.SourceDir(p), _catalog.Extras(p).WinePrefix), MacVictoryFolders.DataName(p.Id));
            _savesFolder = MacVictoryFolders.FindSaves(home);
        }
        SaveOpenButton.IsEnabled = _savesFolder != null;
        SaveDot.Fill = Avalonia.Media.Brush.Parse(_savesFolder != null ? "#30D158" : "#9C9CA6");
        SavePathBox.Text = _savesFolder ?? Path.Combine(home, "data", "<TITLE_ID>", "saves");
        SaveInfoText.IsVisible = _savesFolder == null;
        SaveInfoText.Text = p == null
            ? "No save folder yet. Install a VIctory based runner and run the game once; the folder is created automatically."
            : "No save folder yet. Play with this runner and save once (run the game once); the folder is created automatically.";
    }

    private void SaveRefresh_Click(object? sender, RoutedEventArgs e) => RefreshSaveFolders();

    private void SaveOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (_savesFolder == null || !Directory.Exists(_savesFolder)) return;
        try { Process.Start(new ProcessStartInfo("/usr/bin/open") { ArgumentList = { _savesFolder }, UseShellExecute = false }); }
        catch (Exception ex) { SaveInfoText.Text = "Could not open the folder: " + ex.Message; SaveInfoText.IsVisible = true; }
    }
}
