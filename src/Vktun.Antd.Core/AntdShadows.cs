namespace Vktun.Antd;

/// <summary>
/// Elevation levels used by overlay surfaces.
/// </summary>
public enum AntdShadowLevel
{
    /// <summary>Cards resting on the layout.</summary>
    Card,

    /// <summary>Popups, dropdowns, and flyouts.</summary>
    Popup,

    /// <summary>Modal dialogs.</summary>
    Modal,
}

/// <summary>
/// Platform-neutral shadow parameters for one elevation level. Both the WPF
/// and Avalonia dictionaries project these into their shadow primitives so
/// the two platforms render matching elevations.
/// </summary>
public readonly record struct AntdShadowSpec(double BlurRadius, double OffsetY, double Opacity);

/// <summary>
/// Provides shadow presets per theme mode.
/// </summary>
public static class AntdShadows
{
    private const double DarkOpacityFactor = 0.8d;

    /// <summary>
    /// Gets the shadow spec for an elevation level in a theme mode. Dark mode
    /// softens the opacity to avoid harsh black edges on dark surfaces.
    /// </summary>
    /// <param name="mode">The theme mode.</param>
    /// <param name="level">The elevation level.</param>
    /// <returns>The shadow parameters.</returns>
    public static AntdShadowSpec Get(AntdThemeMode mode, AntdShadowLevel level)
    {
        var spec = level switch
        {
            AntdShadowLevel.Card => new AntdShadowSpec(BlurRadius: 10d, OffsetY: 2d, Opacity: 0.16d),
            AntdShadowLevel.Popup => new AntdShadowSpec(BlurRadius: 16d, OffsetY: 4d, Opacity: 0.22d),
            AntdShadowLevel.Modal => new AntdShadowSpec(BlurRadius: 26d, OffsetY: 8d, Opacity: 0.28d),
            _ => throw new System.ArgumentOutOfRangeException(nameof(level), level, "Unsupported shadow level."),
        };

        return mode == AntdThemeMode.Dark ? spec with { Opacity = spec.Opacity * DarkOpacityFactor } : spec;
    }
}
