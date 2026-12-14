using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace Vktun.Antd.Avalonia;

/// <summary>Common styled text surface for the title, text and paragraph controls.</summary>
[TemplatePart("PART_Copy", typeof(Button))]
public abstract class TypographyBase : TemplatedControl
{
    /// <summary>Identifies the text content.</summary>
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<TypographyBase, string>(nameof(Text), string.Empty);

    /// <summary>Gets or sets the text content.</summary>
    public string Text { get => GetValue(TextProperty); set => SetValue(TextProperty, value); }

    /// <summary>Identifies the semantic text color.</summary>
    public static readonly StyledProperty<AntdTypographyType> TypeProperty =
        AvaloniaProperty.Register<TypographyBase, AntdTypographyType>(nameof(Type), AntdTypographyType.Default);

    /// <summary>Gets or sets the semantic text color.</summary>
    public AntdTypographyType Type { get => GetValue(TypeProperty); set => SetValue(TypeProperty, value); }

    /// <summary>Identifies whether the copy action is available.</summary>
    public static readonly StyledProperty<bool> IsCopyableProperty =
        AvaloniaProperty.Register<TypographyBase, bool>(nameof(IsCopyable), false);

    /// <summary>Gets or sets whether the copy action is available.</summary>
    public bool IsCopyable { get => GetValue(IsCopyableProperty); set => SetValue(IsCopyableProperty, value); }

    /// <summary>Identifies whether overflow is trimmed.</summary>
    public static readonly StyledProperty<bool> EllipsisProperty =
        AvaloniaProperty.Register<TypographyBase, bool>(nameof(Ellipsis), false);

    /// <summary>Gets or sets whether overflow is trimmed.</summary>
    public bool Ellipsis { get => GetValue(EllipsisProperty); set => SetValue(EllipsisProperty, value); }

    /// <summary>Identifies the maximum line count when ellipsis is enabled.</summary>
    public static readonly StyledProperty<int> EllipsisRowsProperty =
        AvaloniaProperty.Register<TypographyBase, int>(nameof(EllipsisRows), 1, coerce: (_, value) => Math.Max(1, value));

    /// <summary>Gets or sets the maximum line count when ellipsis is enabled.</summary>
    public int EllipsisRows { get => GetValue(EllipsisRowsProperty); set => SetValue(EllipsisRowsProperty, value); }

    /// <summary>Identifies whether the text is highlighted.</summary>
    public static readonly StyledProperty<bool> MarkProperty =
        AvaloniaProperty.Register<TypographyBase, bool>(nameof(Mark), false);

    /// <summary>Gets or sets whether the text is highlighted.</summary>
    public bool Mark { get => GetValue(MarkProperty); set => SetValue(MarkProperty, value); }

    /// <summary>Identifies whether text uses a bold weight.</summary>
    public static readonly StyledProperty<bool> StrongProperty =
        AvaloniaProperty.Register<TypographyBase, bool>(nameof(Strong), false);

    /// <summary>Gets or sets whether text uses a bold weight.</summary>
    public bool Strong { get => GetValue(StrongProperty); set => SetValue(StrongProperty, value); }

    /// <summary>Identifies whether the text uses code styling.</summary>
    public static readonly StyledProperty<bool> CodeProperty =
        AvaloniaProperty.Register<TypographyBase, bool>(nameof(Code), false);

    /// <summary>Gets or sets whether the text uses code styling.</summary>
    public bool Code { get => GetValue(CodeProperty); set => SetValue(CodeProperty, value); }

    /// <summary>Identifies whether the text is struck through.</summary>
    public static readonly StyledProperty<bool> DeleteProperty =
        AvaloniaProperty.Register<TypographyBase, bool>(nameof(Delete), false);

    /// <summary>Gets or sets whether the text is struck through.</summary>
    public bool Delete { get => GetValue(DeleteProperty); set => SetValue(DeleteProperty, value); }

    /// <summary>Identifies whether the text is underlined.</summary>
    public static readonly StyledProperty<bool> UnderlineProperty =
        AvaloniaProperty.Register<TypographyBase, bool>(nameof(Underline), false);

    /// <summary>Gets or sets whether the text is underlined.</summary>
    public bool Underline { get => GetValue(UnderlineProperty); set => SetValue(UnderlineProperty, value); }


    private Button? _copy;

    /// <summary>Occurs after an attempted clipboard operation; the argument indicates success.</summary>
    public event EventHandler<bool>? CopyCompleted;

    /// <summary>Copies the complete, untrimmed text when copy is enabled and a clipboard is available.</summary>
    public async Task<bool> CopyAsync()
    {
        if (!IsCopyable || !IsEffectivelyEnabled || string.IsNullOrEmpty(Text) ||
            TopLevel.GetTopLevel(this)?.Clipboard is not { } clipboard)
            return false;
        try
        {
            await clipboard.SetTextAsync(Text);
            return true;
        }
        catch (Exception ex) when (ex is InvalidOperationException or NotSupportedException or System.Runtime.InteropServices.ExternalException)
        {
            return false;
        }
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_copy is not null) _copy.Click -= CopyClick;
        base.OnApplyTemplate(e);
        _copy = e.NameScope.Find<Button>("PART_Copy");
        if (_copy is not null) _copy.Click += CopyClick;
    }

    private async void CopyClick(object? sender, RoutedEventArgs e)
    {
        bool copied = await CopyAsync();
        CopyCompleted?.Invoke(this, copied);
    }
}

/// <summary>A heading with five levels, using the same scale as WPF typography.</summary>
public class TypographyTitle : TypographyBase
{
    /// <summary>Identifies the heading level (1–5).</summary>
    public static readonly StyledProperty<int> LevelProperty =
        AvaloniaProperty.Register<TypographyTitle, int>(nameof(Level), 1, coerce: (_, value) => Math.Clamp(value, 1, 5));

    /// <summary>Gets or sets the heading level (1–5).</summary>
    public int Level { get => GetValue(LevelProperty); set => SetValue(LevelProperty, value); }

}
 
/// <summary>Inline-style semantic text with optional decorations and copy action.</summary>
public class TypographyText : TypographyBase
{
}

/// <summary>Wrapping paragraph with optional multi-line ellipsis and copy action.</summary>
public class TypographyParagraph : TypographyBase
{
}
