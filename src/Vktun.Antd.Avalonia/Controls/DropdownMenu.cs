using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents the menu surface shown by a <see cref="Dropdown"/> overlay.
/// </summary>
public class DropdownMenu : ItemsControl
{
    public static readonly StyledProperty<string?> SelectedKeyProperty =
        AntdProperty.Register<DropdownMenu, string?>(nameof(SelectedKey));

    public static readonly StyledProperty<bool> SelectableProperty =
        AntdProperty.Register<DropdownMenu, bool>(nameof(Selectable));

    public static readonly StyledProperty<bool> MultipleProperty =
        AntdProperty.Register<DropdownMenu, bool>(nameof(Multiple));

    /// <summary>
    /// Occurs when an enabled, non-divider <see cref="DropdownItem"/> inside
    /// the menu is pressed.
    /// </summary>
    public event EventHandler<DropdownItem>? ItemClick;

    public string? SelectedKey
    {
        get => GetValue(SelectedKeyProperty);
        set => SetValue(SelectedKeyProperty, value);
    }

    public bool Selectable
    {
        get => GetValue(SelectableProperty);
        set => SetValue(SelectableProperty, value);
    }

    public bool Multiple
    {
        get => GetValue(MultipleProperty);
        set => SetValue(MultipleProperty, value);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        // CLR events do not route in Avalonia; catch item presses here by
        // walking up from the hit-tested source to its item container.
        if (e.Source is Visual source && FindAncestorItem(source) is { } item
            && !item.IsDisabled && !item.IsDivider)
        {
            if (Selectable && item.Key is { } key)
            {
                SelectedKey = key;
            }

            ItemClick?.Invoke(this, item);
        }
    }

    private DropdownItem? FindAncestorItem(Visual source)
    {
        var node = source;
        while (node is not null)
        {
            if (node is DropdownItem item)
            {
                return item;
            }

            node = node.GetVisualParent() as Visual;
        }

        return null;
    }
}
