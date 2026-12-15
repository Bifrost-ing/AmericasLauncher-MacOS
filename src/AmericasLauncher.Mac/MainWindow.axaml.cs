// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using AmericasLauncher.Mac;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The launcher window (port of the WPF MainWindow). This file holds setup and navigation;
/// each page's code lives in MainWindow.&lt;Page&gt;.cs.
/// </summary>
public partial class MainWindow : Window
{
    private readonly ConfigService _configService = new();
    private readonly RunnerService _runners = new();
    private readonly AppConfig _config;
    private readonly List<RunnerProfile> _profiles;
    private readonly List<RunnerProfile> _launchProfiles;   // the runner cards (all Mac runners)
    private readonly MacRunnerCatalog _catalog;

    public MainWindow()
    {
        InitializeComponent();

        // The version always comes from the assembly (csproj / release tag), never from hard-coded text.
        var version = LauncherUpdateService.CurrentVersionString;
        TitleBarText.Text = Title;
        SidebarVersionText.Text = $"v{version}";

        _config = _configService.Load();
        _catalog = MacRunnerCatalog.Load();
        _profiles = _catalog.Profiles.ToList();
        _launchProfiles = _profiles;   // every Mac runner gets a card
        ApplyCustomRunnerNames();

        ConfirmLaunchAsync = AskBeforeLaunchAsync;
        ConfirmQuitAsync = () => Dialogs.MessageDialog.ShowAsync(this, "Quit", "Quit Americas Launcher?", yesNo: true);
        InitLaunchPage();
        InitSettingsPage();
        InitLauncherUpdates();
        UpdateOneClickState();
        InitLanguage();
        InitWelcome();
        UpdateTitleSection(HomeNavButton);
        InitSidebar();
        UpdateBannerArt();
        InitSession();
        // The sidebar fills the window and keeps its last group at the bottom; when the window is too short it scrolls.
        SidebarScroll.PropertyChanged += (_, e) => { if (e.Property == ScrollViewer.ViewportProperty) SidebarGrid.MinHeight = SidebarScroll.Viewport.Height; };
    }

    /// <summary>Opens the Mac version's Donatello donation page (Buy me a coffee).</summary>
    internal const string CoffeeUrl = "https://donatello.to/JzM1ckey";

    private void Coffee_Click(object? sender, RoutedEventArgs e) => OpenInFinder(CoffeeUrl);   // /usr/bin/open opens URLs too

    /// <summary>The launcher's repository (the sidebar footer's GitHub button).</summary>
    internal const string GithubUrl = "https://github.com/JzM1ckey/AmericasLauncher-MacOS";

    private void GithubPage_Click(object? sender, RoutedEventArgs e) => OpenInFinder(GithubUrl);

    private void Questions_Click(object? sender, RoutedEventArgs e) => OpenInFinder(GithubUrl + "/issues");

    /// <summary>Quit asks first (v3.0.0, as on Windows). A seam for tests.</summary>
    internal Func<Task<bool>> ConfirmQuitAsync { get; set; }

    private async void Quit_Click(object? sender, RoutedEventArgs e)
    {
        if (await ConfirmQuitAsync()) Close();
    }

    /// <summary>The page's name after the title (" - Settings"), as the Windows launcher shows it; a runner page shows the
    /// runner's name. The label is the sidebar's, so it follows the language.</summary>
    private void UpdateTitleSection(RadioButton page)
    {
        var name = page.Content is Control c
            ? c.GetLogicalDescendants().OfType<TextBlock>().FirstOrDefault(t => t.Classes.Contains("nav-label"))?.Text ?? ""
            : "";
        TitleSectionText.Text = name == "" ? "" : "  -  " + name;
    }

    /// <summary>The sidebar page that is open now.</summary>
    private RadioButton CurrentNavButton() =>
        NavButtons().FirstOrDefault(b => b.IsChecked == true) ?? HomeNavButton;

    private IEnumerable<RadioButton> NavButtons() =>
        new[] { HomeNavButton, ReleaseNotesNavButton, LaunchNavButton, SaveNavButton, FoldersNavButton,
            PortStatusNavButton, RunnersNavButton, SettingsNavButton }.Concat(RunnerNavPanel.Children.OfType<RadioButton>());

    /// <summary>The language selector under the version (English, Ukrainian, Russian, French, Spanish), set from the saved choice.</summary>
    private void InitLanguage()
    {
        _loadingLanguage = true;
        LanguageBox.ItemsSource = MacLocalizer.Languages.Select(l => l.Name).ToList();
        var code = MacLocalizer.Normalize(_config.Language);
        LanguageBox.SelectedIndex = Array.FindIndex(MacLocalizer.Languages, l => l.Code == code);
        _loadingLanguage = false;
        MacLocalizer.Register(this);
        MacLocalizer.SetLanguage(code);
    }

    private bool _loadingLanguage;

    private void Language_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (_loadingLanguage || LanguageBox.SelectedIndex < 0) return;
        var code = MacLocalizer.Languages[LanguageBox.SelectedIndex].Code;
        _config.Language = code;
        _configService.Save(_config);
        MacLocalizer.SetLanguage(code);
        // The game settings' tiles are made translated (their captions are upper case), so make them again.
        if (GameSettingsPanel != null) UpdateGameSettings();
        UpdatePlayTimeViews();
        if (SidebarGrid != null) UpdateTitleSection(CurrentNavButton());
    }

    /// <summary>Opens a page by its view name (e.g. "SettingsView").</summary>
    public void ShowPage(string viewName)
    {
        if (viewName.StartsWith("RunnerView:", StringComparison.Ordinal))
        {
            var id = viewName["RunnerView:".Length..];
            if (RunnerNavPanel.Children.OfType<RadioButton>().FirstOrDefault(r => Equals(r.Tag, id)) is not { } line)
                throw new ArgumentException($"No runner page for '{id}' (not installed?).", nameof(viewName));
            line.IsChecked = true;
            return;
        }
        var button = viewName switch
        {
            "HomeView" => HomeNavButton,
            "ReleaseNotesView" => ReleaseNotesNavButton,
            "SaveView" => SaveNavButton,
            "LaunchView" => LaunchNavButton,
            "PortStatusView" => PortStatusNavButton,
            "RunnersView" => RunnersNavButton,
            "SettingsView" => SettingsNavButton,
            "FoldersView" => FoldersNavButton,
            _ => throw new ArgumentException($"Unknown page '{viewName}'.", nameof(viewName))
        };
        button.IsChecked = true;
    }

    private async void Nav_Checked(object? sender, RoutedEventArgs e)
    {
        // Unchecking the previous page raises this too; act only on the newly checked one. The
        // previous button is still checked at this moment, so the page follows the sender.
        if (sender is not RadioButton { IsChecked: true } checkedButton) return;
        if (LaunchView == null || HomeView == null || PortStatusView == null || RunnersView == null || SettingsView == null || SaveView == null
            || FoldersView == null || RunnerView == null || ReleaseNotesView == null) return;
        FlushLaunchOptionsSave();   // an edit made just before leaving Settings is saved

        HomeView.IsVisible = checkedButton == HomeNavButton;
        ReleaseNotesView.IsVisible = checkedButton == ReleaseNotesNavButton;
        LaunchView.IsVisible = checkedButton == LaunchNavButton;
        SaveView.IsVisible = checkedButton == SaveNavButton;
        PortStatusView.IsVisible = checkedButton == PortStatusNavButton;
        RunnersView.IsVisible = checkedButton == RunnersNavButton;
        SettingsView.IsVisible = checkedButton == SettingsNavButton;
        FoldersView.IsVisible = checkedButton == FoldersNavButton;
        RunnerView.IsVisible = checkedButton.Tag is string;
        if (checkedButton.Tag is string runnerId) OpenRunnerPage(runnerId);
        else PlaceLaunchOptions(null);   // the launch options editor goes back to Settings
        UpdateTitleSection(checkedButton);

        if (checkedButton == ReleaseNotesNavButton) LoadReleaseNotes();
        if (checkedButton == HomeNavButton || checkedButton.Tag is string || checkedButton == LaunchNavButton) UpdateBannerArt();
        if (checkedButton == SaveNavButton) RefreshSavePage();
        if (checkedButton == FoldersNavButton) RefreshFoldersPage();
        if (checkedButton == PortStatusNavButton && !_portLoadedOnce)
        {
            _portLoadedOnce = true;
            await LoadPortStatusAsync();
        }
        if (checkedButton == SettingsNavButton)
        {
            LoadLaunchOptionsEditor();
            await RefreshStorageAsync();
        }
    }
}
