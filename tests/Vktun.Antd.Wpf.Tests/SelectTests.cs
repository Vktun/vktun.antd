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
}
