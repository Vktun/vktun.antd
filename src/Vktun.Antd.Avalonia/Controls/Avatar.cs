using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an avatar.
/// </summary>
public class Avatar : ContentControl
{
    public static readonly StyledProperty<AntdAvatarShape> ShapeProperty =
        AntdProperty.Register<Avatar, AntdAvatarShape>(nameof(Shape), AntdAvatarShape.Circle);

    public AntdAvatarShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }
}
