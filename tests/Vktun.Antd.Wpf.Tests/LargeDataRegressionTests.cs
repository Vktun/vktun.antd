using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Data;
using FluentAssertions;
using Vktun.Antd.Wpf;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class LargeDataRegressionTests
{
    [TestMethod]
    public void Table_TenThousandRows_ShouldKeepRealizedRowsBounded()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var items = Enumerable.Range(0, 10000).Select(i => $"Device {i:D5}").ToArray();
            var table = new Table { ItemsSource = items, Height = 320, Width = 480 };
            table.Columns.Add(new DataGridTextColumn { Header = "Device", Binding = new Binding(".") });
            var window = CreateWindow(table, width: 560, height: 400);
            try
            {
                var stopwatch = Stopwatch.StartNew();
                window.Show();
                table.UpdateLayout();
                WpfTestHost.Pump();
                var initial = FindVisualChildren<DataGridRow>(table).Count();
                Trace.WriteLine($"Table initial layout: {stopwatch.ElapsedMilliseconds} ms; realized rows: {initial}");
                initial.Should().BeGreaterThan(0).And.BeLessThan(500);

                table.ScrollIntoView(items[^1]);
                table.UpdateLayout();
                WpfTestHost.Pump();
                var afterScroll = FindVisualChildren<DataGridRow>(table).Count();
                Trace.WriteLine($"Table after scroll: {afterScroll} realized rows");
                afterScroll.Should().BeGreaterThan(0).And.BeLessThan(500);
                table.ItemContainerGenerator.ContainerFromItem(items[^1]).Should().BeOfType<DataGridRow>();
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void Tree_TenThousandRoots_ShouldKeepRealizedContainersBounded()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var tree = new Tree
            {
                ItemsSource = Enumerable.Range(0, 10000).Select(i => $"Node {i:D5}").ToArray(),
                Height = 320,
                Width = 480,
            };
            var window = CreateWindow(tree, width: 560, height: 400);
            try
            {
                var stopwatch = Stopwatch.StartNew();
                window.Show();
                tree.UpdateLayout();
                WpfTestHost.Pump();
                var count = FindVisualChildren<TreeViewItem>(tree).Count();
                Trace.WriteLine($"Tree initial layout: {stopwatch.ElapsedMilliseconds} ms; realized nodes: {count}");
                count.Should().BeGreaterThan(0).And.BeLessThan(500);
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void Select_TenThousandOptions_ShouldPreserveSelectedValuesDuringFiltering()
    {
        WpfTestHost.Run(() =>
        {
            var options = new ObservableCollection<string>(Enumerable.Range(0, 10000)
                .Select(i => $"Device {i:D5}"));
            var select = new Select { ItemsSource = options, IsMultiple = true };
            select.CommitItem(options[0]);
            var stopwatch = Stopwatch.StartNew();
            select.SearchText = "09999";
            Trace.WriteLine($"Select local filter: {stopwatch.ElapsedMilliseconds} ms");
            select.VisibleItems.Cast<object>().Should().Equal(options[^1]);
            select.CommitItem(options[^1]);
            select.CommittedItems.Should().Equal(options[0], options[^1]);
            select.SearchText = "10000";
            select.VisibleItems.Cast<object>().Should().BeEmpty();
            options.Add("Device 10000");
            select.VisibleItems.Cast<object>().Should().Equal("Device 10000");
            select.CommittedItems.Should().HaveCount(2);
        });
    }
}
