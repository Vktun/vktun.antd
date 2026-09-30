using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an empty state.
/// </summary>
public class Empty : ContentControl
{
    public static readonly StyledProperty<object?> DescriptionProperty =
        AntdProperty.Register<Empty, object?>(nameof(Description), "No data");

    public object? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }
}
