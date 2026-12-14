using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using FluentAssertions;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class IndustrialEditorTests
{
    [TestMethod]
    public void DecimalInput_ExactValueInvalidTextAndClear_PreserveBinding()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var model = new Model();
            var editor = new DecimalInput();
            editor.SetBinding(DecimalInput.ValueProperty, new Binding(nameof(Model.Decimal))
            {
                Source = model, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
            var window = CreateWindow(editor);
            try
            {
                window.Show();
                editor.ApplyTemplate();
                WpfTestHost.Pump();
                var text = (TextBox)editor.Template.FindName("PART_TextBox", editor);
                var expected = 12345678901234567890.12345678m;
                text.Text = expected.ToString(System.Globalization.CultureInfo.CurrentCulture);
                editor.TryCommit().Should().BeTrue();
                model.Decimal.Should().Be(expected);
                editor.Value.Should().Be(expected);
                text.Text = "0.12345678901234567890123456789";
                editor.TryCommit().Should().BeFalse();
                model.Decimal.Should().Be(expected);
                editor.Minimum = 0m;
                text.Text = "-1";
                editor.HasInputError.Should().BeTrue();
                editor.TryCommit().Should().BeFalse();
                model.Decimal.Should().Be(expected);
                text.Text = "";
                editor.TryCommit().Should().BeTrue();
                model.Decimal.Should().BeNull();
                BindingOperations.IsDataBound(editor, DecimalInput.ValueProperty).Should().BeTrue();
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void DecimalInput_StepAndPrecision_UseDecimalArithmetic()
    {
        WpfTestHost.Run(() =>
        {
            var editor = new DecimalInput { Value = 0.1m, Step = 0.1m, Precision = 1, Minimum = 0m, Maximum = 0.3m };
            editor.Increment();
            editor.Value.Should().Be(0.2m);
            editor.Increment();
            editor.Increment();
            editor.Value.Should().Be(0.3m);
            editor.Decrement();
            editor.Value.Should().Be(0.2m);
        });
    }

    [TestMethod]
    public void DateTimePicker_DateTimeRangeAndClear_PreserveBinding()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var model = new Model();
            var editor = new DateTimePicker { Minimum = new DateTime(2026,12,1), Maximum = new DateTime(2026,12,31,23,59,59) };
            editor.SetBinding(DateTimePicker.ValueProperty, new Binding(nameof(Model.Date))
            {
                Source = model, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
            var window = CreateWindow(editor);
            try
            {
                window.Show();
                editor.ApplyTemplate();
                WpfTestHost.Pump();
                var date = (DatePicker)editor.Template.FindName("PART_Date", editor);
                var time = (TextBox)editor.Template.FindName("PART_Time", editor);
                time.Text = "14:35:47";
                editor.TryCommit().Should().BeTrue();
                model.Date.Should().Be(new DateTime(2026,12,13,14,35,47));
                date.SetCurrentValue(DatePicker.ValueProperty, new DateTime(2026,12,14));
                model.Date.Should().Be(new DateTime(2026,12,14,14,35,47));
                time.Text = "25:00:00";
                editor.HasInputError.Should().BeTrue();
                editor.TryCommit().Should().BeFalse();
                model.Date.Should().Be(new DateTime(2026,12,14,14,35,47));
                time.Text = "14:35:47";
                date.SetCurrentValue(DatePicker.ValueProperty, new DateTime(2027,1,1));
                editor.HasInputError.Should().BeTrue();
                editor.TryCommit().Should().BeFalse();
                editor.Clear();
                model.Date.Should().BeNull();
                BindingOperations.IsDataBound(editor, DateTimePicker.ValueProperty).Should().BeTrue();
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void Drawer_CloseButtonAndCancellation_PreserveBinding()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var model = new Model();
            var drawer = new Drawer { Title = "Edit", Content = new TextBlock { Text = "Form" } };
            drawer.SetBinding(Drawer.IsOpenProperty, new Binding(nameof(Model.Open))
            {
                Source = model, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
            var window = CreateWindow(drawer);
            try
            {
                window.Show();
                drawer.ApplyTemplate();
                WpfTestHost.Pump();
                bool cancel = true;
                drawer.Closing += (_, e) => e.Cancel = cancel;
                var close = (ButtonBase)drawer.Template.FindName("CloseButton", drawer);
                close.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                drawer.IsOpen.Should().BeTrue();
                model.Open.Should().BeTrue();
                cancel = false;
                close.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                model.Open.Should().BeFalse();
                drawer.Open();
                model.Open.Should().BeTrue();
                drawer.Close();
                model.Open.Should().BeFalse();
                BindingOperations.IsDataBound(drawer, Drawer.IsOpenProperty).Should().BeTrue();
            }
            finally { window.Close(); }
        });
    }

    public sealed class Model
    {
        public decimal? Decimal { get; set; } = 0.1m;
        public DateTime? Date { get; set; } = new DateTime(2026,12,13,8,30,15);
        public bool Open { get; set; } = true;
    }
}
