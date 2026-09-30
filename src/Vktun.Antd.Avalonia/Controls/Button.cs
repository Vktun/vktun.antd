using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an Ant Design styled button with semantic type, size, status, and icon support.
/// </summary>
public class Button : global::Avalonia.Controls.Button
{
    public static readonly StyledProperty<AntdButtonType> TypeProperty =
        AntdProperty.Register<Button, AntdButtonType>(nameof(Type), AntdButtonType.Default);

    public static readonly StyledProperty<AntdControlSize> SizeProperty =
        AntdProperty.Register<Button, AntdControlSize>(nameof(Size), AntdControlSize.Middle);

    public static readonly StyledProperty<AntdStatus> StatusProperty =
        AntdProperty.Register<Button, AntdStatus>(nameof(Status), AntdStatus.None);

    public static readonly StyledProperty<object?> IconProperty =
        AntdProperty.Register<Button, object?>(nameof(Icon));

    public AntdButtonType Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    public AntdControlSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public AntdStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }
}
