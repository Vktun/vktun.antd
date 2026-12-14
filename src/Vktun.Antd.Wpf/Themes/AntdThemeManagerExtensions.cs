using System.Windows;

namespace Vktun.Antd.Wpf;

/// <summary>Provides options-based theme application without changing the manager interface.</summary>
public static class AntdThemeManagerExtensions
{
    /// <summary>Applies independent color and density options to the application.</summary>
    public static void Apply(this IAntdThemeManager manager, Application application, AntdThemeOptions options)
    {
        ArgumentNullException.ThrowIfNull(manager);
        ArgumentNullException.ThrowIfNull(options);
        var configuration = options.Resolve();
        manager.Apply(application, configuration.Mode, configuration.Seed);
    }

    /// <summary>Applies independent color and density options to an element scope.</summary>
    public static void Apply(this IAntdThemeManager manager, FrameworkElement scope, AntdThemeOptions options)
    {
        ArgumentNullException.ThrowIfNull(manager);
        ArgumentNullException.ThrowIfNull(options);
        var configuration = options.Resolve();
        manager.Apply(scope, configuration.Mode, configuration.Seed);
    }
}
