using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using FluentAssertions;
using Vktun.Antd.Wpf;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class TreeControlTests
{
    [TestMethod]
    public void Tree_ShouldSelectRealizedItemsWithoutReplacingBinding()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var model = new SelectionModel();
            var tree = new Tree { ItemsSource = new[] { "Region A", "Region B" } };
            tree.SetBinding(Tree.SelectedNodeProperty, new Binding(nameof(SelectionModel.Value))
            {
                Source = model, Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            });
            var window = CreateWindow(tree);
            try
            {
                window.Show();
                tree.ApplyTemplate();
                WpfTestHost.Pump();
                tree.TrySelectNode("Region B").Should().BeTrue();
                WpfTestHost.Pump();
                tree.SelectedItem.Should().Be("Region B");
                model.Value.Should().Be("Region B");
                BindingOperations.IsDataBound(tree, Tree.SelectedNodeProperty).Should().BeTrue();
                tree.TrySelectNode("not present").Should().BeFalse();
                tree.TrySelectNode(null).Should().BeTrue();
                model.Value.Should().BeNull();
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void TreeSelect_ShouldKeepSelectionBindingAndExposeTemplateParts()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var model = new SelectionModel();
            var picker = new TreeSelect { ItemsSource = new[] { "Station A", "Station B" }, Width = 260 };
            picker.SetBinding(TreeSelect.SelectedItemProperty, new Binding(nameof(SelectionModel.Value))
            {
                Source = model, Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            });
            var window = CreateWindow(picker);
            try
            {
                window.Show();
                picker.ApplyTemplate();
                WpfTestHost.Pump();
                picker.Template.FindName("PART_Popup", picker).Should().BeOfType<Popup>();
                picker.Template.FindName("PART_Tree", picker).Should().BeOfType<Tree>();
                picker.Template.FindName("PART_Toggle", picker).Should().BeOfType<ToggleButton>();
                picker.CommitSelection("Station B");
                model.Value.Should().Be("Station B");
                picker.IsDropDownOpen.Should().BeFalse();
                picker.ClearSelection();
                model.Value.Should().BeNull();
                BindingOperations.IsDataBound(picker, TreeSelect.SelectedItemProperty).Should().BeTrue();
            }
            finally { window.Close(); }
        });
    }

    private sealed class SelectionModel
    {
        public object? Value { get; set; }
    }
}
