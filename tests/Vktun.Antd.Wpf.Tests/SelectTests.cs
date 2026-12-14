using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Data;
using System.Windows.Controls;
using FluentAssertions;
using Vktun.Antd.Wpf;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class SelectTests
{
    [TestMethod]
    public void Select_ShouldKeepCommittedItemsAcrossLocalAndRemoteSearch()
    {
        WpfTestHost.Run(() =>
        {
            var a = new Option("Pump");
            var b = new Option("Valve");
            var source = new ObservableCollection<Option> { a, b };
            var select = new Select { ItemsSource = source, IsMultiple = true, DisplayMemberPath = "Name" };
            var model = new Model();
            select.SetBinding(Select.SelectedItemsProperty, new Binding(nameof(Model.Values))
            {
                Source = model, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            });
            select.CommitItem(a);
            select.SearchText = "val";
            select.VisibleItems.Cast<object>().Should().Equal(b);
            select.CommitItem(b);
            select.CommittedItems.Should().Equal(a, b);
            model.Values.Cast<object>().Should().Equal(a, b);
            select.FilterLocally = false;
            select.ItemsSource = new[] { b };
            select.CommittedItems.Should().Equal(a, b);
            select.CommitItem(b);
            select.CommittedItems.Should().Equal(a);
            select.Loading = true;
            select.CommitItem(b);
            select.CommittedItems.Should().Equal(a);
            select.ClearSelection();
            model.Values.Count.Should().Be(0);
            BindingOperations.IsDataBound(select, Select.SelectedItemsProperty).Should().BeTrue();
        });
    }

    [TestMethod]
    public void Select_ShouldUpdateFilteredObservableSource()
    {
        WpfTestHost.Run(() =>
        {
            var options = new ObservableCollection<string> { "Alpha" };
            var select = new Select { ItemsSource = options, SearchText = "beta" };
            select.VisibleItems.Cast<object>().Should().BeEmpty();
            options.Add("Beta");
            select.VisibleItems.Cast<object>().Should().Equal("Beta");
        });
    }

    [TestMethod]
    public void Select_ShouldExposeVirtualizedListAndSingleSelection()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var select = new Select { ItemsSource = new[] { "A", "B" }, Width = 260 };
            var window = CreateWindow(select);
            try
            {
                window.Show();
                select.ApplyTemplate();
                WpfTestHost.Pump();
                var list = (ListBox)select.Template.FindName("PART_List", select);
                VirtualizingPanel.GetIsVirtualizing(list).Should().BeTrue();
                select.CommitItem("B");
                select.SelectedItem.Should().Be("B");
                select.CommittedItems.Should().Equal("B");
                select.ClearSelection();
                select.SelectedItem.Should().BeNull();
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void Select_RejectsDisabledAndUnknownOptions()
    {
        WpfTestHost.Run(() =>
        {
            var a = new Option("A");
            var b = new Option("B", true);
            var select = new Select { ItemsSource = new[] { a, b }, DisabledMemberPath = "Disabled" };
            select.CommitItem(b);
            select.CommitItem(new Option("Unknown"));
            select.SelectedItem.Should().BeNull();
            select.CommitItem(a with { });
            select.SelectedItem.Should().BeSameAs(a);
        });
    }

    public sealed record Option(string Name, bool Disabled = false);
    public sealed class Model { public IList Values { get; set; } = new ArrayList(); }
    [TestMethod]
    public void Select_DefaultTemplateReusesViewsWithoutMutatingOldSnapshots()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var source = new ObservableCollection<string>(Enumerable.Range(0, 10000)
                .Select(i => $"Device {i:D5}"));
            var select = new Select { ItemsSource = source, SelectedItem = source[0] };
            var window = CreateWindow(select);
            try
            {
                window.Show();
                select.ApplyTemplate();
                WpfTestHost.Pump();
                var list = (ListBox)select.Template.FindName("PART_List", select);
                var selection = (ItemsControl)select.Template.FindName("SelectionItems", select);
                list.ItemsSource.Should().BeNull("closed default popup does not need a collection view");
                var initialSnapshot = select.VisibleItems;
                select.SearchText = "09999";
                list.ItemsSource.Should().BeNull();
                select.VisibleItems.Cast<object>().Should().Equal(source[9999]);
                select.IsDropDownOpen = true;
                WpfTestHost.Pump();
                var optionView = list.ItemsSource;
                var selectionView = selection.ItemsSource;
                optionView.Should().BeSameAs(select.VisibleItemsView);
                selectionView.Should().BeSameAs(select.CommittedItemsView);
                var initialSelection = select.CommittedItems;
                for (int i = 0; i < 20; i++)
                {
                    select.SearchText = (9999 - i).ToString("D5");
                    list.ItemsSource.Should().BeSameAs(optionView);
                    list.Items.Cast<object>().Should().Equal(source[9999 - i]);
                }
                initialSnapshot.Cast<object>().Should().HaveCount(10000);
                select.CommitItem(source[9999]);
                WpfTestHost.Pump();
                list.ItemsSource.Should().BeNull();
                selection.ItemsSource.Should().BeSameAs(selectionView);
                selection.Items.Cast<object>().Should().Equal(source[9999]);
                initialSelection.Should().Equal(source[0]);
                select.SearchText = "10000";
                source.Add("Device 10000");
                list.ItemsSource.Should().BeNull();
                select.IsDropDownOpen = true;
                WpfTestHost.Pump();
                list.ItemsSource.Should().BeSameAs(optionView);
                list.Items.Cast<object>().Should().Equal("Device 10000");
                select.IsDropDownOpen = false;
                WpfTestHost.Pump();
                list.ItemsSource.Should().BeNull();
                select.SelectedItem.Should().Be(source[9999]);
            }
            finally { window.Close(); }
        });
    }
}
