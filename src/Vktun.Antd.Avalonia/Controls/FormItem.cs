using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.LogicalTree;

namespace Vktun.Antd.Avalonia;

/// <summary>Wraps a form editor with a label, validation feedback and field rules.</summary>
public class FormItem : ContentControl
{
    /// <summary>Identifies the field label property.</summary>
    public static readonly StyledProperty<string> LabelProperty =
        AvaloniaProperty.Register<FormItem, string>(nameof(Label), string.Empty);

    /// <summary>Gets or sets the field label.</summary>
    public string Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Identifies the model field key (falls back to the inherited Name) property.</summary>
    public static readonly StyledProperty<string> FieldNameProperty =
        AvaloniaProperty.Register<FormItem, string>(nameof(FieldName), string.Empty);

    /// <summary>Gets or sets the model field key (falls back to the inherited Name).</summary>
    public string FieldName
    {
        get => GetValue(FieldNameProperty);
        set => SetValue(FieldNameProperty, value);
    }

    /// <summary>Identifies the explicit field value property.</summary>
    public static readonly StyledProperty<object?> ValueProperty =
        AvaloniaProperty.Register<FormItem, object?>(nameof(Value), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Gets or sets the explicit field value.</summary>
    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Identifies the required flag property.</summary>
    public static readonly StyledProperty<bool> RequiredProperty =
        AvaloniaProperty.Register<FormItem, bool>(nameof(Required));

    /// <summary>Gets or sets the required flag.</summary>
    public bool Required
    {
        get => GetValue(RequiredProperty);
        set => SetValue(RequiredProperty, value);
    }

    /// <summary>Identifies the help text property.</summary>
    public static readonly StyledProperty<string> HelpProperty =
        AvaloniaProperty.Register<FormItem, string>(nameof(Help), string.Empty);

    /// <summary>Gets or sets the help text.</summary>
    public string Help
    {
        get => GetValue(HelpProperty);
        set => SetValue(HelpProperty, value);
    }

    /// <summary>Identifies the validation status property.</summary>
    public static readonly StyledProperty<AntdFormValidateStatus> ValidateStatusProperty =
        AvaloniaProperty.Register<FormItem, AntdFormValidateStatus>(nameof(ValidateStatus), AntdFormValidateStatus.Default);

    /// <summary>Gets or sets the validation status.</summary>
    public AntdFormValidateStatus ValidateStatus
    {
        get => GetValue(ValidateStatusProperty);
        set => SetValue(ValidateStatusProperty, value);
    }

    /// <summary>Identifies the feedback indicator flag property.</summary>
    public static readonly StyledProperty<bool> HasFeedbackProperty =
        AvaloniaProperty.Register<FormItem, bool>(nameof(HasFeedback));

    /// <summary>Gets or sets the feedback indicator flag.</summary>
    public bool HasFeedback
    {
        get => GetValue(HasFeedbackProperty);
        set => SetValue(HasFeedbackProperty, value);
    }

    /// <summary>Identifies the label layout property.</summary>
    public static readonly StyledProperty<AntdFormLayout> LayoutProperty =
        AvaloniaProperty.Register<FormItem, AntdFormLayout>(nameof(Layout), AntdFormLayout.Vertical);

    /// <summary>Gets or sets the label layout.</summary>
    public AntdFormLayout Layout
    {
        get => GetValue(LayoutProperty);
        set => SetValue(LayoutProperty, value);
    }

    /// <summary>Identifies the validation error property.</summary>
    public static readonly StyledProperty<string> ErrorMessageProperty =
        AvaloniaProperty.Register<FormItem, string>(nameof(ErrorMessage), string.Empty);

    /// <summary>Gets or sets the validation error.</summary>
    public string ErrorMessage
    {
        get => GetValue(ErrorMessageProperty);
        set => SetValue(ErrorMessageProperty, value);
    }

    /// <summary>Identifies the validation rule collection property.</summary>
    public static readonly StyledProperty<ObservableCollection<FormRule>?> RulesProperty =
        AvaloniaProperty.Register<FormItem, ObservableCollection<FormRule>?>(nameof(Rules));

    /// <summary>Gets or sets the validation rule collection.</summary>
    public ObservableCollection<FormRule>? Rules
    {
        get => GetValue(RulesProperty);
        set => SetValue(RulesProperty, value);
    }


    /// <summary>Identifies the effective help or error text.</summary>
    public static readonly DirectProperty<FormItem, string> DisplayHelpProperty =
        AvaloniaProperty.RegisterDirect<FormItem, string>(nameof(DisplayHelp), item => item.DisplayHelp);

    /// <summary>Identifies whether a help message is present.</summary>
    public static readonly DirectProperty<FormItem, bool> HasHelpProperty =
        AvaloniaProperty.RegisterDirect<FormItem, bool>(nameof(HasHelp), item => item.HasHelp);

    private string _displayHelp = string.Empty;
    private bool _hasHelp;

    /// <summary>Gets the displayed validation error or help text.</summary>
    public string DisplayHelp => _displayHelp;

    /// <summary>Gets whether a help message is present.</summary>
    public bool HasHelp => _hasHelp;

    /// <summary>Creates a form item with its own independent rule collection.</summary>
    public FormItem() => SetCurrentValue(RulesProperty, new ObservableCollection<FormRule>());

    /// <summary>Validates the current field using the enclosing form model when available.</summary>
    public bool Validate() => Validate(ResolveValue(this.FindLogicalAncestorOfType<Form>()?.Model));

    /// <summary>Validates an explicit value and updates the feedback properties.</summary>
    public bool Validate(object? value)
    {
        if (Content is RangePicker range && !range.IsRangeValid)
            return Fail("Select a complete, ordered date range within the permitted dates.");
        if (Required && !new RequiredRule().Validate(value))
            return Fail("This field is required.");

        if (Rules is { } rules)
        {
            foreach (var rule in rules)
            {
                if (!rule.Validate(value))
                    return Fail(string.IsNullOrWhiteSpace(rule.Message) ? "Invalid value." : rule.Message);
            }
        }

        SetCurrentValue(ErrorMessageProperty, string.Empty);
        SetCurrentValue(ValidateStatusProperty, AntdFormValidateStatus.Success);
        return true;
    }

    /// <summary>Resets feedback without changing editor values or the model.</summary>
    public void ResetValidation()
    {
        SetCurrentValue(ErrorMessageProperty, string.Empty);
        SetCurrentValue(ValidateStatusProperty, AntdFormValidateStatus.Default);
    }

    internal object? ResolveValue(IDictionary<string, object?>? model)
    {
        // Explicit Value (including null) is authoritative; otherwise use the named
        // model field, then a known editor. No reflection or implicit model writes.
        if (IsSet(ValueProperty))
            return Value;
        var key = string.IsNullOrWhiteSpace(FieldName) ? Name : FieldName;
        if (!string.IsNullOrWhiteSpace(key) && model?.TryGetValue(key, out var value) == true)
            return value;
        return Content switch
        {
            CheckboxGroup group => group.Value,
            RadioGroup group => group.Value,
            Select select => select.IsMultiple ? select.SelectedItems : select.SelectedItem,
            RangePicker range => range.HasCompleteRange && range.IsRangeValid
                ? new[] { range.StartValue!.Value.Date, range.EndValue!.Value.Date } : null,
            TextBox textBox => textBox.Text,
            InputNumber number => number.Value,
            global::Avalonia.Controls.DatePicker date => date.SelectedDate,
            SelectingItemsControl selector => selector.SelectedItem,
            ToggleButton toggle => toggle.IsChecked,
            _ => null,
        };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == HelpProperty || change.Property == ErrorMessageProperty ||
            change.Property == ValidateStatusProperty)
        {
            var text = ValidateStatus == AntdFormValidateStatus.Error && !string.IsNullOrEmpty(ErrorMessage)
                ? ErrorMessage : Help ?? string.Empty;
            SetAndRaise(DisplayHelpProperty, ref _displayHelp, text);
            SetAndRaise(HasHelpProperty, ref _hasHelp, !string.IsNullOrWhiteSpace(text));
        }
        else if (change.Property == IsKeyboardFocusWithinProperty &&
                 !change.GetNewValue<bool>() &&
                 this.FindLogicalAncestorOfType<Form>() is { ValidateOnBlur: true } form)
        {
            Validate(ResolveValue(form.Model));
        }
    }

    private bool Fail(string message)
    {
        SetCurrentValue(ErrorMessageProperty, message);
        SetCurrentValue(ValidateStatusProperty, AntdFormValidateStatus.Error);
        return false;
    }
}
