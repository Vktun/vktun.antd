using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a spinning loading indicator.
/// </summary>
public class Spin : ContentControl
{
    public static readonly StyledProperty<bool> IsSpinningProperty =
        AntdProperty.Register<Spin, bool>(nameof(IsSpinning), true);

    public static readonly StyledProperty<object?> TipProperty =
        AntdProperty.Register<Spin, object?>(nameof(Tip));

    public bool IsSpinning
    {
        get => GetValue(IsSpinningProperty);
        set => SetValue(IsSpinningProperty, value);
    }

    public object? Tip
    {
        get => GetValue(TipProperty);
        set => SetValue(TipProperty, value);
    }
}
