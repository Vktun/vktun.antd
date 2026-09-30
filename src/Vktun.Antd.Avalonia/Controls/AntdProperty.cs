using System.Collections;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Vktun.Antd.Avalonia;

internal static class AntdProperty
{
    public static StyledProperty<T> Register<TOwner, T>(string name, T defaultValue = default!)
        where TOwner : AvaloniaObject
    {
#pragma warning disable AVP1001
        return AvaloniaProperty.Register<TOwner, T>(name, defaultValue);
#pragma warning restore AVP1001
    }
}
