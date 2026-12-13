using Avalonia;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Default Avalonia theme manager for Ant Design token resources.
/// </summary>
public sealed class AntdThemeManager : IAntdThemeManager
{
    /// <summary>
    /// Gets the shared theme manager instance.
    /// </summary>
    public static AntdThemeManager Current { get; } = new();

    private AntdThemeManager()
    {
    }

    /// <inheritdoc />
    public void Apply(Application application, AntdThemeMode theme, AntdSeedToken? seed = null)
    {
        ArgumentNullException.ThrowIfNull(application);

        // Validate before creating resources or changing the platform variant.
        AntdTokenFactory.Create(theme, seed ?? AntdSeedToken.Default);

        var resources = application.Resources as AntdThemeResources
            ?? application.Resources.MergedDictionaries
            .OfType<AntdThemeResources>()
            .FirstOrDefault();

        if (resources is null)
        {
            resources = new AntdThemeResources();
            application.Resources.MergedDictionaries.Add(resources);
        }

        resources.ApplyTheme(theme, seed);

        // Also synchronize on a no-op token update (native theme may have changed).
        application.RequestedThemeVariant = theme == AntdThemeMode.Dark
            ? global::Avalonia.Styling.ThemeVariant.Dark
            : global::Avalonia.Styling.ThemeVariant.Light;
    }
}
