using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a floating action button.
/// </summary>
public class FloatButton : Button
{
    public static readonly StyledProperty<AntdFloatButtonShape> ShapeProperty =
        AntdProperty.Register<FloatButton, AntdFloatButtonShape>(nameof(Shape), AntdFloatButtonShape.Circle);

    public static readonly StyledProperty<AntdFloatButtonPlacement> PlacementProperty =
        AntdProperty.Register<FloatButton, AntdFloatButtonPlacement>(nameof(Placement), AntdFloatButtonPlacement.BottomRight);

    public static readonly StyledProperty<bool> IsGlobalProperty =
        AntdProperty.Register<FloatButton, bool>(nameof(IsGlobal));

    public AntdFloatButtonShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    public AntdFloatButtonPlacement Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    public bool IsGlobal
    {
        get => GetValue(IsGlobalProperty);
        set => SetValue(IsGlobalProperty, value);
    }
}
