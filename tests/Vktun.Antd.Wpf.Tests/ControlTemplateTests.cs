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
}
