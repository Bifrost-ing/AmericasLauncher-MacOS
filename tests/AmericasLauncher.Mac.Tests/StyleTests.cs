// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Media;

namespace AmericasLauncher.Tests;

public class StyleTests
{
    private static T Styled<T>(T control) where T : Control
    {
        var w = new Window { Content = control };
        w.Show();
        return control;
    }

    [AvaloniaFact]
    public void PatriotBlueButton_IsAClearGlassButton()   // macOS push button: a soft translucent white fill, not a solid grey
    {
        var b = Styled(new Button { Content = "Install", Classes = { "patriot-blue-button" } });
        var fill = Assert.IsAssignableFrom<ISolidColorBrush>(b.Background);
        Assert.Equal(Colors.White.R, fill.Color.R);
        Assert.InRange(fill.Color.A, 1, 80);
        Assert.Equal(Colors.White, ((ISolidColorBrush)b.Foreground!).Color);
    }

    [AvaloniaFact]
    public void PatriotRedButton_IsThePrimaryTintedGlassButton()
    {
        var b = Styled(new Button { Content = "Launch", Classes = { "patriot-blue-button", "patriot-red-button" } });
        var glass = Assert.IsAssignableFrom<IGradientBrush>(b.Background);
        Assert.Equal(Color.Parse("#1A8CFF"), glass.GradientStops[0].Color);   // macOS system blue
    }

    [AvaloniaFact]
    public void SwitchToggle_HasNoOnOffText()
    {
        // As on macOS: the switch shows its state itself; no "ON" / "OFF" / "N/A" words beside it
        var t = Styled(new ToggleButton { Classes = { "switch-toggle" } });
        Assert.Null(t.Content);
        t.IsChecked = true;
        Assert.Null(t.Content);
        t.IsEnabled = false;
        Assert.Null(t.Content);
    }

    [AvaloniaFact]
    public void FieldLabel_IsSmallSemiBoldMuted()
    {
        var l = Styled(new TextBlock { Text = "GAME FOLDER", Classes = { "field-label" } });
        Assert.Equal(11, l.FontSize);
        Assert.Equal(FontWeight.SemiBold, l.FontWeight);
    }
}
