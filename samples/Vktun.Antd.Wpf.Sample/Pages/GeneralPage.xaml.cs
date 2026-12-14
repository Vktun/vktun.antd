using System.Windows;
using System.Windows.Controls;

namespace Vktun.Antd.Wpf.Sample.Pages;

public partial class GeneralPage : UserControl
{
    public GeneralPage()
    {
        InitializeComponent();
    }

    private void OpenThemedWindow_OnClick(object sender, RoutedEventArgs e)
    {
        var dialog = new AntdWindow
        {
            Owner = Window.GetWindow(this),
            Title = "Vktun Antd · 主题窗口",
            Width = 640,
            Height = 420,
            MinWidth = 360,
            MinHeight = 240,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false,
            Content = new TextBlock
            {
                Text = "拖动标题栏、双击最大化、调整窗口尺寸，体验系统窗口行为。",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(24),
            },
        };
        dialog.Show();
    }
}
