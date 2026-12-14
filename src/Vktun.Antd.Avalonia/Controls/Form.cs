using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.LogicalTree;

namespace Vktun.Antd.Avalonia;

/// <summary>Represents an Ant Design form container with synchronous validation.</summary>
public class Form : StackPanel
{
    /// <summary>Identifies the form layout property.</summary>
    public static readonly StyledProperty<AntdFormLayout> LayoutProperty =
        AvaloniaProperty.Register<Form, AntdFormLayout>(nameof(Layout), AntdFormLayout.Vertical);

    /// <summary>Gets or sets the form layout.</summary>
    public AntdFormLayout Layout
    {
        get => GetValue(LayoutProperty);
        set => SetValue(LayoutProperty, value);
    }

    /// <summary>Identifies the optional dictionary model property.</summary>
    public static readonly StyledProperty<IDictionary<string, object?>?> ModelProperty =
        AvaloniaProperty.Register<Form, IDictionary<string, object?>?>(nameof(Model));

    /// <summary>Gets or sets the optional dictionary model.</summary>
    public IDictionary<string, object?>? Model
    {
        get => GetValue(ModelProperty);
        set => SetValue(ModelProperty, value);
    }

    /// <summary>Identifies the validate-on-field-blur flag property.</summary>
    public static readonly StyledProperty<bool> ValidateOnBlurProperty =
        AvaloniaProperty.Register<Form, bool>(nameof(ValidateOnBlur), true);

    /// <summary>Gets or sets the validate-on-field-blur flag.</summary>
    public bool ValidateOnBlur
    {
        get => GetValue(ValidateOnBlurProperty);
        set => SetValue(ValidateOnBlurProperty, value);
    }


    /// <summary>Occurs only after all fields pass validation.</summary>
    public event EventHandler? FormSubmit;

    /// <summary>Occurs when an attempted submission fails validation.</summary>
    public event EventHandler? FormSubmitFailed;

    /// <summary>Validates all fields, including those after the first failure.</summary>
    public bool Validate()
    {
        bool valid = true;
        foreach (var item in Fields())
            if (!item.Validate(item.ResolveValue(Model)))
                valid = false;
        return valid;
    }

    /// <summary>Clears validation feedback without changing bound data.</summary>
    public void ResetValidation()
    {
        foreach (var item in Fields())
            item.ResetValidation();
    }

    /// <summary>Validates and raises the appropriate submission event.</summary>
    public void SubmitForm()
    {
        if (Validate())
            FormSubmit?.Invoke(this, EventArgs.Empty);
        else
            FormSubmitFailed?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LayoutProperty)
            SetCurrentValue(OrientationProperty, Layout == AntdFormLayout.Inline
                ? Orientation.Horizontal : Orientation.Vertical);
    }

    // Do not validate items inside nested forms: each form owns its own model.
    private IEnumerable<FormItem> Fields() => this.GetLogicalDescendants()
        .OfType<FormItem>()
        .Where(item => ReferenceEquals(item.FindLogicalAncestorOfType<Form>(), this));
}
