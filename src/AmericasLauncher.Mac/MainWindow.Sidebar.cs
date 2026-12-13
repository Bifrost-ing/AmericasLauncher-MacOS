// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using AmericasLauncher.Mac;

namespace AmericasLauncher;

/// <summary>
/// The sidebar (v3.0.0, as the Windows launcher 3.0.0): its menu button folds it into an icon rail (labels, group names
/// and badges hide, the group names become rules and the runner pages show their initials), and Launch's chevron folds
/// the runner pages away. Both choices are kept in mac-settings.json.
/// </summary>
public partial class MainWindow
{
    private const double SidebarWidth = 256, RailWidth = 76;
    private bool _sidebarCollapsed;

    private void InitSidebar()
    {
        ApplySidebarCollapsed(_macSettings.SidebarCollapsed);
        ApplyLaunchGroupFolded(_macSettings.LaunchGroupFolded);
    }

    private void SidebarToggle_Click(object? sender, RoutedEventArgs e)
    {
        _macSettings.SidebarCollapsed = !_sidebarCollapsed;
        _macSettings.Save();
        ApplySidebarCollapsed(_macSettings.SidebarCollapsed);
    }

    private void LaunchGroupToggle_Click(object? sender, RoutedEventArgs e)
    {
        _macSettings.LaunchGroupFolded = !_macSettings.LaunchGroupFolded;
        _macSettings.Save();
        ApplyLaunchGroupFolded(_macSettings.LaunchGroupFolded);
    }

    internal bool SidebarCollapsed => _sidebarCollapsed;

    /// <summary>Full sidebar, or the icon rail.</summary>
    internal void ApplySidebarCollapsed(bool collapsed)
    {
        _sidebarCollapsed = collapsed;
        SidebarPanel.Width = collapsed ? RailWidth : SidebarWidth;
        SidebarPanel.Padding = collapsed ? new Thickness(10, 16) : new Thickness(14, 16);
        SidebarLogo.IsVisible = SidebarBrandText.IsVisible = !collapsed;
        SidebarBrand.Margin = collapsed ? new Thickness(0) : new Thickness(8, 0, 0, 0);
        SidebarToggleButton.HorizontalAlignment = collapsed ? Avalonia.Layout.HorizontalAlignment.Center : Avalonia.Layout.HorizontalAlignment.Stretch;
        Grid.SetColumn(SidebarToggleButton, collapsed ? 1 : 2);
        ToolTip.SetTip(SidebarToggleButton, MacLocalizer.T(collapsed ? "Expand menu" : "Collapse menu"));
        Avalonia.Automation.AutomationProperties.SetName(SidebarToggleButton, collapsed ? "Expand menu" : "Collapse menu");

        foreach (var group in SidebarGrid.GetLogicalDescendants().OfType<DockPanel>().Where(d => d.Classes.Contains("nav-group")))
        {
            group.Children.OfType<TextBlock>().First().IsVisible = !collapsed;
            group.Margin = collapsed ? new Thickness(6, 8) : group == NavGeneralLabel ? new Thickness(4, 2, 4, 4) : new Thickness(4, 12, 4, 4);
            group.Children.OfType<Border>().First().Margin = collapsed ? new Thickness(0) : new Thickness(10, 1, 0, 0);
        }
        foreach (var t in SidebarGrid.GetLogicalDescendants().OfType<Control>())
        {
            if (t.Classes.Contains("nav-label") || t.Classes.Contains("nav-badge") && t != SettingsUpdateDot) t.IsVisible = !collapsed;
            if (t is Avalonia.Controls.Shapes.Path { } p && p.Classes.Contains("nav")) p.Margin = collapsed ? new Thickness(0) : new Thickness(0, 0, 12, 0);
            if (t is RadioButton r && r.Classes.Contains("nav-radio") || t == CoffeeButton)
                ((ContentControl)t).HorizontalContentAlignment = collapsed ? Avalonia.Layout.HorizontalAlignment.Center : Avalonia.Layout.HorizontalAlignment.Stretch;
        }
        LaunchGroupToggle.IsVisible = !collapsed;
        LaunchSubLine.IsVisible = !collapsed;
        foreach (var line in RunnerNavPanel.Children.OfType<RadioButton>()) StyleRunnerNavLine(line);

        var update = _launcherUpdate != null;
        SettingsUpdateDot.IsVisible = update && !collapsed;
        SettingsRailDot.IsVisible = update && collapsed;

        // Footer: in a row, or stacked in the rail
        SidebarToolbar.ColumnDefinitions = new ColumnDefinitions(collapsed ? "*" : "Auto,Auto,*,Auto");
        SidebarToolbar.RowDefinitions = new RowDefinitions(collapsed ? "Auto,Auto,Auto" : "Auto");
        var buttons = new[] { GithubPageButton, QuestionsButton, QuitButton };
        for (var i = 0; i < buttons.Length; i++)
        {
            Grid.SetColumn(buttons[i], collapsed ? 0 : i == 2 ? 3 : i);
            Grid.SetRow(buttons[i], collapsed ? i : 0);
            buttons[i].HorizontalAlignment = collapsed ? Avalonia.Layout.HorizontalAlignment.Center : Avalonia.Layout.HorizontalAlignment.Left;
            buttons[i].Margin = collapsed ? new Thickness(0, 2) : new Thickness(0);
        }
    }

    /// <summary>A runner page's line: its name, or its initials in the icon rail.</summary>
    private void StyleRunnerNavLine(RadioButton line)
    {
        line.Margin = _sidebarCollapsed ? new Thickness(0, 1) : new Thickness(28, 1, 0, 1);
        line.HorizontalContentAlignment = _sidebarCollapsed ? Avalonia.Layout.HorizontalAlignment.Center : Avalonia.Layout.HorizontalAlignment.Stretch;
        if (line.Content is Grid g)
        {
            g.Children[0].IsVisible = !_sidebarCollapsed;
            g.Children[1].IsVisible = _sidebarCollapsed;
        }
    }

    /// <summary>"MacBox GDK (srt fork)" -> "MS", "WinMac" -> "WI": the rail's label for a runner page.</summary>
    internal static string Monogram(string name)
    {
        var words = name.Split(' ', '(', ')', '-').Where(w => w.Length > 0 && char.IsLetterOrDigit(w[0])).ToList();
        if (words.Count == 0) return "?";
        return words.Count == 1
            ? words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant()
            : $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[^1][0])}";
    }

    /// <summary>Shows or folds away Launch's runner pages; the chevron points the way they go.</summary>
    internal void ApplyLaunchGroupFolded(bool folded)
    {
        LaunchSubItems.IsVisible = !folded;
        if (LaunchGroupChevron.RenderTransform is RotateTransform rotate) rotate.Angle = folded ? 0 : 180;
        else LaunchGroupChevron.RenderTransform = new RotateTransform(folded ? 0 : 180);
        ToolTip.SetTip(LaunchGroupToggle, MacLocalizer.T(folded ? "Show runner pages" : "Hide runner pages"));
        Avalonia.Automation.AutomationProperties.SetName(LaunchGroupToggle, folded ? "Show runner pages" : "Hide runner pages");
        // An open runner page that gets folded away hands over to Launch
        if (folded && RunnerNavPanel.Children.OfType<RadioButton>().Any(r => r.IsChecked == true)) ShowPage("LaunchView");
    }
}
