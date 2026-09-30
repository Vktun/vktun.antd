using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a reusable content card.
/// </summary>
public class Card : ContentControl
{
    public static readonly StyledProperty<object?> TitleProperty =
        AntdProperty.Register<Card, object?>(nameof(Title));

    public static readonly StyledProperty<object?> ExtraProperty =
        AntdProperty.Register<Card, object?>(nameof(Extra));

    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public object? Extra
    {
        get => GetValue(ExtraProperty);
        set => SetValue(ExtraProperty, value);
    }
}
