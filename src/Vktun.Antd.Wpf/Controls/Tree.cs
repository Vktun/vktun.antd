using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Vktun.Antd.Wpf;

/// <summary>
/// A token-styled native TreeView. Selection and expansion retain WPF's
/// keyboard and hierarchical data-template behavior.
/// </summary>
public class Tree : TreeView
{
    private bool _syncingSelection;

    static Tree()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Tree), new FrameworkPropertyMetadata(typeof(Tree)));
    }

    /// <summary>Creates a tree and connects the node expansion command.</summary>
    public Tree()
    {
        AddHandler(TreeViewItem.ExpandedEvent, new RoutedEventHandler(OnNodeExpanded));
        Loaded += (_, _) =>
        {
            if (SelectedNode is not null)
                TrySelectNode(SelectedNode);
        };
    }

    /// <summary>Identifies the bindable selection property.</summary>
    public static readonly DependencyProperty SelectedNodeProperty =
        DependencyProperty.Register(nameof(SelectedNode), typeof(object), typeof(Tree),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedNodeChanged));

    /// <summary>
    /// Gets or sets the selected data item. A programmatic selection can select
    /// realized containers only; expand or load its ancestors first.
    /// </summary>
    public object? SelectedNode
    {
        get => GetValue(SelectedNodeProperty);
        set => SetValue(SelectedNodeProperty, value);
    }

    /// <summary>Identifies the command invoked with the expanded data item.</summary>
    public static readonly DependencyProperty ExpandCommandProperty =
        DependencyProperty.Register(nameof(ExpandCommand), typeof(ICommand), typeof(Tree), new PropertyMetadata(null));

    /// <summary>Gets or sets a command for application-owned lazy loading.</summary>
    public ICommand? ExpandCommand
    {
        get => (ICommand?)GetValue(ExpandCommandProperty);
        set => SetValue(ExpandCommandProperty, value);
    }

    /// <summary>
    /// Attempts to select a realized, enabled node, or clear the realized selection.
    /// Does not traverse the data graph, load children, or expand ancestors.
    /// </summary>
    public bool TrySelectNode(object? node)
    {
        if (Equals(SelectedItem, node))
        {
            SyncSelectedNode(node);
            return true;
        }

        var target = FindContainer(this, node ?? SelectedItem);
        if (target is null || (node is not null && !target.IsEnabled))
            return false;

        target.SetCurrentValue(TreeViewItem.IsSelectedProperty, node is not null);
        if (Equals(SelectedItem, node))
        {
            SyncSelectedNode(node);
            return true;
        }
        return false;
    }

    /// <inheritdoc />
    protected override void OnSelectedItemChanged(RoutedPropertyChangedEventArgs<object> e)
    {
        SyncSelectedNode(e.NewValue);
        base.OnSelectedItemChanged(e);
    }

    private void SyncSelectedNode(object? node)
    {
        var previous = _syncingSelection;
        _syncingSelection = true;
        try { SetCurrentValue(SelectedNodeProperty, node); }
        finally { _syncingSelection = previous; }
    }

    private static void OnSelectedNodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var tree = (Tree)d;
        if (!tree._syncingSelection)
            tree.TrySelectNode(e.NewValue);
    }

    private static TreeViewItem? FindContainer(DependencyObject root, object? item)
    {
        if (item is null)
            return null;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is TreeView)
                continue; // Ignore a separate tree embedded in a node template.
            if (child is TreeViewItem container && Equals(ItemFromContainer(container), item))
                return container;
            var result = FindContainer(child, item);
            if (result is not null)
                return result;
        }
        return null;
    }

    internal static object? ItemFromContainer(TreeViewItem container)
    {
        var owner = ItemsControl.ItemsControlFromItemContainer(container);
        var item = owner?.ItemContainerGenerator.ItemFromContainer(container);
        return item == DependencyProperty.UnsetValue ? null : item;
    }

    private void OnNodeExpanded(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is not TreeViewItem container)
            return;

        var node = ItemFromContainer(container);
        if (node is not null && ExpandCommand is { } command && command.CanExecute(node))
            command.Execute(node);
    }
}
