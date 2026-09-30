using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;

namespace Vktun.Antd.Wpf;

public class DropdownItem : HeaderedContentControl
{
    static DropdownItem()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DropdownItem),
            new FrameworkPropertyMetadata(typeof(DropdownItem)));
    }

    public static readonly DependencyProperty KeyProperty =
        DependencyProperty.Register(nameof(Key), typeof(string), typeof(DropdownItem),
            new PropertyMetadata(null));

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(object), typeof(DropdownItem),
            new PropertyMetadata(null));

    public static readonly DependencyProperty IsDisabledProperty =
        DependencyProperty.Register(nameof(IsDisabled), typeof(bool), typeof(DropdownItem),
            new PropertyMetadata(false));

    public static readonly DependencyProperty IsDividerProperty =
        DependencyProperty.Register(nameof(IsDivider), typeof(bool), typeof(DropdownItem),
            new PropertyMetadata(false));

    public static readonly DependencyProperty DangerProperty =
        DependencyProperty.Register(nameof(Danger), typeof(bool), typeof(DropdownItem),
            new PropertyMetadata(false));

    public static readonly RoutedEvent ClickEvent =
        EventManager.RegisterRoutedEvent("Click", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(DropdownItem));

    public string? Key
    {
        get => (string?)GetValue(KeyProperty);
        set => SetValue(KeyProperty, value);
    }

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public bool IsDisabled
    {
        get => (bool)GetValue(IsDisabledProperty);
        set => SetValue(IsDisabledProperty, value);
    }

    public bool IsDivider
    {
        get => (bool)GetValue(IsDividerProperty);
        set => SetValue(IsDividerProperty, value);
    }

    public bool Danger
    {
        get => (bool)GetValue(DangerProperty);
        set => SetValue(DangerProperty, value);
    }

    public event RoutedEventHandler Click
    {
        add => AddHandler(ClickEvent, value);
        remove => RemoveHandler(ClickEvent, value);
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (IsDisabled || IsDivider)
        {
            e.Handled = true;
            return;
        }

        base.OnMouseLeftButtonDown(e);
        RaiseEvent(new RoutedEventArgs(ClickEvent, this));
    }
}

[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
public class Dropdown : ContentControl, IDropdownInteractionOwner
{
    private readonly DropdownInteraction _interaction;

    static Dropdown()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Dropdown),
            new FrameworkPropertyMetadata(typeof(Dropdown)));
    }

    public Dropdown()
    {
        _interaction = new DropdownInteraction(this);
    }

    FrameworkElement IDropdownInteractionOwner.Element => this;

    AntdDropdownTrigger IDropdownInteractionOwner.Trigger => Trigger;

    bool IDropdownInteractionOwner.Disabled => Disabled;

    bool IDropdownInteractionOwner.IsOpen => IsOpen;

    RoutedEvent IDropdownInteractionOwner.ItemClickEvent => ItemClickEvent;

    RoutedEvent IDropdownInteractionOwner.VisibleChangeEvent => VisibleChangeEvent;

    void IDropdownInteractionOwner.SetIsOpen(bool value) => SetCurrentValue(IsOpenProperty, value);

    public static readonly DependencyProperty MenuProperty =
        DependencyProperty.Register(nameof(Menu), typeof(DropdownMenu), typeof(Dropdown),
            new PropertyMetadata(null, OnMenuChanged));

    public static readonly DependencyProperty PlacementProperty =
        DependencyProperty.Register(nameof(Placement), typeof(PlacementMode), typeof(Dropdown),
            new PropertyMetadata(PlacementMode.Bottom));

    public static readonly DependencyProperty TriggerProperty =
        DependencyProperty.Register(nameof(Trigger), typeof(AntdDropdownTrigger), typeof(Dropdown),
            new PropertyMetadata(AntdDropdownTrigger.Hover));

    public static readonly DependencyProperty IsOpenProperty =
        DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(Dropdown),
            new PropertyMetadata(false, OnIsOpenChanged));

    public static readonly DependencyProperty ArrowProperty =
        DependencyProperty.Register(nameof(Arrow), typeof(bool), typeof(Dropdown),
            new PropertyMetadata(false));

    public static readonly DependencyProperty DisabledProperty =
        DependencyProperty.Register(nameof(Disabled), typeof(bool), typeof(Dropdown),
            new PropertyMetadata(false));

    public static readonly DependencyProperty DestroyPopupOnHideProperty =
        DependencyProperty.Register(nameof(DestroyPopupOnHide), typeof(bool), typeof(Dropdown),
            new PropertyMetadata(true));

    public static readonly DependencyProperty GetPopupContainerProperty =
        DependencyProperty.Register(nameof(GetPopupContainer), typeof(FrameworkElement), typeof(Dropdown),
            new PropertyMetadata(null));

    public static readonly DependencyProperty OverlayStyleProperty =
        DependencyProperty.Register(nameof(OverlayStyle), typeof(Style), typeof(Dropdown),
            new PropertyMetadata(null));

    public static readonly DependencyProperty OverlayClassNameProperty =
        DependencyProperty.Register(nameof(OverlayClassName), typeof(string), typeof(Dropdown),
            new PropertyMetadata(null));

    public static readonly RoutedEvent VisibleChangeEvent =
        EventManager.RegisterRoutedEvent("VisibleChange", RoutingStrategy.Bubble,
            typeof(DropdownVisibleChangeRoutedEventHandler), typeof(Dropdown));

    public static readonly RoutedEvent ItemClickEvent =
        EventManager.RegisterRoutedEvent("ItemClick", RoutingStrategy.Bubble,
            typeof(DropdownItemClickRoutedEventHandler), typeof(Dropdown));

    public DropdownMenu? Menu
    {
        get => (DropdownMenu?)GetValue(MenuProperty);
        set => SetValue(MenuProperty, value);
    }

    public PlacementMode Placement
    {
        get => (PlacementMode)GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    public AntdDropdownTrigger Trigger
    {
        get => (AntdDropdownTrigger)GetValue(TriggerProperty);
        set => SetValue(TriggerProperty, value);
    }

    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public bool Arrow
    {
        get => (bool)GetValue(ArrowProperty);
        set => SetValue(ArrowProperty, value);
    }

    public bool Disabled
    {
        get => (bool)GetValue(DisabledProperty);
        set => SetValue(DisabledProperty, value);
    }

    public bool DestroyPopupOnHide
    {
        get => (bool)GetValue(DestroyPopupOnHideProperty);
        set => SetValue(DestroyPopupOnHideProperty, value);
    }

    public FrameworkElement? GetPopupContainer
    {
        get => (FrameworkElement?)GetValue(GetPopupContainerProperty);
        set => SetValue(GetPopupContainerProperty, value);
    }

    public Style? OverlayStyle
    {
        get => (Style?)GetValue(OverlayStyleProperty);
        set => SetValue(OverlayStyleProperty, value);
    }

    public string? OverlayClassName
    {
        get => (string?)GetValue(OverlayClassNameProperty);
        set => SetValue(OverlayClassNameProperty, value);
    }

    public event DropdownVisibleChangeRoutedEventHandler VisibleChange
    {
        add => AddHandler(VisibleChangeEvent, value);
        remove => RemoveHandler(VisibleChangeEvent, value);
    }

    public event DropdownItemClickRoutedEventHandler ItemClick
    {
        add => AddHandler(ItemClickEvent, value);
        remove => RemoveHandler(ItemClickEvent, value);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _interaction.ApplyTemplate(this);
    }

    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        _interaction.HandleMouseEnter();
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        _interaction.HandleMouseLeave();
    }

    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseLeftButtonDown(e);

        if (Disabled) return;

        if (Trigger == AntdDropdownTrigger.Click)
        {
            if (_interaction.IsClosing) return;
            e.Handled = true;
            var targetIsOpen = !IsOpen;
            Dispatcher.BeginInvoke(() =>
            {
                SetCurrentValue(IsOpenProperty, targetIsOpen);
            }, DispatcherPriority.Input);
        }
    }

    protected override void OnPreviewMouseRightButtonDown(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseRightButtonDown(e);
        _interaction.ToggleForContextMenu(e);
    }

    private static void OnMenuChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((Dropdown)d)._interaction.HandleMenuChanged(e.OldValue as DropdownMenu, e.NewValue as DropdownMenu);
    }

    private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((Dropdown)d)._interaction.HandleIsOpenChanged((bool)e.NewValue);
    }

    public void Show()
    {
        IsOpen = true;
    }

    public void Hide()
    {
        IsOpen = false;
    }
}

public class DropdownMenu : ItemsControl
{
    static DropdownMenu()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DropdownMenu),
            new FrameworkPropertyMetadata(typeof(DropdownMenu)));
    }

    public static readonly DependencyProperty SelectedKeyProperty =
        DependencyProperty.Register(nameof(SelectedKey), typeof(string), typeof(DropdownMenu),
            new PropertyMetadata(null));

    public static readonly DependencyProperty SelectableProperty =
        DependencyProperty.Register(nameof(Selectable), typeof(bool), typeof(DropdownMenu),
            new PropertyMetadata(false));

    public static readonly DependencyProperty MultipleProperty =
        DependencyProperty.Register(nameof(Multiple), typeof(bool), typeof(DropdownMenu),
            new PropertyMetadata(false));

    public string? SelectedKey
    {
        get => (string?)GetValue(SelectedKeyProperty);
        set => SetValue(SelectedKeyProperty, value);
    }

    public bool Selectable
    {
        get => (bool)GetValue(SelectableProperty);
        set => SetValue(SelectableProperty, value);
    }

    public bool Multiple
    {
        get => (bool)GetValue(MultipleProperty);
        set => SetValue(MultipleProperty, value);
    }
}

[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
public class DropdownButton : Button, IDropdownInteractionOwner
{
    private readonly DropdownInteraction _interaction;

    static DropdownButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DropdownButton),
            new FrameworkPropertyMetadata(typeof(DropdownButton)));
    }

    public DropdownButton()
    {
        _interaction = new DropdownInteraction(this);
    }

    FrameworkElement IDropdownInteractionOwner.Element => this;

    AntdDropdownTrigger IDropdownInteractionOwner.Trigger => Trigger;

    bool IDropdownInteractionOwner.Disabled => Disabled;

    bool IDropdownInteractionOwner.IsOpen => IsOpen;

    RoutedEvent IDropdownInteractionOwner.ItemClickEvent => ItemClickEvent;

    RoutedEvent IDropdownInteractionOwner.VisibleChangeEvent => VisibleChangeEvent;

    void IDropdownInteractionOwner.SetIsOpen(bool value) => SetCurrentValue(IsOpenProperty, value);

    public static readonly DependencyProperty MenuProperty =
        DependencyProperty.Register(nameof(Menu), typeof(DropdownMenu), typeof(DropdownButton),
            new PropertyMetadata(null, OnMenuChanged));

    public static readonly DependencyProperty PlacementProperty =
        DependencyProperty.Register(nameof(Placement), typeof(PlacementMode), typeof(DropdownButton),
            new PropertyMetadata(PlacementMode.Bottom));

    public static readonly DependencyProperty TriggerProperty =
        DependencyProperty.Register(nameof(Trigger), typeof(AntdDropdownTrigger), typeof(DropdownButton),
            new PropertyMetadata(AntdDropdownTrigger.Hover));

    public static readonly DependencyProperty IsOpenProperty =
        DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(DropdownButton),
            new PropertyMetadata(false, OnIsOpenChanged));

    public new static readonly DependencyProperty TypeProperty =
        DependencyProperty.Register(nameof(Type), typeof(AntdButtonType), typeof(DropdownButton),
            new PropertyMetadata(AntdButtonType.Default));

    public new static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(AntdControlSize), typeof(DropdownButton),
            new PropertyMetadata(AntdControlSize.Middle));

    public static readonly DependencyProperty ArrowProperty =
        DependencyProperty.Register(nameof(Arrow), typeof(bool), typeof(DropdownButton),
            new PropertyMetadata(false));

    public static readonly DependencyProperty DisabledProperty =
        DependencyProperty.Register(nameof(Disabled), typeof(bool), typeof(DropdownButton),
            new PropertyMetadata(false));

    public new static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(object), typeof(DropdownButton),
            new PropertyMetadata(null));

    public static readonly RoutedEvent VisibleChangeEvent =
        EventManager.RegisterRoutedEvent("VisibleChange", RoutingStrategy.Bubble,
            typeof(DropdownVisibleChangeRoutedEventHandler), typeof(DropdownButton));

    public static readonly RoutedEvent ItemClickEvent =
        EventManager.RegisterRoutedEvent("ItemClick", RoutingStrategy.Bubble,
            typeof(DropdownItemClickRoutedEventHandler), typeof(DropdownButton));

    public DropdownMenu? Menu
    {
        get => (DropdownMenu?)GetValue(MenuProperty);
        set => SetValue(MenuProperty, value);
    }

    public PlacementMode Placement
    {
        get => (PlacementMode)GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    public AntdDropdownTrigger Trigger
    {
        get => (AntdDropdownTrigger)GetValue(TriggerProperty);
        set => SetValue(TriggerProperty, value);
    }

    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public new AntdButtonType Type
    {
        get => (AntdButtonType)GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    public new AntdControlSize Size
    {
        get => (AntdControlSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public bool Arrow
    {
        get => (bool)GetValue(ArrowProperty);
        set => SetValue(ArrowProperty, value);
    }

    public bool Disabled
    {
        get => (bool)GetValue(DisabledProperty);
        set => SetValue(DisabledProperty, value);
    }

    public new object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public event DropdownVisibleChangeRoutedEventHandler VisibleChange
    {
        add => AddHandler(VisibleChangeEvent, value);
        remove => RemoveHandler(VisibleChangeEvent, value);
    }

    public event DropdownItemClickRoutedEventHandler ItemClick
    {
        add => AddHandler(ItemClickEvent, value);
        remove => RemoveHandler(ItemClickEvent, value);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _interaction.ApplyTemplate(this);
    }

    protected override void OnClick()
    {
        if (Disabled) return;

        if (Trigger == AntdDropdownTrigger.Click)
        {
            if (_interaction.IsClosing) return;
            SetCurrentValue(IsOpenProperty, !IsOpen);
        }
    }

    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        _interaction.HandleMouseEnter();
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        _interaction.HandleMouseLeave();
    }

    protected override void OnPreviewMouseRightButtonDown(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseRightButtonDown(e);
        _interaction.ToggleForContextMenu(e);
    }

    private static void OnMenuChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((DropdownButton)d)._interaction.HandleMenuChanged(e.OldValue as DropdownMenu, e.NewValue as DropdownMenu);
    }

    private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((DropdownButton)d)._interaction.HandleIsOpenChanged((bool)e.NewValue);
    }
}

public delegate void DropdownVisibleChangeRoutedEventHandler(object sender, DropdownVisibleChangeRoutedEventArgs e);

public delegate void DropdownItemClickRoutedEventHandler(object sender, DropdownItemClickRoutedEventArgs e);

public class DropdownVisibleChangeRoutedEventArgs : RoutedEventArgs
{
    public bool Visible { get; }

    public DropdownVisibleChangeRoutedEventArgs(RoutedEvent routedEvent, object source, bool visible)
        : base(routedEvent, source)
    {
        Visible = visible;
    }
}

public class DropdownItemClickRoutedEventArgs : RoutedEventArgs
{
    public DropdownItem? Item { get; }

    public string? Key { get; }

    public DropdownItemClickRoutedEventArgs(RoutedEvent routedEvent, object source, DropdownItem? item)
        : base(routedEvent, source)
    {
        Item = item;
        Key = item?.Key;
    }
}

public static class DropdownAssist
{
    public static readonly DependencyProperty ArrowIconProperty =
        DependencyProperty.RegisterAttached("ArrowIcon", typeof(object), typeof(DropdownAssist),
            new PropertyMetadata(null));

    public static object? GetArrowIcon(DependencyObject obj)
    {
        return obj.GetValue(ArrowIconProperty);
    }

    public static void SetArrowIcon(DependencyObject obj, object? value)
    {
        obj.SetValue(ArrowIconProperty, value);
    }
}
