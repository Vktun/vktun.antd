using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a segmented selector.
/// </summary>
public class Segmented : ListBox
{
    public static readonly StyledProperty<bool> BlockProperty =
        AntdProperty.Register<Segmented, bool>(nameof(Block));

    public bool Block
    {
        get => GetValue(BlockProperty);
        set => SetValue(BlockProperty, value);
    }
}
