using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Shows an overlay surface anchored to its content. The overlay is
/// presented through a Flyout, which provides placement, light dismiss,
/// and hover-follow behavior.
/// </summary>
public class Dropdown : ContentControl
{
    public static readonly StyledProperty<object?> OverlayProperty =
        AntdProperty.Register<Dropdown, object?>(nameof(Overlay));

    public static readonly StyledProperty<AntdDropdownTrigger> TriggerProperty =
        AntdProperty.Register<Dropdown, AntdDropdownTrigger>(nameof(Trigger), AntdDropdownTrigger.Hover);

    public static readonly StyledProperty<global::Avalonia.Controls.PlacementMode> PlacementProperty =
        AntdProperty.Register<Dropdown, global::Avalonia.Controls.PlacementMode>(nameof(Placement), global::Avalonia.Controls.PlacementMode.Bottom);

    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<Dropdown, bool>(nameof(IsOpen), defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    /// <summary>
    /// Occurs after the dropdown opens or closes; the argument is the new state.
    /// </summary>
    public event EventHandler<bool>? VisibleChange;

    /// <summary>
    /// Occurs when an item of a <see cref="DropdownMenu"/> overlay is pressed.
    /// </summary>
    public event EventHandler<DropdownItem>? ItemClick;

    private Flyout? _flyout;
    private DropdownMenu? _subscribedMenu;

    public Dropdown()
    {
        AddHandler(ContextRequestedEvent, OnContextRequestedHandler, global::Avalonia.Interactivity.RoutingStrategies.Bubble);
    }

    public object? Overlay
    {
        get => GetValue(OverlayProperty);
        set => SetValue(OverlayProperty, value);
    }

    public AntdDropdownTrigger Trigger
    {
        get => GetValue(TriggerProperty);
        set => SetValue(TriggerProperty, value);
    }

    public global::Avalonia.Controls.PlacementMode Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);

        if (Trigger == AntdDropdownTrigger.Hover)
        {
            Open();
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (Trigger == AntdDropdownTrigger.Click)
        {
            Toggle();
        }
    }

    private void OnContextRequestedHandler(object? sender, ContextRequestedEventArgs e)
    {
        if (Trigger == AntdDropdownTrigger.ContextMenu)
        {
            e.Handled = true;
            Open();
        }
    }

    /// <summary>
    /// Opens the dropdown if it is not already open and the control is attached
    /// to a visual tree with an overlay assigned.
    /// </summary>
    public void Open()
    {
        if (IsOpen || Overlay is null || this.GetVisualRoot() is null)
        {
            return;
        }

        var flyout = EnsureFlyout();
        flyout.ShowAt(this);
        SetCurrentValue(IsOpenProperty, true);
        VisibleChange?.Invoke(this, true);
    }

    /// <summary>
    /// Closes the dropdown if it is open.
    /// </summary>
    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        _flyout?.Hide();
    }

    /// <summary>
    /// Toggles between the open and closed states.
    /// </summary>
    public void Toggle()
    {
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        if (_flyout?.IsOpen == true)
        {
            _flyout.Hide();
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        switch (change.Property)
        {
            case var p when p == OverlayProperty:
                DetachMenu(_subscribedMenu);
                if (_flyout is not null)
                {
                    _flyout.Content = Overlay;
                    AttachMenu(Overlay as DropdownMenu);
                }

                break;
            case var p when p == PlacementProperty && _flyout is not null:
                _flyout.Placement = Placement;
                break;
            case var p when p == IsOpenProperty && !GetValue(IsOpenProperty):
                // TwoWay bindings may push false; make sure the flyout follows.
                if (_flyout?.IsOpen == true)
                {
                    _flyout.Hide();
                }

                break;
        }
    }

    private Flyout EnsureFlyout()
    {
        if (_flyout is not null)
        {
            return _flyout;
        }

        _flyout = new Flyout
        {
            Content = Overlay,
            Placement = Placement,
            ShowMode = Trigger == AntdDropdownTrigger.Hover
                ? FlyoutShowMode.TransientWithDismissOnPointerMoveAway
                : FlyoutShowMode.Standard,
        };
        _flyout.FlyoutPresenterClasses.Add("antd-dropdown");
        _flyout.Closed += OnFlyoutClosed;
        AttachMenu(Overlay as DropdownMenu);
        return _flyout;
    }

    private void OnFlyoutClosed(object? sender, EventArgs e)
    {
        DetachMenu(_subscribedMenu);
        SetCurrentValue(IsOpenProperty, false);
        VisibleChange?.Invoke(this, false);
    }

    private void AttachMenu(DropdownMenu? menu)
    {
        if (menu is null)
        {
            return;
        }

        _subscribedMenu = menu;
        menu.ItemClick += OnMenuItemClick;
    }

    private void DetachMenu(DropdownMenu? menu)
    {
        if (menu is null)
        {
            return;
        }

        menu.ItemClick -= OnMenuItemClick;
        if (ReferenceEquals(_subscribedMenu, menu))
        {
            _subscribedMenu = null;
        }
    }

    private void OnMenuItemClick(object? sender, DropdownItem item)
    {
        ItemClick?.Invoke(this, item);
        Close();
    }
}
