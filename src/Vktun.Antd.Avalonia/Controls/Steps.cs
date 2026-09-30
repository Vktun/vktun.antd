using System;
using System.Collections;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// A steps indicator driving <see cref="Step"/> items from a moving
/// <see cref="Current"/> index.
/// </summary>
public class Steps : ItemsControl
{
    public static readonly StyledProperty<int> CurrentProperty =
        AvaloniaProperty.Register<Steps, int>(nameof(Current), defaultBindingMode: global::Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<int> InitialProperty =
        AntdProperty.Register<Steps, int>(nameof(Initial));

    public static readonly StyledProperty<AntdStepStatus> StatusProperty =
        AntdProperty.Register<Steps, AntdStepStatus>(nameof(Status), AntdStepStatus.Process);

    public static readonly StyledProperty<AntdStepsDirection> DirectionProperty =
        AntdProperty.Register<Steps, AntdStepsDirection>(nameof(Direction), AntdStepsDirection.Horizontal);

    /// <summary>
    /// Occurs when a clickable step is pressed.
    /// </summary>
    public event EventHandler<Step>? StepClick;

    private INotifyCollectionChanged? _observedItems;

    public int Current
    {
        get => GetValue(CurrentProperty);
        set => SetValue(CurrentProperty, value);
    }

    public int Initial
    {
        get => GetValue(InitialProperty);
        set => SetValue(InitialProperty, value);
    }

    public AntdStepStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public AntdStepsDirection Direction
    {
        get => GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    /// <summary>
    /// Moves the current index, clamped to the item range.
    /// </summary>
    /// <param name="index">The target index.</param>
    public void MoveTo(int index)
    {
        var steps = StepsList();
        if (steps.Count == 0)
        {
            return;
        }

        SetCurrentValue(CurrentProperty, Math.Clamp(index, 0, steps.Count - 1));
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (e.Source is Visual source && FindAncestorStep(source) is { Disabled: false, Clickable: true } step)
        {
            MoveTo(step.Index - Initial);
            StepClick?.Invoke(this, step);
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        switch (change.Property)
        {
            case var p when p == CurrentProperty || p == InitialProperty || p == StatusProperty:
                SyncSteps();
                break;
            case var p when p == ItemsSourceProperty:
                ObserveItems(change.NewValue as IEnumerable);
                break;
        }
    }

    private void ObserveItems(IEnumerable? items)
    {
        if (_observedItems is not null)
        {
            _observedItems.CollectionChanged -= OnItemsChanged;
            _observedItems = null;
        }

        if (items is INotifyCollectionChanged observable)
        {
            _observedItems = observable;
            observable.CollectionChanged += OnItemsChanged;
        }

        SyncSteps();
    }

    private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e) => SyncSteps();

    private void SyncSteps()
    {
        var steps = StepsList();
        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            step.SetCurrentValue(Step.IndexProperty, Initial + i);
            step.SetCurrentValue(Step.NumberProperty, Initial + i + 1);
            step.SetCurrentValue(Step.IsCurrentProperty, i == Current);
            step.SetCurrentValue(Step.IsLastProperty, i == steps.Count - 1);

            // Steps before the cursor finish, the cursor takes the container
            // status (usually Process or Error), later steps wait.
            var status = i < Current
                ? AntdStepStatus.Finish
                : i == Current ? Status : AntdStepStatus.Wait;
            step.SetCurrentValue(Step.StatusProperty, status);
        }
    }

    private System.Collections.Generic.List<Step> StepsList()
    {
        return Items.OfType<Step>().ToList();
    }

    private Step? FindAncestorStep(Visual source)
    {
        var node = source;
        while (node is not null)
        {
            if (node is Step step)
            {
                return step;
            }

            node = node.GetVisualParent() as Visual;
        }

        return null;
    }
}
