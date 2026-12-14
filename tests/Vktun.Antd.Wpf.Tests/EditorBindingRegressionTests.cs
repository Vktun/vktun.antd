using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using FluentAssertions;
using static Vktun.Antd.Wpf.Tests.WpfTestHelpers;

namespace Vktun.Antd.Wpf.Tests;

[TestClass]
public sealed class EditorBindingRegressionTests
{
    [TestMethod]
    public void InputNumber_CommitAndIncrement_PreserveTwoWayBinding()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var model = new Model();
            var editor = new InputNumber { Minimum = 1, Maximum = 480, Precision = 0 };
            editor.SetBinding(InputNumber.ValueProperty, new Binding(nameof(Model.Number))
            {
                Source = model, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
            var window = CreateWindow(editor);
            try
            {
                window.Show();
                editor.ApplyTemplate();
                WpfTestHost.Pump();
                var textbox = (TextBox)editor.Template.FindName("PART_TextBox", editor);
                textbox.Text = "35";
                editor.CommitText();
                editor.Value.Should().Be(35d);
                model.Number.Should().Be(35d);
                editor.Increment();
                model.Number.Should().Be(36d);
                textbox.Text = "NaN";
                editor.CommitText();
                model.Number.Should().Be(36d);
                BindingOperations.IsDataBound(editor, InputNumber.ValueProperty).Should().BeTrue();
            }
            finally { window.Close(); }
        });
    }

    [TestMethod]
    public void DatePicker_ChooseAndClear_PreserveTwoWayBinding()
    {
        WpfTestHost.Run(() =>
        {
            InitializeThemeResources();
            var model = new Model();
            var picker = new Vktun.Antd.Wpf.DatePicker();
            picker.SetBinding(Vktun.Antd.Wpf.DatePicker.ValueProperty, new Binding(nameof(Model.Date))
            {
                Source = model, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
            var window = CreateWindow(picker);
            try
            {
                window.Show();
                picker.ApplyTemplate();
                WpfTestHost.Pump();
                var calendar = (System.Windows.Controls.Calendar)picker.Template.FindName("PART_Calendar", picker);
                var next = new DateTime(2026, 12, 14);
                calendar.SelectedDate = next;
                picker.Value.Should().Be(next);
                model.Date.Should().Be(next);
                picker.Clear();
                model.Date.Should().BeNull();
                BindingOperations.IsDataBound(picker, Vktun.Antd.Wpf.DatePicker.ValueProperty).Should().BeTrue();
            }
            finally { window.Close(); }
        });
    }

    public sealed class Model
    {
        public double? Number { get; set; } = 30d;
        public DateTime? Date { get; set; } = new DateTime(2026, 12, 13);
    }
}
