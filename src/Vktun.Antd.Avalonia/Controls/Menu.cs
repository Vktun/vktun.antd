using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a menu.
/// </summary>
public class Menu : ItemsControl
{
    public static readonly StyledProperty<AntdMenuMode> ModeProperty =
        AntdProperty.Register<Menu, AntdMenuMode>(nameof(Mode), AntdMenuMode.Vertical);

    // Named MenuTheme instead of Theme: TemplatedControl already defines Theme
    // (ControlTheme), and hiding it broke ControlTheme assignment on menus.
    public static readonly StyledProperty<AntdMenuTheme> MenuThemeProperty =
        AntdProperty.Register<Menu, AntdMenuTheme>(nameof(MenuTheme), AntdMenuTheme.Light);

    public AntdMenuMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    public AntdMenuTheme MenuTheme
    {
        get => GetValue(MenuThemeProperty);
        set => SetValue(MenuThemeProperty, value);
    }
}
