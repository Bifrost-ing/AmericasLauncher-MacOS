// SPDX-License-Identifier: GPL-3.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Mac;

namespace AmericasLauncher;

/// <summary>
/// WinMac's button mappings editor, as WinMac.app's (Controls → View and edit…): Keyboard and mouse or Controller,
/// a filter, one row an action with its keys (or its pad button), a restore button, then Save. Changes apply on the
/// next launch.
/// </summary>
public partial class MainWindow
{
    private async void RunnerPageControls_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile) return;
        if (MacControlsIni.Load(profile, _catalog.Extras(profile)) is not { } map)
        {
            Log(MacLocalizer.T("The button mappings come with WinMac's source: press Install / Update first."));
            return;
        }

        var win = NewDialog(MacLocalizer.T("Button mappings"), 620, 640);
        var controller = false;
        var rows = new StackPanel { Spacing = 6 };
        var note = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brush.Parse("#A3A3AD"), FontSize = 12.5, Margin = new Thickness(0, 8, 0, 8) };
        var problem = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brush.Parse("#FFD60A"), FontSize = 12.5 };
        var filter = new TextBox { Watermark = MacLocalizer.T("Filter actions or keys"), Classes = { "modern-text-box" } };
        var save = DialogButton(MacLocalizer.T("Save"), primary: true);
        var cancel = DialogButton(MacLocalizer.T("Cancel"), primary: false);

        void Refresh()
        {
            var bad = map.Changed.FirstOrDefault(a => !map.Valid(a));
            problem.Text = bad is null ? "" : MacLocalizer.T("Check the binding for " + MacLocalizer.T(MacControlsIni.Label(bad)));
            save.IsEnabled = map.Changed.Count > 0 && bad is null;
        }

        void Fill()
        {
            note.Text = MacLocalizer.T(controller
                ? "Choose what each physical button sends to the game. All connected controllers share this layout; the prompts show the game button."
                : "Type the keys for each action, separated by commas, or NONE to unbind. MOUSE1, MOUSE2 and MOUSE3 are the left, right and middle buttons.");
            rows.Children.Clear();
            var text = filter.Text?.Trim() ?? "";
            foreach (var action in map.Actions.Where(a => MacControlsIni.IsPad(a) == controller))
            {
                var label = MacLocalizer.T(MacControlsIni.Label(action));
                if (text.Length > 0 && !label.Contains(text, StringComparison.OrdinalIgnoreCase)
                    && !map.Values[action].Contains(text, StringComparison.OrdinalIgnoreCase)) continue;
                rows.Children.Add(Row(action, label));
            }
        }

        Control Row(string action, string label)
        {
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,200,Auto"), Height = 34 };
            grid.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis });
            Control editor;
            if (controller)
            {
                var items = map.Buttons.Append("NONE").ToList();
                var box = new ComboBox
                {
                    ItemsSource = items, Width = 190, SelectedItem = items.FirstOrDefault(i => i == map.Values[action]),
                    ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<string>((b, _) => new TextBlock
                    {
                        Text = b == "NONE" ? MacLocalizer.T("Unbound") : MacControlsIni.Symbols.TryGetValue(b ?? "", out var s) ? s : b
                    }),
                    Classes = { "modern-combo-box" }
                };
                box.SelectionChanged += (_, _) => { if (box.SelectedItem is string b) { map.Values[action] = b; Refresh(); } };
                editor = box;
            }
            else
            {
                var box = new TextBox { Text = map.Values[action], Width = 190, Classes = { "modern-text-box" } };
                box.TextChanged += (_, _) =>
                {
                    map.Values[action] = box.Text ?? "";
                    box.Classes.Set("error", !map.Valid(action));
                    Refresh();
                };
                editor = box;
            }
            Grid.SetColumn(editor, 1);
            grid.Children.Add(editor);
            var restore = new Button { Content = "↺", Classes = { "sidebar-icon" }, Margin = new Thickness(6, 0, 0, 0) };
            ToolTip.SetTip(restore, MacLocalizer.T("Restore") + " " + map.Defaults[action]);
            restore.Click += (_, _) => { map.Values[action] = map.Defaults[action]; Fill(); Refresh(); };
            Grid.SetColumn(restore, 2);
            grid.Children.Add(restore);
            return grid;
        }

        var tabs = new WrapPanel();
        foreach (var (name, pad) in new[] { ("Keyboard and mouse", false), ("Controller", true) })
        {
            var segment = new RadioButton { Content = MacLocalizer.T(name), GroupName = "controls-device", IsChecked = pad == controller };
            segment.Classes.Add("segment");
            segment.IsCheckedChanged += (_, _) =>
            {
                if (segment.IsChecked != true) return;
                controller = pad;
                filter.Text = "";
                Fill();
            };
            tabs.Children.Add(segment);
        }
        var tabBar = new Border { Child = tabs, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 4) };
        tabBar.Classes.Add("segment-bar");
        filter.TextChanged += (_, _) => Fill();

        save.Click += (_, _) =>
        {
            try
            {
                map.Save();
                Log(MacLocalizer.T("Button mappings saved: " + map.File));
                win.Close();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                problem.Text = MacLocalizer.T("Not saved: " + ex.Message);
            }
        };
        cancel.Click += (_, _) => win.Close();

        var scroll = new ScrollViewer { Content = rows, Height = 380, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
        var footer = new TextBlock { Text = MacLocalizer.T("Changes apply on the next launch."), Foreground = Brush.Parse("#A3A3AD"), FontSize = 12, Margin = new Thickness(0, 6, 0, 0) };
        Fill();
        Refresh();
        win.Content = DialogLayout([tabBar, note, filter, new Border { Height = 8 }, scroll, problem, footer], cancel, save);
        await win.ShowDialog(this);
    }
}
