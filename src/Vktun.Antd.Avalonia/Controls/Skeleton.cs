using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a skeleton loading placeholder.
/// </summary>
public class Skeleton : TemplatedControl
{
    public static readonly StyledProperty<bool> ActiveProperty =
        AntdProperty.Register<Skeleton, bool>(nameof(Active));

    public bool Active
    {
        get => GetValue(ActiveProperty);
        set => SetValue(ActiveProperty, value);
    }
}
