using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using FluentAssertions;
using Vktun.Antd.Avalonia;
using AntdButton = Vktun.Antd.Avalonia.Button;
using AntdComboBox = Vktun.Antd.Avalonia.ComboBox;
using AntdProgress = Vktun.Antd.Avalonia.Progress;
using AntdSlider = Vktun.Antd.Avalonia.Slider;
using AntdSwitch = Vktun.Antd.Avalonia.Switch;

namespace Vktun.Antd.Avalonia.Tests;

[TestClass]
public sealed class AvaloniaControlsTests
{
    [TestMethod]
    public void AvaloniaControls_ShouldExposeWpfAlignedSurface()
    {
        var controlTypes = new[]
        {
            typeof(Alert),
            typeof(Avatar),
            typeof(Badge),
            typeof(Breadcrumb),
            typeof(AntdButton),
            typeof(Calendar),
            typeof(Card),
            typeof(Checkbox),
            typeof(Collapse),
            typeof(AntdComboBox),
            typeof(DatePicker),
            typeof(Descriptions),
            typeof(Divider),
            typeof(Drawer),
            typeof(Dropdown),
            typeof(Empty),
            typeof(Flex),
            typeof(FloatButton),
            typeof(Form),
            typeof(Grid),
            typeof(Row),
            typeof(Col),
#pragma warning disable CS0618
            typeof(IconButton),
#pragma warning restore CS0618
            typeof(Input),
            typeof(InputNumber),
            typeof(Layout),
            typeof(List),
            typeof(Menu),
            typeof(Pagination),
            typeof(PasswordInput),
            typeof(Popconfirm),
            typeof(AntdProgress),
            typeof(Radio),
            typeof(Result),
            typeof(Segmented),
            typeof(Skeleton),
            typeof(AntdSlider),
            typeof(Space),
            typeof(Spin),
            typeof(Splitter),
            typeof(Statistic),
            typeof(Steps),
            typeof(AntdSwitch),
            typeof(Table),
            typeof(Tabs),
            typeof(Tag),
            typeof(Timeline),
            typeof(Tooltip),
            typeof(Typography),
            typeof(TypographyTitle),
            typeof(TypographyText),
            typeof(TypographyParagraph),
            typeof(Watermark),
        };

        controlTypes.Should().OnlyContain(static type => type.IsPublic);
    }

    [TestMethod]
    public void StyledProperties_ShouldRoundTripCommonControls()
    {
        var button = new AntdButton
        {
            Type = AntdButtonType.Primary,
            Size = AntdControlSize.Large,
            Status = AntdStatus.Warning,
            Icon = "+",
        };

        var input = new Input
        {
            Prefix = "@",
            Suffix = ".com",
            Status = AntdStatus.Success,
            Size = AntdControlSize.Small,
            Variant = AntdInputVariant.Filled,
        };

        var tag = new Tag
        {
            Color = AntdTagColor.Success,
            IsClosable = true,
            IsCheckable = true,
            IsChecked = true,
            Borderless = true,
            Content = "Ready",
        };

        button.Type.Should().Be(AntdButtonType.Primary);
        button.Size.Should().Be(AntdControlSize.Large);
        button.Status.Should().Be(AntdStatus.Warning);
        button.Icon.Should().Be("+");
        input.Prefix.Should().Be("@");
        input.Suffix.Should().Be(".com");
        input.Status.Should().Be(AntdStatus.Success);
        input.Size.Should().Be(AntdControlSize.Small);
        input.Variant.Should().Be(AntdInputVariant.Filled);
        tag.Color.Should().Be(AntdTagColor.Success);
        tag.IsClosable.Should().BeTrue();
        tag.IsCheckable.Should().BeTrue();
        tag.IsChecked.Should().BeTrue();
        tag.Borderless.Should().BeTrue();
    }

    [TestMethod]
    public void InputNumberAndPagination_ShouldCoerceValues()
    {
        var inputNumber = new InputNumber
        {
            Minimum = 0,
            Maximum = 10,
            Precision = 2,
            Value = 12.345d,
        };

        var pagination = new Pagination
        {
            Total = 500,
            PageSize = 10,
            CurrentPage = 999,
        };

        inputNumber.Value.Should().Be(10d);

        inputNumber.Value = 3.333d;

        inputNumber.Value.Should().Be(3.33d);
        pagination.PageCount.Should().Be(50);
        pagination.CurrentPage.Should().Be(50);
    }

    [TestMethod]
    public void Tabs_ShouldSelectFirstEnabledPaneAndSwitchByCommand()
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

        tabs.SelectTabCommand.Execute(codePane);

        tabs.SelectedIndex.Should().Be(1);
        tabs.SelectedKey.Should().Be("code");
        tabs.SelectedItem.Should().BeSameAs(codePane);
        codePane.IsSelected.Should().BeTrue();
        designPane.IsSelected.Should().BeFalse();
    }

    [TestMethod]
    public void DropdownFamily_ShouldExposeDropdownMenuAndDropdownItem()
    {
        var menu = new DropdownMenu
        {
            SelectedKey = "a",
            Selectable = true,
            Multiple = false,
            ItemsSource = new[]
            {
                new DropdownItem { Key = "a", Header = "A", IsDisabled = false },
                new DropdownItem { IsDivider = true, Danger = false },
            },
        };

        menu.SelectedKey.Should().Be("a");
        menu.Selectable.Should().BeTrue();
        menu.Items.Should().HaveCount(2);
    }

    [TestMethod]
    public void Dropdown_OpenWhileDetachedFromVisualTreeShouldBeNoOp()
    {
        var dropdown = new Dropdown
        {
            Content = "trigger",
            Overlay = new DropdownMenu(),
            Trigger = AntdDropdownTrigger.Click,
            Placement = global::Avalonia.Controls.PlacementMode.Top,
        };

        dropdown.Open();
        dropdown.IsOpen.Should().BeFalse();

        dropdown.Toggle();
        dropdown.IsOpen.Should().BeFalse();

        dropdown.Close();
        dropdown.IsOpen.Should().BeFalse();
        dropdown.Placement.Should().Be(global::Avalonia.Controls.PlacementMode.Top);
        dropdown.Trigger.Should().Be(AntdDropdownTrigger.Click);
    }

    [TestMethod]
    public void Drawer_ShouldToggleStateAndRoundTripProperties()
    {
        var drawer = new Drawer
        {
            Title = "Settings",
            Placement = AntdDrawerPlacement.Left,
            PanelWidth = 320,
            PanelHeight = 200,
            ShowMask = false,
            MaskClosable = false,
        };

        drawer.IsOpen.Should().BeFalse();

        drawer.Open();
        drawer.IsOpen.Should().BeTrue();

        drawer.Toggle();
        drawer.IsOpen.Should().BeFalse();

        drawer.Title.Should().Be("Settings");
        drawer.Placement.Should().Be(AntdDrawerPlacement.Left);
        drawer.PanelWidth.Should().Be(320d);
        drawer.PanelHeight.Should().Be(200d);
        drawer.ShowMask.Should().BeFalse();
        drawer.MaskClosable.Should().BeFalse();
    }

    [TestMethod]
    public void CollapsePanel_ShouldToggleAndRaiseExpandedChanged()
    {
        var panel = new CollapsePanel { Key = "a", Header = "A", Extra = "x", Content = "body" };
        var fired = 0;
        panel.IsExpandedChanged += (_, _) => fired++;

        panel.IsExpanded.Should().BeFalse();

        panel.Toggle();
        panel.IsExpanded.Should().BeTrue();
        fired.Should().Be(1);

        panel.Disabled = true;
        panel.Toggle();
        panel.IsExpanded.Should().BeTrue();
        fired.Should().Be(1);
    }

    [TestMethod]
    public void Collapse_AccordionShouldCollapseSiblingPanels()
    {
        var first = new CollapsePanel { Key = "a", Header = "A" };
        var second = new CollapsePanel { Key = "b", Header = "B" };
        var third = new CollapsePanel { Key = "c", Header = "C" };
        var collapse = new Collapse
        {
            Accordion = true,
            ItemsSource = new[] { first, second, third },
        };

        first.IsExpanded = true;

        first.IsExpanded.Should().BeTrue();
        second.IsExpanded.Should().BeFalse();

        second.IsExpanded = true;

        second.IsExpanded.Should().BeTrue();
        first.IsExpanded.Should().BeFalse();
        third.IsExpanded.Should().BeFalse();

        // Non-accordion collapses keep independent state.
        collapse.SetValue(Collapse.AccordionProperty, false);
        third.IsExpanded = true;

        second.IsExpanded.Should().BeTrue();
        third.IsExpanded.Should().BeTrue();
    }

    [TestMethod]
    public void Popconfirm_RaiseMethodsShouldFireEventsWithoutPopup()
    {
        var confirmed = 0;
        var cancelled = 0;
        var popconfirm = new Popconfirm
        {
            Title = "Delete?",
            OkText = "Yes",
            CancelText = "No",
            Content = "Delete",
        };
        popconfirm.Confirm += (_, _) => confirmed++;
        popconfirm.Cancel += (_, _) => cancelled++;

        popconfirm.Open();
        popconfirm.IsOpen.Should().BeFalse(); // detached from the tree: no-op

        popconfirm.RaiseConfirm();
        popconfirm.RaiseCancel();

        confirmed.Should().Be(1);
        cancelled.Should().Be(1);
        popconfirm.IsOpen.Should().BeFalse();
        popconfirm.OkText.Should().Be("Yes");
        popconfirm.CancelText.Should().Be("No");
    }

    [TestMethod]
    public void Menu_SelectShouldDeselectOtherItemsAndTrackKey()
    {
        var inbox = new MenuItem { Key = "inbox", Header = "Inbox" };
        var users = new MenuItem { Key = "users", Header = "Users" };
        var mail = new Submenu
        {
            Key = "mail",
            Header = "Mail",
            ItemsSource = new[] { inbox, users },
        };
        var menu = new Menu
        {
            ItemsSource = new object[] { mail },
        };

        menu.SelectedKey.Should().BeNull();

        menu.Select(inbox);
        inbox.IsSelected.Should().BeTrue();
        menu.SelectedKey.Should().Be("inbox");

        menu.Select(users);
        users.IsSelected.Should().BeTrue();
        inbox.IsSelected.Should().BeFalse();
        menu.SelectedKey.Should().Be("users");
    }

    [TestMethod]
    public void MenuItem_HasSubmenuShouldTrackItemsSource()
    {
        var item = new MenuItem { Header = "Group" };
        item.HasSubmenu.Should().BeFalse();

        var children = new System.Collections.ObjectModel.ObservableCollection<MenuItem>
        {
            new() { Header = "Child" },
        };
        item.ItemsSource = children;
        item.HasSubmenu.Should().BeTrue();

        children.Clear();
        item.HasSubmenu.Should().BeFalse();
    }

    [TestMethod]
    public void Steps_CurrentShouldDriveItemStatusAndNumbers()
    {
        var draft = new Step { Title = "Draft" };
        var review = new Step { Title = "Review" };
        var ship = new Step { Title = "Ship" };
        var steps = new Steps
        {
            ItemsSource = new[] { draft, review, ship },
        };

        draft.Status.Should().Be(AntdStepStatus.Process);
        review.Status.Should().Be(AntdStepStatus.Wait);
        draft.Number.Should().Be(1);
        ship.IsLast.Should().BeTrue();
        draft.IsCurrent.Should().BeTrue();

        steps.Current = 1;

        draft.Status.Should().Be(AntdStepStatus.Finish);
        review.Status.Should().Be(AntdStepStatus.Process);
        review.IsCurrent.Should().BeTrue();
        draft.IsCurrent.Should().BeFalse();

        steps.Status = AntdStepStatus.Error;

        review.Status.Should().Be(AntdStepStatus.Error);

        steps.MoveTo(99);
        steps.Current.Should().Be(2);

        steps.MoveTo(-5);
        steps.Current.Should().Be(0);
    }

    [TestMethod]
    public void Timeline_ShouldMarkLastItemAndRoundTripItemProperties()
    {
        var first = new TimelineItem { Label = "09:00", Content = "Created" };
        var second = new TimelineItem { Content = "Published", Color = AntdTimelineColor.Green, Position = AntdTimelinePosition.Right };
        var timeline = new Timeline
        {
            Pending = "Uploading...",
            ItemsSource = new[] { first, second },
        };

        first.IsLast.Should().BeFalse();
        second.IsLast.Should().BeTrue();
        timeline.Pending.Should().Be("Uploading...");
        second.Color.Should().Be(AntdTimelineColor.Green);
        second.Position.Should().Be(AntdTimelinePosition.Right);

        var extra = new System.Collections.ObjectModel.ObservableCollection<TimelineItem> { first, second };
        timeline.ItemsSource = extra;
        second.IsLast.Should().BeTrue();

        extra.Add(new TimelineItem());
        second.IsLast.Should().BeFalse();
    }

    [TestMethod]
    public void Watermark_ShouldRoundTripPropertiesWithWpfDefaults()
    {
        var watermark = new Watermark
        {
            Text = "Vktun.Antd",
            Angle = -30d,
            GapX = 220d,
            GapY = 140d,
            Content = "body",
        };

        watermark.Text.Should().Be("Vktun.Antd");
        watermark.Angle.Should().Be(-30d);
        watermark.GapX.Should().Be(220d);
        watermark.GapY.Should().Be(140d);

        var defaults = new Watermark();
        defaults.Angle.Should().Be(-24d);
        defaults.GapX.Should().Be(180d);
        defaults.GapY.Should().Be(120d);
        defaults.Opacity.Should().Be(0.12d);
        defaults.FontSize.Should().Be(18d);
    }

    [TestMethod]
    public void OverlayHost_FloatButtonPlacementShouldFollowPlacementProperty()
    {
        var root = new global::Avalonia.Controls.Grid();
        var host = OverlayHost.Attach(root);
        var button = new FloatButton
        {
            Placement = AntdFloatButtonPlacement.TopLeft,
            GlobalMargin = new global::Avalonia.Thickness(8),
        };

        host.AddFloatButton(button);

        button.HorizontalAlignment.Should().Be(global::Avalonia.Layout.HorizontalAlignment.Left);
        button.VerticalAlignment.Should().Be(global::Avalonia.Layout.VerticalAlignment.Top);
        button.Margin.Should().Be(new global::Avalonia.Thickness(8));

        button.Placement = AntdFloatButtonPlacement.BottomRight;
        host.UpdateFloatButton(button);

        button.HorizontalAlignment.Should().Be(global::Avalonia.Layout.HorizontalAlignment.Right);
        button.VerticalAlignment.Should().Be(global::Avalonia.Layout.VerticalAlignment.Bottom);

        host.RemoveFloatButton(button);
        button.Parent.Should().NotBeSameAs(host);
    }

    [TestMethod]
    public void InputNumber_ShouldCoerceWhenSetThroughStyledProperty()
    {
        // Bindings and style setters bypass CLR wrappers; coercion must still apply.
        var inputNumber = new InputNumber();
        inputNumber.SetValue(InputNumber.MinimumProperty, 0);
        inputNumber.SetValue(InputNumber.MaximumProperty, 10);
        inputNumber.SetValue(InputNumber.PrecisionProperty, 1);

        inputNumber.SetValue(InputNumber.ValueProperty, 42d);

        inputNumber.Value.Should().Be(10d);

        inputNumber.SetValue(InputNumber.ValueProperty, 3.14159d);

        inputNumber.Value.Should().Be(3.1d);
    }

    [TestMethod]
    public void Tag_CheckedChangedShouldFireWhenSetThroughStyledProperty()
    {
        var tag = new Tag();
        var fired = false;
        tag.CheckedChanged += (_, _) => fired = true;

        tag.SetValue(Tag.IsCheckedProperty, true);

        fired.Should().BeTrue();
    }

    [TestMethod]
    public void Pagination_CommandsShouldMoveCurrentPage()
    {
        var pagination = new Pagination { Total = 45, PageSize = 10, CurrentPage = 2 };

        pagination.NextPageCommand.Execute(null);

        pagination.CurrentPage.Should().Be(3);

        pagination.PrevPageCommand.Execute(null);
        pagination.PrevPageCommand.Execute(null);
        pagination.PrevPageCommand.Execute(null);

        pagination.CurrentPage.Should().Be(1);
        pagination.PageCount.Should().Be(5);
    }

    [TestMethod]
    public void Statistic_FormattedValueShouldTrackValueChanges()
    {
        var statistic = new Statistic { Title = "Conversion", Value = 0.2734, ValueFormat = "{0:P1}" };

        statistic.FormattedValue.Should().Be("27.3 %");

        statistic.SetValue(Statistic.ValueProperty, 0.5);

        statistic.FormattedValue.Should().Be("50.0 %");
    }

    [TestMethod]
    public void Menu_MenuThemeShouldNotShadowControlTheme()
    {
        var menu = new Menu
        {
            MenuTheme = AntdMenuTheme.Dark,
            Mode = AntdMenuMode.Inline,
        };

        menu.MenuTheme.Should().Be(AntdMenuTheme.Dark);

        // The inherited ControlTheme Theme property must remain assignable.
        var controlTheme = new global::Avalonia.Styling.ControlTheme(typeof(Menu));
        menu.Theme = controlTheme;

        menu.Theme.Should().BeSameAs(controlTheme);
    }

    [TestMethod]
    public void Tabs_SelectionShouldUpdateThroughStyledProperties()
    {
        var designPane = new TabPane { Key = "design", Header = "Design" };
        var codePane = new TabPane { Key = "code", Header = "Code" };
        var tabs = new Tabs();
        tabs.SetValue(Tabs.ItemsProperty, new ObservableCollection<TabPane> { designPane, codePane });

        tabs.GetValue(Tabs.SelectedItemProperty).Should().Be(designPane);

        tabs.SetValue(Tabs.SelectedIndexProperty, 1);

        tabs.SelectedKey.Should().Be("code");
        codePane.IsSelected.Should().BeTrue();
    }

    [TestMethod]
    public void ThemeResources_ShouldExposeTagPresetBrushesPerMode()
    {
        var light = new AntdThemeResources();
        var dark = new AntdThemeResources { Theme = AntdThemeMode.Dark };

        light[AntdTagPresets.BackgroundKey(AntdTagColor.Blue)].Should().BeAssignableTo<ISolidColorBrush>();
        dark[AntdTagPresets.ForegroundKey(AntdTagColor.Blue)].Should().BeAssignableTo<ISolidColorBrush>();

        var lightBlue = (ISolidColorBrush)light[AntdTagPresets.BackgroundKey(AntdTagColor.Blue)];
        var darkBlue = (ISolidColorBrush)dark[AntdTagPresets.BackgroundKey(AntdTagColor.Blue)];
        (lightBlue.Color.R + lightBlue.Color.G + lightBlue.Color.B)
            .Should()
            .BeGreaterThan(darkBlue.Color.R + darkBlue.Color.G + darkBlue.Color.B);
    }

    [TestMethod]
    public void ThemeManager_ApplyShouldSyncPlatformThemeVariant()
    {
        var application = new Application();

        AntdThemeManager.Current.Apply(application, AntdThemeMode.Dark);

        application.RequestedThemeVariant.Should().Be(global::Avalonia.Styling.ThemeVariant.Dark);

        AntdThemeManager.Current.Apply(application, AntdThemeMode.Compact);

        application.RequestedThemeVariant.Should().Be(global::Avalonia.Styling.ThemeVariant.Light);
    }

    [TestMethod]
    public void ThemeManager_ShouldUpdateExistingThemeResources()
    {
        var application = new Application();
        var themeResources = new AntdThemeResources();
        application.Resources.MergedDictionaries.Add(themeResources);

        AntdThemeManager.Current.Apply(application, AntdThemeMode.Dark, new AntdSeedToken { PrimaryColor = AntdColor.Parse("#FF69B4") });

        themeResources.Theme.Should().Be(AntdThemeMode.Dark);
        var brush = themeResources[AntdResourceKeys.BrushPrimary].Should().BeAssignableTo<ISolidColorBrush>().Subject;
        brush.Color.Should().Be(Color.FromRgb(255, 105, 180));
    }

    [TestMethod]
    public void ThemeManager_ShouldUpdateRootThemeResources()
    {
        var application = new Application
        {
            Resources = new AntdThemeResources(),
        };

        AntdThemeManager.Current.Apply(application, AntdThemeMode.Dark, new AntdSeedToken { PrimaryColor = AntdColor.Parse("#FF69B4") });

        var themeResources = application.Resources.Should().BeOfType<AntdThemeResources>().Subject;
        themeResources.Theme.Should().Be(AntdThemeMode.Dark);
        var brush = application.Resources[AntdResourceKeys.BrushPrimary].Should().BeAssignableTo<ISolidColorBrush>().Subject;
        brush.Color.Should().Be(Color.FromRgb(255, 105, 180));
    }

    [TestMethod]
    public void OverlayHost_ShouldReusePanelOwnedHostAndClearTransientState()
    {
        var root = new global::Avalonia.Controls.Grid();
        var host = OverlayHost.Attach(root);
        OverlayHost.Attach(root).Should().BeSameAs(host);
        root.Children.OfType<OverlayHost>().Should().ContainSingle();

        host.ShowMessage("Saved", MessageKind.Success, TimeSpan.FromSeconds(30));
        host.ShowNotification(new NotificationRequest { Title = "Uploaded" });
        var first = host.ShowModalAsync(new ModalRequest { Title = "First" });
        var second = host.ShowModalAsync(new ModalRequest { Title = "Second" });

        host.ClearTransient();
        host.Items.Should().BeEmpty();
        first.IsCompletedSuccessfully.Should().BeTrue();
        second.IsCompletedSuccessfully.Should().BeTrue();
        first.Result.Should().BeFalse();
        second.Result.Should().BeFalse();

        // Reusing the same panel must not add a second overlay host.
        OverlayHost.Attach(root).Should().BeSameAs(host);
        var next = host.ShowModalAsync(new ModalRequest { Title = "Next" });
        host.CloseLatestModal(true);
        next.Result.Should().BeTrue();
        host.ClearTransient();
        root.Children.Remove(host);
        OverlayHost.Get(root).Should().BeNull();
        OverlayHost.Attach(root).Should().NotBeSameAs(host);
        root.Children.OfType<OverlayHost>().Should().ContainSingle();
    }

    [TestMethod]
    public void OverlayHost_InvalidDuration_ShouldNotCreateAnEntry()
    {
        var host = OverlayHost.Attach(new global::Avalonia.Controls.Grid());
        Action invalid = () => host.ShowMessage("Invalid", MessageKind.Info, TimeSpan.FromSeconds(-1));
        invalid.Should().Throw<ArgumentOutOfRangeException>();
        host.Items.Should().BeEmpty();
    }

    [TestMethod]
    public void OverlayServices_ShouldAttachHostAndCompleteModalTasks()
    {
        var root = new global::Avalonia.Controls.Grid();
        var messageService = new MessageService();
        var notificationService = new NotificationService();
        var modalService = new ModalService();

        messageService.Show(root, "Saved", MessageKind.Success);
        notificationService.Show(root, new NotificationRequest { Title = "Uploaded", Description = "File complete" });
        var modalTask = modalService.ShowAsync(root, new ModalRequest { Title = "Confirm", Content = "Continue?" });

        var host = OverlayHost.Get(root);

        host.Should().NotBeNull();
        host!.Items.Count.Should().Be(3);
        modalTask.IsCompleted.Should().BeFalse();

        host.CloseLatestModal(true);

        modalTask.IsCompletedSuccessfully.Should().BeTrue();
        modalTask.Result.Should().BeTrue();
    }

    [TestMethod]
    public void OverlayServices_ShouldPairEachModalWithItsOwnCompletion()
    {
        var root = new global::Avalonia.Controls.Grid();
        var modalService = new ModalService();

        var firstTask = modalService.ShowAsync(root, new ModalRequest { Title = "First", Content = "1" });
        var secondTask = modalService.ShowAsync(root, new ModalRequest { Title = "Second", Content = "2" });

        var host = OverlayHost.Get(root)!;

        host.CloseLatestModal(false);

        secondTask.IsCompletedSuccessfully.Should().BeTrue();
        secondTask.Result.Should().BeFalse();
        firstTask.IsCompleted.Should().BeFalse();
        host.Items.Count.Should().Be(1);
    }
}
