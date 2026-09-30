using System;
using Avalonia;
using Avalonia.Controls.Primitives;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a collapsible panel item inside a <see cref="Collapse"/>.
/// </summary>
public class CollapsePanel : HeaderedContentControl
{
    public static readonly StyledProperty<string?> KeyProperty =
        AntdProperty.Register<CollapsePanel, string?>(nameof(Key));

    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<CollapsePanel, bool>(nameof(IsExpanded), defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<object?> ExtraProperty =
        AntdProperty.Register<CollapsePanel, object?>(nameof(Extra));

    public static readonly StyledProperty<bool> DisabledProperty =
        AntdProperty.Register<CollapsePanel, bool>(nameof(Disabled));

    /// <summary>
    /// Occurs when the expanded state changes.
    /// </summary>
    public event EventHandler? IsExpandedChanged;

    public string? Key
    {
        get => GetValue(KeyProperty);
        set => SetValue(KeyProperty, value);
    }

    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    public object? Extra
    {
        get => GetValue(ExtraProperty);
        set => SetValue(ExtraProperty, value);
    }

    public bool Disabled
    {
        get => GetValue(DisabledProperty);
        set => SetValue(DisabledProperty, value);
    }

    /// <summary>
    /// Toggles the expanded state unless the panel is disabled.
    /// </summary>
    public void Toggle()
    {
        if (!Disabled)
        {
            IsExpanded = !IsExpanded;
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsExpandedProperty)
        {
            IsExpandedChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
