using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>Radio button presentation mode.</summary>
public enum AntdRadioButtonStyle
{
    /// <summary>Standard circle indicator.</summary>
    Default,
    /// <summary>Filled selected button.</summary>
    Solid,
    /// <summary>Outlined selected button.</summary>
    Outline,
}

/// <summary>
/// Represents an Ant Design radio button.
/// </summary>
public class Radio : RadioButton
{
    /// <summary>Identifies the button appearance property.</summary>
    public static readonly StyledProperty<AntdRadioButtonStyle> ButtonStyleProperty =
        AntdProperty.Register<Radio, AntdRadioButtonStyle>(nameof(ButtonStyle));

    /// <summary>Gets or sets the radio appearance.</summary>
    public AntdRadioButtonStyle ButtonStyle
    {
        get => GetValue(ButtonStyleProperty);
        set => SetValue(ButtonStyleProperty, value);
    }

    public static readonly StyledProperty<AntdStatus> StatusProperty =
        AntdProperty.Register<Radio, AntdStatus>(nameof(Status), AntdStatus.None);

    public AntdStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }
}
