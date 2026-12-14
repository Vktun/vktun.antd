using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Vktun.Antd.Avalonia;

/// <summary>A rich, anchored flyout with click, hover and focus activation.</summary>
public class Popover : ContentControl
{
    /// <summary>Identifies the optional heading.</summary>
    public static readonly StyledProperty<object?> TitleProperty =
        AvaloniaProperty.Register<Popover, object?>(nameof(Title));

    /// <summary>Gets or sets the optional heading.</summary>
    public object? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }

    /// <summary>Identifies the overlay content.</summary>
    public static readonly StyledProperty<object?> PopoverContentProperty =
        AvaloniaProperty.Register<Popover, object?>(nameof(PopoverContent));

    /// <summary>Gets or sets the overlay content.</summary>
    public object? PopoverContent { get => GetValue(PopoverContentProperty); set => SetValue(PopoverContentProperty, value); }

    /// <summary>Identifies the overlay content template.</summary>
    public static readonly StyledProperty<IDataTemplate?> PopoverContentTemplateProperty =
        AvaloniaProperty.Register<Popover, IDataTemplate?>(nameof(PopoverContentTemplate));

    /// <summary>Gets or sets the overlay content template.</summary>
    public IDataTemplate? PopoverContentTemplate { get => GetValue(PopoverContentTemplateProperty); set => SetValue(PopoverContentTemplateProperty, value); }

    /// <summary>Identifies the activation mode.</summary>
    public static readonly StyledProperty<AntdPopoverTrigger> TriggerProperty =
        AvaloniaProperty.Register<Popover, AntdPopoverTrigger>(nameof(Trigger), AntdPopoverTrigger.Hover);

    /// <summary>Gets or sets the activation mode.</summary>
    public AntdPopoverTrigger Trigger { get => GetValue(TriggerProperty); set => SetValue(TriggerProperty, value); }

    /// <summary>Identifies the flyout placement.</summary>
    public static readonly StyledProperty<PlacementMode> PlacementProperty =
        AvaloniaProperty.Register<Popover, PlacementMode>(nameof(Placement), PlacementMode.Top);

    /// <summary>Gets or sets the flyout placement.</summary>
    public PlacementMode Placement { get => GetValue(PlacementProperty); set => SetValue(PlacementProperty, value); }

    /// <summary>Identifies the requested open state.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<Popover, bool>(nameof(IsOpen), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Gets or sets the requested open state.</summary>
    public bool IsOpen { get => GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }

    /// <summary>Identifies the minimum overlay width.</summary>
    public static readonly StyledProperty<double> OverlayMinWidthProperty =
        AvaloniaProperty.Register<Popover, double>(nameof(OverlayMinWidth), 177d, validate: value => double.IsFinite(value) && value >= 0);

    /// <summary>Gets or sets the minimum overlay width.</summary>
    public double OverlayMinWidth { get => GetValue(OverlayMinWidthProperty); set => SetValue(OverlayMinWidthProperty, value); }

    /// <summary>Identifies the maximum overlay width.</summary>
    public static readonly StyledProperty<double> OverlayMaxWidthProperty =
        AvaloniaProperty.Register<Popover, double>(nameof(OverlayMaxWidth), 400d, validate: value => double.IsFinite(value) && value > 0);

    /// <summary>Gets or sets the maximum overlay width.</summary>
    public double OverlayMaxWidth { get => GetValue(OverlayMaxWidthProperty); set => SetValue(OverlayMaxWidthProperty, value); }

    /// <summary>Identifies the hover opening delay in milliseconds.</summary>
    public static readonly StyledProperty<int> MouseEnterDelayProperty =
        AvaloniaProperty.Register<Popover, int>(nameof(MouseEnterDelay), 100, validate: value => value >= 0);

    /// <summary>Gets or sets the hover opening delay in milliseconds.</summary>
    public int MouseEnterDelay { get => GetValue(MouseEnterDelayProperty); set => SetValue(MouseEnterDelayProperty, value); }

    /// <summary>Identifies the hover closing delay in milliseconds.</summary>
    public static readonly StyledProperty<int> MouseLeaveDelayProperty =
        AvaloniaProperty.Register<Popover, int>(nameof(MouseLeaveDelay), 150, validate: value => value >= 0);

    /// <summary>Gets or sets the hover closing delay in milliseconds.</summary>
    public int MouseLeaveDelay { get => GetValue(MouseLeaveDelayProperty); set => SetValue(MouseLeaveDelayProperty, value); }


    /// <summary>Occurs when the actual overlay opens or closes.</summary>
    public event EventHandler<bool>? VisibleChange;

    private Flyout? _flyout;
    private Border? _body;
    private ContentControl? _heading;
    private ContentControl? _content;
    private DispatcherTimer? _timer;
    private bool _opening;
    private bool _visible;
    private bool _updatingPopup;
    private bool _detaching;

    /// <summary>Initializes the activation handlers.</summary>
    public Popover()
    {
        AddHandler(global::Avalonia.Controls.Button.ClickEvent, OnButtonClick, RoutingStrategies.Bubble, true);
        AddHandler(PointerPressedEvent, OnAnchorPointerPressed, RoutingStrategies.Bubble, true);
    }

    /// <summary>Requests opening. A detached control defers until it is attached.</summary>
    public void Open()
    {
        CancelTimer();
        if (IsEffectivelyEnabled)
            SetCurrentValue(IsOpenProperty, true);
    }

    /// <summary>Closes the overlay and cancels a pending hover action.</summary>
    public void Close()
    {
        CancelTimer();
        SetCurrentValue(IsOpenProperty, false);
    }

    /// <summary>Toggles the requested open state.</summary>
    public void Toggle()
    {
        if (IsOpen) Close(); else Open();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _detaching = false;
        if (IsOpen)
            Dispatcher.UIThread.Post(SyncPopup);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _detaching = true;
        Close();
        ReleaseFlyout();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        if (Trigger == AntdPopoverTrigger.Hover)
            Schedule(true, MouseEnterDelay);
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (Trigger == AntdPopoverTrigger.Hover)
            Schedule(false, MouseLeaveDelay);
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
        var p = change.Property;
        if (p == IsOpenProperty)
            SyncPopup();
        else if (p == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled)
            Close();
        else if (p == TriggerProperty)
        {
            Close();
            ReleaseFlyout();
        }
        else if (p == PlacementProperty && _flyout is not null)
            _flyout.Placement = Placement;
        else if (p == TitleProperty || p == PopoverContentProperty || p == PopoverContentTemplateProperty ||
                 p == OverlayMinWidthProperty || p == OverlayMaxWidthProperty)
            RefreshContent();
        else if (p == IsKeyboardFocusWithinProperty && Trigger == AntdPopoverTrigger.Focus)
        {
            if (IsKeyboardFocusWithin) Open();
            else Schedule(false, MouseLeaveDelay);
        }
    }

    private bool IsAnchorSource(object? source)
    {
        if (source is not Visual visual) return false;
        for (Visual? node = visual; node is not null; node = node.GetVisualParent())
            if (ReferenceEquals(node, this)) return true;
        return false;
    }

    private void OnButtonClick(object? sender, RoutedEventArgs e)
    {
        if (Trigger == AntdPopoverTrigger.Click && IsAnchorSource(e.Source))
            Toggle();
    }

    private void OnAnchorPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (Trigger != AntdPopoverTrigger.Click || !IsAnchorSource(e.Source) ||
            !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        // Buttons raise Click (including keyboard activation); avoid toggling twice.
        for (var node = e.Source as Visual; node is not null && !ReferenceEquals(node, this); node = node.GetVisualParent())
            if (node is global::Avalonia.Controls.Button) return;
        Toggle();
    }

    private void Schedule(bool open, int delay)
    {
        CancelTimer();
        _opening = open;
        _timer ??= new DispatcherTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(Math.Max(1, delay));
        _timer.Tick -= OnTimer;
        _timer.Tick += OnTimer;
        _timer.Start();
    }

    private void CancelTimer()
    {
        if (_timer is null) return;
        _timer.Stop();
        _timer.Tick -= OnTimer;
    }

    private void OnTimer(object? sender, EventArgs e)
    {
        CancelTimer();
        if (_opening)
        {
            if (Trigger == AntdPopoverTrigger.Hover && IsPointerOver) Open();
        }
        else if (Trigger == AntdPopoverTrigger.Hover)
        {
            if (!IsPointerOver && _body?.IsPointerOver != true) Close();
        }
        else if (Trigger == AntdPopoverTrigger.Focus &&
                 !IsKeyboardFocusWithin && _body?.IsKeyboardFocusWithin != true)
            Close();
    }

    private void SyncPopup()
    {
        if (_updatingPopup) return;
        if (!IsOpen)
        {
            if (_flyout?.IsOpen == true) _flyout.Hide();
            return;
        }
        if (!IsEffectivelyEnabled || _detaching)
        {
            Close();
            return;
        }
        if (this.GetVisualRoot() is null) return;
        var flyout = EnsureFlyout();
        if (!flyout.IsOpen) flyout.ShowAt(this);
        if (!flyout.IsOpen) SetCurrentValue(IsOpenProperty, false);
    }

    private Flyout EnsureFlyout()
    {
        if (_flyout is not null) return _flyout;
        _heading = new ContentControl { Classes = { "antd-popover-heading" } };
        _content = new ContentControl();
        _body = new Border
        {
            Classes = { "antd-popover-surface" },
            Child = new StackPanel { Spacing = 8, Children = { _heading, _content } },
        };
        _body.PointerEntered += OnBodyEntered;
        _body.PointerExited += OnBodyExited;
        _body.PropertyChanged += OnBodyPropertyChanged;
        _body.AddHandler(KeyDownEvent, OnBodyKeyDown, RoutingStrategies.Bubble, true);
        RefreshContent();

        // Transient does not move keyboard focus away from the trigger.
        _flyout = new Flyout
        {
            Content = _body, Placement = Placement,
            ShowMode = Trigger == AntdPopoverTrigger.Click ? FlyoutShowMode.Standard : FlyoutShowMode.Transient,
        };
        _flyout.FlyoutPresenterClasses.Add("antd-dropdown");
        _flyout.Opened += OnOpened;
        _flyout.Closed += OnClosed;
        return _flyout;
    }

    private void RefreshContent()
    {
        if (_body is null || _heading is null || _content is null) return;
        _body.MaxWidth = OverlayMaxWidth;
        _body.MinWidth = Math.Min(OverlayMinWidth, OverlayMaxWidth);
        _heading.Content = Title;
        _heading.IsVisible = Title is not null && (Title is not string text || !string.IsNullOrWhiteSpace(text));
        _content.Content = PopoverContent;
        _content.ContentTemplate = PopoverContentTemplate;
    }

    private void OnBodyEntered(object? sender, PointerEventArgs e)
    {
        if (Trigger == AntdPopoverTrigger.Hover) CancelTimer();
    }

    private void OnBodyExited(object? sender, PointerEventArgs e)
    {
        if (Trigger == AntdPopoverTrigger.Hover) Schedule(false, MouseLeaveDelay);
    }

    private void OnBodyPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != IsKeyboardFocusWithinProperty || Trigger != AntdPopoverTrigger.Focus) return;
        if (_body?.IsKeyboardFocusWithin == true) CancelTimer();
        else Schedule(false, MouseLeaveDelay);
    }

    private void OnBodyKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Close();
            e.Handled = true;
        }
    }

    private void OnOpened(object? sender, EventArgs e)
    {
        if (_visible) return;
        _visible = true;
        VisibleChange?.Invoke(this, true);
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        CancelTimer();
        _updatingPopup = true;
        try { SetCurrentValue(IsOpenProperty, false); }
        finally { _updatingPopup = false; }
        if (!_visible) return;
        _visible = false;
        VisibleChange?.Invoke(this, false);
    }

    private void ReleaseFlyout()
    {
        CancelTimer();
        if (_flyout is not null)
        {
            _flyout.Hide();
            _flyout.Opened -= OnOpened;
            _flyout.Closed -= OnClosed;
            _flyout.Content = null;
        }
        if (_body is not null)
        {
            _body.PointerEntered -= OnBodyEntered;
            _body.PointerExited -= OnBodyExited;
            _body.PropertyChanged -= OnBodyPropertyChanged;
            _body.RemoveHandler(KeyDownEvent, OnBodyKeyDown);
        }
        if (_heading is not null) _heading.Content = null;
        if (_content is not null) _content.Content = null;
        _flyout = null;
        _body = null;
        _heading = null;
        _content = null;
    }
}
