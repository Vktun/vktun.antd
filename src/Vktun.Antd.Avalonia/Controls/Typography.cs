using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Represents Ant Design typography text.
/// </summary>
public class Typography : TextBlock
{
    public static readonly StyledProperty<AntdTypographyType> TypeProperty =
        AntdProperty.Register<Typography, AntdTypographyType>(nameof(Type), AntdTypographyType.Default);

    public AntdTypographyType Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }
}
