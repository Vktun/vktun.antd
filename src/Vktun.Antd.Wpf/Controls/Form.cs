using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

namespace Vktun.Antd.Wpf;

/// <summary>
/// Represents a form validation rule.
/// </summary>
public abstract class FormRule : DependencyObject
{
    /// <summary>
    /// Gets or sets the validation message.
    /// </summary>
    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Message"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MessageProperty =
        DependencyProperty.Register(nameof(Message), typeof(string), typeof(FormRule),
            new PropertyMetadata(string.Empty));

    /// <summary>
    /// Validates the value.
    /// </summary>
    public abstract bool Validate(object? value);
}

/// <summary>
/// Represents a required field validation rule.
/// </summary>
public class RequiredRule : FormRule
{
    /// <summary>
    /// Validates that the value is not null or empty.
    /// </summary>
    public override bool Validate(object? value) => AntdValidation.IsRequiredValuePresent(value);
}

/// <summary>
/// Represents a string length validation rule.
/// </summary>
public class LengthRule : FormRule
{
    /// <summary>
    /// Gets or sets the minimum length.
    /// </summary>
    public int Min
    {
        get => (int)GetValue(MinProperty);
        set => SetValue(MinProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Min"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MinProperty =
        DependencyProperty.Register(nameof(Min), typeof(int), typeof(LengthRule),
            new PropertyMetadata(0));

    /// <summary>
    /// Gets or sets the maximum length.
    /// </summary>
    public int Max
    {
        get => (int)GetValue(MaxProperty);
        set => SetValue(MaxProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Max"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty MaxProperty =
        DependencyProperty.Register(nameof(Max), typeof(int), typeof(LengthRule),
            new PropertyMetadata(int.MaxValue));

    /// <summary>
    /// Validates the string length.
    /// </summary>
    public override bool Validate(object? value) => AntdValidation.IsLengthValid(value, Min, Max);
}

/// <summary>
/// Represents a pattern validation rule.
/// </summary>
public class PatternRule : FormRule
{
    /// <summary>
    /// Gets or sets the regex pattern.
    /// </summary>
    public string Pattern
    {
        get => (string)GetValue(PatternProperty);
        set => SetValue(PatternProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Pattern"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PatternProperty =
        DependencyProperty.Register(nameof(Pattern), typeof(string), typeof(PatternRule),
            new PropertyMetadata(string.Empty));

    /// <summary>
    /// Validates against the pattern.
    /// </summary>
    public override bool Validate(object? value) => AntdValidation.IsPatternValid(value, Pattern);
}

/// <summary>
/// Represents a form item component with Ant Design styling.
/// </summary>
public class FormItem : ContentControl
{
    static FormItem()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(FormItem), new FrameworkPropertyMetadata(typeof(FormItem)));
    }

    /// <summary>
    /// Gets or sets the label text.
    /// </summary>
    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Label"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(FormItem),
            new PropertyMetadata(string.Empty));

    /// <summary>
    /// Gets or sets the field name.
    /// </summary>
    public new string Name
    {
        get => (string)GetValue(NameProperty);
        set => SetValue(NameProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Name"/> dependency property.
    /// </summary>
    public new static readonly DependencyProperty NameProperty =
        DependencyProperty.Register(nameof(Name), typeof(string), typeof(FormItem),
            new PropertyMetadata(string.Empty));

    /// <summary>Identifies the model field key. The existing Name remains a fallback.</summary>
    public static readonly DependencyProperty FieldNameProperty =
        DependencyProperty.Register(nameof(FieldName), typeof(string), typeof(FormItem),
            new PropertyMetadata(string.Empty));

    /// <summary>Gets or sets the model field key independently of the control name.</summary>
    public string FieldName
    {
        get => (string)GetValue(FieldNameProperty);
        set => SetValue(FieldNameProperty, value);
    }

    /// <summary>Identifies the explicit field value (including a bound null).</summary>
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(object), typeof(FormItem),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    /// <summary>Gets or sets the explicit value to validate.</summary>
    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the field is required.
    /// </summary>
    public bool Required
    {
        get => (bool)GetValue(RequiredProperty);
        set => SetValue(RequiredProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Required"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty RequiredProperty =
        DependencyProperty.Register(nameof(Required), typeof(bool), typeof(FormItem),
            new PropertyMetadata(false));

    /// <summary>
    /// Gets or sets the help text.
    /// </summary>
    public string Help
    {
        get => (string)GetValue(HelpProperty);
        set => SetValue(HelpProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Help"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HelpProperty =
        DependencyProperty.Register(nameof(Help), typeof(string), typeof(FormItem),
            new PropertyMetadata(string.Empty, OnFeedbackChanged));

    /// <summary>
    /// Gets or sets the validation status.
    /// </summary>
    public AntdFormValidateStatus ValidateStatus
    {
        get => (AntdFormValidateStatus)GetValue(ValidateStatusProperty);
        set => SetValue(ValidateStatusProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="ValidateStatus"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ValidateStatusProperty =
        DependencyProperty.Register(nameof(ValidateStatus), typeof(AntdFormValidateStatus), typeof(FormItem),
            new PropertyMetadata(AntdFormValidateStatus.Default));

    /// <summary>
    /// Gets or sets whether to show feedback icon.
    /// </summary>
    public bool HasFeedback
    {
        get => (bool)GetValue(HasFeedbackProperty);
        set => SetValue(HasFeedbackProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="HasFeedback"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HasFeedbackProperty =
        DependencyProperty.Register(nameof(HasFeedback), typeof(bool), typeof(FormItem),
            new PropertyMetadata(false));

    /// <summary>
    /// Gets or sets the label column span.
    /// </summary>
    public int LabelCol
    {
        get => (int)GetValue(LabelColProperty);
        set => SetValue(LabelColProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="LabelCol"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LabelColProperty =
        DependencyProperty.Register(nameof(LabelCol), typeof(int), typeof(FormItem),
            new PropertyMetadata(6));

    /// <summary>
    /// Gets or sets the wrapper column span.
    /// </summary>
    public int WrapperCol
    {
        get => (int)GetValue(WrapperColProperty);
        set => SetValue(WrapperColProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="WrapperCol"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty WrapperColProperty =
        DependencyProperty.Register(nameof(WrapperCol), typeof(int), typeof(FormItem),
            new PropertyMetadata(18));

    /// <summary>
    /// Gets or sets the validation rules.
    /// </summary>
    public List<FormRule> Rules
    {
        get => (List<FormRule>?)GetValue(RulesProperty) ?? _defaultRules;
        set => SetValue(RulesProperty, value);
    }

    private readonly List<FormRule> _defaultRules = new();

    /// <summary>Initializes instance-owned rules without a shared metadata collection.</summary>
    public FormItem()
    {
        SetCurrentValue(RulesProperty, _defaultRules);
        IsKeyboardFocusWithinChanged += OnFieldFocusChanged;
    }

    /// <summary>
    /// Identifies the <see cref="Rules"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty RulesProperty =
        DependencyProperty.Register(nameof(Rules), typeof(List<FormRule>), typeof(FormItem),
            new PropertyMetadata(null));

    /// <summary>
    /// Gets or sets the error message.
    /// </summary>
    public string ErrorMessage
    {
        get => (string)GetValue(ErrorMessageProperty);
        set => SetValue(ErrorMessageProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="ErrorMessage"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ErrorMessageProperty =
        DependencyProperty.Register(nameof(ErrorMessage), typeof(string), typeof(FormItem),
            new PropertyMetadata(string.Empty, OnFeedbackChanged));

    private static readonly DependencyPropertyKey DisplayHelpPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(DisplayHelp), typeof(string), typeof(FormItem),
            new PropertyMetadata(string.Empty));

    /// <summary>Identifies the computed help or error text.</summary>
    public static readonly DependencyProperty DisplayHelpProperty = DisplayHelpPropertyKey.DependencyProperty;

    /// <summary>Gets the error message when present, otherwise the configured help.</summary>
    public string DisplayHelp => (string)GetValue(DisplayHelpProperty);

    private static void OnFeedbackChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var item = (FormItem)d;
        item.SetValue(DisplayHelpPropertyKey, !string.IsNullOrEmpty(item.ErrorMessage)
            ? item.ErrorMessage : item.Help ?? string.Empty);
    }

    /// <summary>Validates this field against the enclosing form, if present.</summary>
    public bool Validate() => Validate(ResolveValue(FindOwningForm()?.Model));

    /// <summary>Validates the supplied value and updates feedback without replacing bindings.</summary>
    public bool Validate(object? value)
    {
        if (Content is RangePicker range &&
            (range.StartValue.HasValue != range.EndValue.HasValue ||
             (range.StartValue.HasValue && range.EndValue.HasValue && range.StartValue.Value.Date > range.EndValue.Value.Date)))
            return Fail("Select a complete, ordered date range.");

        if (Required && !AntdValidation.IsRequiredValuePresent(value))
        {
            var requiredRule = Rules.Find(rule => rule is RequiredRule);
            return Fail(string.IsNullOrWhiteSpace(requiredRule?.Message) ? "This field is required." : requiredRule.Message);
        }

        foreach (var rule in Rules)
        {
            if (!rule.Validate(value))
                return Fail(string.IsNullOrWhiteSpace(rule.Message) ? "Invalid value." : rule.Message);
        }

        SetCurrentValue(ErrorMessageProperty, string.Empty);
        SetCurrentValue(ValidateStatusProperty, AntdFormValidateStatus.Success);
        return true;
    }

    /// <summary>Clears validation feedback without clearing or resetting the business data.</summary>
    public void ResetValidation()
    {
        SetCurrentValue(ErrorMessageProperty, string.Empty);
        SetCurrentValue(ValidateStatusProperty, AntdFormValidateStatus.Default);
    }

    internal object? ResolveValue(IDictionary<string, object?>? model)
    {
        // An explicit value or binding (even null) wins over the model and editor.
        var source = DependencyPropertyHelper.GetValueSource(this, ValueProperty);
        if (source.BaseValueSource != BaseValueSource.Default || source.IsExpression || source.IsCurrent)
            return Value;

        string key = !string.IsNullOrWhiteSpace(FieldName) ? FieldName
            : !string.IsNullOrWhiteSpace(Name) ? Name : base.Name;
        if (!string.IsNullOrWhiteSpace(key) && model?.TryGetValue(key, out var value) == true)
            return value;

        return Content switch
        {
            Select select => select.IsMultiple ? select.SelectedItems : select.SelectedItem,
            CheckboxGroup group => group.Value,
            RadioGroup group => group.Value,
            RangePicker range => range.StartValue is { } start && range.EndValue is { } end
                ? new[] { start.Date, end.Date } : null,
            DatePicker date => date.Value,
            System.Windows.Controls.DatePicker date => date.SelectedDate,
            PasswordInput password => password.Password,
            PasswordBox password => password.Password,
            InputNumber number => number.Value,
            TextBox text => text.Text,
            System.Windows.Controls.ComboBox combo when combo.IsEditable => combo.Text,
            ListBox list when list.SelectionMode != SelectionMode.Single => list.SelectedItems,
            Selector selector => selector.SelectedItem,
            ToggleButton toggle => toggle.IsChecked,
            RangeBase range => range.Value,
            _ => null,
        };
    }

    private Form? FindOwningForm()
    {
        for (DependencyObject? parent = LogicalTreeHelper.GetParent(this); parent is not null;
             parent = LogicalTreeHelper.GetParent(parent))
            if (parent is Form form) return form;
        return null;
    }

    private void OnFieldFocusChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is not false || FindOwningForm() is not { ValidateOnBlur: true } form)
            return;
        // Allow LostFocus bindings to update their sources before reading the model.
        Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            if (!IsKeyboardFocusWithin && ReferenceEquals(FindOwningForm(), form) && form.ValidateOnBlur)
                Validate(ResolveValue(form.Model));
        }));
    }

    private bool Fail(string message)
    {
        SetCurrentValue(ErrorMessageProperty, message);
        SetCurrentValue(ValidateStatusProperty, AntdFormValidateStatus.Error);
        return false;
    }
}

/// <summary>
/// Represents a form container component with Ant Design styling.
/// </summary>
public class Form : ItemsControl
{
    static Form()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Form), new FrameworkPropertyMetadata(typeof(Form)));
    }

    /// <summary>
    /// Gets or sets the form layout.
    /// </summary>
    public AntdFormLayout Layout
    {
        get => (AntdFormLayout)GetValue(LayoutProperty);
        set => SetValue(LayoutProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Layout"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LayoutProperty =
        DependencyProperty.Register(nameof(Layout), typeof(AntdFormLayout), typeof(Form),
            new PropertyMetadata(AntdFormLayout.Horizontal));

    /// <summary>
    /// Gets or sets the label column span.
    /// </summary>
    public int LabelCol
    {
        get => (int)GetValue(LabelColProperty);
        set => SetValue(LabelColProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="LabelCol"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LabelColProperty =
        DependencyProperty.Register(nameof(LabelCol), typeof(int), typeof(Form),
            new PropertyMetadata(6));

    /// <summary>
    /// Gets or sets the wrapper column span.
    /// </summary>
    public int WrapperCol
    {
        get => (int)GetValue(WrapperColProperty);
        set => SetValue(WrapperColProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="WrapperCol"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty WrapperColProperty =
        DependencyProperty.Register(nameof(WrapperCol), typeof(int), typeof(Form),
            new PropertyMetadata(18));

    /// <summary>
    /// Gets or sets the label alignment.
    /// </summary>
    public HorizontalAlignment LabelAlign
    {
        get => (HorizontalAlignment)GetValue(LabelAlignProperty);
        set => SetValue(LabelAlignProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="LabelAlign"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty LabelAlignProperty =
        DependencyProperty.Register(nameof(LabelAlign), typeof(HorizontalAlignment), typeof(Form),
            new PropertyMetadata(HorizontalAlignment.Right));

    /// <summary>
    /// Gets or sets whether to validate on blur.
    /// </summary>
    public bool ValidateOnBlur
    {
        get => (bool)GetValue(ValidateOnBlurProperty);
        set => SetValue(ValidateOnBlurProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="ValidateOnBlur"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ValidateOnBlurProperty =
        DependencyProperty.Register(nameof(ValidateOnBlur), typeof(bool), typeof(Form),
            new PropertyMetadata(true));

    /// <summary>
    /// Gets or sets the form data.
    /// </summary>
    public IDictionary<string, object?> Model
    {
        get => (IDictionary<string, object?>)GetValue(ModelProperty);
        set => SetValue(ModelProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Model"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty ModelProperty =
        DependencyProperty.Register(nameof(Model), typeof(IDictionary<string, object?>), typeof(Form),
            new PropertyMetadata(null));

    /// <summary>
    /// Validates all form items.
    /// </summary>
    public bool Validate()
    {
        bool valid = true;
        foreach (var item in Fields())
            if (!item.Validate(item.ResolveValue(Model)))
                valid = false;
        return valid;
    }

    /// <summary>Resets all validation feedback without modifying the model.</summary>
    public void ResetValidation()
    {
        foreach (var item in Fields())
            item.ResetValidation();
    }

    /// <summary>Validates the form and raises the success or failure routed event.</summary>
    public void SubmitForm()
    {
        if (Validate())
            RaiseFormSubmitEvent();
        else
            RaiseEvent(new RoutedEventArgs(FormSubmitFailedEvent, this));
    }

    private IEnumerable<FormItem> Fields()
    {
        foreach (var item in Items)
            if (item is DependencyObject element)
                foreach (var field in WalkFields(element))
                    yield return field;
    }

    private static IEnumerable<FormItem> WalkFields(DependencyObject element)
    {
        // Nested forms own their own validation; editors inside a field are not separate fields.
        if (element is Form) yield break;
        if (element is FormItem field)
        {
            yield return field;
            yield break;
        }
        foreach (var child in LogicalTreeHelper.GetChildren(element))
            if (child is DependencyObject dependency)
                foreach (var item in WalkFields(dependency))
                    yield return item;
    }

    /// <summary>Identifies the failed submission routed event.</summary>
    public static readonly RoutedEvent FormSubmitFailedEvent =
        EventManager.RegisterRoutedEvent(nameof(FormSubmitFailed), RoutingStrategy.Direct,
            typeof(RoutedEventHandler), typeof(Form));

    /// <summary>Occurs after a submission fails validation.</summary>
    public event RoutedEventHandler FormSubmitFailed
    {
        add => AddHandler(FormSubmitFailedEvent, value);
        remove => RemoveHandler(FormSubmitFailedEvent, value);
    }

    /// <summary>
    /// Raised when the form is submitted successfully.
    /// </summary>
    public static readonly RoutedEvent FormSubmitEvent =
        EventManager.RegisterRoutedEvent("FormSubmit", RoutingStrategy.Direct,
            typeof(RoutedEventHandler), typeof(Form));

    public event RoutedEventHandler FormSubmit
    {
        add => AddHandler(FormSubmitEvent, value);
        remove => RemoveHandler(FormSubmitEvent, value);
    }

    private void RaiseFormSubmitEvent()
    {
        RaiseEvent(new RoutedEventArgs(FormSubmitEvent, this));
    }
}
