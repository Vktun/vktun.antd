using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using FluentAssertions;
using Vktun.Antd.Wpf;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class TabsControlTests
{
    [TestMethod]
    public void Tabs_ShouldSelectFirstEnabledPane_WhenItemsAssigned()
    {
        WpfTestHost.Run(() =>
        {
            var designPane = new TabPane { Key = "design", Header = "Design" };
            var codePane = new TabPane { Key = "code", Header = "Code" };

            var tabs = new Tabs
            {
                Items = new ObservableCollection<TabPane> { designPane, codePane },
            };

            tabs.SelectedIndex.Should().Be(0);
            tabs.SelectedKey.Should().Be("design");
            tabs.SelectedItem.Should().BeSameAs(designPane);
            designPane.IsSelected.Should().BeTrue();
            codePane.IsSelected.Should().BeFalse();
        });
    }


    [TestMethod]
    public void Tabs_SelectTabCommand_ShouldSwitchSelection()
    {
        WpfTestHost.Run(() =>
        {
            var designPane = new TabPane { Key = "design", Header = "Design" };
            var codePane = new TabPane { Key = "code", Header = "Code" };

            var tabs = new Tabs
            {
                Items = new ObservableCollection<TabPane> { designPane, codePane },
            };

            tabs.SelectTabCommand.CanExecute(codePane).Should().BeTrue();
            tabs.SelectTabCommand.Execute(codePane);

            tabs.SelectedIndex.Should().Be(1);
            tabs.SelectedKey.Should().Be("code");
            tabs.SelectedItem.Should().BeSameAs(codePane);
            designPane.IsSelected.Should().BeFalse();
            codePane.IsSelected.Should().BeTrue();
        });
    }


    [TestMethod]
    public void Tabs_ShouldRenderSelectedPaneContent_WhenPaneContentIsVisual()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var designContent = new TextBlock { Text = "Design content" };
            var codeContent = new TextBlock { Text = "Code content" };
            var designPane = new TabPane { Key = "design", Header = "Design", Content = designContent };
            var codePane = new TabPane { Key = "code", Header = "Code", Content = codeContent };

            var tabs = new Tabs
            {
                Items = new ObservableCollection<TabPane> { designPane, codePane },
                SelectedIndex = 0,
                Width = 360,
                Height = 220,
            };

            var window = CreateWindow(tabs, width: 420, height: 280);

            try
            {
                window.Show();
                tabs.ApplyTemplate();
                WpfTestHost.Pump();

                tabs.SelectedItem.Should().BeSameAs(designPane);
                FindVisualChildren<TextBlock>(tabs).Any(textBlock => textBlock.Text == "Design content").Should().BeTrue();
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void Tabs_ResetActiveIndicator_ShouldReplaceFrozenTranslateTransform()
    {
        WpfTestHost.Run(() =>
        {
            var frozenTransform = new TranslateTransform(12, 0);
            frozenTransform.Freeze();
            var indicator = new Border
            {
                Width = 20,
                Opacity = 0.95,
                RenderTransform = frozenTransform,
            };
            var tabs = new Tabs
            {
                _activeIndicator = indicator,
                _activeIndicatorTransform = frozenTransform,
            };
            tabs.ResetActiveIndicator();

            var transform = indicator.RenderTransform.Should().BeOfType<TranslateTransform>().Subject;
            transform.IsFrozen.Should().BeFalse();
            transform.X.Should().Be(0);
            indicator.Width.Should().Be(0);
            indicator.Opacity.Should().Be(0);
        });
    }
}
