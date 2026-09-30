using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;

namespace Vktun.Antd.Wpf;

/// <summary>
/// Behavior contract implemented by <see cref="Dropdown"/> and
/// <see cref="DropdownButton"/> so their shared popup, hover, and menu
/// interaction logic can live in <see cref="DropdownInteraction"/>.
/// </summary>
internal interface IDropdownInteractionOwner
{
    FrameworkElement Element { get; }

    AntdDropdownTrigger Trigger { get; }

    bool Disabled { get; }

    bool IsOpen { get; }

    RoutedEvent ItemClickEvent { get; }

    RoutedEvent VisibleChangeEvent { get; }

    void SetIsOpen(bool value);
}

/// <summary>
/// Shared popup lifecycle, hover-close timing, and menu wiring used by both
/// dropdown controls, which derive from different base classes.
/// </summary>
internal sealed class DropdownInteraction(IDropdownInteractionOwner owner)
{
    private static readonly TimeSpan HoverCloseDelay = TimeSpan.FromMilliseconds(150);

    private Popup? _popup;
    private bool _isPopupClosing;
    private DispatcherTimer? _hoverCloseTimer;

    /// <summary>
    /// Gets a value indicating whether the popup just closed and a click
    /// toggle should be ignored to avoid reopening immediately.
    /// </summary>
    public bool IsClosing => _isPopupClosing;

    /// <summary>
    /// Rebinds to the template popup; safe across template reapplication.
    /// </summary>
    public void ApplyTemplate(Control templatedParent)
    {
        // Templates can be reapplied (theme switches); detach from the old popup
        // first so handlers are not stacked and the old popup can be collected.
        if (_popup is not null)
        {
            _popup.Closed -= OnPopupClosed;
        }

        _popup = templatedParent.Template?.FindName("PART_Popup", templatedParent) as Popup;

        if (_popup is not null)
        {
            _popup.Closed += OnPopupClosed;
        }
    }

    /// <summary>
    /// Opens the popup on mouse enter when the trigger is hover.
    /// </summary>
    public void HandleMouseEnter()
    {
        if (owner.Disabled)
        {
            return;
        }

        if (owner.Trigger == AntdDropdownTrigger.Hover)
        {
            StopHoverCloseTimer();
            owner.SetIsOpen(true);
        }
    }

    /// <summary>
    /// Arms the hover-close timer on mouse leave when the trigger is hover.
    /// </summary>
    public void HandleMouseLeave()
    {
        if (owner.Trigger == AntdDropdownTrigger.Hover)
        {
            StartHoverCloseTimer();
        }
    }

    /// <summary>
    /// Toggles the popup for the context-menu trigger.
    /// </summary>
    public void ToggleForContextMenu(MouseButtonEventArgs e)
    {
        if (owner.Disabled)
        {
            return;
        }

        if (owner.Trigger != AntdDropdownTrigger.ContextMenu)
        {
            return;
        }

        e.Handled = true;
        var targetIsOpen = !owner.IsOpen;
        owner.Element.Dispatcher.BeginInvoke(() => owner.SetIsOpen(targetIsOpen), DispatcherPriority.Input);
    }

    /// <summary>
    /// Handles the popup closing by resetting the open state and briefly
    /// suppressing click toggles.
    /// </summary>
    public void HandlePopupClosed()
    {
        owner.SetIsOpen(false);
        _isPopupClosing = true;
        owner.Element.Dispatcher.BeginInvoke(() => _isPopupClosing = false, DispatcherPriority.Background);
    }

    /// <summary>
    /// Rewires item-click and hover handlers when the <see cref="DropdownMenu"/> changes.
    /// </summary>
    public void HandleMenuChanged(DropdownMenu? oldMenu, DropdownMenu? newMenu)
    {
        if (oldMenu is not null)
        {
            oldMenu.RemoveHandler(DropdownItem.ClickEvent, new RoutedEventHandler(OnMenuItemClick));
            oldMenu.MouseEnter -= OnMenuMouseEnter;
            oldMenu.MouseLeave -= OnMenuMouseLeave;
        }

        if (newMenu is not null)
        {
            newMenu.AddHandler(DropdownItem.ClickEvent, new RoutedEventHandler(OnMenuItemClick));
            newMenu.MouseEnter += OnMenuMouseEnter;
            newMenu.MouseLeave += OnMenuMouseLeave;
        }
    }

    /// <summary>
    /// Raises the owner's VisibleChange event for the new open state.
    /// </summary>
    public void HandleIsOpenChanged(bool isOpen)
    {
        owner.Element.RaiseEvent(new DropdownVisibleChangeRoutedEventArgs(owner.VisibleChangeEvent, owner.Element, isOpen));
    }

    private void OnPopupClosed(object? sender, EventArgs e)
    {
        HandlePopupClosed();
    }

    private void OnMenuMouseEnter(object sender, MouseEventArgs e)
    {
        if (owner.Trigger == AntdDropdownTrigger.Hover)
        {
            StopHoverCloseTimer();
        }
    }

    private void OnMenuMouseLeave(object sender, MouseEventArgs e)
    {
        if (owner.Trigger == AntdDropdownTrigger.Hover)
        {
            StartHoverCloseTimer();
        }
    }

    private void OnMenuItemClick(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is DropdownItem item)
        {
            owner.Element.RaiseEvent(new DropdownItemClickRoutedEventArgs(owner.ItemClickEvent, owner.Element, item));
            owner.SetIsOpen(false);
        }
    }

    private void StartHoverCloseTimer()
    {
        StopHoverCloseTimer();
        _hoverCloseTimer = new DispatcherTimer { Interval = HoverCloseDelay };
        _hoverCloseTimer.Tick += OnHoverCloseTimerTick;
        _hoverCloseTimer.Start();
    }

    private void StopHoverCloseTimer()
    {
        if (_hoverCloseTimer is not null)
        {
            _hoverCloseTimer.Stop();
            _hoverCloseTimer.Tick -= OnHoverCloseTimerTick;
            _hoverCloseTimer = null;
        }
    }

    private void OnHoverCloseTimerTick(object? sender, EventArgs e)
    {
        StopHoverCloseTimer();
        owner.SetIsOpen(false);
    }
}
