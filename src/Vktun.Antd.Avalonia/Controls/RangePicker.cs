using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;
using NativeCalendar = global::Avalonia.Controls.Calendar;

namespace Vktun.Antd.Avalonia;

/// <summary>A date-only range picker with independently bindable endpoints and inclusive bounds.</summary>
[TemplatePart("PART_Start", typeof(Button))]
[TemplatePart("PART_End", typeof(Button))]
[TemplatePart("PART_Clear", typeof(Button))]
public class RangePicker : TemplatedControl
{
    /// <summary>Identifies the start date.</summary>
    public static readonly StyledProperty<DateTime?> StartValueProperty =
        AvaloniaProperty.Register<RangePicker, DateTime?>(nameof(StartValue), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Gets or sets the start date.</summary>
    public DateTime? StartValue { get => GetValue(StartValueProperty); set => SetValue(StartValueProperty, value); }

    /// <summary>Identifies the end date.</summary>
    public static readonly StyledProperty<DateTime?> EndValueProperty =
        AvaloniaProperty.Register<RangePicker, DateTime?>(nameof(EndValue), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Gets or sets the end date.</summary>
    public DateTime? EndValue { get => GetValue(EndValueProperty); set => SetValue(EndValueProperty, value); }

    /// <summary>Identifies the inclusive minimum date.</summary>
    public static readonly StyledProperty<DateTime?> MinDateProperty =
        AvaloniaProperty.Register<RangePicker, DateTime?>(nameof(MinDate));

    /// <summary>Gets or sets the inclusive minimum date.</summary>
    public DateTime? MinDate { get => GetValue(MinDateProperty); set => SetValue(MinDateProperty, value); }

    /// <summary>Identifies the inclusive maximum date.</summary>
    public static readonly StyledProperty<DateTime?> MaxDateProperty =
        AvaloniaProperty.Register<RangePicker, DateTime?>(nameof(MaxDate));

    /// <summary>Gets or sets the inclusive maximum date.</summary>
    public DateTime? MaxDate { get => GetValue(MaxDateProperty); set => SetValue(MaxDateProperty, value); }

    /// <summary>Identifies the start placeholder.</summary>
    public static readonly StyledProperty<string> StartPlaceholderProperty =
        AvaloniaProperty.Register<RangePicker, string>(nameof(StartPlaceholder), "Start date");

    /// <summary>Gets or sets the start placeholder.</summary>
    public string StartPlaceholder { get => GetValue(StartPlaceholderProperty); set => SetValue(StartPlaceholderProperty, value); }

    /// <summary>Identifies the end placeholder.</summary>
    public static readonly StyledProperty<string> EndPlaceholderProperty =
        AvaloniaProperty.Register<RangePicker, string>(nameof(EndPlaceholder), "End date");

    /// <summary>Gets or sets the end placeholder.</summary>
    public string EndPlaceholder { get => GetValue(EndPlaceholderProperty); set => SetValue(EndPlaceholderProperty, value); }

    /// <summary>Identifies the display format.</summary>
    public static readonly StyledProperty<string> FormatProperty =
        AvaloniaProperty.Register<RangePicker, string>(nameof(Format), "yyyy-MM-dd");

    /// <summary>Gets or sets the display format.</summary>
    public string Format { get => GetValue(FormatProperty); set => SetValue(FormatProperty, value); }

    /// <summary>Identifies whether the clear button is displayed.</summary>
    public static readonly StyledProperty<bool> AllowClearProperty =
        AvaloniaProperty.Register<RangePicker, bool>(nameof(AllowClear), true);

    /// <summary>Gets or sets whether the clear button is displayed.</summary>
    public bool AllowClear { get => GetValue(AllowClearProperty); set => SetValue(AllowClearProperty, value); }

    /// <summary>Identifies whether shortcut ranges are displayed.</summary>
    public static readonly StyledProperty<bool> ShowPresetsProperty =
        AvaloniaProperty.Register<RangePicker, bool>(nameof(ShowPresets), true);

    /// <summary>Gets or sets whether shortcut ranges are displayed.</summary>
    public bool ShowPresets { get => GetValue(ShowPresetsProperty); set => SetValue(ShowPresetsProperty, value); }

    /// <summary>Identifies whether interaction is disabled.</summary>
    public static readonly StyledProperty<bool> IsDisabledProperty =
        AvaloniaProperty.Register<RangePicker, bool>(nameof(IsDisabled));

    /// <summary>Gets or sets whether interaction is disabled.</summary>
    public bool IsDisabled { get => GetValue(IsDisabledProperty); set => SetValue(IsDisabledProperty, value); }

    /// <summary>Identifies the semantic status.</summary>
    public static readonly StyledProperty<AntdStatus> StatusProperty =
        AvaloniaProperty.Register<RangePicker, AntdStatus>(nameof(Status), AntdStatus.None);

    /// <summary>Gets or sets the semantic status.</summary>
    public AntdStatus Status { get => GetValue(StatusProperty); set => SetValue(StatusProperty, value); }

    /// <summary>Identifies the control size.</summary>
    public static readonly StyledProperty<AntdControlSize> SizeProperty =
        AvaloniaProperty.Register<RangePicker, AntdControlSize>(nameof(Size), AntdControlSize.Middle);

    /// <summary>Gets or sets the control size.</summary>
    public AntdControlSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }


    /// <summary>Identifies the computed validity state. Empty is valid; partial is not.</summary>
    public static readonly DirectProperty<RangePicker, bool> IsRangeValidProperty =
        AvaloniaProperty.RegisterDirect<RangePicker, bool>(nameof(IsRangeValid), owner => owner.IsRangeValid);

    private bool _valid = true;

    /// <summary>Gets whether both dates are absent or form a complete, ordered, in-bounds range.</summary>
    public bool IsRangeValid => _valid;

    /// <summary>Gets whether both endpoints exist.</summary>
    public bool HasCompleteRange => StartValue.HasValue && EndValue.HasValue;

    /// <summary>Occurs when one or both endpoints change.</summary>
    public event EventHandler? ValueChanged;

    private Button? _start;
    private Button? _end;
    private Button? _clear;
    private Flyout? _flyout;
    private bool _batch;
    private bool _editingStart;

    protected override bool IsEnabledCore => base.IsEnabledCore && !IsDisabled;

    /// <summary>Atomically validates the proposed pair before updating both endpoint bindings.</summary>
    public bool TrySetRange(DateTime? start, DateTime? end)
    {
        if (!IsEffectivelyEnabled || !Valid(start, end, allowPartial: false))
            return false;
        SetRange(start, end);
        return true;
    }

    /// <summary>Clears both endpoints without replacing their bindings.</summary>
    public void Clear()
    {
        if (IsEffectivelyEnabled)
            SetRange(null, null);
    }

    /// <summary>Applies an inclusive trailing range ending on the specified day.</summary>
    public bool TryApplyTrailingDays(int days, DateTime? today = null)
    {
        if (days < 1) return false;
        var end = (today ?? DateTime.Today).Date;
        if (days - 1 > (end - DateTime.MinValue.Date).TotalDays) return false;
        return TrySetRange(end.AddDays(1 - days), end);
    }

    private void SetRange(DateTime? start, DateTime? end)
    {
        start = start?.Date;
        end = end?.Date;
        if (StartValue == start && EndValue == end) return;
        _batch = true;
        try
        {
            SetCurrentValue(StartValueProperty, start);
            SetCurrentValue(EndValueProperty, end);
        }
        finally { _batch = false; }
        Refresh();
        ValueChanged?.Invoke(this, EventArgs.Empty);
    }

    private bool Valid(DateTime? start, DateTime? end, bool allowPartial)
    {
        if (MinDate is { } min && MaxDate is { } max && min.Date > max.Date)
            return false;
        if (!start.HasValue && !end.HasValue) return true;
        if (!allowPartial && (!start.HasValue || !end.HasValue)) return false;
        return InBounds(start) && InBounds(end) &&
            (!start.HasValue || !end.HasValue || start.Value.Date <= end.Value.Date);
    }

    private bool InBounds(DateTime? date) => !date.HasValue ||
        ((!MinDate.HasValue || date.Value.Date >= MinDate.Value.Date) &&
         (!MaxDate.HasValue || date.Value.Date <= MaxDate.Value.Date));

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == IsDisabledProperty)
            UpdateIsEffectivelyEnabled();
        if (property == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled)
            _flyout?.Hide();

        if (property == StartValueProperty || property == EndValueProperty)
        {
            if (!_batch)
            {
                Refresh();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        else if (property == MinDateProperty || property == MaxDateProperty ||
                 property == FormatProperty || property == StartPlaceholderProperty ||
                 property == EndPlaceholderProperty || property == AllowClearProperty)
            Refresh();
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _flyout?.Hide();
        if (_start is not null) _start.Click -= StartClick;
        if (_end is not null) _end.Click -= EndClick;
        if (_clear is not null) _clear.Click -= ClearClick;
        base.OnApplyTemplate(e);
        _start = e.NameScope.Find<Button>("PART_Start");
        _end = e.NameScope.Find<Button>("PART_End");
        _clear = e.NameScope.Find<Button>("PART_Clear");
        if (_start is not null) _start.Click += StartClick;
        if (_end is not null) _end.Click += EndClick;
        if (_clear is not null) _clear.Click += ClearClick;
        Refresh();
    }

    /// <inheritdoc/>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _flyout?.Hide();
        base.OnDetachedFromVisualTree(e);
    }

    private void Refresh()
    {
        SetAndRaise(IsRangeValidProperty, ref _valid, Valid(StartValue, EndValue, allowPartial: false));
        if (_start is not null) _start.Content = FormatDate(StartValue, StartPlaceholder);
        if (_end is not null) _end.Content = FormatDate(EndValue, EndPlaceholder);
        if (_clear is not null) _clear.IsVisible = AllowClear && (StartValue.HasValue || EndValue.HasValue);
    }

    private string FormatDate(DateTime? value, string placeholder)
    {
        if (!value.HasValue) return placeholder;
        try { return value.Value.ToString(Format); }
        catch (FormatException) { return value.Value.ToString("yyyy-MM-dd"); }
    }

    private void StartClick(object? sender, RoutedEventArgs e) => ShowCalendar(true);
    private void EndClick(object? sender, RoutedEventArgs e) => ShowCalendar(false);
    private void ClearClick(object? sender, RoutedEventArgs e) => Clear();

    private void ShowCalendar(bool start)
    {
        if (!IsEffectivelyEnabled || this.GetVisualRoot() is null) return;
        _flyout?.Hide();
        _editingStart = start;
        var calendar = new NativeCalendar { SelectionMode = CalendarSelectionMode.SingleDate };
        var initial = start ? StartValue : EndValue;
        // Calendar's native bounds prevent selecting days outside the permitted range.
        var lower = MinDate?.Date;
        var upper = MaxDate?.Date;
        if (start && EndValue is { } end && (!upper.HasValue || end.Date < upper.Value)) upper = end.Date;
        if (!start && StartValue is { } begin && (!lower.HasValue || begin.Date > lower.Value)) lower = begin.Date;
        if (lower.HasValue && upper.HasValue && lower > upper)
            return;
        calendar.DisplayDateStart = lower;
        calendar.DisplayDateEnd = upper;
        var display = initial?.Date ?? DateTime.Today;
        if (lower.HasValue && display < lower.Value) display = lower.Value;
        if (upper.HasValue && display > upper.Value) display = upper.Value;
        calendar.DisplayDate = display;
        if (initial.HasValue && (!lower.HasValue || initial.Value.Date >= lower.Value) &&
            (!upper.HasValue || initial.Value.Date <= upper.Value))
            calendar.SelectedDate = initial.Value.Date;
        calendar.SelectedDatesChanged += (_, _) =>
        {
            if (calendar.SelectedDate is not { } chosen) return;
            var nextStart = _editingStart ? chosen : StartValue;
            var nextEnd = _editingStart ? EndValue : chosen;
            if (!Valid(nextStart, nextEnd, allowPartial: true)) return;
            SetRange(nextStart, nextEnd);
            _flyout?.Hide();
        };
        var body = new StackPanel { Spacing = 8, Children = { calendar } };
        if (ShowPresets)
        {
            var presets = new WrapPanel();
            foreach (var days in new[] { 1, 7, 30 })
            {
                var button = new Button { Content = days == 1 ? "Today" : $"Last {days} days",
                    Size = AntdControlSize.Small, Margin = new Thickness(0, 0, 4, 4) };
                var now = DateTime.Today;
                button.IsEnabled = Valid(now.AddDays(1 - days), now, allowPartial: false);
                button.Click += (_, _) => { if (TryApplyTrailingDays(days)) _flyout?.Hide(); };
                presets.Children.Add(button);
            }
            body.Children.Add(presets);
        }
        _flyout = new Flyout { Content = body, Placement = PlacementMode.Bottom, ShowMode = FlyoutShowMode.Standard };
        _flyout.FlyoutPresenterClasses.Add("antd-dropdown");
        _flyout.ShowAt(start ? (Control?)_start ?? this : (Control?)_end ?? this);
    }
}
