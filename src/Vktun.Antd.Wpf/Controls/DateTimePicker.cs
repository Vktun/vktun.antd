using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Vktun.Antd.Wpf;

/// <summary>A date and time editor with nullable, binding-safe DateTime values.
/// Date-only DatePicker remains unchanged.</summary>
[TemplatePart(Name = "PART_Date", Type = typeof(DatePicker))]
[TemplatePart(Name = "PART_Time", Type = typeof(TextBox))]
public class DateTimePicker : Control
{
    private DatePicker? _date;
    private TextBox? _time;
    private bool _syncing;

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(DateTime?), typeof(DateTimePicker),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));
    public DateTime? Value { get => (DateTime?)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(DateTime?), typeof(DateTimePicker), new PropertyMetadata(null, OnConstraintsChanged));
    public DateTime? Minimum { get => (DateTime?)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(DateTime?), typeof(DateTimePicker), new PropertyMetadata(null, OnConstraintsChanged));
    public DateTime? Maximum { get => (DateTime?)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }

    public static readonly DependencyProperty AllowClearProperty = DependencyProperty.Register(
        nameof(AllowClear), typeof(bool), typeof(DateTimePicker), new PropertyMetadata(true));
    public bool AllowClear { get => (bool)GetValue(AllowClearProperty); set => SetValue(AllowClearProperty, value); }

    public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
        nameof(Size), typeof(AntdControlSize), typeof(DateTimePicker), new PropertyMetadata(AntdControlSize.Middle));
    public AntdControlSize Size { get => (AntdControlSize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    private static readonly DependencyPropertyKey HasInputErrorPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(HasInputError), typeof(bool), typeof(DateTimePicker), new PropertyMetadata(false));
    public static readonly DependencyProperty HasInputErrorProperty = HasInputErrorPropertyKey.DependencyProperty;
    /// <summary>True when the displayed date/time is invalid or outside the allowed range.</summary>
    public bool HasInputError => (bool)GetValue(HasInputErrorProperty);

    static DateTimePicker() => DefaultStyleKeyProperty.OverrideMetadata(typeof(DateTimePicker),
        new FrameworkPropertyMetadata(typeof(DateTimePicker)));

    public override void OnApplyTemplate()
    {
        if (_date is not null) _date.ValueChanged -= OnDateChanged;
        if (_time is not null)
        {
            _time.TextChanged -= OnTimeChanged;
            _time.LostKeyboardFocus -= OnTimeLostFocus;
            _time.PreviewKeyDown -= OnTimeKeyDown;
        }
        base.OnApplyTemplate();
        _date = GetTemplateChild("PART_Date") as DatePicker;
        _time = GetTemplateChild("PART_Time") as TextBox;
        if (_date is not null) _date.ValueChanged += OnDateChanged;
        if (_time is not null)
        {
            _time.TextChanged += OnTimeChanged;
            _time.LostKeyboardFocus += OnTimeLostFocus;
            _time.PreviewKeyDown += OnTimeKeyDown;
        }
        Synchronize();
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((DateTimePicker)d).Synchronize();
    private static void OnConstraintsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((DateTimePicker)d).ValidateInput();

    private void Synchronize()
    {
        if (_syncing) return;
        _syncing = true;
        try
        {
            _date?.SetCurrentValue(DatePicker.ValueProperty, Value?.Date);
            if (_time is not null)
                _time.Text = Value.HasValue
                    ? Value.Value.TimeOfDay.ToString(@"hh\:mm\:ss\.fffffff", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.')
                    : "00:00:00";
        }
        finally { _syncing = false; }
        ValidateInput();
    }

    private void OnDateChanged(object sender, RoutedEventArgs e)
    {
        if (!_syncing) TryCommit();
    }
    private void OnTimeChanged(object sender, TextChangedEventArgs e)
    {
        if (!_syncing) ValidateInput();
    }
    private void OnTimeLostFocus(object sender, KeyboardFocusChangedEventArgs e) => TryCommit();
    private void OnTimeKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { TryCommit(); e.Handled = true; }
    }

    private bool IsInRange(DateTime? value) =>
        !(Minimum.HasValue && Maximum.HasValue && Minimum.Value > Maximum.Value) &&
        (!value.HasValue || ((!Minimum.HasValue || value.Value >= Minimum.Value) &&
                             (!Maximum.HasValue || value.Value <= Maximum.Value)));

    private bool TryRead(out DateTime? value)
    {
        value = null;
        if (_date is null || _time is null) { value = Value; return IsInRange(value); }
        if (!_date.Value.HasValue) return (AllowClear || !Value.HasValue) && IsInRange(null);
        if (!TimeSpan.TryParseExact(_time.Text.Trim(),
                new[] { @"hh\:mm", @"hh\:mm\:ss", @"hh\:mm\:ss\.FFFFFFF" },
                CultureInfo.InvariantCulture, out var time) ||
            time < TimeSpan.Zero || time >= TimeSpan.FromDays(1))
            return false;
        var date = DateTime.SpecifyKind(_date.Value.Value.Date, Value?.Kind ?? DateTimeKind.Unspecified);
        value = date.Add(time);
        return IsInRange(value);
    }

    private void ValidateInput() => SetValue(HasInputErrorPropertyKey, !TryRead(out _));

    /// <summary>Commit valid date/time, or leave the previous bound value intact on invalid input.</summary>
    public bool TryCommit()
    {
        if (_syncing) return true;
        if (!TryRead(out var value))
        {
            SetValue(HasInputErrorPropertyKey, true);
            return false;
        }
        SetCurrentValue(ValueProperty, value);
        Synchronize();
        return true;
    }

    public void Clear()
    {
        if (!AllowClear) return;
        SetCurrentValue(ValueProperty, null);
        Synchronize();
    }
}
