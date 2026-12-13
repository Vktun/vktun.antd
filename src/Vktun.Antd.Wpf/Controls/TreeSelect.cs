using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace Vktun.Antd.Wpf;

/// <summary>
/// A single-selection hierarchical picker. ItemsSource and SearchText can be
/// bound to application-owned data and filtering logic.
/// </summary>
[TemplatePart(Name = "PART_Tree", Type = typeof(Tree))]
[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
[TemplatePart(Name = "PART_Toggle", Type = typeof(ToggleButton))]
[TemplatePart(Name = "PART_Clear", Type = typeof(ButtonBase))]
[TemplatePart(Name = "PART_Search", Type = typeof(TextBox))]
public class TreeSelect : Control
{
    private Tree? _tree;
    private Popup? _popup;
    private ToggleButton? _toggle;
    private ButtonBase? _clear;
    private TextBox? _search;
    private UIElement? _popupRoot;

    static TreeSelect()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(TreeSelect), new FrameworkPropertyMetadata(typeof(TreeSelect)));
    }

    /// <summary>Creates a picker that closes on unload or disable.</summary>
    public TreeSelect()
    {
        Unloaded += (_, _) => SetCurrentValue(IsDropDownOpenProperty, false);
        IsEnabledChanged += (_, _) =>
        {
            if (!IsEnabled)
                SetCurrentValue(IsDropDownOpenProperty, false);
        };
    }

    /// <summary>Identifies the <see cref="ItemsSource"/> dependency property.</summary>
    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(TreeSelect),
            new PropertyMetadata(null));

    /// <summary>Gets or sets the root nodes.</summary>
    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>Identifies the <see cref="ItemTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty ItemTemplateProperty =
        DependencyProperty.Register(nameof(ItemTemplate), typeof(DataTemplate), typeof(TreeSelect),
            new PropertyMetadata(null));

    /// <summary>Gets or sets the hierarchical data template for nodes.</summary>
    public DataTemplate? ItemTemplate
    {
        get => (DataTemplate?)GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>Identifies the <see cref="ItemContainerStyle"/> dependency property.</summary>
    public static readonly DependencyProperty ItemContainerStyleProperty =
        DependencyProperty.Register(nameof(ItemContainerStyle), typeof(Style), typeof(TreeSelect),
            new PropertyMetadata(null));

    /// <summary>Gets or sets the style for generated node containers.</summary>
    public Style? ItemContainerStyle
    {
        get => (Style?)GetValue(ItemContainerStyleProperty);
        set => SetValue(ItemContainerStyleProperty, value);
    }

    /// <summary>Identifies the <see cref="SelectionTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty SelectionTemplateProperty =
        DependencyProperty.Register(nameof(SelectionTemplate), typeof(DataTemplate), typeof(TreeSelect),
            new PropertyMetadata(null));

    /// <summary>Gets or sets the selected item display template.</summary>
    public DataTemplate? SelectionTemplate
    {
        get => (DataTemplate?)GetValue(SelectionTemplateProperty);
        set => SetValue(SelectionTemplateProperty, value);
    }

    /// <summary>Identifies the <see cref="SelectedItem"/> dependency property.</summary>
    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(TreeSelect),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedItemChanged));

    /// <summary>Gets or sets the committed selected data item.</summary>
    public object? SelectedItem
    {
        get => (object?)GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>Identifies the <see cref="IsDropDownOpen"/> dependency property.</summary>
    public static readonly DependencyProperty IsDropDownOpenProperty =
        DependencyProperty.Register(nameof(IsDropDownOpen), typeof(bool), typeof(TreeSelect),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    /// <summary>Gets or sets whether the popup is open.</summary>
    public bool IsDropDownOpen
    {
        get => (bool)GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    /// <summary>Identifies the <see cref="Placeholder"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(TreeSelect),
            new PropertyMetadata("请选择"));

    /// <summary>Gets or sets the text shown when no item is selected.</summary>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Identifies the <see cref="AllowClear"/> dependency property.</summary>
    public static readonly DependencyProperty AllowClearProperty =
        DependencyProperty.Register(nameof(AllowClear), typeof(bool), typeof(TreeSelect),
            new PropertyMetadata(true));

    /// <summary>Gets or sets whether the selection can be cleared.</summary>
    public bool AllowClear
    {
        get => (bool)GetValue(AllowClearProperty);
        set => SetValue(AllowClearProperty, value);
    }

    /// <summary>Identifies the <see cref="ShowSearch"/> dependency property.</summary>
    public static readonly DependencyProperty ShowSearchProperty =
        DependencyProperty.Register(nameof(ShowSearch), typeof(bool), typeof(TreeSelect),
            new PropertyMetadata(false));

    /// <summary>Gets or sets whether the optional search input is visible.</summary>
    public bool ShowSearch
    {
        get => (bool)GetValue(ShowSearchProperty);
        set => SetValue(ShowSearchProperty, value);
    }

    /// <summary>Identifies the <see cref="SearchText"/> dependency property.</summary>
    public static readonly DependencyProperty SearchTextProperty =
        DependencyProperty.Register(nameof(SearchText), typeof(string), typeof(TreeSelect),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    /// <summary>Gets or sets the search query; the application supplies filtered roots.</summary>
    public string SearchText
    {
        get => (string)GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Identifies the <see cref="ExpandCommand"/> dependency property.</summary>
    public static readonly DependencyProperty ExpandCommandProperty =
        DependencyProperty.Register(nameof(ExpandCommand), typeof(ICommand), typeof(TreeSelect),
            new PropertyMetadata(null));

    /// <summary>Gets or sets the command called when a node expands.</summary>
    public ICommand? ExpandCommand
    {
        get => (ICommand?)GetValue(ExpandCommandProperty);
        set => SetValue(ExpandCommandProperty, value);
    }

    /// <summary>Identifies the <see cref="MaxDropDownHeight"/> dependency property.</summary>
    public static readonly DependencyProperty MaxDropDownHeightProperty =
        DependencyProperty.Register(nameof(MaxDropDownHeight), typeof(double), typeof(TreeSelect),
            new PropertyMetadata(320d), value => value is double h && double.IsFinite(h) && h > 0d);

    /// <summary>Gets or sets the maximum height of the popup.</summary>
    public double MaxDropDownHeight
    {
        get => (double)GetValue(MaxDropDownHeightProperty);
        set => SetValue(MaxDropDownHeightProperty, value);
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        if (_tree is not null)
            _tree.PreviewMouseLeftButtonUp -= OnTreeMouseUp;
        if (_popup is not null)
            _popup.Opened -= OnPopupOpened;
        if (_clear is not null)
            _clear.Click -= OnClearClick;
        if (_popupRoot is not null)
            _popupRoot.PreviewKeyDown -= OnPopupKeyDown;

        base.OnApplyTemplate();
        _tree = GetTemplateChild("PART_Tree") as Tree;
        _popup = GetTemplateChild("PART_Popup") as Popup;
        _toggle = GetTemplateChild("PART_Toggle") as ToggleButton;
        _clear = GetTemplateChild("PART_Clear") as ButtonBase;
        _search = GetTemplateChild("PART_Search") as TextBox;
        _popupRoot = _popup?.Child;

        if (_tree is not null)
            _tree.PreviewMouseLeftButtonUp += OnTreeMouseUp;
        if (_popup is not null)
            _popup.Opened += OnPopupOpened;
        if (_clear is not null)
            _clear.Click += OnClearClick;
        if (_popupRoot is not null)
            _popupRoot.PreviewKeyDown += OnPopupKeyDown;
    }

    /// <summary>Clears the committed value without replacing its binding.</summary>
    public void ClearSelection()
    {
        SetCurrentValue(SelectedItemProperty, null);
        _tree?.TrySelectNode(null);
    }

    internal void CommitSelection(object? item)
    {
        if (item is null || !IsEnabled)
            return;

        SetCurrentValue(SelectedItemProperty, item);
        CloseAndFocus();
    }

    private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var picker = (TreeSelect)d;
        if (picker._tree is { } tree && !tree.TrySelectNode(e.NewValue))
            tree.TrySelectNode(null);
    }

    private void OnPopupOpened(object? sender, EventArgs e)
    {
        // Wait for popup layout so existing selection containers are available.
        Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
        {
            if (!IsDropDownOpen || !IsLoaded)
                return;
            if (_tree is { } tree && !tree.TrySelectNode(SelectedItem))
                tree.TrySelectNode(null);
            if (ShowSearch && _search is not null)
                _search.Focus();
            else
                _tree?.Focus();
        }));
    }

    private void OnClearClick(object sender, RoutedEventArgs e) => ClearSelection();

    private void OnTreeMouseUp(object sender, MouseButtonEventArgs e)
    {
        for (var current = e.OriginalSource as DependencyObject; current is not null; current = GetParent(current))
        {
            if (current is ButtonBase || current is TreeView && current != _tree)
                return; // Expanding a node or using an embedded button is not selection.
            if (current is TreeViewItem node)
            {
                if (node.IsEnabled && node.IsSelected)
                    CommitSelection(Tree.ItemFromContainer(node));
                return;
            }
            if (current == _tree)
                return;
        }
    }

    private static DependencyObject? GetParent(DependencyObject current)
    {
        if (current is Visual or Visual3D)
            return VisualTreeHelper.GetParent(current);
        if (current is FrameworkContentElement element)
            return element.Parent ?? ContentOperations.GetParent(element);
        if (current is ContentElement content)
            return ContentOperations.GetParent(content);
        return LogicalTreeHelper.GetParent(current);
    }

    private void OnPopupKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            CloseAndFocus();
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && _tree?.IsKeyboardFocusWithin == true && _tree.SelectedItem is { } item)
        {
            CommitSelection(item);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (!e.Handled && (e.Key == Key.F4 ||
            (e.Key == Key.System && e.SystemKey == Key.Down && Keyboard.Modifiers.HasFlag(ModifierKeys.Alt))))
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
