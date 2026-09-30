using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a feedback alert.
/// </summary>
public class Alert : ContentControl
{
    public static readonly StyledProperty<AntdAlertType> TypeProperty =
        AntdProperty.Register<Alert, AntdAlertType>(nameof(Type), AntdAlertType.Info);

    public static readonly StyledProperty<bool> ShowIconProperty =
        AntdProperty.Register<Alert, bool>(nameof(ShowIcon), true);

    public static readonly StyledProperty<bool> ClosableProperty =
        AntdProperty.Register<Alert, bool>(nameof(Closable));

    public static readonly StyledProperty<string?> CloseTextProperty =
        AntdProperty.Register<Alert, string?>(nameof(CloseText));

    public static readonly StyledProperty<object?> MessageProperty =
        AntdProperty.Register<Alert, object?>(nameof(Message));

    public static readonly StyledProperty<object?> DescriptionProperty =
        AntdProperty.Register<Alert, object?>(nameof(Description));

    public static readonly StyledProperty<bool> BannerProperty =
        AntdProperty.Register<Alert, bool>(nameof(Banner));

    public static readonly StyledProperty<bool> IsClosedProperty =
        AntdProperty.Register<Alert, bool>(nameof(IsClosed));

    public AntdAlertType Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    public bool ShowIcon
    {
        get => GetValue(ShowIconProperty);
        set => SetValue(ShowIconProperty, value);
    }

    public bool Closable
    {
        get => GetValue(ClosableProperty);
        set => SetValue(ClosableProperty, value);
    }

    public string? CloseText
    {
        get => GetValue(CloseTextProperty);
        set => SetValue(CloseTextProperty, value);
    }

    public object? Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public object? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public bool Banner
    {
        get => GetValue(BannerProperty);
        set => SetValue(BannerProperty, value);
    }

    public bool IsClosed
    {
        get => GetValue(IsClosedProperty);
        set => SetValue(IsClosedProperty, value);
    }

    public void Close()
    {
        IsClosed = true;
    }
}
