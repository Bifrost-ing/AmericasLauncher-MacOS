// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Input.Platform;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Mac;

namespace AmericasLauncher.Controls;

/// <summary>
/// A folder path shown as a short trail ("larp › saves") instead of the whole line (the Windows launcher's 3.4.0). A
/// click shows the full path, with buttons to open the folder in Finder or copy the path. Text that is not a path is
/// shown as it is.
/// </summary>
public sealed class PathChip : Button
{
    public static readonly StyledProperty<string?> PathProperty = AvaloniaProperty.Register<PathChip, string?>(nameof(Path));

    /// <summary>The full path.</summary>
    public string? Path
    {
        get => GetValue(PathProperty);
        set => SetValue(PathProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(Button);

    public PathChip()
    {
        Classes.Add("path-chip");
        HorizontalAlignment = HorizontalAlignment.Left;
        Rebuild();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == PathProperty) Rebuild();
    }

    /// <summary>Folder names that say nothing on their own, left out of the short trail.</summary>
    private static readonly Regex Noise = new(@"^([0-9A-Fa-f]{8}|<TITLE_ID>|data|bin|out|drive_c|users|AppData|Local)$", RegexOptions.IgnoreCase);

    private static string[] Parts(string path) => path.Split('/', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>The last two telling folder names of <paramref name="path"/>; the last name when there is only one.</summary>
    internal static IReadOnlyList<string> Trail(string path)
    {
        var parts = Parts(path);
        if (parts.Length == 0) return [path];
        var leaf = parts[^1];
        var parent = parts[..^1].LastOrDefault(p => !Noise.IsMatch(p));
        return parent == null ? [leaf] : [parent, leaf];
    }

    private void Rebuild()
    {
        var text = Path ?? "";
        var isPath = text.StartsWith('/') && Parts(text).Length > 0;
        IsHitTestVisible = Focusable = isPath;
        Flyout = null;
        if (!isPath)
        {
            Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, Classes = { "card-note" } };
            return;
        }

        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        row.Children.Add(Icon("Icon.Folder"));
        var trail = Trail(text);
        for (var i = 0; i < trail.Count; i++)
        {
            if (i > 0) row.Children.Add(new TextBlock { Text = "›", Classes = { "path-chip-sep" }, VerticalAlignment = VerticalAlignment.Center });
            row.Children.Add(new TextBlock
            {
                Text = trail[i], VerticalAlignment = VerticalAlignment.Center, MaxWidth = 220, TextTrimming = TextTrimming.CharacterEllipsis,
                Classes = { i == trail.Count - 1 ? "path-chip-leaf" : "path-chip-part" }
            });
        }
        var chevron = Icon("Icon.ChevronDown");
        chevron.Width = chevron.Height = 10;
        row.Children.Add(chevron);
        Content = row;
        ToolTip.SetTip(this, text);
        AutomationProperties.SetName(this, text);

        // The full path, then open and copy
        var full = new SelectableTextBlock { Text = text, FontFamily = new FontFamily("Menlo"), FontSize = 12, TextWrapping = TextWrapping.Wrap, MaxWidth = 460 };
        var open = new Button { Content = "Open folder", Classes = { "patriot-blue-button" }, Padding = new Thickness(12, 6) };
        var copy = new Button { Content = "Copy path", Classes = { "secondary-button" }, Padding = new Thickness(12, 6) };
        var flyout = new Flyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
        open.Click += (_, _) =>
        {
            flyout.Hide();
            var folder = Directory.Exists(text) ? text : System.IO.Path.GetDirectoryName(text);
            if (folder == null || !Directory.Exists(folder)) return;
            try { Process.Start(new ProcessStartInfo("/usr/bin/open") { ArgumentList = { folder }, UseShellExecute = false }); }
            catch { /* Finder is not available */ }
        };
        copy.Click += async (_, _) =>
        {
            if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard) await clipboard.SetTextAsync(text);
            copy.Content = MacLocalizer.T("Copied");
        };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 10, 0, 0) };
        buttons.Children.Add(open);
        buttons.Children.Add(copy);
        var body = new StackPanel { Margin = new Thickness(4) };
        body.Children.Add(full);
        body.Children.Add(buttons);
        flyout.Content = body;
        flyout.Opening += (_, _) => copy.Content = MacLocalizer.T("Copy path");
        Flyout = flyout;
    }

    private Avalonia.Controls.Shapes.Path Icon(string key) => new()
    {
        Classes = { "icon" },
        Data = Application.Current?.FindResource(key) as Geometry ?? this.FindResource(key) as Geometry,
        Width = 13, Height = 13, Stretch = Stretch.Uniform, VerticalAlignment = VerticalAlignment.Center
    };
}
