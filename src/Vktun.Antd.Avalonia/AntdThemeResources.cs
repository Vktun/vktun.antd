using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A mergeable resource dictionary that exposes Vktun.Antd tokens as Avalonia resources.
/// </summary>
public sealed class AntdThemeResources : ResourceDictionary
{
    private AntdThemeMode _theme = AntdThemeMode.Light;
    private AntdSeedToken _seed = AntdSeedToken.Default;

    /// <summary>
    /// Initializes a new instance of the <see cref="AntdThemeResources"/> class.
    /// </summary>
    public AntdThemeResources()
    {
        ReloadTokens(AntdTokenFactory.Create(_theme, _seed));
    }

    /// <summary>
    /// Gets or sets the active theme mode.
    /// </summary>
    public AntdThemeMode Theme
    {
        get => _theme;
        set
        {
            if (_theme == value)
            {
                return;
            }

            UpdateTokens(value, _seed, syncVariant: true);
        }
    }

    /// <summary>
    /// Applies theme mode and seed token in a single update so the token
    /// dictionary is rebuilt at most once; a no-op when both values are unchanged.
    /// </summary>
    /// <param name="theme">The theme mode.</param>
    /// <param name="seed">The seed token, or null to use the default.</param>
    public void ApplyTheme(AntdThemeMode theme, AntdSeedToken? seed)
    {
        var effectiveSeed = seed ?? AntdSeedToken.Default;
        if (_theme == theme && _seed.Equals(effectiveSeed))
        {
            return;
        }

        UpdateTokens(theme, effectiveSeed, syncVariant: true);
    }

    /// <summary>
    /// Mirrors the antd theme mode onto the platform theme variant so
    /// FluentTheme-styled native controls (scrollbars, combo popups, text
    /// carets) follow the same light/dark switch as the antd tokens.
    /// Compact shares the Light color scheme and maps to Light.
    /// </summary>
    private void SyncPlatformThemeVariant()
    {
        var application = Application.Current;
        if (application is null)
        {
            return;
        }

        application.RequestedThemeVariant = _theme == AntdThemeMode.Dark ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    /// <summary>
    /// Gets or sets the seed token used to generate runtime resources.
    /// </summary>
    public AntdSeedToken Seed
    {
        get => _seed;
        set
        {
            var effectiveSeed = value ?? AntdSeedToken.Default;
            if (_seed.Equals(effectiveSeed))
            {
                return;
            }

            UpdateTokens(_theme, effectiveSeed, syncVariant: false);
        }
    }

    private void UpdateTokens(AntdThemeMode theme, AntdSeedToken seed, bool syncVariant)
    {
        // Reject invalid input before clearing existing resources or changing the platform variant.
        var tokens = AntdTokenFactory.Create(theme, seed);
        _theme = theme;
        _seed = seed;
        ReloadTokens(tokens);
        if (syncVariant)
            SyncPlatformThemeVariant();
    }

    private void ReloadTokens(AntdTokenSet tokens)
    {
        var resources = AntdThemeResourceMap.Create(tokens, _theme);
        Clear();
        foreach (var resource in resources)
        {
            this[resource.Key] = resource.Kind switch
            {
                AntdThemeResourceKind.Color => AntdColorHelper.ToAvaloniaColor((AntdColor)resource.Value),
                AntdThemeResourceKind.Brush => AntdColorHelper.Brush((AntdColor)resource.Value),
                AntdThemeResourceKind.Metric => (double)resource.Value,
                AntdThemeResourceKind.CornerRadius => new CornerRadius((double)resource.Value),
                AntdThemeResourceKind.Shadow => CreateShadow((AntdShadowSpec)resource.Value),
                _ => throw new ArgumentOutOfRangeException(nameof(resource)),
            };
        }
    }

    private static BoxShadows CreateShadow(AntdShadowSpec spec)
    {
        return new BoxShadows(new BoxShadow
        {
            Color = Color.FromArgb((byte)Math.Clamp(spec.Opacity * 255d, 0d, 255d), 0, 0, 0),
            OffsetY = spec.OffsetY,
            Blur = spec.BlurRadius,
        });
    }
}
