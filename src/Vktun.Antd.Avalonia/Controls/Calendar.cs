using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a calendar surface.
/// </summary>
public class Calendar : ContentControl
{
    public static readonly StyledProperty<DateTimeOffset?> SelectedDateProperty =
        AntdProperty.Register<Calendar, DateTimeOffset?>(nameof(SelectedDate));

    public DateTimeOffset? SelectedDate
    {
        get => GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }
}
