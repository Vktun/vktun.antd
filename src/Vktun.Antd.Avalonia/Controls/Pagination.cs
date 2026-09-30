using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents an Ant Design pagination control.
/// </summary>
public class Pagination : TemplatedControl
{
    public static readonly StyledProperty<int> TotalProperty =
        AntdProperty.Register<Pagination, int>(nameof(Total));

    public static readonly StyledProperty<int> PageSizeProperty =
        AntdProperty.Register<Pagination, int>(nameof(PageSize), 10);

    public static readonly StyledProperty<int> CurrentPageProperty =
        AntdProperty.Register<Pagination, int>(nameof(CurrentPage), 1);

    public static readonly StyledProperty<int> PageCountProperty =
        AntdProperty.Register<Pagination, int>(nameof(PageCount), 1);

    /// <summary>
    /// Occurs after the current page changed through user interaction or assignment.
    /// </summary>
    public event EventHandler<int>? PageChanged;

    public Pagination()
    {
        PrevPageCommand = new DelegateCommand<object?>(_ => CurrentPage--);
        NextPageCommand = new DelegateCommand<object?>(_ => CurrentPage++);
    }

    public ICommand PrevPageCommand { get; }

    public ICommand NextPageCommand { get; }

    public int Total
    {
        get => GetValue(TotalProperty);
        set => SetValue(TotalProperty, value);
    }

    public int PageSize
    {
        get => GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }

    public int CurrentPage
    {
        get => GetValue(CurrentPageProperty);
        set => SetValue(CurrentPageProperty, value);
    }

    public int PageCount => GetValue(PageCountProperty);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        switch (change.Property)
        {
            case var p when p == TotalProperty:
                if (GetValue(TotalProperty) < 0)
                {
                    SetValue(TotalProperty, 0);
                }

                RefreshDerivedValues(reclampPage: false);
                break;
            case var p when p == PageSizeProperty:
                if (GetValue(PageSizeProperty) < 1)
                {
                    SetValue(PageSizeProperty, 1);
                }

                RefreshDerivedValues(reclampPage: true);
                break;
            case var p when p == CurrentPageProperty:
                ReclampCurrentPage();
                break;
        }
    }

    private void RefreshDerivedValues(bool reclampPage)
    {
        var pageCount = Math.Max(1, (int)Math.Ceiling(Total / (double)Math.Max(1, PageSize)));
        SetValue(PageCountProperty, pageCount);
        if (reclampPage)
        {
            ReclampCurrentPage();
        }
    }

    private void ReclampCurrentPage()
    {
        var page = GetValue(CurrentPageProperty);
        var clamped = Math.Clamp(page, 1, GetValue(PageCountProperty));
        if (clamped != page)
        {
            SetValue(CurrentPageProperty, clamped);
        }
        else
        {
            PageChanged?.Invoke(this, clamped);
        }
    }
}
