using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an item inside a <see cref="DropdownMenu"/> with optional icon,
/// divider, disabled, and danger semantics.
/// </summary>
public class DropdownItem : HeaderedContentControl
{
    public static readonly StyledProperty<string?> KeyProperty =
        AntdProperty.Register<DropdownItem, string?>(nameof(Key));

    public static readonly StyledProperty<object?> IconProperty =
        AntdProperty.Register<DropdownItem, object?>(nameof(Icon));

    public static readonly StyledProperty<bool> IsDisabledProperty =
        AntdProperty.Register<DropdownItem, bool>(nameof(IsDisabled));

    public static readonly StyledProperty<bool> IsDividerProperty =
        AntdProperty.Register<DropdownItem, bool>(nameof(IsDivider));

    public static readonly StyledProperty<bool> DangerProperty =
        AntdProperty.Register<DropdownItem, bool>(nameof(Danger));

    /// <summary>
    /// Occurs when an enabled, non-divider item is pressed.
    /// </summary>
    public event EventHandler? Click;

    public string? Key
    {
        get => GetValue(KeyProperty);
        set => SetValue(KeyProperty, value);
    }

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public bool IsDisabled
    {
        get => GetValue(IsDisabledProperty);
        set => SetValue(IsDisabledProperty, value);
    }

    public bool IsDivider
    {
        get => GetValue(IsDividerProperty);
        set => SetValue(IsDividerProperty, value);
    }

    public bool Danger
    {
        get => GetValue(DangerProperty);
        set => SetValue(DangerProperty, value);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (IsDisabled || IsDivider)
        {
            e.Handled = true;
            return;
        }

        Click?.Invoke(this, EventArgs.Empty);
    }
}
