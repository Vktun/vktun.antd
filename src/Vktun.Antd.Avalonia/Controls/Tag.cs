using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a semantic label with optional close and check states.
/// </summary>
public class Tag : ContentControl
{
    public static readonly StyledProperty<AntdTagColor> ColorProperty =
        AntdProperty.Register<Tag, AntdTagColor>(nameof(Color), AntdTagColor.Default);

    public static readonly StyledProperty<bool> IsClosableProperty =
        AntdProperty.Register<Tag, bool>(nameof(IsClosable));

    public static readonly StyledProperty<bool> IsCheckableProperty =
        AntdProperty.Register<Tag, bool>(nameof(IsCheckable));

    public static readonly StyledProperty<bool> IsCheckedProperty =
        AntdProperty.Register<Tag, bool>(nameof(IsChecked));

    public static readonly StyledProperty<bool> BorderlessProperty =
        AntdProperty.Register<Tag, bool>(nameof(Borderless));

    public event EventHandler? CloseClick;

    public event EventHandler? CheckedChanged;

    public AntdTagColor Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public bool IsClosable
    {
        get => GetValue(IsClosableProperty);
        set => SetValue(IsClosableProperty, value);
    }

    public bool IsCheckable
    {
        get => GetValue(IsCheckableProperty);
        set => SetValue(IsCheckableProperty, value);
    }

    public bool IsChecked
    {
        get => GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsCheckedProperty)
        {
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool Borderless
    {
        get => GetValue(BorderlessProperty);
        set => SetValue(BorderlessProperty, value);
    }

    public void RaiseCloseClickEvent()
    {
        CloseClick?.Invoke(this, EventArgs.Empty);
    }
}
