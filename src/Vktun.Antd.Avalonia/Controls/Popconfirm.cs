using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a pop confirmation surface.
/// </summary>
public class Popconfirm : ContentControl
{
    public static readonly StyledProperty<bool> IsOpenProperty =
        AntdProperty.Register<Popconfirm, bool>(nameof(IsOpen));

    public static readonly StyledProperty<object?> TitleProperty =
        AntdProperty.Register<Popconfirm, object?>(nameof(Title));

    public event EventHandler? Confirm;

    public event EventHandler? Cancel;

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public void RaiseConfirm()
    {
        IsOpen = false;
        Confirm?.Invoke(this, EventArgs.Empty);
    }

    public void RaiseCancel()
    {
        IsOpen = false;
        Cancel?.Invoke(this, EventArgs.Empty);
    }
}
