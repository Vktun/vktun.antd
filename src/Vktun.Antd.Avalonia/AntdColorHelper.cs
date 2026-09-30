using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Vktun.Antd.Avalonia;

internal static class AntdColorHelper
{
    public static Color ToAvaloniaColor(AntdColor color)
    {
        return Color.FromArgb(color.A, color.R, color.G, color.B);
    }

    /// <summary>
    /// Brushes are immutable so reloaded theme dictionaries never hand out
    /// mutable instances (mirrors the Freeze() calls on the WPF side).
    /// </summary>
    public static ISolidColorBrush Brush(AntdColor color)
    {
        return new ImmutableSolidColorBrush(ToAvaloniaColor(color));
    }
}
