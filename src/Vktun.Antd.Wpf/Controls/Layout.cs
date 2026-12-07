using System.Windows;
using System.Windows.Controls;

namespace Vktun.Antd.Wpf;

/// <summary>
/// Represents an Ant Design style application layout container.
/// Docks headers, footers, and siders before filling remaining space with <see cref="LayoutContent"/>,
/// regardless of XAML child declaration order.
/// </summary>
public class Layout : DockPanel
{
    /// <inheritdoc />
    protected override Size MeasureOverride(Size constraint)
    {
        var children = GetOrderedChildren();
        var usedWidth = 0d;
        var usedHeight = 0d;
        var maxWidth = 0d;
        var maxHeight = 0d;
        var nonFillCount = LastChildFill ? children.Count - 1 : children.Count;

        for (var i = 0; i < children.Count; i++)
        {
            var child = children[i];
            var remaining = new Size(
                Math.Max(0d, constraint.Width - usedWidth),
                Math.Max(0d, constraint.Height - usedHeight));
            child.Measure(remaining);
            var desired = child.DesiredSize;

            if (i < nonFillCount)
            {
                switch (GetDock(child))
                {
                    case Dock.Left:
                    case Dock.Right:
                        maxHeight = Math.Max(maxHeight, usedHeight + desired.Height);
                        usedWidth += desired.Width;
                        break;
                    case Dock.Top:
                    case Dock.Bottom:
                        maxWidth = Math.Max(maxWidth, usedWidth + desired.Width);
                        usedHeight += desired.Height;
                        break;
                }
            }
            else
            {
                maxWidth = Math.Max(maxWidth, usedWidth + desired.Width);
                maxHeight = Math.Max(maxHeight, usedHeight + desired.Height);
            }
        }

        return new Size(Math.Max(maxWidth, usedWidth), Math.Max(maxHeight, usedHeight));
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size arrangeSize)
    {
        var children = GetOrderedChildren();
        var left = 0d;
        var top = 0d;
        var right = 0d;
        var bottom = 0d;
        var nonFillCount = LastChildFill ? children.Count - 1 : children.Count;

        for (var i = 0; i < children.Count; i++)
        {
            var child = children[i];
            var desired = child.DesiredSize;
            var rect = new Rect(
                left,
                top,
                Math.Max(0d, arrangeSize.Width - (left + right)),
                Math.Max(0d, arrangeSize.Height - (top + bottom)));

            if (i < nonFillCount)
            {
                switch (GetDock(child))
                {
                    case Dock.Left:
                        left += desired.Width;
                        rect.Width = desired.Width;
                        break;
                    case Dock.Right:
                        right += desired.Width;
                        rect.X = Math.Max(0d, arrangeSize.Width - right);
                        rect.Width = desired.Width;
                        break;
                    case Dock.Top:
                        top += desired.Height;
                        rect.Height = desired.Height;
                        break;
                    case Dock.Bottom:
                        bottom += desired.Height;
                        rect.Y = Math.Max(0d, arrangeSize.Height - bottom);
                        rect.Height = desired.Height;
                        break;
                }
            }

            child.Arrange(rect);
        }

        return arrangeSize;
    }

    private List<UIElement> GetOrderedChildren()
    {
        var ordered = new List<UIElement>(InternalChildren.Count);
        var contents = new List<UIElement>();

        foreach (UIElement child in InternalChildren)
        {
            if (child is LayoutContent)
            {
                contents.Add(child);
            }
            else
            {
                ordered.Add(child);
            }
        }

        ordered.AddRange(contents);
        return ordered;
    }
}

/// <summary>
/// Represents a layout header region.
/// </summary>
public class LayoutHeader : ContentControl
{
    static LayoutHeader()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(LayoutHeader), new FrameworkPropertyMetadata(typeof(LayoutHeader)));
    }

    public LayoutHeader()
    {
        DockPanel.SetDock(this, Dock.Top);
    }
}

/// <summary>
/// Represents a layout footer region.
/// </summary>
public class LayoutFooter : ContentControl
{
    static LayoutFooter()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(LayoutFooter), new FrameworkPropertyMetadata(typeof(LayoutFooter)));
    }

    public LayoutFooter()
    {
        DockPanel.SetDock(this, Dock.Bottom);
    }
}

/// <summary>
/// Represents a layout sider region.
/// </summary>
public class LayoutSider : ContentControl
{
    /// <summary>
    /// Identifies the <see cref="Placement"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PlacementProperty =
        DependencyProperty.Register(nameof(Placement), typeof(Dock), typeof(LayoutSider),
            new PropertyMetadata(Dock.Left, OnPlacementChanged));

    static LayoutSider()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(LayoutSider), new FrameworkPropertyMetadata(typeof(LayoutSider)));
    }

    public LayoutSider()
    {
        DockPanel.SetDock(this, Placement);
    }

    /// <summary>
    /// Gets or sets the docking placement for the sider.
    /// </summary>
    public Dock Placement
    {
        get => (Dock)GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    private static void OnPlacementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is LayoutSider sider)
        {
            DockPanel.SetDock(sider, sider.Placement);
        }
    }
}

/// <summary>
/// Represents the primary layout content region.
/// </summary>
public class LayoutContent : ContentControl
{
    static LayoutContent()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(LayoutContent), new FrameworkPropertyMetadata(typeof(LayoutContent)));
    }
}
