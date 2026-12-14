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
public sealed class OverlayServiceTests
{
    [TestMethod]
    public void Services_ShouldAttachOverlayHostToWindow()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());

            var window = new Window
            {
                Content = new Grid(),
                Width = 600,
                Height = 400,
            };

            var messageService = new MessageService();
            var notificationService = new NotificationService();
            var modalService = new ModalService();

            messageService.Show(window, "test");
            notificationService.Show(window, new NotificationRequest { Title = "title", Description = "body" });
            var modalTask = modalService.ShowAsync(window, new ModalRequest { Title = "modal", Content = "body" });

            WpfTestHost.Pump();

            var root = window.Content.Should().BeOfType<Grid>().Subject;
            root.Children.Count.Should().BeGreaterThan(1);
            OverlayHost.Get(window).Should().NotBeNull();
            modalTask.IsCompleted.Should().BeFalse();
        });
    }


    [TestMethod]
    public void FloatButton_ShouldAttachToOverlayHostWhenGlobal()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());

            var container = new StackPanel();
            var floatButton = new FloatButton
            {
                IsGlobal = true,
            };
            container.Children.Add(floatButton);

            var window = new Window
            {
                Content = new Grid
                {
                    Children =
                    {
                        container,
                    },
                },
                Width = 600,
                Height = 400,
            };

            window.Show();
            WpfTestHost.Pump();

            OverlayHost.Get(window).Should().NotBeNull();
            container.Children.Count.Should().Be(0);
            ((Grid)window.Content).Children.Count.Should().BeGreaterThan(1);

            floatButton.IsGlobal = false;
            WpfTestHost.Pump();

            container.Children.Count.Should().Be(1);
            container.Children[0].Should().BeSameAs(floatButton);
            window.Close();
        });
    }


    [TestMethod]
    public void Dropdown_MenuItemWiringRaisesItemClickAndCloses()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());

            var item = new DropdownItem { Key = "save", Content = "Save" };
            var menu = new DropdownMenu();
            menu.Items.Add(item);

            // The dropdown itself stays out of the visual tree so its template
            // popup never opens a real HWND; the menu wiring under test is
            // independent of the template.
            var dropdown = new Dropdown
            {
                Content = "Actions",
                Menu = menu,
                Trigger = AntdDropdownTrigger.Click,
            };

            var window = new Window
            {
                Content = new Grid
                {
                    Children =
                    {
                        menu,
                    },
                },
                Width = 400,
                Height = 300,
            };

            window.Show();
            WpfTestHost.Pump();

            var visibleStates = new List<bool>();
            dropdown.VisibleChange += (_, e) => visibleStates.Add(e.Visible);
            var clickedItems = new List<DropdownItem?>();
            dropdown.ItemClick += (_, e) => clickedItems.Add(e.Item);

            dropdown.Show();
            WpfTestHost.Pump();
            dropdown.IsOpen.Should().BeTrue();

            item.RaiseEvent(new RoutedEventArgs(DropdownItem.ClickEvent, item));
            WpfTestHost.Pump();

            clickedItems.Should().ContainSingle().Which.Should().BeSameAs(item);
            dropdown.IsOpen.Should().BeFalse();
            visibleStates.Should().ContainInOrder(true, false);
            window.Close();
        });
    }


    [TestMethod]
    public void FloatButton_ShouldAttachToOverlayHostWhenGlobalInsideContentPresenter()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());

            var floatButton = new FloatButton
            {
                IsGlobal = true,
            };

            var presenter = new ContentPresenter
            {
                Content = floatButton,
            };

            var window = new Window
            {
                Content = new Grid
                {
                    Children =
                    {
                        presenter,
                    },
                },
                Width = 600,
                Height = 400,
            };

            window.Show();
            WpfTestHost.Pump();

            OverlayHost.Get(window).Should().NotBeNull();
            presenter.Content.Should().BeNull();
            ((Grid)window.Content).Children.Count.Should().BeGreaterThan(1);

            floatButton.IsGlobal = false;
            WpfTestHost.Pump();

            presenter.Content.Should().BeSameAs(floatButton);
            window.Close();
        });
    }
    [TestMethod]
    public void Modal_PreCancelledRequestDoesNotAttachOverlay()
    {
        WpfTestHost.Run(() =>
        {
            var window = new Window { Content = new Grid() };
            using var source = new System.Threading.CancellationTokenSource();
            source.Cancel();
            var task = new ModalService().ShowAsync(window, new ModalRequest { Title = "Cancelled" }, source.Token);
            task.IsCompletedSuccessfully.Should().BeTrue();
            task.Result.Should().BeNull();
            OverlayHost.Get(window).Should().BeNull();
            window.Close();
        });
    }

    [TestMethod]
    public void Modal_CancellationFromWorkerCompletesWithoutBlockingDispatcher()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var window = CreateWindow(new Grid());
            using var source = new System.Threading.CancellationTokenSource();
            var task = new ModalService().ShowAsync(window, new ModalRequest { Title = "Cancel" }, source.Token);
            var cancel = Task.Run(() => source.Cancel());
            // The worker must not wait for this STA dispatcher.
            bool returned = cancel.Wait(TimeSpan.FromSeconds(3));
            WpfTestHost.Pump();
            returned.Should().BeTrue();
            task.IsCompletedSuccessfully.Should().BeTrue();
            task.Result.Should().BeNull();
            window.Close();
        });
    }
    [TestMethod]
    public void Modal_ReusesEditorAcrossRepeatedCancellation()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var window = CreateWindow(new Grid());
            var editor = new Input { Text = "Preserved" };
            try
            {
                window.Show();
                for (int cycle = 0; cycle < 25; cycle++)
                {
                    using var source = new System.Threading.CancellationTokenSource();
                    var task = new ModalService().ShowAsync(window,
                        new ModalRequest { Title = "Edit", Content = editor }, source.Token);
                    source.Cancel();
                    WpfTestHost.Pump();
                    task.IsCompletedSuccessfully.Should().BeTrue();
                    task.Result.Should().BeNull();
                    editor.Parent.Should().BeNull();
                }
                editor.Text.Should().Be("Preserved");
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void Toasts_ClosingOwnerBeforeFirstShowClearsLongRunningTimers()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var window = CreateWindow(new Grid());
            var host = OverlayHost.Attach(window);
            var items = new List<Border>();
            for (int i = 0; i < 100; i++)
                items.Add(host.ShowMessage(window, "Pending " + i, MessageKind.Info, TimeSpan.FromHours(1)));
            host.ActiveToastCount.Should().Be(100);
            window.Close();
            WpfTestHost.Pump();
            host.ActiveToastCount.Should().Be(0);
            items.Should().OnlyContain(item => item.Parent == null);
        });
    }

    [TestMethod]
    public void Toasts_InvalidDurationDoesNotLeaveVisualOrTimer()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var window = CreateWindow(new Grid());
            var host = OverlayHost.Attach(window);
            Action show = () => host.ShowMessage(window, "Invalid", MessageKind.Info, TimeSpan.FromSeconds(-1));
            show.Should().Throw<ArgumentOutOfRangeException>();
            host.ActiveToastCount.Should().Be(0);
            window.Close();
        });
    }

}
