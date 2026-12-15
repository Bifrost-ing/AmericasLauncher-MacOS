// SPDX-License-Identifier: GPL-3.0-only
using AmericasLauncher.Mac;

namespace AmericasLauncher;

/// <summary>
/// The activity indicator in the title bar: what the launcher is busy with (deleting, downloading an update,
/// installing or building a runner) and a progress bar, seen from every page. Without a known fraction the bar runs
/// indeterminate.
/// </summary>
public partial class MainWindow
{
    private readonly List<ActivityToken> _activities = [];

    private sealed class ActivityToken(MainWindow owner, string text) : IDisposable
    {
        public string Text { get; } = text;
        public double? Fraction { get; set; }
        public void Dispose() => owner.EndActivity(this);
    }

    /// <summary>Shows <paramref name="text"/> with a running bar until the returned token is disposed.</summary>
    private IDisposable BeginActivity(string text, out Action<double> report)
    {
        var token = new ActivityToken(this, MacLocalizer.T(text));
        _activities.Add(token);
        report = fraction =>
        {
            token.Fraction = Math.Clamp(fraction, 0, 1);
            Avalonia.Threading.Dispatcher.UIThread.Post(ShowActivity);
        };
        ShowActivity();
        return token;
    }

    private IDisposable BeginActivity(string text) => BeginActivity(text, out _);

    private void EndActivity(ActivityToken token)
    {
        _activities.Remove(token);
        ShowActivity();
    }

    private void ShowActivity()
    {
        var top = _activities.LastOrDefault();
        ActivityPanel.IsVisible = top != null;
        if (top == null) return;
        ActivityText.Text = top.Fraction is { } f ? $"{top.Text} {f:P0}" : top.Text;
        ActivityBar.IsIndeterminate = top.Fraction == null;
        if (top.Fraction is { } v) ActivityBar.Value = v * 100;
    }
}
