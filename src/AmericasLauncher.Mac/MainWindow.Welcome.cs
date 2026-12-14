// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;

namespace AmericasLauncher;

/// <summary>
/// The first-start welcome (as on Windows since v3.3.0), for the Mac: your language, the game's folder and the
/// runner Quick Play uses, each on its own and each skippable. It shows once, on the first start of a launcher that
/// has nothing set up yet; one that already has a game folder or a Quick Play setup is not asked.
/// </summary>
public partial class MainWindow
{
    /// <summary>Whether the first-start welcome is due: not decided yet and nothing set up (a seam for tests).</summary>
    internal static bool WelcomeIsDue(AppConfig config) =>
        config.WelcomeSetupDone == null && string.IsNullOrEmpty(config.GameFolder) && string.IsNullOrEmpty(config.OneClickRunnerId);

    private void InitWelcome()
    {
        // A launcher that was set up before the welcome existed is not asked: it counts as done.
        if (_config.WelcomeSetupDone == null && !WelcomeIsDue(_config))
        {
            _config.WelcomeSetupDone = true;
            _configService.Save(_config);
            return;
        }
        if (WelcomeIsDue(_config)) Opened += async (_, _) => await ShowWelcomeAsync();
    }

    /// <summary>Shows the welcome. Closing it by any button counts as done, so it does not come back.</summary>
    internal async Task ShowWelcomeAsync()
    {
        var language = new ComboBox
        {
            ItemsSource = MacLocalizer.Languages.Select(l => l.Name).ToList(),
            SelectedIndex = Array.FindIndex(MacLocalizer.Languages, l => l.Code == MacLocalizer.Normalize(_config.Language)),
            MinWidth = 220,
        };
        language.SelectionChanged += (_, _) =>
        {
            if (language.SelectedIndex >= 0) LanguageBox.SelectedIndex = language.SelectedIndex;   // the window's own language box does the change
        };

        var folderText = Txt(WelcomeFolderText(), 12.5, "#9A9AA6");
        var folder = DialogButton(MacLocalizer.T("Choose the game folder"), primary: false);
        folder.Click += async (_, _) =>
        {
            await PickGameFolderAsync();
            folderText.Text = WelcomeFolderText();
        };

        var runners = QuickPlayChoices();
        var list = new ListBox
        {
            ItemsSource = runners, Background = Brush.Parse("#141418"), Foreground = Brush.Parse("#FFFFFF"),
            BorderBrush = Brush.Parse("#34343B"), FontSize = 13, Height = 150, SelectedItem = runners.FirstOrDefault(),
            ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<RunnerProfile>((p, _) => new TextBlock
            {
                Text = p?.Id == QuickPlayMainRunnerId ? $"{p.Name}  ({MacLocalizer.T("Recommended")})" : p?.Name
            })
        };

        var win = NewDialog(MacLocalizer.T("Welcome to Americas Launcher"), 520, 640);
        var setUp = DialogButton(MacLocalizer.T("Set up this runner"), primary: true);
        var skip = DialogButton(MacLocalizer.T("Skip"), primary: false);
        setUp.Click += (_, _) => win.Close(list.SelectedItem as RunnerProfile);
        skip.Click += (_, _) => win.Close(null);
        win.Content = DialogLayout(
        [
            Txt(MacLocalizer.T("Three quick steps. Every one can be skipped, and everything can be changed later in Settings."), 13),
            Txt("1. " + MacLocalizer.T("Your language"), 14, "#FFFFFF"), language,
            Txt("2. " + MacLocalizer.T("Where the game is"), 14, "#FFFFFF"), folderText, folder,
            Txt("3. " + MacLocalizer.T("The runner for Quick Play (MacBox GDK is recommended)"), 14, "#FFFFFF"), list,
        ], setUp, skip);

        var chosen = await win.ShowDialog<RunnerProfile?>(this);
        _config.WelcomeSetupDone = true;
        _configService.Save(_config);
        if (chosen != null) await ShowRunnerSettingsPopupAsync(chosen, finishSetup: true);
    }

    private string WelcomeFolderText() =>
        string.IsNullOrWhiteSpace(_config.GameFolder)
            ? MacLocalizer.T("No game folder chosen yet.")
            : MacLocalizer.T($"Game folder: {_config.GameFolder}");
}
