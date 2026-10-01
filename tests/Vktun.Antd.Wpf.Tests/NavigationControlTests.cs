using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Vktun.Antd.Wpf;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class NavigationControlTests
{
    [TestMethod]
    public void Menu_SelectItem_ShouldUpdateSelectionAndRaiseEvent()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var inbox = new MenuItem { Key = "inbox", Header = "Inbox" };
            var users = new MenuItem { Key = "users", Header = "Users" };
            var group = new MenuItem { Key = "group", Header = "Group" };
            var menu = new Menu
            {
                ItemsSource = new[] { inbox, users, group },
            };

            var window = CreateWindow(menu);
            try
            {
                window.Show();
                WpfTestHost.Pump();

                var raised = new List<MenuItem>();
                menu.SelectionChanged += (_, e) => raised.Add(e.Item!);

                menu.SelectItem(inbox);

                menu.SelectedKey.Should().Be("inbox");
                menu.SelectedItem.Should().BeSameAs(inbox);
                inbox.IsSelected.Should().BeTrue();

                menu.SelectItem(users);

                users.IsSelected.Should().BeTrue();
                inbox.IsSelected.Should().BeFalse();
                raised.Should().HaveCount(2);
                raised[0].Should().BeSameAs(inbox);
                raised[1].Should().BeSameAs(users);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [TestMethod]
    public void Menu_SelectItem_ShouldDeselectItemsAcrossSubmenus()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var child = new MenuItem { Key = "child", Header = "Child" };
            var parent = new MenuItem { Key = "parent", Header = "Parent" };
            parent.Items.Add(child);

            var top = new MenuItem { Key = "top", Header = "Top" };
            var menu = new Menu
            {
                ItemsSource = new[] { top, parent },
            };

            var window = CreateWindow(menu);
            try
            {
                window.Show();
                WpfTestHost.Pump();

                menu.SelectItem(child);
                child.IsSelected.Should().BeTrue();

                menu.SelectItem(top);
                child.IsSelected.Should().BeFalse();
                menu.SelectedKey.Should().Be("top");
            }
            finally
            {
                window.Close();
            }
        });
    }
}
