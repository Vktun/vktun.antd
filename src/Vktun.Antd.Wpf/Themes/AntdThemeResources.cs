using System;
using System.Windows;

namespace Vktun.Antd.Wpf;

/// <summary>
/// A mergeable resource dictionary that injects Ant Design inspired resources and styles.
/// </summary>
public sealed class AntdThemeResources : ResourceDictionary
{
    private static readonly Uri[] SharedDictionaries =
    {
        new("/Vktun.Antd.Wpf;component/Themes/Generic.xaml", UriKind.Relative),
    };

    // WPF does not deduplicate ResourceDictionary instances by Source, so each
    // "new ResourceDictionary { Source = ... }" reloads and parses every style
    // file. Cache the loaded instance and share it across all scopes instead.
    private static readonly Dictionary<Uri, ResourceDictionary> LoadedSharedDictionaries = [];

    private readonly ResourceDictionary _tokenDictionary = new();
    private AntdThemeMode _theme = AntdThemeMode.Light;
    private AntdSeedToken _seed = AntdSeedToken.Default;

    /// <summary>
    /// Initializes a new instance of the <see cref="AntdThemeResources"/> class.
    /// </summary>
    public AntdThemeResources()
    {
        foreach (var dictionary in SharedDictionaries)
        {
            if (!LoadedSharedDictionaries.TryGetValue(dictionary, out var loaded))
            {
                loaded = new ResourceDictionary { Source = dictionary };
                LoadedSharedDictionaries[dictionary] = loaded;
            }

            MergedDictionaries.Add(loaded);
        }

        MergedDictionaries.Add(_tokenDictionary);
        ReloadTokens();
    }

    /// <summary>
    /// Gets or sets the active theme mode.
    /// </summary>
    public AntdThemeMode Theme
    {
        get => _theme;
        set
        {
            if (_theme == value)
            {
                return;
            }

            _theme = value;
            ReloadTokens();
        }
    }

    /// <summary>
    /// Gets or sets the seed token used to generate runtime resources.
    /// </summary>
    public AntdSeedToken Seed
    {
        get => _seed;
        set
        {
            var effectiveSeed = value ?? AntdSeedToken.Default;
            if (_seed.Equals(effectiveSeed))
            {
                return;
            }

            _seed = effectiveSeed;
            ReloadTokens();
        }
    }

    private void ReloadTokens()
    {
        _tokenDictionary.Clear();
        var tokens = AntdTokenFactory.Create(_theme, _seed);
        foreach (System.Collections.DictionaryEntry entry in tokens)
        {
            _tokenDictionary[entry.Key] = entry.Value;
        }
    }
}

