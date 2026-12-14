using System.Collections;
using System.Text.RegularExpressions;
using Avalonia;

namespace Vktun.Antd.Avalonia;

/// <summary>Base class for synchronous form validation rules.</summary>
public abstract class FormRule : AvaloniaObject
{
    /// <summary>Identifies the validation message.</summary>
    public static readonly StyledProperty<string> MessageProperty =
        AvaloniaProperty.Register<FormRule, string>(nameof(Message), string.Empty);

    /// <summary>Gets or sets the validation message.</summary>
    public string Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>Returns whether the supplied value satisfies the rule.</summary>
    public abstract bool Validate(object? value);
}

/// <summary>Rejects null, whitespace strings and empty collections.</summary>
public class RequiredRule : FormRule
{
    /// <inheritdoc/>
    public override bool Validate(object? value) => value switch
    {
        null => false,
        string text => !string.IsNullOrWhiteSpace(text),
        ICollection collection => collection.Count > 0,
        _ => true,
    };
}

/// <summary>Checks the inclusive length range of a string.</summary>
public class LengthRule : FormRule
{
    /// <summary>Identifies the minimum length.</summary>
    public static readonly StyledProperty<int> MinProperty =
        AvaloniaProperty.Register<LengthRule, int>(nameof(Min), validate: n => n >= 0);

    /// <summary>Identifies the maximum length.</summary>
    public static readonly StyledProperty<int> MaxProperty =
        AvaloniaProperty.Register<LengthRule, int>(nameof(Max), int.MaxValue, validate: n => n >= 0);

    /// <summary>Gets or sets the inclusive minimum length.</summary>
    public int Min { get => GetValue(MinProperty); set => SetValue(MinProperty, value); }

    /// <summary>Gets or sets the inclusive maximum length.</summary>
    public int Max { get => GetValue(MaxProperty); set => SetValue(MaxProperty, value); }

    /// <inheritdoc/>
    public override bool Validate(object? value) =>
        value is not string text || (text.Length >= Min && text.Length <= Max);
}

/// <summary>Matches string values against a regular expression with a bounded execution time.</summary>
public class PatternRule : FormRule
{
    /// <summary>Identifies the regular expression pattern.</summary>
    public static readonly StyledProperty<string> PatternProperty =
        AvaloniaProperty.Register<PatternRule, string>(nameof(Pattern), string.Empty);

    /// <summary>Gets or sets the regular expression pattern.</summary>
    public string Pattern { get => GetValue(PatternProperty); set => SetValue(PatternProperty, value); }

    /// <inheritdoc/>
    public override bool Validate(object? value)
    {
        if (value is not string text || string.IsNullOrEmpty(Pattern))
            return true;
        try
        {
            return Regex.IsMatch(text, Pattern, RegexOptions.None, TimeSpan.FromMilliseconds(250));
        }
        catch (ArgumentException) { return false; }
        catch (RegexMatchTimeoutException) { return false; }
    }
}
