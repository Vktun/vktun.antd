using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Windows;
using System.Windows.Controls;

namespace Vktun.Antd.Wpf.Sample.Controls;

/// <summary>Restricts the live inspector to a small safe set of demo-only properties.</summary>
internal sealed class PreviewControlProperties(Control target)
{
    [Category("控件"), DisplayName("控件类型"), ReadOnly(true)]
    public string ControlType => target.GetType().Name;

    [Category("视觉"), DisplayName("字体大小"), Range(8d, 36d)]
    public double FontSize
    {
        get => target.FontSize;
        set => target.SetCurrentValue(Control.FontSizeProperty, value);
    }

    [Category("视觉"), DisplayName("不透明度"), Range(0.2d, 1d)]
    public double Opacity
    {
        get => target.Opacity;
        set => target.SetCurrentValue(UIElement.OpacityProperty, value);
    }

    [Category("交互"), DisplayName("是否启用")]
    public bool IsEnabled
    {
        get => target.IsEnabled;
        set => target.SetCurrentValue(UIElement.IsEnabledProperty, value);
    }
}
