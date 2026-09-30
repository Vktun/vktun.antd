using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a divider with optional content.
/// </summary>
public class Divider : ContentControl
{
    public static readonly StyledProperty<AntdDividerTextPlacement> TextPlacementProperty =
        AntdProperty.Register<Divider, AntdDividerTextPlacement>(nameof(TextPlacement), AntdDividerTextPlacement.Center);

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AntdProperty.Register<Divider, Orientation>(nameof(Orientation), Orientation.Horizontal);

    public AntdDividerTextPlacement TextPlacement
    {
        get => GetValue(TextPlacementProperty);
        set => SetValue(TextPlacementProperty, value);
    }

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }
}
