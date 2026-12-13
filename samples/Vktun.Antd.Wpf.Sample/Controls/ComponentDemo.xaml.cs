using System;
using System.Windows;
using System.Windows.Controls;

namespace Vktun.Antd.Wpf.Sample.Controls;

public partial class ComponentDemo : UserControl
{
    private static readonly MessageService MessageService = new();

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(ComponentDemo), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty DescriptionProperty =
        DependencyProperty.Register(nameof(Description), typeof(string), typeof(ComponentDemo), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty XamlCodeProperty =
        DependencyProperty.Register(nameof(XamlCode), typeof(string), typeof(ComponentDemo),
            new PropertyMetadata(string.Empty, OnCodeChanged));

    public static readonly DependencyProperty CSharpCodeProperty =
        DependencyProperty.Register(nameof(CSharpCode), typeof(string), typeof(ComponentDemo),
            new PropertyMetadata(string.Empty, OnCodeChanged));

    public static readonly DependencyProperty PreviewContentProperty =
        DependencyProperty.Register(nameof(PreviewContent), typeof(object), typeof(ComponentDemo), new PropertyMetadata(null));

    public static readonly DependencyProperty PreviewMinHeightProperty =
        DependencyProperty.Register(nameof(PreviewMinHeight), typeof(double), typeof(ComponentDemo), new PropertyMetadata(100d));

    public static readonly DependencyProperty IsCodeExpandedProperty =
        DependencyProperty.Register(nameof(IsCodeExpanded), typeof(bool), typeof(ComponentDemo), new PropertyMetadata(false));

    public static readonly DependencyProperty HasCodeProperty =
        DependencyProperty.Register(nameof(HasCode), typeof(bool), typeof(ComponentDemo), new PropertyMetadata(false));

    public ComponentDemo()
    {
        InitializeComponent();
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public string XamlCode
    {
        get => (string)GetValue(XamlCodeProperty);
        set => SetValue(XamlCodeProperty, value);
    }

    public string CSharpCode
    {
        get => (string)GetValue(CSharpCodeProperty);
        set => SetValue(CSharpCodeProperty, value);
    }

    public object? PreviewContent
    {
        get => GetValue(PreviewContentProperty);
        set => SetValue(PreviewContentProperty, value);
    }

    public double PreviewMinHeight
    {
        get => (double)GetValue(PreviewMinHeightProperty);
        set => SetValue(PreviewMinHeightProperty, value);
    }

    public bool IsCodeExpanded
    {
        get => (bool)GetValue(IsCodeExpandedProperty);
        set => SetValue(IsCodeExpandedProperty, value);
    }

    public bool HasCode
    {
        get => (bool)GetValue(HasCodeProperty);
        private set => SetValue(HasCodeProperty, value);
    }

    private static void OnCodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var demo = (ComponentDemo)d;
        demo.HasCode = !string.IsNullOrWhiteSpace(demo.XamlCode) || !string.IsNullOrWhiteSpace(demo.CSharpCode);
    }

    private void Inspector_OnExpanded(object sender, RoutedEventArgs e)
    {
        if (!ReferenceEquals(sender, e.Source))
            return;

        var target = FindPreviewControl(PreviewContent as DependencyObject);
        LivePropertyGrid.SelectedObject = target is null ? null : new PreviewControlProperties(target);
        InspectorHint.Text = target is null
            ? "此演示没有可调试的 Antd Control。"
            : $"正在调试 {target.GetType().Name} · 仅修改当前示例的视觉参数，不改源码。";
    }

    private void RefreshInspector_OnClick(object sender, RoutedEventArgs e) => LivePropertyGrid.Refresh();

    private static Control? FindPreviewControl(DependencyObject? root)
    {
        if (root is null) return null;
        if (root is Control control && control.GetType().Assembly == typeof(Vktun.Antd.Wpf.Button).Assembly)
            return control;
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
            if (FindPreviewControl(child) is { } result)
                return result;
        return null;
    }

    private void ToggleCodeButton_OnClick(object sender, RoutedEventArgs e)
    {
        IsCodeExpanded = !IsCodeExpanded;
    }

    private void CopyXamlButton_OnClick(object sender, RoutedEventArgs e)
    {
        CopySnippet(XamlCode, "已复制 XAML 代码片段");
    }

    private void CopyCSharpButton_OnClick(object sender, RoutedEventArgs e)
    {
        CopySnippet(CSharpCode, "已复制 C# 代码片段");
    }

    private void CopySnippet(string code, string toast)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return;
        }

        try
        {
            Clipboard.SetText(code);
            if (Window.GetWindow(this) is { } owner)
            {
                MessageService.Show(owner, toast, MessageKind.Success);
            }
        }
        catch (Exception)
        {
            // Ignore clipboard contention errors from external clipboard watchers.
        }
    }
}
