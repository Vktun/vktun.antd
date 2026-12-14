using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using Avalonia.Threading;
using Avalonia.Interactivity;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A small confirmation bubble shown over its content when pressed.
/// </summary>
public class Popconfirm : ContentControl
{
    public static readonly StyledProperty<object?> TitleProperty =
        AntdProperty.Register<Popconfirm, object?>(nameof(Title));

    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<Popconfirm, bool>(nameof(IsOpen), defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<string> OkTextProperty =
        AntdProperty.Register<Popconfirm, string>(nameof(OkText), "OK");

    public static readonly StyledProperty<string> CancelTextProperty =
        AntdProperty.Register<Popconfirm, string>(nameof(CancelText), "Cancel");

    public static readonly StyledProperty<global::Avalonia.Controls.PlacementMode> PlacementProperty =
        AntdProperty.Register<Popconfirm, global::Avalonia.Controls.PlacementMode>(nameof(Placement), global::Avalonia.Controls.PlacementMode.Top);

    /// <summary>
    /// Occurs when the confirm action is chosen.
    /// </summary>
    public event EventHandler? Confirm;

    /// <summary>
    /// Occurs when the cancel action is chosen or the popup is dismissed.
    /// </summary>
    public event EventHandler? Cancel;

    private AnchoredFlyoutSession? _session;
    private bool _detaching;
    private bool _syncing;
    private bool _explicitClose;

    private AnchoredFlyoutSession Session => _session ??= new(this, CreateFlyout, OnVisibilityChanged);

    public Popconfirm()
    {
        AddHandler(global::Avalonia.Controls.Button.ClickEvent, OnButtonClick, RoutingStrategies.Bubble, true);
        AddHandler(PointerPressedEvent, OnAnchorPressed, RoutingStrategies.Bubble, true);
    }

    /// <summary>Occurs when the popup actually opens or closes.</summary>
    public event EventHandler<bool>? VisibleChange;

    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public string OkText
    {
        get => GetValue(OkTextProperty);
        set => SetValue(OkTextProperty, value);
    }

    public string CancelText
    {
        get => GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    public global::Avalonia.Controls.PlacementMode Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    /// <summary>Opens the popup; an imperative call while detached remains a no-op.</summary>
    public void Open()
    {
        if (IsEffectivelyEnabled && this.GetVisualRoot() is not null)
            SetCurrentValue(IsOpenProperty, true);
    }

    /// <summary>Closes the confirmation popup without raising a decision event.</summary>
    public void Close()
    {
        _explicitClose = true;
        try { SetCurrentValue(IsOpenProperty, false); }
        finally { _explicitClose = false; }
    }

    /// <summary>Raises the explicit confirm event and closes the popup.</summary>
    public void RaiseConfirm()
    {
        Close();
        Confirm?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raises the explicit cancel event and closes the popup.</summary>
    public void RaiseCancel()
    {
        Close();
        Cancel?.Invoke(this, EventArgs.Empty);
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
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && IsAnchorSource(e.Source, true))
            Toggle();
    }

    private void OnButtonClick(object? sender, RoutedEventArgs e)
    {
        if (IsAnchorSource(e.Source, false)) Toggle();
    }

    private void Toggle()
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
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var p = change.Property;
        if (p == IsOpenProperty) SyncPopup();
        else if (p == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled) Close();
        else if ((p == TitleProperty || p == OkTextProperty || p == CancelTextProperty) &&
                 _session?.Current is { } flyout)
            flyout.Content = BuildPopupContent();
        else if (p == PlacementProperty && _session?.Current is { } current)
            current.Placement = Placement;
    }

    private void SyncPopup()
    {
        if (_syncing) return;
        if (!IsOpen)
        {
            // A bound false is also a programmatic close, not a cancel action.
            bool wasExplicit = _explicitClose;
            _explicitClose = true;
            try { _session?.Hide(); }
            finally { _explicitClose = wasExplicit; }
            return;
        }
        if (_detaching || !IsEffectivelyEnabled)
        {
            Close();
            return;
        }
        if (this.GetVisualRoot() is null) return;
        if (!Session.Show() && IsOpen) Close();
    }

    private Flyout CreateFlyout()
    {
        var flyout = new Flyout
        {
            Content = BuildPopupContent(),
            Placement = Placement,
            ShowMode = FlyoutShowMode.Standard,
        };
        flyout.FlyoutPresenterClasses.Add("antd-dropdown");
        return flyout;
    }

    private void OnVisibilityChanged(bool visible)
    {
        bool dismissed = !visible && !_explicitClose && !_detaching;
        if (!visible)
        {
            _syncing = true;
            try { SetCurrentValue(IsOpenProperty, false); }
            finally { _syncing = false; }
        }
        VisibleChange?.Invoke(this, visible);
        if (dismissed) Cancel?.Invoke(this, EventArgs.Empty);
    }

    private Control BuildPopupContent()
    {
        var cancelButton = new Button { Content = CancelText, MinWidth = 72, MinHeight = 28 };
        cancelButton.Click += (_, _) => RaiseCancel();

        var okButton = new Button { Content = OkText, MinWidth = 72, MinHeight = 28, Type = AntdButtonType.Primary };
        okButton.Click += (_, _) => RaiseConfirm();

        var actions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Right,
            Children =
            {
                cancelButton,
                okButton,
            },
        };

        var title = new TextBlock
        {
            Text = Title?.ToString() ?? string.Empty,
            TextWrapping = TextWrapping.Wrap,
        };
        title.Bind(TextBlock.ForegroundProperty, new global::Avalonia.Markup.Xaml.MarkupExtensions.DynamicResourceExtension(AntdResourceKeys.BrushText));

        var popup = new StackPanel
        {
            Spacing = 12,
            MinWidth = 220,
            Margin = new Thickness(4),
            Children =
            {
                title,
                actions,
            },
        };
        return popup;
    }
}
