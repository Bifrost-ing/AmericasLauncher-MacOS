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
    public void PatriotBlueButton_IsATonalGreyButton()   // v3.0.0 theme, as the Windows launcher 3.0.0
    {
        var b = Styled(new Button { Content = "Install", Classes = { "patriot-blue-button" } });
        Assert.Equal(Color.Parse("#2A2A30"), ((ISolidColorBrush)b.Background!).Color);
        Assert.Equal(Colors.White, ((ISolidColorBrush)b.Foreground!).Color);
    }

    [AvaloniaFact]
    public void PatriotRedButton_IsThePrimaryAccentButton()
    {
        var b = Styled(new Button { Content = "Launch", Classes = { "patriot-blue-button", "patriot-red-button" } });
        Assert.Equal(Color.Parse("#26BBFF"), ((ISolidColorBrush)b.Background!).Color);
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
