using System.Collections;
using System.Text.RegularExpressions;

namespace Vktun.Antd;

/// <summary>Platform-independent synchronous validation shared by the WPF and Avalonia form adapters.</summary>
public static class AntdValidation
{
    /// <summary>Checks for a non-null value, non-blank string or non-empty collection.
    /// Boolean false and numeric zero are valid values.</summary>
    public static bool IsRequiredValuePresent(object? value) => value switch
    {
        null => false,
        string text => !string.IsNullOrWhiteSpace(text),
        ICollection collection => collection.Count > 0,
        _ => true,
    };

    /// <summary>Validates the inclusive string length. Non-string values are left to other rules.</summary>
    public static bool IsLengthValid(object? value, int min, int max) =>
        value is not string text || (text.Length >= min && text.Length <= max);

    /// <summary>Validates string values against a regular expression. An invalid expression
    /// or a match exceeding the 250 ms timeout is treated as a validation failure.
    /// A missing pattern or non-string value is left to other rules.</summary>
    public static bool IsPatternValid(object? value, string? pattern)
    {
        if (value is not string text || string.IsNullOrEmpty(pattern))
            return true;
        try
        {
            return Regex.IsMatch(text, pattern, RegexOptions.None, TimeSpan.FromMilliseconds(250));
        }
        catch (ArgumentException) { return false; }
        catch (RegexMatchTimeoutException) { return false; }
    }
}
