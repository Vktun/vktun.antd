namespace Vktun.Antd;

/// <summary>
/// Defines the seed values used to derive semantic theme resources. Equality
/// is value-based; two seeds with identical values resolve to the same tokens.
/// </summary>
public sealed record AntdSeedToken
{
    // Parsed once; the property initializers below used to re-parse these
    // literals for every instance, including ones that override all colors.
    private static readonly AntdColor DefaultPrimary = AntdColor.Parse("#1677FF");
    private static readonly AntdColor DefaultSuccess = AntdColor.Parse("#52C41A");
    private static readonly AntdColor DefaultWarning = AntdColor.Parse("#FAAD14");
    private static readonly AntdColor DefaultError = AntdColor.Parse("#FF4D4F");

    /// <summary>
    /// Gets or sets the primary brand color.
    /// </summary>
    public AntdColor PrimaryColor { get; init; } = DefaultPrimary;

    /// <summary>
    /// Gets or sets the success color.
    /// </summary>
    public AntdColor SuccessColor { get; init; } = DefaultSuccess;

    /// <summary>
    /// Gets or sets the warning color.
    /// </summary>
    public AntdColor WarningColor { get; init; } = DefaultWarning;

    /// <summary>
    /// Gets or sets the error color.
    /// </summary>
    public AntdColor ErrorColor { get; init; } = DefaultError;

    /// <summary>
    /// Gets or sets the base font size.
    /// </summary>
    public double FontSizeBase { get; init; } = 14d;

    /// <summary>
    /// Gets or sets the small control height.
    /// </summary>
    public double ControlHeightSmall { get; init; } = 32d;

    /// <summary>
    /// Gets or sets the default control height.
    /// </summary>
    public double ControlHeightMiddle { get; init; } = 40d;

    /// <summary>
    /// Gets or sets the large control height.
    /// </summary>
    public double ControlHeightLarge { get; init; } = 48d;

    /// <summary>Gets the small table row height in device-independent units.</summary>
    public double TableRowHeightSmall { get; init; } = 39d;

    /// <summary>Gets the middle table row height in device-independent units.</summary>
    public double TableRowHeightMiddle { get; init; } = 48d;

    /// <summary>Gets the large table row height in device-independent units.</summary>
    public double TableRowHeightLarge { get; init; } = 71d;

    /// <summary>
    /// Gets or sets the default radius.
    /// </summary>
    public double BorderRadius { get; init; } = 8d;

    /// <summary>
    /// Gets a default token set.
    /// </summary>
    public static AntdSeedToken Default { get; } = new();

    /// <summary>
    /// Gets the explicit layout density, or null to inherit the legacy theme mode.
    /// </summary>
    public AntdDensity? Density { get; init; }

    /// <summary>Gets the surface palette family, independent of brand color and density.</summary>
    public AntdSurfaceStyle SurfaceStyle { get; init; } = AntdSurfaceStyle.Default;
}
