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
public sealed class DataEntryControlTests
{
    [TestMethod]
    public void Pagination_ShouldClampCurrentPageToPageCount()
    {
        WpfTestHost.Run(() =>
        {
            var pagination = new Pagination
            {
                Total = 500,
                PageSize = 10,
                CurrentPage = 999,
            };

            pagination.CurrentPage.Should().Be(50);
        });
    }


    [TestMethod]
    public void InputNumber_ShouldClampStepPrecisionAndSynchronizeText()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var inputNumber = new InputNumber
            {
                Width = 180,
                Minimum = 0,
                Maximum = 10,
                Step = 0.25,
                Precision = 2,
                Value = 12.345,
                Prefix = "RMB",
                Suffix = "CNY",
            };

            var window = CreateWindow(inputNumber);

            try
            {
                window.Show();
                inputNumber.ApplyTemplate();
                WpfTestHost.Pump();

                inputNumber.Value.Should().Be(10d);

                var textBox = inputNumber.Template.FindName("PART_TextBox", inputNumber).Should().BeOfType<TextBox>().Subject;
                textBox.Text.Should().Be("10.00");

                inputNumber.Decrement();
                inputNumber.Value.Should().Be(9.75d);
                textBox.Text.Should().Be("9.75");

                textBox.Text = "3.333";
                CommitInputNumberText(inputNumber);

                inputNumber.Value.Should().Be(3.33d);
                textBox.Text.Should().Be("3.33");

                inputNumber.Value = -2d;
                inputNumber.Value.Should().Be(0d);
            }
            finally
            {
                window.Close();
            }
        });
    }


    [TestMethod]
    public void InputNumber_SpinnerButtons_ShouldAdjustValue()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();

            var inputNumber = new InputNumber
            {
                Width = 180,
                Minimum = 0,
                Maximum = 10,
                Step = 0.5,
                Value = 1.5,
            };

            var window = CreateWindow(inputNumber);

            try
            {
                window.Show();
                inputNumber.ApplyTemplate();
                WpfTestHost.Pump();

                var textBox = inputNumber.Template.FindName("PART_TextBox", inputNumber).Should().BeOfType<TextBox>().Subject;
                var upButton = inputNumber.Template.FindName("PART_UpButton", inputNumber).Should().BeAssignableTo<ButtonBase>().Subject;
                var downButton = inputNumber.Template.FindName("PART_DownButton", inputNumber).Should().BeAssignableTo<ButtonBase>().Subject;

                upButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, upButton));
                inputNumber.Value.Should().Be(2d);

                downButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, downButton));
                inputNumber.Value.Should().Be(1.5d);

                textBox.Text = "4";
                upButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, upButton));
                inputNumber.Value.Should().Be(4.5d);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
