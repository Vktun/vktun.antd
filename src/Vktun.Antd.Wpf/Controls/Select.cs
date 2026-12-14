using System.Collections;
using System.Collections.Specialized;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace Vktun.Antd.Wpf;

/// <summary>A searchable single- or multiple-selection picker with application-owned remote search.</summary>
[TemplatePart(Name = "PART_List", Type = typeof(ListBox))]
[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
[TemplatePart(Name = "PART_Toggle", Type = typeof(ToggleButton))]
[TemplatePart(Name = "PART_Clear", Type = typeof(ButtonBase))]
[TemplatePart(Name = "PART_Search", Type = typeof(TextBox))]
public class Select : Control
{
    private ListBox? _list;
    private Popup? _popup;
    private ToggleButton? _toggle;
    private ButtonBase? _clear;
    private TextBox? _search;
    private UIElement? _popupRoot;
    private INotifyCollectionChanged? _sourceChanges;
    private INotifyCollectionChanged? _selectionChanges;
    private SnapshotView? _visibleView;
    private SnapshotView? _committedView;

    static Select() => DefaultStyleKeyProperty.OverrideMetadata(typeof(Select),
        new FrameworkPropertyMetadata(typeof(Select)));

    /// <summary>Initializes selection and popup lifecycle.</summary>
    public Select()
    {
        Unloaded += (_, _) => SetCurrentValue(IsDropDownOpenProperty, false);
        IsEnabledChanged += (_, _) =>
        {
            if (!IsEnabled) SetCurrentValue(IsDropDownOpenProperty, false);
        };
    }

    /// <summary>Identifies the <see cref="ItemsSource"/> dependency property.</summary>
    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(Select),
            new PropertyMetadata(null, OnFilterChanged));

    /// <summary>Available options; may be replaced by an asynchronous search result.</summary>
    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>Identifies the <see cref="SelectedItem"/> dependency property.</summary>
    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(Select),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectionChanged));

    /// <summary>Committed value in single-selection mode.</summary>
    public object? SelectedItem
    {
        get => (object?)GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>Identifies the <see cref="SelectedItems"/> dependency property.</summary>
    public static readonly DependencyProperty SelectedItemsProperty =
        DependencyProperty.Register(nameof(SelectedItems), typeof(IList), typeof(Select),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectionChanged));

    /// <summary>Committed values in multiple mode; user actions publish a new list snapshot.</summary>
    public IList? SelectedItems
    {
        get => (IList?)GetValue(SelectedItemsProperty);
        set => SetValue(SelectedItemsProperty, value);
    }

    /// <summary>Identifies the <see cref="IsMultiple"/> dependency property.</summary>
    public static readonly DependencyProperty IsMultipleProperty =
        DependencyProperty.Register(nameof(IsMultiple), typeof(bool), typeof(Select),
            new PropertyMetadata(false, OnSelectionChanged));

    /// <summary>Enables multiple selection.</summary>
    public bool IsMultiple
    {
        get => (bool)GetValue(IsMultipleProperty);
        set => SetValue(IsMultipleProperty, value);
    }

    /// <summary>Identifies the <see cref="SearchText"/> dependency property.</summary>
    public static readonly DependencyProperty SearchTextProperty =
        DependencyProperty.Register(nameof(SearchText), typeof(string), typeof(Select),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnFilterChanged));

    /// <summary>Current query; bind to a view model for remote search.</summary>
    public string SearchText
    {
        get => (string)GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Identifies the <see cref="FilterLocally"/> dependency property.</summary>
    public static readonly DependencyProperty FilterLocallyProperty =
        DependencyProperty.Register(nameof(FilterLocally), typeof(bool), typeof(Select),
            new PropertyMetadata(true, OnFilterChanged));

    /// <summary>Filters the supplied options locally; disable for remote search.</summary>
    public bool FilterLocally
    {
        get => (bool)GetValue(FilterLocallyProperty);
        set => SetValue(FilterLocallyProperty, value);
    }

    /// <summary>Identifies the <see cref="ShowSearch"/> dependency property.</summary>
    public static readonly DependencyProperty ShowSearchProperty =
        DependencyProperty.Register(nameof(ShowSearch), typeof(bool), typeof(Select),
            new PropertyMetadata(true));

    /// <summary>Displays the search input.</summary>
    public bool ShowSearch
    {
        get => (bool)GetValue(ShowSearchProperty);
        set => SetValue(ShowSearchProperty, value);
    }

    /// <summary>Identifies the <see cref="DisplayMemberPath"/> dependency property.</summary>
    public static readonly DependencyProperty DisplayMemberPathProperty =
        DependencyProperty.Register(nameof(DisplayMemberPath), typeof(string), typeof(Select),
            new PropertyMetadata(string.Empty, OnFilterChanged));

    /// <summary>Property path used for option display and local matching.</summary>
    public string DisplayMemberPath
    {
        get => (string)GetValue(DisplayMemberPathProperty);
        set => SetValue(DisplayMemberPathProperty, value);
    }

    /// <summary>Identifies the optional disabled-member path.</summary>
    public static readonly DependencyProperty DisabledMemberPathProperty =
        DependencyProperty.Register(nameof(DisabledMemberPath), typeof(string), typeof(Select),
            new PropertyMetadata(string.Empty));

    /// <summary>Boolean option property indicating that the option cannot be selected.</summary>
    public string DisabledMemberPath
    {
        get => (string)GetValue(DisabledMemberPathProperty);
        set => SetValue(DisabledMemberPathProperty, value);
    }

    /// <summary>Identifies the <see cref="ItemTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty ItemTemplateProperty =
        DependencyProperty.Register(nameof(ItemTemplate), typeof(DataTemplate), typeof(Select),
            new PropertyMetadata(null));

    /// <summary>Optional option template.</summary>
    public DataTemplate? ItemTemplate
    {
        get => (DataTemplate?)GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>Identifies the <see cref="Placeholder"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(Select),
            new PropertyMetadata("请选择"));

    /// <summary>Text shown when selection is empty.</summary>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Identifies the <see cref="AllowClear"/> dependency property.</summary>
    public static readonly DependencyProperty AllowClearProperty =
        DependencyProperty.Register(nameof(AllowClear), typeof(bool), typeof(Select),
            new PropertyMetadata(true));

    /// <summary>Displays the clear action.</summary>
    public bool AllowClear
    {
        get => (bool)GetValue(AllowClearProperty);
        set => SetValue(AllowClearProperty, value);
    }

    /// <summary>Identifies the <see cref="Loading"/> dependency property.</summary>
    public static readonly DependencyProperty LoadingProperty =
        DependencyProperty.Register(nameof(Loading), typeof(bool), typeof(Select),
            new PropertyMetadata(false));

    /// <summary>Shows a loading state supplied by the view model.</summary>
    public bool Loading
    {
        get => (bool)GetValue(LoadingProperty);
        set => SetValue(LoadingProperty, value);
    }

    /// <summary>Identifies the <see cref="IsDropDownOpen"/> dependency property.</summary>
    public static readonly DependencyProperty IsDropDownOpenProperty =
        DependencyProperty.Register(nameof(IsDropDownOpen), typeof(bool), typeof(Select),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    /// <summary>Popup open state.</summary>
    public bool IsDropDownOpen
    {
        get => (bool)GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    /// <summary>Identifies the <see cref="MaxDropDownHeight"/> dependency property.</summary>
    public static readonly DependencyProperty MaxDropDownHeightProperty =
        DependencyProperty.Register(nameof(MaxDropDownHeight), typeof(double), typeof(Select),
            new PropertyMetadata(320d), value => value is double height && double.IsFinite(height) && height > 0);

    /// <summary>Maximum height of the option list.</summary>
    public double MaxDropDownHeight
    {
        get => (double)GetValue(MaxDropDownHeightProperty);
        set => SetValue(MaxDropDownHeightProperty, value);
    }

    /// <summary>Identifies the <see cref="EmptyText"/> dependency property.</summary>
    public static readonly DependencyProperty EmptyTextProperty =
        DependencyProperty.Register(nameof(EmptyText), typeof(string), typeof(Select),
            new PropertyMetadata("暂无选项"));

    /// <summary>Text shown when no options match.</summary>
    public string EmptyText
    {
        get => (string)GetValue(EmptyTextProperty);
        set => SetValue(EmptyTextProperty, value);
    }

    private static readonly DependencyPropertyKey VisibleItemsPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(VisibleItems), typeof(IEnumerable), typeof(Select),
            new PropertyMetadata(Array.Empty<object>()));

    /// <summary>Identifies the filtered options.</summary>
    public static readonly DependencyProperty VisibleItemsProperty = VisibleItemsPropertyKey.DependencyProperty;

    /// <summary>Gets the options for the current query.</summary>
    public IEnumerable VisibleItems => (IEnumerable)GetValue(VisibleItemsProperty);

    private static readonly DependencyPropertyKey CommittedItemsPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(CommittedItems), typeof(IReadOnlyList<object>), typeof(Select),
            new PropertyMetadata(Array.AsReadOnly(Array.Empty<object>())));

    /// <summary>Identifies the current selection snapshot.</summary>
    public static readonly DependencyProperty CommittedItemsProperty = CommittedItemsPropertyKey.DependencyProperty;

    /// <summary>Gets committed selections independent of filtered options.</summary>
    public IReadOnlyList<object> CommittedItems => (IReadOnlyList<object>)GetValue(CommittedItemsProperty);

    /// <summary>Stable collection view for option-list templates; the public VisibleItems snapshot remains independent.</summary>
    public ICollectionView VisibleItemsView => (_visibleView ??= new SnapshotView(VisibleItems.Cast<object>())).View;

    /// <summary>Stable collection view for selected-item templates; CommittedItems remains an independent snapshot.</summary>
    public ICollectionView CommittedItemsView => (_committedView ??= new SnapshotView(CommittedItems)).View;

    // A fresh enumerable per query would make the ItemsControl acquire another
    // default CollectionView. Keep one view per template source, reset only its
    // items, and preserve the existing snapshot dependency-property contract.
    private sealed class SnapshotView
    {
        private readonly ResettableItems _items = new();
        public ListCollectionView View { get; }

        public SnapshotView(IEnumerable<object> initial)
        {
            _items.Replace(initial);
            View = new ListCollectionView(_items);
        }

        public void Replace(IEnumerable<object> values) => _items.Replace(values);
    }

    private sealed class ResettableItems : ObservableCollection<object>
    {
        public void Replace(IEnumerable<object> values)
        {
            CheckReentrancy();
            Items.Clear();
            foreach (var value in values) Items.Add(value);
            OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
            OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }
    }

    private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var select = (Select)d;
        if (e.Property == ItemsSourceProperty)
        {
            if (select._sourceChanges is not null)
                CollectionChangedEventManager.RemoveHandler(select._sourceChanges, select.OnSourceChanged);
            select._sourceChanges = e.NewValue as INotifyCollectionChanged;
            if (select._sourceChanges is not null)
                CollectionChangedEventManager.AddHandler(select._sourceChanges, select.OnSourceChanged);
        }
        select.RefreshOptions();
    }

    private static void OnSelectionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var select = (Select)d;
        if (e.Property == SelectedItemsProperty)
        {
            if (select._selectionChanges is not null)
                CollectionChangedEventManager.RemoveHandler(select._selectionChanges, select.OnCollectionSelectionChanged);
            select._selectionChanges = e.NewValue as INotifyCollectionChanged;
            if (select._selectionChanges is not null)
                CollectionChangedEventManager.AddHandler(select._selectionChanges, select.OnCollectionSelectionChanged);
        }
        select.RefreshSelection();
    }

    private void OnSourceChanged(object? sender, NotifyCollectionChangedEventArgs e) => RefreshOptions();
    private void OnCollectionSelectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => RefreshSelection();

    private void RefreshOptions()
    {
        var snapshot = AntdSelectLogic.Filter(ItemsSource, SearchText, FilterLocally, DisplayMemberPath);
        SetValue(VisibleItemsPropertyKey, snapshot);
        _visibleView?.Replace(snapshot);
    }

    private void RefreshSelection()
    {
        var snapshot = AntdSelectLogic.Snapshot(IsMultiple, SelectedItem, SelectedItems);
        SetValue(CommittedItemsPropertyKey, snapshot);
        _committedView?.Replace(snapshot);
    }

    internal static string GetDisplayText(object item, string? path) =>
        AntdSelectLogic.DisplayText(item, path);

    /// <summary>Clears the selection without replacing a data binding.</summary>
    public void ClearSelection()
    {
        if (IsMultiple)
            SetCurrentValue(SelectedItemsProperty, new object[0]);
        else
            SetCurrentValue(SelectedItemProperty, null);
    }

    /// <summary>Commits a single value or toggles a value in multiple mode.</summary>
    public void CommitItem(object? item)
    {
        if (item == DependencyProperty.UnsetValue || Loading || !IsEnabled ||
            !AntdSelectLogic.TryResolveOption(ItemsSource, item, DisabledMemberPath, out var resolved)) return;
        item = resolved!;

        if (!IsMultiple)
        {
            SetCurrentValue(SelectedItemProperty, item);
            CloseAndFocus();
            return;
        }

        SetCurrentValue(SelectedItemsProperty, AntdSelectLogic.ToggleSnapshot(CommittedItems, item));
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        if (_list is not null) _list.PreviewMouseLeftButtonUp -= OnListMouseUp;
        if (_popup is not null) _popup.Opened -= OnPopupOpened;
        if (_clear is not null) _clear.Click -= OnClearClick;
        if (_popupRoot is not null) _popupRoot.PreviewKeyDown -= OnPopupKeyDown;

        base.OnApplyTemplate();
        _list = GetTemplateChild("PART_List") as ListBox;
        _popup = GetTemplateChild("PART_Popup") as Popup;
        _toggle = GetTemplateChild("PART_Toggle") as ToggleButton;
        _clear = GetTemplateChild("PART_Clear") as ButtonBase;
        _search = GetTemplateChild("PART_Search") as TextBox;
        _popupRoot = _popup?.Child;
        if (_list is not null) _list.PreviewMouseLeftButtonUp += OnListMouseUp;
        if (_popup is not null) _popup.Opened += OnPopupOpened;
        if (_clear is not null) _clear.Click += OnClearClick;
        if (_popupRoot is not null) _popupRoot.PreviewKeyDown += OnPopupKeyDown;
    }

    private void OnClearClick(object sender, RoutedEventArgs e) => ClearSelection();

    private void OnPopupOpened(object? sender, EventArgs e) =>
        Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
        {
            if (!IsDropDownOpen || !IsLoaded) return;
            if (ShowSearch && _search is not null) _search.Focus();
            else _list?.Focus();
        }));

    private void OnListMouseUp(object sender, MouseButtonEventArgs e)
    {
        for (var current = e.OriginalSource as DependencyObject; current is not null; current = GetParent(current))
        {
            if (current is ListBoxItem container && _list is { } list &&
                ReferenceEquals(ItemsControl.ItemsControlFromItemContainer(container), list))
            {
                if (container.IsEnabled)
                    CommitItem(list.ItemContainerGenerator.ItemFromContainer(container));
                return;
            }
            if (current is ButtonBase || current == _list) return;
        }
    }

    private static DependencyObject? GetParent(DependencyObject current) =>
        current is Visual or Visual3D ? VisualTreeHelper.GetParent(current)
        : current is FrameworkContentElement element ? element.Parent ?? ContentOperations.GetParent(element)
        : current is ContentElement content ? ContentOperations.GetParent(content)
        : LogicalTreeHelper.GetParent(current);

    private void OnPopupKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { CloseAndFocus(); e.Handled = true; }
        else if (e.Key == Key.Down && _search?.IsKeyboardFocusWithin == true && _list is { Items.Count: > 0 } list)
        {
            list.SelectedIndex = Math.Max(0, list.SelectedIndex);
            list.ScrollIntoView(list.SelectedItem);
            list.UpdateLayout();
            if (list.ItemContainerGenerator.ContainerFromIndex(list.SelectedIndex) is ListBoxItem option)
                option.Focus();
            else list.Focus();
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && _list?.IsKeyboardFocusWithin == true)
        {
            CommitItem(_list.SelectedItem);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (!e.Handled && (e.Key == Key.F4 || (e.Key == Key.System && e.SystemKey == Key.Down && Keyboard.Modifiers.HasFlag(ModifierKeys.Alt))))
        {
            SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen);
            e.Handled = true;
        }
        else if (!e.Handled && e.Key == Key.Escape && IsDropDownOpen)
        {
            CloseAndFocus();
            e.Handled = true;
        }
    }

    private void CloseAndFocus()
    {
        SetCurrentValue(IsDropDownOpenProperty, false);
        _toggle?.Focus();
    }
}
