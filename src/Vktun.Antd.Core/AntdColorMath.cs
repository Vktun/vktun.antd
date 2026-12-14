using System;

namespace Vktun.Antd;

internal static class AntdColorMath
{
    public static AntdColor Blend(AntdColor from, AntdColor to, double ratio)
    {
        ratio = Math.Clamp(ratio, 0d, 1d);
        return AntdColor.FromArgb(
            (byte)Math.Round(from.A + ((to.A - from.A) * ratio)),
            (byte)Math.Round(from.R + ((to.R - from.R) * ratio)),
            (byte)Math.Round(from.G + ((to.G - from.G) * ratio)),
            (byte)Math.Round(from.B + ((to.B - from.B) * ratio)));
    }

    public static AntdColor WithOpacity(AntdColor color, double opacity)
    {
        return AntdColor.FromArgb((byte)Math.Round(255d * Math.Clamp(opacity, 0d, 1d)), color.R, color.G, color.B);
    }

    // sRGB relative luminance and contrast for opaque UI surfaces.
    internal static double ContrastRatio(AntdColor a, AntdColor b)
    {
        static double Linear(byte channel)
        {
            var value = channel / 255d;
            return value <= 0.04045d ? value / 12.92d : Math.Pow((value + 0.055d) / 1.055d, 2.4d);
        }
        static double Luminance(AntdColor color) =>
            0.2126d * Linear(color.R) + 0.7152d * Linear(color.G) + 0.0722d * Linear(color.B);

        var first = Luminance(a);
        var second = Luminance(b);
        return (Math.Max(first, second) + 0.05d) / (Math.Min(first, second) + 0.05d);
    }

    // Choose a readable solid foreground without changing the brand background.
    // For a translucent custom seed, calculate contrast against its container.
    internal static AntdColor ContrastingForeground(AntdColor background, AntdColor container)
    {
        var opaqueContainer = AntdColor.FromRgb(container.R, container.G, container.B);
        var composite = Blend(opaqueContainer, AntdColor.FromRgb(background.R, background.G, background.B), background.A / 255d);
        var black = AntdColor.FromRgb(0, 0, 0);
        var white = AntdColor.FromRgb(255, 255, 255);
        return ContrastRatio(white, composite) >= 4.5d ? white : black;
    }

    // Preserve the brand hue as far as possible, blending toward the more
    // contrasting endpoint. Focus outlines are intentionally opaque.
    internal static AntdColor EnsureFocusContrast(AntdColor candidate, AntdColor surface, AntdColor layout)
    {
        const double minimum = 3d;
        candidate = AntdColor.FromRgb(candidate.R, candidate.G, candidate.B);
        double Score(AntdColor color) => Math.Min(ContrastRatio(color, surface), ContrastRatio(color, layout));
        if (Score(candidate) >= minimum)
            return candidate;

        var black = AntdColor.FromRgb(0, 0, 0);
        var white = AntdColor.FromRgb(255, 255, 255);
        var target = Score(black) >= Score(white) ? black : white;
        for (var i = 1; i <= 100; i++)
        {
            var color = Blend(candidate, target, i / 100d);
            if (Score(color) >= minimum)
                return color;
        }
        return target;
    }
}
