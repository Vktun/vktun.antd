using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a tab item.
/// </summary>
public class TabPane : ContentControl
{
    public static readonly StyledProperty<string?> KeyProperty =
        AntdProperty.Register<TabPane, string?>(nameof(Key));

    public static readonly StyledProperty<object?> HeaderProperty =
        AntdProperty.Register<TabPane, object?>(nameof(Header));

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AntdProperty.Register<TabPane, bool>(nameof(IsSelected));

    public string? Key
    {
        get => GetValue(KeyProperty);
        set => SetValue(KeyProperty, value);
    }

    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }
}
