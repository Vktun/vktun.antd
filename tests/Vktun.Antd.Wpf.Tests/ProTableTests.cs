using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using FluentAssertions;
using Vktun.Antd.Wpf;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class ProTableTests
{
    [TestMethod]
    public void ProTable_ShouldPreservePageBindingAndReuseExistingTable()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var model = new PagingModel();
            var table = new Table { ItemsSource = new[] { "First" } };
            var column = new DataGridTextColumn { Header = "Name", Binding = new Binding(".") };
            table.Columns.Add(column);
            var pro = new ProTable { Content = table, Total = 100, Height = 350 };
            pro.SetBinding(ProTable.CurrentPageProperty, new Binding(nameof(PagingModel.Page))
            {
                Source = model, Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            });
            var window = CreateWindow(pro, width: 680, height: 450);
            try
            {
                window.Show();
                WpfTestHost.Pump();
                pro.ApplyTemplate();
                var pagination = (Pagination)pro.Template.FindName("PART_Pagination", pro);
                pagination.NextPageCommand.CanExecute(null).Should().BeTrue();
                pagination.NextPageCommand.Execute(null);
                WpfTestHost.Pump();
                pro.CurrentPage.Should().Be(2);
                pro.Padding.Left.Should().Be(12d);
                AntdThemeManager.Current.Apply(Application.Current!, AntdDesktopThemes.Minimal);
                WpfTestHost.Pump();
                pro.Padding.Left.Should().Be(10d);
                table.RowHeight.Should().Be(36d);
                model.Page.Should().Be(2);
                BindingOperations.IsDataBound(pagination, Pagination.CurrentPageProperty).Should().BeTrue();
                BindingOperations.IsDataBound(pro, ProTable.CurrentPageProperty).Should().BeTrue();
                FindVisualChildren<Table>(pro).Should().ContainSingle().Which.Should().BeSameAs(table);

                var toggle = (System.Windows.Controls.Primitives.ToggleButton)pro.Template.FindName("ColumnToggle", pro);
                toggle.IsChecked = true;
                WpfTestHost.Pump();
                var checkbox = FindVisualChildren<Vktun.Antd.Wpf.Checkbox>(pro).Single();
                checkbox.IsChecked.Should().BeTrue();
                checkbox.SetCurrentValue(System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty, false);
                WpfTestHost.Pump();
                column.Visibility.Should().Be(Visibility.Collapsed);
                checkbox.SetCurrentValue(System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty, true);
                WpfTestHost.Pump();
                column.Visibility.Should().Be(Visibility.Visible);
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void ColumnVisibilityConverter_ShouldRoundTripVisibility()
    {
        var converter = new ColumnVisibilityConverter();
        var culture = System.Globalization.CultureInfo.InvariantCulture;
        converter.Convert(Visibility.Visible, typeof(bool), null!, culture).Should().Be(true);
        converter.Convert(Visibility.Collapsed, typeof(bool), null!, culture).Should().Be(false);
        converter.ConvertBack(false, typeof(Visibility), null!, culture).Should().Be(Visibility.Collapsed);
        converter.ConvertBack(true, typeof(Visibility), null!, culture).Should().Be(Visibility.Visible);
    }

    private sealed class PagingModel
    {
        public int Page { get; set; } = 1;
    }
}
