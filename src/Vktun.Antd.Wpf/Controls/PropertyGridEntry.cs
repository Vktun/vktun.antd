using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Vktun.Antd.Wpf;

/// <summary>Identifies the built-in property editor.</summary>
public enum PropertyGridEditorKind
{
    /// <summary>A non-editable value.</summary>
    ReadOnly,
    /// <summary>A string or scalar converted using its CLR type converter.</summary>
    Text,
    /// <summary>A Boolean or nullable Boolean.</summary>
    Boolean,
    /// <summary>A non-nullable enumeration.</summary>
    Enum,
}

/// <summary>Represents one editable property discovered through TypeDescriptor.</summary>
public sealed class PropertyGridEntry : INotifyPropertyChanged
{
    private readonly object _owner;
    private readonly PropertyDescriptor _descriptor;
    private object? _value;
    private string _textValue = string.Empty;
    private string? _error;

    internal PropertyGridEntry(object owner, PropertyDescriptor descriptor, bool readOnly)
    {
        _owner = owner;
        _descriptor = descriptor;
        IsReadOnly = readOnly || descriptor.IsReadOnly;
        var type = Nullable.GetUnderlyingType(descriptor.PropertyType) ?? descriptor.PropertyType;
        IsNullableBoolean = descriptor.PropertyType == typeof(bool?);
        EditorKind = IsReadOnly ? PropertyGridEditorKind.ReadOnly
            : type == typeof(bool) ? PropertyGridEditorKind.Boolean
            : descriptor.PropertyType.IsEnum && !type.IsDefined(typeof(FlagsAttribute), false) ? PropertyGridEditorKind.Enum
            : descriptor.Converter.CanConvertFrom(typeof(string)) && descriptor.Converter.CanConvertTo(typeof(string))
                ? PropertyGridEditorKind.Text : PropertyGridEditorKind.ReadOnly;
        IsReadOnly = EditorKind == PropertyGridEditorKind.ReadOnly;
        EnumValues = EditorKind == PropertyGridEditorKind.Enum ? System.Enum.GetValues(type) : Array.Empty<object>();
        Refresh();
    }

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Gets the CLR property name.</summary>
    public string Name => _descriptor.Name;

    /// <summary>Gets the display label.</summary>
    public string DisplayName => _descriptor.DisplayName;

    /// <summary>Gets the category.</summary>
    public string Category => _descriptor.Category;

    /// <summary>Gets the description.</summary>
    public string Description => _descriptor.Description;

    /// <summary>Gets the original CLR property type.</summary>
    public Type PropertyType => _descriptor.PropertyType;

    /// <summary>Gets whether editing is prohibited.</summary>
    public bool IsReadOnly { get; }

    /// <summary>Gets the built-in editor kind.</summary>
    public PropertyGridEditorKind EditorKind { get; }

    /// <summary>Gets whether the Boolean editor permits null.</summary>
    public bool IsNullableBoolean { get; }

    /// <summary>Gets the available enum values.</summary>
    public Array EnumValues { get; }

    /// <summary>Gets or sets the value through the descriptor, with validation.</summary>
    public object? Value
    {
        get => _value;
        set => TrySetValue(value);
    }

    /// <summary>Gets or commits culture-aware text without converting numbers to double.</summary>
    public string TextValue
    {
        get => _textValue;
        set
        {
            if (IsReadOnly)
                return;

            _textValue = value ?? string.Empty;
            Notify(nameof(TextValue));
            try
            {
                var type = PropertyType;
                var converted = type == typeof(string) ? _textValue
                    : string.IsNullOrWhiteSpace(_textValue) && Nullable.GetUnderlyingType(type) is not null ? null
                    : _descriptor.Converter.ConvertFromString(null, CultureInfo.CurrentCulture, _textValue);

                // Keep invalid user input visible until corrected or refreshed.
                TrySetValue(converted);
            }
            catch (Exception ex)
            {
                SetError(ex.GetBaseException().Message);
            }
        }
    }

    /// <summary>Gets the current conversion, validation or setter error.</summary>
    public string? Error => _error;

    /// <summary>Gets whether the entry has an error.</summary>
    public bool HasError => !string.IsNullOrEmpty(_error);

    /// <summary>
    /// Validates a typed value before writing it to the selected object.
    /// Returns false without writing when type or annotation validation fails.
    /// A user-defined setter can still throw or have side effects.
    /// </summary>
    public bool TrySetValue(object? value)
    {
        if (IsReadOnly)
            return false;

        try
        {
            var type = Nullable.GetUnderlyingType(PropertyType) ?? PropertyType;
            if (value is null ? PropertyType.IsValueType && Nullable.GetUnderlyingType(PropertyType) is null
                              : !type.IsInstanceOfType(value))
                throw new ArgumentException($"Invalid value for {DisplayName} ({PropertyType.Name}).");

            var context = new ValidationContext(_owner) { MemberName = Name, DisplayName = DisplayName };
            var results = new System.Collections.Generic.List<ValidationResult>();
            var attributes = _descriptor.Attributes.OfType<ValidationAttribute>();
            if (!Validator.TryValidateValue(value, context, results, attributes))
            {
                SetError(string.Join(Environment.NewLine, results.Select(r => r.ErrorMessage)));
                Notify(nameof(Value));
                return false;
            }

            if (!Equals(_value, value))
                _descriptor.SetValue(_owner, value);
            Refresh();
            return !HasError;
        }
        catch (Exception ex)
        {
            SetError(ex.GetBaseException().Message);
            Notify(nameof(Value));
            return false;
        }
    }

    /// <summary>Reloads the property value and discards pending invalid text.</summary>
    public void Refresh()
    {
        try
        {
            _value = _descriptor.GetValue(_owner);
            _textValue = _value is null ? string.Empty
                : _descriptor.Converter.CanConvertTo(typeof(string))
                    ? _descriptor.Converter.ConvertToString(null, CultureInfo.CurrentCulture, _value) ?? string.Empty
                    : _value.ToString() ?? string.Empty;
            SetError(null);
        }
        catch (Exception ex)
        {
            _value = null;
            _textValue = string.Empty;
            SetError(ex.GetBaseException().Message);
        }

        Notify(nameof(Value));
        Notify(nameof(TextValue));
    }

    private void SetError(string? error)
    {
        if (_error == error)
            return;
        _error = error;
        Notify(nameof(Error));
        Notify(nameof(HasError));
    }

    private void Notify(string property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
