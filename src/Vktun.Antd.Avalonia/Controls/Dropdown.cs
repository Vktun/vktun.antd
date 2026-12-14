using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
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

    private AnchoredFlyoutSession? _session;
    private DropdownMenu? _subscribedMenu;
    private bool _detaching;
    private bool _syncing;

    private AnchoredFlyoutSession Session => _session ??= new(this, CreateFlyout, OnVisibilityChanged);

    public Dropdown()
    {
        AddHandler(ContextRequestedEvent, OnContextRequestedHandler, RoutingStrategies.Bubble);
        AddHandler(global::Avalonia.Controls.Button.ClickEvent, OnButtonClick, RoutingStrategies.Bubble, true);
        AddHandler(PointerPressedEvent, OnAnchorPressed, RoutingStrategies.Bubble, true);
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

    private bool IsAnchorSource(object? source, bool skipButtons)
    {
        for (Visual? node = source as Visual; node is not null; node = node.GetVisualParent())
        {
            if (ReferenceEquals(node, this)) return true;
            if (skipButtons && node is global::Avalonia.Controls.Button) return false;
        }
        return false;
    }

    private void OnAnchorPressed(object? sender, PointerPressedEventArgs e)
    {
        if (Trigger == AntdDropdownTrigger.Click && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed &&
            IsAnchorSource(e.Source, skipButtons: true))
            Toggle();
    }

    private void OnButtonClick(object? sender, RoutedEventArgs e)
    {
        if (Trigger == AntdDropdownTrigger.Click && IsAnchorSource(e.Source, skipButtons: false))
            Toggle();
    }

    private void OnContextRequestedHandler(object? sender, ContextRequestedEventArgs e)
    {
        if (Trigger == AntdDropdownTrigger.ContextMenu)
        {
            e.Handled = true;
            Open();
        }
    }

    /// <summary>Opens an attached dropdown. A detached imperative call remains a no-op.</summary>
    public void Open()
    {
        if (Overlay is not null && IsEffectivelyEnabled && this.GetVisualRoot() is not null)
            SetCurrentValue(IsOpenProperty, true);
    }

    /// <summary>Closes the dropdown and clears any pending bound open state.</summary>
    public void Close() => SetCurrentValue(IsOpenProperty, false);

    /// <summary>Toggles between the open and closed states.</summary>
    public void Toggle()
    {
        if (IsOpen) Close(); else Open();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _detaching = false;
        if (IsOpen) Dispatcher.UIThread.Post(SyncPopup);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _detaching = true;
        Close();
        _session?.Release();
        DetachMenu(_subscribedMenu);
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!e.Handled && e.Key == Key.Escape && IsOpen)
        {
            Close();
            e.Handled = true;
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == IsOpenProperty) SyncPopup();
        else if (property == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled) Close();
        else if (property == TriggerProperty)
        {
            Close();
            _session?.Release();
        }
        else if (property == OverlayProperty)
        {
            DetachMenu(_subscribedMenu);
            if (Overlay is null) Close();
            if (_session?.Current is { } flyout) flyout.Content = Overlay;
            if (_session?.IsVisible == true) AttachMenu(Overlay as DropdownMenu);
            if (IsOpen) SyncPopup();
        }
        else if (property == PlacementProperty && _session?.Current is { } flyout)
            flyout.Placement = Placement;
    }

    private void SyncPopup()
    {
        if (_syncing) return;
        if (!IsOpen)
        {
            _session?.Hide();
            return;
        }
        if (_detaching || !IsEffectivelyEnabled || Overlay is null)
        {
            Close();
            return;
        }
        // An externally bound true value may arrive before attachment.
        if (this.GetVisualRoot() is null) return;
        if (!Session.Show() && IsOpen) Close();
    }

    private Flyout CreateFlyout()
    {
        var flyout = new Flyout
        {
            Content = Overlay,
            Placement = Placement,
            ShowMode = Trigger == AntdDropdownTrigger.Hover
                ? FlyoutShowMode.TransientWithDismissOnPointerMoveAway
                : FlyoutShowMode.Standard,
        };
        flyout.FlyoutPresenterClasses.Add("antd-dropdown");
        return flyout;
    }

    private void OnVisibilityChanged(bool visible)
    {
        if (visible) AttachMenu(Overlay as DropdownMenu);
        else
        {
            DetachMenu(_subscribedMenu);
            _syncing = true;
            try { SetCurrentValue(IsOpenProperty, false); }
            finally { _syncing = false; }
        }
        VisibleChange?.Invoke(this, visible);
    }

    private void AttachMenu(DropdownMenu? menu)
    {
        if (menu is null)
        {
            return;
        }

        if (ReferenceEquals(_subscribedMenu, menu)) return;
        DetachMenu(_subscribedMenu);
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
