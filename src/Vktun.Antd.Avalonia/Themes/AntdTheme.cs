using System;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;

namespace Vktun.Antd.Avalonia;

/// <summary>
/// Styles entry point that loads all Ant Design component styles. Add it to
/// <c>Application.Styles</c> instead of a manual StyleInclude, alongside the
/// token resources (for example <c>&lt;antd:AntdThemeResources /&gt;</c>):
/// <code>
/// &lt;Application.Styles&gt;
///   &lt;FluentTheme /&gt;
///   &lt;antd:AntdTheme /&gt;
/// &lt;/Application.Styles&gt;
/// </code>
/// </summary>
public class AntdTheme : Styles
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AntdTheme"/> class.
    /// </summary>
    public AntdTheme()
    {
        Add(new StyleInclude((Uri?)null)
        {
            Source = new Uri("avares://Vktun.Antd.Avalonia/Themes/Generic.axaml"),
        });
    }
}
