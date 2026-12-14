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
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using FluentAssertions;
using Vktun.Antd.Wpf;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class ControlTemplateTests
{
    [TestMethod]
    public void ComboBoxTemplate_ShouldExposePopupPartsAndReactToThemeSwitch()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());

            var comboBox = new ComboBox
            {
                Width = 220,
                ItemsSource = new[] { "Ocean", "Aurora", "Nebula" },
                SelectedIndex = 0,
            };

            var window = new Window
            {
                Content = comboBox,
                Width = 420,
                Height = 240,
            };

            try
            {
                window.Show();
                comboBox.ApplyTemplate();
                comboBox.IsDropDownOpen = true;
                WpfTestHost.Pump();

                var popup = comboBox.Template.FindName("PART_Popup", comboBox).Should().BeOfType<Popup>().Subject;
                var popupBorder = comboBox.Template.FindName("PART_PopupBorder", comboBox).Should().BeOfType<Border>().Subject;
                var arrow = comboBox.Template.FindName("PART_Arrow", comboBox).Should().BeOfType<Path>().Subject;
                var border = comboBox.Template.FindName("Border", comboBox).Should().BeOfType<Border>().Subject;

                // HandyControl-inspired design: Popup positions relative to Border (not entire ComboBox)
                popup.PlacementTarget.Should().BeSameAs(border);
                ((SolidColorBrush)popupBorder.Background).Color.Should().Be(((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushBgElevated]).Color);
                ((SolidColorBrush)arrow.Stroke).Color.Should().Be(((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushPrimary]).Color);

                AntdThemeManager.Current.Apply(Application.Current, AntdThemeMode.Dark);
                comboBox.IsDropDownOpen = false;
                comboBox.ApplyTemplate();
                comboBox.IsDropDownOpen = true;
                WpfTestHost.Pump();

                popupBorder = comboBox.Template.FindName("PART_PopupBorder", comboBox).Should().BeOfType<Border>().Subject;
                popupBorder.Background.Should().BeOfType<SolidColorBrush>();
                popupBorder.BorderBrush.Should().BeOfType<SolidColorBrush>();
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void ComboBoxToggleSurface_ShouldProvideHitTestAreaAndToggleDropDown()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());

            var comboBox = new ComboBox
            {
                Width = 220,
                ItemsSource = new[] { "Ocean", "Aurora", "Nebula" },
                SelectedIndex = 0,
            };

            var window = new Window
            {
                Content = comboBox,
                Width = 420,
                Height = 240,
            };

            try
            {
                window.Show();
                comboBox.ApplyTemplate();
                WpfTestHost.Pump();

                var toggle = comboBox.Template.FindName("PART_DropDownToggle", comboBox).Should().BeOfType<ToggleBlock>().Subject;
                toggle.ApplyTemplate();
                WpfTestHost.Pump();

                VisualTreeHelper.GetChild(toggle, 0).Should().BeOfType<Border>();
                comboBox.IsDropDownOpen.Should().BeFalse();

                InvokeToggleBlockMouseDown(toggle);
                WpfTestHost.Pump();

                comboBox.IsDropDownOpen.Should().BeTrue();
                toggle.IsChecked.Should().BeTrue();

                InvokeToggleBlockMouseDown(toggle);
                WpfTestHost.Pump();

                comboBox.IsDropDownOpen.Should().BeFalse();
                toggle.IsChecked.Should().BeFalse();
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void Popconfirm_ShouldOpenOnTriggerClick_AndRaiseConfirmWhenConfirmed()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var popconfirm = new Popconfirm
            {
                Title = "Confirm delete?",
                Content = new Button { Content = "Delete" },
            };

            var window = CreateWindow(popconfirm);

            try
            {
                window.Show();
                popconfirm.ApplyTemplate();
                WpfTestHost.Pump();

                popconfirm.IsOpen.Should().BeFalse();

                InvokePopconfirmPreviewMouseDown(popconfirm);
                WpfTestHost.Pump();

                popconfirm.IsOpen.Should().BeTrue();

                var confirmed = false;
                popconfirm.Confirm += (_, _) => confirmed = true;

                var confirmButton = popconfirm.Template.FindName("PART_ConfirmButton", popconfirm)
                    .Should().BeOfType<Button>()
                    .Subject;
                confirmButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, confirmButton));
                WpfTestHost.Pump();

                confirmed.Should().BeTrue();
                popconfirm.IsOpen.Should().BeFalse();
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void DatePickerTemplate_ShouldExposePopupAndCalendarPartsAndReactToThemeSwitch()
    {
        WpfTestHost.Run(() =>
        {
            Application.Current!.Resources = new ResourceDictionary();
            Application.Current.Resources.MergedDictionaries.Add(new AntdThemeResources());

            var datePicker = new DatePicker
            {
                Width = 220,
                SelectedDate = new DateTime(2026, 4, 3),
                DisplayDate = new DateTime(2026, 4, 3),
            };

            var window = new Window
            {
                Content = datePicker,
                Width = 420,
                Height = 280,
            };

            try
            {
                window.Show();
                datePicker.ApplyTemplate();
                datePicker.IsDropDownOpen = true;
                WpfTestHost.Pump();

                var popup = datePicker.Template.FindName("PART_Popup", datePicker).Should().BeOfType<Popup>().Subject;
                var popupBorder = datePicker.Template.FindName("PART_PopupBorder", datePicker).Should().BeOfType<Border>().Subject;
                var calendar = datePicker.Template.FindName("PART_Calendar", datePicker).Should().BeOfType<Calendar>().Subject;

                popup.PlacementTarget.Should().BeSameAs(datePicker);
                datePicker.IsDropDownOpen.Should().BeTrue();
                calendar.ApplyTemplate();

                var calendarItem = calendar.Template.FindName("PART_CalendarItem", calendar).Should().BeOfType<CalendarItem>().Subject;
                calendarItem.ApplyTemplate();

                var headerButton = calendarItem.Template.FindName("PART_HeaderButton", calendarItem) as Button
                    ?? FindVisualChildren<Button>(calendarItem).FirstOrDefault(button => button.Name == "PART_HeaderButton");
                var dayButton = FindVisualChildren<CalendarDayButton>(calendarItem).FirstOrDefault();
                var selectedDay = FindVisualChildren<CalendarDayButton>(calendarItem).FirstOrDefault(button => button.IsSelected);

                popupBorder.Background.Should().BeOfType<SolidColorBrush>();

                if (headerButton is not null)
                {
                    headerButton.Background.Should().BeOfType<SolidColorBrush>();
                    ((SolidColorBrush)headerButton.Background).Color.Should().Be(((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushFillQuaternary]).Color);
                }

                dayButton.Should().NotBeNull();
                calendar.CalendarDayButtonStyle.Should().NotBeNull();
                dayButton!.Style.Should().BeSameAs(calendar.CalendarDayButtonStyle);
                dayButton.FontSize.Should().Be((double)Application.Current.Resources[AntdResourceKeys.FontSizeSmall]);

                if (selectedDay is not null)
                {
                    selectedDay.Style.Should().BeSameAs(calendar.CalendarDayButtonStyle);
                }

                AntdThemeManager.Current.Apply(Application.Current, AntdThemeMode.Dark);
                datePicker.IsDropDownOpen = false;
                datePicker.ApplyTemplate();
                datePicker.IsDropDownOpen = true;
                WpfTestHost.Pump();

                popupBorder = datePicker.Template.FindName("PART_PopupBorder", datePicker).Should().BeOfType<Border>().Subject;
                popupBorder.Background.Should().BeOfType<SolidColorBrush>();
                popupBorder.BorderBrush.Should().BeOfType<SolidColorBrush>();
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void AlertTemplate_ShouldResolveSemanticBrushesShowDescriptionAndClose()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var alert = new Alert
            {
                Type = AntdAlertType.Success,
                Message = "Build succeeded",
                Description = "All packages compiled cleanly.",
                ShowIcon = true,
                Closable = true,
            };

            var window = CreateWindow(alert);

            try
            {
                window.Show();
                alert.ApplyTemplate();
                WpfTestHost.Pump();

                var rootBorder = alert.Template.FindName("RootBorder", alert).Should().BeOfType<Border>().Subject;
                var description = alert.Template.FindName("DescriptionPresenter", alert).Should().BeOfType<ContentPresenter>().Subject;
                var closeButton = alert.Template.FindName("PART_CloseButton", alert).Should().BeAssignableTo<ButtonBase>().Subject;

                var expectedLightBg = ((SolidColorBrush)Application.Current!.Resources[AntdResourceKeys.BrushSuccessBg]).Color;
                var expectedLightBorder = ((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushSuccessBorder]).Color;
                ((SolidColorBrush)rootBorder.Background).Color.Should().Be(expectedLightBg);
                ((SolidColorBrush)rootBorder.BorderBrush).Color.Should().Be(expectedLightBorder);
                description.Visibility.Should().Be(Visibility.Visible);

                AntdThemeManager.Current.Apply(Application.Current, AntdThemeMode.Dark);
                WpfTestHost.Pump();

                var expectedDarkBg = ((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushSuccessBg]).Color;
                ((SolidColorBrush)rootBorder.Background).Color.Should().Be(expectedDarkBg);
                expectedDarkBg.Should().NotBe(expectedLightBg);

                closeButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, closeButton));
                WpfTestHost.Pump();

                alert.IsClosed.Should().BeTrue();
                rootBorder.Visibility.Should().Be(Visibility.Collapsed);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void ProgressTemplate_ShouldRenderLineWidthAndCircleArc()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var lineProgress = new Progress
            {
                Width = 260,
                Percent = 50,
            };

            var circleProgress = new Progress
            {
                Type = AntdProgressType.Circle,
                Percent = 75,
                CircleWidth = 100,
            };

            var panel = new StackPanel();
            panel.Children.Add(lineProgress);
            panel.Children.Add(circleProgress);
            var window = CreateWindow(panel, width: 420, height: 320);

            try
            {
                window.Show();
                lineProgress.ApplyTemplate();
                circleProgress.ApplyTemplate();
                WpfTestHost.Pump();

                var track = lineProgress.Template.FindName("PART_Track", lineProgress).Should().BeOfType<Border>().Subject;
                var bar = lineProgress.Template.FindName("PART_ProgressBar", lineProgress).Should().BeOfType<Border>().Subject;
                var percentText = lineProgress.Template.FindName("PART_PercentText", lineProgress).Should().BeOfType<TextBlock>().Subject;

                percentText.Text.Should().Be("50%");
                bar.Width.Should().BeApproximately(track.ActualWidth * 0.5d, 1d);

                var arc = circleProgress.Template.FindName("PART_ProgressArc", circleProgress).Should().BeOfType<Path>().Subject;
                var circleText = circleProgress.Template.FindName("PART_PercentText", circleProgress).Should().BeOfType<TextBlock>().Subject;

                circleText.Text.Should().Be("75%");
                arc.Data.Should().NotBeNull();
                arc.Data!.IsEmpty().Should().BeFalse();
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void BadgeTemplate_ShouldKeepDotVisibleWhenCountIsNull()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var badge = new Badge
            {
                Dot = true,
                Content = new Button { Content = "Status" },
            };

            var window = CreateWindow(badge);

            try
            {
                window.Show();
                badge.ApplyTemplate();
                WpfTestHost.Pump();

                var badgeElement = badge.Template.FindName("BadgeElement", badge).Should().BeOfType<Border>().Subject;
                badgeElement.Visibility.Should().Be(Visibility.Visible);
                badgeElement.Width.Should().Be(8d);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void ButtonTemplate_ShouldApplyDashedOutlineAndPrimaryErrorSurface()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var dashedButton = new Button { Type = AntdButtonType.Dashed, Content = "Dashed" };
            var dangerPrimary = new Button { Type = AntdButtonType.Primary, Status = AntdStatus.Error, Content = "Delete" };
            var panel = new StackPanel();
            panel.Children.Add(dashedButton);
            panel.Children.Add(dangerPrimary);

            var window = CreateWindow(panel);

            try
            {
                window.Show();
                dashedButton.ApplyTemplate();
                dangerPrimary.ApplyTemplate();
                WpfTestHost.Pump();

                var dashedOutline = dashedButton.Template.FindName("DashedOutline", dashedButton).Should().BeOfType<Rectangle>().Subject;
                dashedOutline.Visibility.Should().Be(Visibility.Visible);

                var dangerRoot = dangerPrimary.Template.FindName("RootBorder", dangerPrimary).Should().BeOfType<Border>().Subject;
                var expectedError = ((SolidColorBrush)Application.Current!.Resources[AntdResourceKeys.BrushError]).Color;
                var expectedForeground = ((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushOnError]).Color;
                ((SolidColorBrush)dangerRoot.Background).Color.Should().Be(expectedError);
                ((SolidColorBrush)dangerPrimary.Foreground).Color.Should().Be(expectedForeground);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void SelectionTemplates_ShouldDistinguishIndeterminateCheckboxAndRadioButtonStyles()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var checkbox = new Checkbox { Content = "Partial", Indeterminate = true };
            var outlineRadio = new Radio { Content = "Outline", ButtonStyle = AntdRadioButtonStyle.Outline, IsChecked = true };
            var solidRadio = new Radio { Content = "Solid", ButtonStyle = AntdRadioButtonStyle.Solid, IsChecked = true };

            var panel = new StackPanel();
            panel.Children.Add(checkbox);
            panel.Children.Add(outlineRadio);
            panel.Children.Add(solidRadio);

            var window = CreateWindow(panel);

            try
            {
                window.Show();
                checkbox.ApplyTemplate();
                outlineRadio.ApplyTemplate();
                solidRadio.ApplyTemplate();
                WpfTestHost.Pump();

                var indeterminate = checkbox.Template.FindName("Indeterminate", checkbox).Should().BeOfType<Border>().Subject;
                indeterminate.Visibility.Should().Be(Visibility.Visible);

                var outlineBox = outlineRadio.Template.FindName("ButtonContainer", outlineRadio).Should().BeOfType<Border>().Subject;
                var solidBox = solidRadio.Template.FindName("ButtonContainer", solidRadio).Should().BeOfType<Border>().Subject;

                var expectedContainer = ((SolidColorBrush)Application.Current!.Resources[AntdResourceKeys.BrushBgContainer]).Color;
                var expectedPrimary = ((SolidColorBrush)Application.Current.Resources[AntdResourceKeys.BrushPrimary]).Color;

                ((SolidColorBrush)outlineBox.Background).Color.Should().Be(expectedContainer);
                ((SolidColorBrush)outlineBox.BorderBrush).Color.Should().Be(expectedPrimary);
                ((SolidColorBrush)solidBox.Background).Color.Should().Be(expectedPrimary);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void TableStyle_ShouldRespectDensityBordersAndLocalOverrides()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var table = new Table { Width = 400, Height = 180 };
            var window = CreateWindow(table, width: 460, height: 240);

            try
            {
                window.Show();
                table.ApplyTemplate();
                WpfTestHost.Pump();

                table.RowHeight.Should().Be(48d);
                table.GridLinesVisibility.Should().Be(DataGridGridLinesVisibility.None);
                table.EnableRowVirtualization.Should().BeTrue();
                table.EnableColumnVirtualization.Should().BeTrue();

                table.Bordered = true;
                table.GridLinesVisibility.Should().Be(DataGridGridLinesVisibility.All);
                table.BorderThickness.Should().Be(new Thickness(1));

                table.TableSize = AntdTableSize.Small;
                table.RowHeight.Should().Be(39d);
                table.TableSize = AntdTableSize.Middle;
                table.RowHeight.Should().Be(48d);
                table.TableSize = AntdTableSize.Large;
                table.RowHeight.Should().Be(71d);

                AntdThemeManager.Current.Apply(Application.Current!, AntdThemeMode.Compact);
                WpfTestHost.Pump();
                table.RowHeight.Should().Be(67d);

                table.RowHeight = 52d;
                table.TableSize = AntdTableSize.Small;
                table.RowHeight.Should().Be(52d);
                table.ClearValue(DataGrid.RowHeightProperty);
                table.RowHeight.Should().Be(35d);

                table.Bordered = false;
                table.GridLinesVisibility.Should().Be(DataGridGridLinesVisibility.None);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [TestMethod]
    public void TableState_ShouldShowEmptyAndLoadingAndRemoveOverlayWhenRowsArrive()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var rows = new ObservableCollection<string>();
            var table = new Table { ItemsSource = rows, Height = 180 };
            var window = CreateWindow(new AdornerDecorator { Child = table }, width: 460, height: 240);
            try
            {
                window.Show();
                WpfTestHost.Pump();
                var layer = AdornerLayer.GetAdornerLayer(table)!;
                layer.GetAdorners(table)!.Should().ContainSingle();
                layer.GetAdorners(table)!.Single().IsHitTestVisible.Should().BeFalse();

                table.Loading = true;
                WpfTestHost.Pump();
                layer.GetAdorners(table)!.Single().IsHitTestVisible.Should().BeTrue();

                rows.Add("First");
                WpfTestHost.Pump();
                layer.GetAdorners(table)!.Should().ContainSingle();

                table.Loading = false;
                WpfTestHost.Pump();
                layer.GetAdorners(table).Should().BeNullOrEmpty();

                rows.Clear();
                WpfTestHost.Pump();
                layer.GetAdorners(table)!.Should().ContainSingle();

                table.ShowEmptyState = false;
                WpfTestHost.Pump();
                layer.GetAdorners(table).Should().BeNullOrEmpty();
            }
            finally
            {
                window.Close();
            }
        });
    }

    [TestMethod]
    public void TableTemplate_ShouldInheritDataGridTemplateAndRenderRows()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var table = new Table
            {
                Width = 400,
                Height = 180,
                ItemsSource = new[]
                {
                    new { Name = "v1.0.0", Status = "Released" },
                    new { Name = "v0.9.0", Status = "Beta" },
                },
            };
            table.Columns.Add(new DataGridTextColumn { Header = "Version", Binding = new System.Windows.Data.Binding("Name") });
            table.Columns.Add(new DataGridTextColumn { Header = "Status", Binding = new System.Windows.Data.Binding("Status") });

            var window = CreateWindow(table, width: 460, height: 240);

            try
            {
                window.Show();
                table.ApplyTemplate();
                WpfTestHost.Pump();

                table.Template.Should().NotBeNull();
                var header = FindVisualChildren<DataGridColumnHeader>(table)
                    .First(h => ReferenceEquals(h.Column, table.Columns[0]));
                header.ApplyTemplate();
                header.Template.FindName("PART_LeftHeaderGripper", header).Should().BeOfType<Thumb>();
                header.Template.FindName("PART_RightHeaderGripper", header).Should().BeOfType<Thumb>();
                table.Columns[0].SortDirection = System.ComponentModel.ListSortDirection.Ascending;
                WpfTestHost.Pump();
                ((System.Windows.Shapes.Path)header.Template.FindName("SortGlyph", header))
                    .Visibility.Should().Be(Visibility.Visible);
                FindVisualChildren<DataGridRow>(table).Should().HaveCount(2);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void TabsTemplate_ShouldRenderHeaderButtonsAndPositionActiveIndicator()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var tabs = new Tabs
            {
                Width = 420,
                Height = 180,
                Items = new ObservableCollection<TabPane>
                {
                    new() { Key = "design", Header = "Design", Content = new TextBlock { Text = "Design body" } },
                    new() { Key = "code", Header = "Code", Content = new TextBlock { Text = "Code body" } },
                },
            };

            var window = CreateWindow(tabs, width: 480, height: 240);

            try
            {
                window.Show();
                tabs.ApplyTemplate();
                WpfTestHost.Pump();

                var headerHost = tabs.Template.FindName("PART_TabHeadersItemsControl", tabs)
                    .Should().BeOfType<TabHeaderItemsControl>()
                    .Subject;
                var headerButtons = FindVisualChildren<System.Windows.Controls.Button>(headerHost).ToList();
                headerButtons.Should().HaveCount(2);

                var indicator = tabs.Template.FindName("PART_ActiveIndicator", tabs)
                    .Should().BeOfType<Border>()
                    .Subject;
                indicator.Width.Should().BeGreaterThan(10);
                indicator.Opacity.Should().BeGreaterThan(0.5);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void Watermark_ShouldKeepFullContentOpacityAndExposeWatermarkOpacity()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var watermark = new Watermark
            {
                Text = "Ant Design WPF",
                Content = new TextBlock { Text = "Protected" },
            };

            var window = CreateWindow(watermark, width: 320, height: 180);

            try
            {
                window.Show();
                watermark.ApplyTemplate();
                WpfTestHost.Pump();

                watermark.Opacity.Should().Be(1d);
                watermark.WatermarkOpacity.Should().BeGreaterThan(0d).And.BeLessThan(0.5d);
                watermark.WatermarkBrush.Should().NotBeNull();
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void RowAndLayout_ShouldFitThreeSpan8ColumnsWithGutterAndDockFooterAtBottom()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var row = new Row { Width = 600, Gutter = 16 };
            var col1 = new Col { Span = 8, Content = new Border { Height = 40 } };
            var col2 = new Col { Span = 8, Content = new Border { Height = 40 } };
            var col3 = new Col { Span = 8, Content = new Border { Height = 40 } };
            row.Children.Add(col1);
            row.Children.Add(col2);
            row.Children.Add(col3);

            var layout = new Layout { Width = 400, Height = 200 };
            var header = new LayoutHeader { Content = "Header" };
            var sider = new LayoutSider { Width = 100, Content = "Sider" };
            var content = new LayoutContent { Content = "Content" };
            var footer = new LayoutFooter { Content = "Footer" };
            layout.Children.Add(header);
            layout.Children.Add(sider);
            layout.Children.Add(content);
            layout.Children.Add(footer);

            var stack = new StackPanel();
            stack.Children.Add(row);
            stack.Children.Add(layout);

            var window = CreateWindow(stack, width: 680, height: 340);

            try
            {
                window.Show();
                WpfTestHost.Pump();

                var p1 = col1.TranslatePoint(new Point(0, 0), row);
                var p2 = col2.TranslatePoint(new Point(0, 0), row);
                var p3 = col3.TranslatePoint(new Point(0, 0), row);

                p1.Y.Should().BeApproximately(p2.Y, 0.5);
                p2.Y.Should().BeApproximately(p3.Y, 0.5);
                col1.ActualWidth.Should().BeGreaterThan(150);

                var headerPos = header.TranslatePoint(new Point(0, 0), layout);
                var contentPos = content.TranslatePoint(new Point(0, 0), layout);
                var footerPos = footer.TranslatePoint(new Point(0, 0), layout);

                headerPos.Y.Should().Be(0);
                contentPos.Y.Should().BeGreaterThanOrEqualTo(header.ActualHeight - 0.5);
                footerPos.Y.Should().BeGreaterThan(contentPos.Y);
                (footerPos.Y + footer.ActualHeight).Should().BeApproximately(layout.ActualHeight, 1.0);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void StepsAndLinkButton_ShouldUseOneBasedDisplayNumberAndPreserveLinkColor()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var steps = new Steps { Current = 1 };
            var step1 = new Step { Title = "First" };
            var step2 = new Step { Title = "Second" };
            var step3 = new Step { Title = "Third" };
            steps.Items.Add(step1);
            steps.Items.Add(step2);
            steps.Items.Add(step3);

            var linkButton = new Button { Type = AntdButtonType.Link, Content = "Link" };

            var panel = new StackPanel();
            panel.Children.Add(steps);
            panel.Children.Add(linkButton);

            var window = CreateWindow(panel, width: 520, height: 220);

            try
            {
                window.Show();
                steps.ApplyTemplate();
                linkButton.ApplyTemplate();
                WpfTestHost.Pump();

                step1.DisplayNumber.Should().Be(1);
                step2.DisplayNumber.Should().Be(2);
                step3.DisplayNumber.Should().Be(3);

                var expectedPrimary = ((SolidColorBrush)Application.Current!.Resources[AntdResourceKeys.BrushPrimary]).Color;
                var linkContent = linkButton.Template.FindName("ContentPresenter", linkButton)
                    .Should().BeOfType<ContentPresenter>()
                    .Subject;
                var resolvedBrush = TextElement.GetForeground(linkContent).Should().BeOfType<SolidColorBrush>().Subject;
                resolvedBrush.Color.Should().Be(expectedPrimary);
            }
            finally
            {
                window.Close();
            }
        });
    }
    [TestMethod]
    public void SelectTemplate_ClearAndToggleShareOneBorder()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var select = new Select { ItemsSource = new[] { "A", "B" }, SelectedItem = "A", Width = 320 };
            var window = CreateWindow(select);
            try
            {
                window.Show();
                select.ApplyTemplate();
                WpfTestHost.Pump();
                var surface = select.Template.FindName("SelectionSurface", select).Should().BeOfType<Border>().Subject;
                var toggle = select.Template.FindName("PART_Toggle", select).Should().BeOfType<ToggleButton>().Subject;
                var clear = select.Template.FindName("PART_Clear", select).Should().BeOfType<Button>().Subject;
                var position = clear.TranslatePoint(new Point(0, 0), surface);
                position.X.Should().BeGreaterThan(0);
                (position.X + clear.ActualWidth).Should().BeLessThanOrEqualTo(surface.ActualWidth);
                toggle.BorderThickness.Should().Be(new Thickness(0));
                clear.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
                select.SelectedItem.Should().BeNull();
            }
            finally { window.Close(); }
        });
    }
    [TestMethod]
    public void Input_PlaceholderDoesNotChangeTextOrInterceptInput()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var input = new Input { Placeholder = "Search devices", AllowClear = true };
            var window = CreateWindow(input);
            try
            {
                window.Show();
                input.ApplyTemplate();
                WpfTestHost.Pump();
                var hint = (TextBlock)input.Template.FindName("PART_Placeholder", input);
                hint.Text.Should().Be("Search devices");
                hint.Visibility.Should().Be(Visibility.Visible);
                hint.IsHitTestVisible.Should().BeFalse();
                input.Text.Should().BeEmpty();
                input.Text = "Pump";
                hint.Visibility.Should().Be(Visibility.Collapsed);
                input.Text = "";
                hint.Visibility.Should().Be(Visibility.Visible);
                input.Placeholder = "";
                hint.Visibility.Should().Be(Visibility.Collapsed);
                input.Placeholder = "Filter";
                hint.Text.Should().Be("Filter");
                hint.Visibility.Should().Be(Visibility.Visible);
                input.Text.Should().BeEmpty();
            }
            finally { window.Close(); }
        });
    }
}
