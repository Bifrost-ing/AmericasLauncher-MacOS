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
    public void PatriotBlueButton_IsAClearGlassButton()   // Liquid Glass: a translucent white gradient, not a solid grey
    {
        var b = Styled(new Button { Content = "Install", Classes = { "patriot-blue-button" } });
        var glass = Assert.IsAssignableFrom<IGradientBrush>(b.Background);
        Assert.All(glass.GradientStops, g => Assert.InRange(g.Color.A, 1, 254));
        Assert.Equal(Colors.White, ((ISolidColorBrush)b.Foreground!).Color);
    }

    [AvaloniaFact]
    public void PatriotRedButton_IsThePrimaryTintedGlassButton()
    {
        var b = Styled(new Button { Content = "Launch", Classes = { "patriot-blue-button", "patriot-red-button" } });
        var glass = Assert.IsAssignableFrom<IGradientBrush>(b.Background);
        Assert.Equal(Color.Parse("#5CCBFF").B, glass.GradientStops[0].Color.B);
    }

    [AvaloniaFact]
    public void SwitchToggle_ShowsOnWhenChecked_AndNaWhenDisabled()
    {
        var t = Styled(new ToggleButton { Classes = { "switch-toggle" } });
        Assert.Equal("OFF", t.Content);
        t.IsChecked = true;
        Assert.Equal("ON", t.Content);
        t.IsEnabled = false;
        Assert.Equal("N/A", t.Content);
    }

    [AvaloniaFact]
    public void FieldLabel_IsSmallSemiBoldMuted()
    {
        var l = Styled(new TextBlock { Text = "GAME FOLDER", Classes = { "field-label" } });
        Assert.Equal(11, l.FontSize);
        Assert.Equal(FontWeight.SemiBold, l.FontWeight);
    }
}
