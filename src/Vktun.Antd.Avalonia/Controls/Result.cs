using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a result page.
/// </summary>
public class Result : ContentControl
{
    public static readonly StyledProperty<AntdResultStatus> StatusProperty =
        AntdProperty.Register<Result, AntdResultStatus>(nameof(Status), AntdResultStatus.Info);

    public static readonly StyledProperty<object?> TitleProperty =
        AntdProperty.Register<Result, object?>(nameof(Title));

    public AntdResultStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }
}
