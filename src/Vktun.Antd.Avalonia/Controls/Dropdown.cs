using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a dropdown trigger and content pair.
/// </summary>
public class Dropdown : ContentControl
{
    public static readonly StyledProperty<object?> OverlayProperty =
        AntdProperty.Register<Dropdown, object?>(nameof(Overlay));

    public object? Overlay
    {
        get => GetValue(OverlayProperty);
        set => SetValue(OverlayProperty, value);
    }
}
