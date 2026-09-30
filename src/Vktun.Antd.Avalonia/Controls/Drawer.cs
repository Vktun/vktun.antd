using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a drawer.
/// </summary>
public class Drawer : ContentControl
{
    public static readonly StyledProperty<bool> IsOpenProperty =
        AntdProperty.Register<Drawer, bool>(nameof(IsOpen));

    public static readonly StyledProperty<AntdDrawerPlacement> PlacementProperty =
        AntdProperty.Register<Drawer, AntdDrawerPlacement>(nameof(Placement), AntdDrawerPlacement.Right);

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public AntdDrawerPlacement Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }
}
