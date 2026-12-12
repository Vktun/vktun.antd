using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Vktun.Antd.Wpf;

/// <summary>Displays table state without replacing the native DataGrid template.</summary>
internal sealed class TableStateAdorner : Adorner
{
    private readonly ContentControl _content;
    private readonly VisualCollection _children;

    internal TableStateAdorner(Table table, Style style) : base(table)
    {
        ClipToBounds = true;
        Focusable = false;
        _content = new ContentControl
        {
            DataContext = table,
            Style = style,
            Focusable = false,
            IsTabStop = false,
        };
        _children = new VisualCollection(this) { _content };
    }

    protected override int VisualChildrenCount => _children?.Count ?? 0;
    protected override Visual GetVisualChild(int index) => _children[index];

    protected override Size MeasureOverride(Size constraint)
    {
        var size = AdornedElement.RenderSize;
        _content.Measure(size);
        return size;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _content.Arrange(new Rect(finalSize));
        return finalSize;
    }
}
