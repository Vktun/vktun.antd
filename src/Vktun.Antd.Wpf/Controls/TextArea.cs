using System.Windows;
using System.Windows.Controls;

namespace Vktun.Antd.Wpf;

/// <summary>Multiline editor preserving native WPF TextBox editing, selection, undo and binding.</summary>
public class TextArea : TextBox
{
    static TextArea()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(TextArea), new FrameworkPropertyMetadata(typeof(TextArea)));
        AcceptsReturnProperty.OverrideMetadata(typeof(TextArea), new FrameworkPropertyMetadata(true));
        TextWrappingProperty.OverrideMetadata(typeof(TextArea), new FrameworkPropertyMetadata(TextWrapping.Wrap));
        VerticalScrollBarVisibilityProperty.OverrideMetadata(typeof(TextArea), new FrameworkPropertyMetadata(ScrollBarVisibility.Auto));
        VerticalContentAlignmentProperty.OverrideMetadata(typeof(TextArea), new FrameworkPropertyMetadata(VerticalAlignment.Top));
    }

    /// <summary>Text displayed when the editor is empty; not part of the bound Text.</summary>
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(TextArea), new PropertyMetadata(string.Empty));
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }

    /// <summary>Optional semantic input status, independent from WPF validation errors.</summary>
    public static readonly DependencyProperty StatusProperty =
        DependencyProperty.Register(nameof(Status), typeof(AntdStatus), typeof(TextArea), new PropertyMetadata(AntdStatus.None));
    public AntdStatus Status { get => (AntdStatus)GetValue(StatusProperty); set => SetValue(StatusProperty, value); }
}
