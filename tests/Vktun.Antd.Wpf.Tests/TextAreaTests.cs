using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using FluentAssertions;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class TextAreaTests
{
    [TestMethod]
    public void TextArea_MultilineBindingAndPlaceholder_PreserveNativeText()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var model = new Model();
            var editor = new TextArea { Height = 90, Placeholder = "备注" };
            editor.SetBinding(TextBox.TextProperty, new Binding(nameof(Model.Text))
            {
                Source = model, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
            var window = CreateWindow(editor);
            try
            {
                window.Show();
                editor.ApplyTemplate();
                WpfTestHost.Pump();
                editor.AcceptsReturn.Should().BeTrue();
                editor.TextWrapping.Should().Be(TextWrapping.Wrap);
                var host = (ScrollViewer)editor.Template.FindName("PART_ContentHost", editor);
                host.VerticalScrollBarVisibility.Should().Be(ScrollBarVisibility.Auto);
                var placeholder = (TextBlock)editor.Template.FindName("PlaceholderText", editor);
                placeholder.Visibility.Should().Be(Visibility.Visible);
                editor.SetCurrentValue(TextBox.TextProperty, "first\r\nsecond");
                WpfTestHost.Pump();
                model.Text.Should().Be("first\r\nsecond");
                placeholder.Visibility.Should().Be(Visibility.Collapsed);
                editor.IsReadOnly = true;
                editor.Text.Should().Be(model.Text);
                BindingOperations.IsDataBound(editor, TextBox.TextProperty).Should().BeTrue();
            }
            finally { window.Close(); }
        });
    }

    public sealed class Model { public string Text { get; set; } = ""; }
}
