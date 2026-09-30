using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents a numeric input box with min, max, step, and precision.
/// </summary>
public class InputNumber : TemplatedControl
{
    public static readonly StyledProperty<double> ValueProperty =
        AntdProperty.Register<InputNumber, double>(nameof(Value));

    public static readonly StyledProperty<double> MinimumProperty =
        AntdProperty.Register<InputNumber, double>(nameof(Minimum), double.NegativeInfinity);

    public static readonly StyledProperty<double> MaximumProperty =
        AntdProperty.Register<InputNumber, double>(nameof(Maximum), double.PositiveInfinity);

    public static readonly StyledProperty<double> StepProperty =
        AntdProperty.Register<InputNumber, double>(nameof(Step), 1d);

    public static readonly StyledProperty<int> PrecisionProperty =
        AntdProperty.Register<InputNumber, int>(nameof(Precision), -1);

    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public double Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public double Step
    {
        get => GetValue(StepProperty);
        set => SetValue(StepProperty, value);
    }

    public int Precision
    {
        get => GetValue(PrecisionProperty);
        set => SetValue(PrecisionProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        switch (change.Property)
        {
            case var p when p == ValueProperty:
                SetValue(ValueProperty, CoerceValue(GetValue(ValueProperty)));
                break;
            case var p when p == MinimumProperty || p == MaximumProperty || p == PrecisionProperty:
                SetValue(ValueProperty, CoerceValue(GetValue(ValueProperty)));
                break;
            case var p when p == StepProperty && GetValue(StepProperty) <= 0d:
                SetValue(StepProperty, 1d);
                break;
        }
    }

    public void Increment()
    {
        Value += Step;
    }

    public void Decrement()
    {
        Value -= Step;
    }

    private double CoerceValue(double value)
    {
        var coerced = Math.Clamp(value, Minimum, Maximum);
        return Precision >= 0 ? Math.Round(coerced, Precision, MidpointRounding.AwayFromZero) : coerced;
    }
}
