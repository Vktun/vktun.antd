namespace Vktun.Antd;

/// <summary>Specifies the independent color scheme.</summary>
public enum AntdColorMode
{
    /// <summary>Light surfaces and dark text.</summary>
    Light,
    /// <summary>Dark surfaces and light text.</summary>
    Dark,
}

/// <summary>Specifies the independent layout density.</summary>
public enum AntdDensity
{
    /// <summary>Standard seed metrics without an offset.</summary>
    Comfortable,
    /// <summary>Smaller controls and tighter spacing.</summary>
    Compact,
    /// <summary>Larger controls and spacing for touch input.</summary>
    Touch,
}

/// <summary>Configures theme color, density and seed independently.</summary>
public sealed record AntdThemeOptions
{
    /// <summary>Gets the color scheme.</summary>
    public AntdColorMode ColorMode { get; init; } = AntdColorMode.Light;

    /// <summary>Gets the layout density.</summary>
    public AntdDensity Density { get; init; } = AntdDensity.Comfortable;

    /// <summary>Gets the unscaled base tokens.</summary>
    public AntdSeedToken Seed { get; init; } = AntdSeedToken.Default;

    /// <summary>Converts options to the existing mode and seed contract.</summary>
    public AntdThemeConfiguration Resolve()
    {
        ArgumentNullException.ThrowIfNull(Seed);
        if (!Enum.IsDefined(Density))
            throw new ArgumentOutOfRangeException(nameof(Density), Density, "Unsupported layout density.");

        var mode = ColorMode switch
        {
            AntdColorMode.Light => AntdThemeMode.Light,
            AntdColorMode.Dark => AntdThemeMode.Dark,
            _ => throw new ArgumentOutOfRangeException(nameof(ColorMode), ColorMode, "Unsupported color mode."),
        };
        return new AntdThemeConfiguration(mode, Seed with { Density = Density });
    }

    /// <summary>Resolves explicit density or falls back to the legacy mode.</summary>
    public static AntdDensity GetDensity(AntdThemeMode mode, AntdSeedToken seed)
    {
        ArgumentNullException.ThrowIfNull(seed);
        return seed.Density ?? (mode == AntdThemeMode.Compact ? AntdDensity.Compact : AntdDensity.Comfortable);
    }
}
