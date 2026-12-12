using Avalonia;

namespace Vktun.Antd.Avalonia;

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
}
