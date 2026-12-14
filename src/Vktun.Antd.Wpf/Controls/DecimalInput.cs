using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Vktun.Antd.Wpf;

/// <summary>
/// Represents an exact decimal input with nullable value and stepper controls.
/// </summary>
[TemplatePart(Name = "PART_TextBox", Type = typeof(TextBox))]
[TemplatePart(Name = "PART_UpButton", Type = typeof(ButtonBase))]
[TemplatePart(Name = "PART_DownButton", Type = typeof(ButtonBase))]
public class DecimalInput : Control
{
    private TextBox? _textBox;
    private static readonly DependencyPropertyKey HasInputErrorPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(HasInputError), typeof(bool), typeof(DecimalInput), new PropertyMetadata(false));
    public static readonly DependencyProperty HasInputErrorProperty = HasInputErrorPropertyKey.DependencyProperty;
    /// <summary>True when the current text cannot be committed. Bind save eligibility to this property.</summary>
    public bool HasInputError => (bool)GetValue(HasInputErrorProperty);
    private void SetInputError(bool error) => SetValue(HasInputErrorPropertyKey, error);
    private ButtonBase? _upButton;
    private ButtonBase? _downButton;

    /// <summary>
    /// Identifies the <see cref="Value"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(decimal?), typeof(DecimalInput),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));

    /// <summary>
    /// Identifies the <see cref="Minimum"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MinimumProperty =
        DependencyProperty.Register(nameof(Minimum), typeof(decimal), typeof(DecimalInput),
            new PropertyMetadata(decimal.MinValue, OnRangePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="Maximum"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MaximumProperty =
        DependencyProperty.Register(nameof(Maximum), typeof(decimal), typeof(DecimalInput),
            new PropertyMetadata(decimal.MaxValue, OnRangePropertyChanged));

    /// <summary>
    /// Identifies the <see cref="Step"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty StepProperty =
        DependencyProperty.Register(nameof(Step), typeof(decimal), typeof(DecimalInput),
            new PropertyMetadata(1m), v => (decimal)v > 0m);

    /// <summary>
    /// Identifies the <see cref="Precision"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PrecisionProperty =
        DependencyProperty.Register(nameof(Precision), typeof(int), typeof(DecimalInput),
            new PropertyMetadata(-1, OnValueChanged), v => (int)v >= -1 && (int)v <= 28);

    /// <summary>
    /// Identifies the <see cref="Placeholder"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(DecimalInput),
            new PropertyMetadata("请输入数字"));

    /// <summary>
    /// Identifies the <see cref="Size"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(AntdControlSize), typeof(DecimalInput),
            new PropertyMetadata(AntdControlSize.Middle));

    /// <summary>
    /// Identifies the <see cref="Status"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty StatusProperty =
        DependencyProperty.Register(nameof(Status), typeof(AntdStatus), typeof(DecimalInput),
            new PropertyMetadata(AntdStatus.None));

    /// <summary>
    /// Identifies the <see cref="Prefix"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PrefixProperty =
        DependencyProperty.Register(nameof(Prefix), typeof(object), typeof(DecimalInput),
            new PropertyMetadata(null));

    /// <summary>
    /// Identifies the <see cref="Suffix"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SuffixProperty =
        DependencyProperty.Register(nameof(Suffix), typeof(object), typeof(DecimalInput),
            new PropertyMetadata(null));

    static DecimalInput()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DecimalInput), new FrameworkPropertyMetadata(typeof(DecimalInput)));
    }

    /// <summary>
    /// Gets or sets the current numeric value.
    /// </summary>
    public decimal? Value
    {
        get => (decimal?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum allowed value.
    /// </summary>
    public decimal Minimum
    {
        get => (decimal)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>
    /// Gets or sets the maximum allowed value.
    /// </summary>
    public decimal Maximum
    {
        get => (decimal)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>
    /// Gets or sets the step delta used by the up/down controls.
    /// </summary>
    public decimal Step
    {
        get => (decimal)GetValue(StepProperty);
        set => SetValue(StepProperty, value);
    }

    /// <summary>
    /// Gets or sets the number precision used for formatting and stepping.
    /// </summary>
    public int Precision
    {
        get => (int)GetValue(PrecisionProperty);
        set => SetValue(PrecisionProperty, value);
    }

    /// <summary>
    /// Gets or sets the placeholder text.
    /// </summary>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>
    /// Gets or sets the control size.
    /// </summary>
    public AntdControlSize Size
    {
        get => (AntdControlSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the semantic status.
    /// </summary>
    public AntdStatus Status
    {
        get => (AntdStatus)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// Gets or sets optional prefix content.
    /// </summary>
    public object? Prefix
    {
        get => GetValue(PrefixProperty);
        set => SetValue(PrefixProperty, value);
    }

    /// <summary>
    /// Gets or sets optional suffix content.
    /// </summary>
    public object? Suffix
    {
        get => GetValue(SuffixProperty);
        set => SetValue(SuffixProperty, value);
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        if (_textBox is not null)
        {
            _textBox.TextChanged -= OnTextChanged;
            _textBox.LostFocus -= OnTextBoxLostFocus;
            _textBox.PreviewKeyDown -= OnTextBoxPreviewKeyDown;
        }

        if (_upButton is not null)
        {
            _upButton.RemoveHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnUpButtonClick));
        }

        if (_downButton is not null)
        {
            _downButton.RemoveHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnDownButtonClick));
        }

        base.OnApplyTemplate();

        _textBox = GetTemplateChild("PART_TextBox") as TextBox;
        _upButton = GetTemplateChild("PART_UpButton") as ButtonBase;
        _downButton = GetTemplateChild("PART_DownButton") as ButtonBase;

        if (_textBox is not null)
        {
            _textBox.TextChanged += OnTextChanged;
            _textBox.LostFocus += OnTextBoxLostFocus;
            _textBox.PreviewKeyDown += OnTextBoxPreviewKeyDown;
            UpdateText();
        }

        if (_upButton is not null)
        {
            _upButton.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnUpButtonClick), true);
        }

        if (_downButton is not null)
        {
            _downButton.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnDownButtonClick), true);
        }
    }

    /// <summary>
    /// Increments the value by <see cref="Step"/>.
    /// </summary>
    public void Increment()
    {
        StepBy(Step);
    }

    /// <summary>
    /// Decrements the value by <see cref="Step"/>.
    /// </summary>
    public void Decrement()
    {
        StepBy(-Step);
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not DecimalInput inputNumber)
        {
            return;
        }

        // External values are displayed exactly, not rounded or silently clamped.
        inputNumber.UpdateText();
    }

    private static void OnRangePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DecimalInput inputNumber)
        {
            inputNumber.ValidateText();
        }
    }

    private void OnUpButtonClick(object sender, RoutedEventArgs e)
    {
        if (TryCommit()) Increment();
        e.Handled = true;
    }

    private void OnDownButtonClick(object sender, RoutedEventArgs e)
    {
        if (TryCommit()) Decrement();
        e.Handled = true;
    }

    private void OnTextBoxLostFocus(object sender, RoutedEventArgs e)
    {
        CommitText();
    }

    private void OnTextBoxPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        CommitText();
        e.Handled = true;
    }

    internal void CommitText() => TryCommit();

    /// <summary>Commits valid text without replacing the Value binding. Empty text means null.</summary>
    public bool TryCommit()
    {
        if (_textBox is null) return !HasInputError;
        if (!TryParse(out var value))
        {
            SetInputError(true);
            return false;
        }

        SetCurrentValue(ValueProperty, value);
        UpdateText();
        return true;
    }

    private void OnTextChanged(object sender, TextChangedEventArgs e) => ValidateText();
    private void ValidateText() => SetInputError(Minimum > Maximum ||
        (_textBox is not null && !TryParse(out _)) ||
        (_textBox is null && Value is { } value && (value < Minimum || value > Maximum)));

    private bool TryParse(out decimal? value)
    {
        value = null;
        var text = _textBox?.Text?.Trim();
        if (Minimum > Maximum) return false;
        if (string.IsNullOrEmpty(text)) return true;
        if (!TryParseExact(text, CultureInfo.CurrentCulture, out var parsed) &&
            !TryParseExact(text, CultureInfo.InvariantCulture, out parsed))
            return false;
        if (Minimum > Maximum || parsed < Minimum || parsed > Maximum) return false;
        // Reject rather than silently rounding a user's entered industrial value.
        if (Precision >= 0 && decimal.Round(parsed, Precision, MidpointRounding.AwayFromZero) != parsed) return false;
        value = parsed;
        return true;
    }

    // Decimal.TryParse can round excess significant digits. Compare canonical
    // fixed-point strings so a value that cannot be represented exactly is rejected.
    private static bool TryParseExact(string text, CultureInfo culture, out decimal value)
    {
        const NumberStyles styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (!decimal.TryParse(text, styles, culture, out value)) return false;
        var nfi = culture.NumberFormat;
        return Canonical(text, nfi) == Canonical(value.ToString("0.############################", culture), nfi);
    }

    private static string Canonical(string text, NumberFormatInfo nfi)
    {
        bool negative = text.StartsWith(nfi.NegativeSign, StringComparison.Ordinal);
        if (negative) text = text[nfi.NegativeSign.Length..];
        else if (text.StartsWith(nfi.PositiveSign, StringComparison.Ordinal))
            text = text[nfi.PositiveSign.Length..];
        int split = text.IndexOf(nfi.NumberDecimalSeparator, StringComparison.Ordinal);
        string integer = (split < 0 ? text : text[..split]).TrimStart('0');
        string fraction = split < 0 ? "" : text[(split + nfi.NumberDecimalSeparator.Length)..].TrimEnd('0');
        if (integer.Length == 0) integer = "0";
        return (negative && (integer != "0" || fraction.Length > 0) ? "-" : "") + integer +
            (fraction.Length == 0 ? "" : "." + fraction);
    }

    private void StepBy(decimal delta)
    {
        if (HasInputError || Minimum > Maximum) return;
        var current = Value ?? Math.Clamp(0m, Minimum, Maximum);
        decimal next;
        try { next = current + delta; }
        catch (OverflowException) { next = delta > 0 ? Maximum : Minimum; }
        next = Math.Clamp(next, Minimum, Maximum);
        if (Precision >= 0 && decimal.Round(next, Precision, MidpointRounding.AwayFromZero) != next) return;
        SetCurrentValue(ValueProperty, next);
        UpdateText();
    }

    private void UpdateText()
    {
        if (_textBox is null)
        {
            ValidateText();
            return;
        }

        _textBox.Text = Value.HasValue ? FormatValue(Value.Value) : string.Empty;
        ValidateText();
    }

    private string FormatValue(decimal value) => value.ToString("0.############################", CultureInfo.CurrentCulture);
}
