using System.Windows;
using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;

namespace PromptNotesManager.Services;

public sealed class ThemeService : IThemeService
{
    private const string SettingKey = "theme";

    private static readonly Uri LightDictionaryUri =
        new("pack://application:,,,/Themes/Colors.Light.xaml", UriKind.Absolute);
    private static readonly Uri DarkDictionaryUri =
        new("pack://application:,,,/Themes/Colors.Dark.xaml", UriKind.Absolute);

    private readonly ISettingsRepository? _settings;
    private ResourceDictionary? _activeDictionary;

    public ThemeService(ISettingsRepository? settings = null)
    {
        _settings = settings;
    }

    public AppTheme CurrentTheme { get; private set; } = AppTheme.Light;
    public event EventHandler<AppTheme>? ThemeChanged;

    public void SetTheme(AppTheme theme)
    {
        ApplyThemeInternal(theme);
        _ = _settings?.SetAsync(SettingKey, theme.ToString());
    }

    public async Task LoadAsync(CancellationToken ct = default)
    {
        var theme = AppTheme.Light;
        if (_settings is not null)
        {
            var raw = await _settings.GetAsync(SettingKey, ct).ConfigureAwait(false);
            if (Enum.TryParse<AppTheme>(raw, ignoreCase: true, out var parsed))
                theme = parsed;
        }

        var app = Application.Current;
        if (app is null)
        {
            ApplyThemeInternal(theme);
            return;
        }

        await app.Dispatcher.InvokeAsync(() => ApplyThemeInternal(theme));
    }

    private void ApplyThemeInternal(AppTheme theme)
    {
        var fired = CurrentTheme != theme || _activeDictionary is null;

        var app = Application.Current;
        if (app is not null)
        {
            var uri = theme == AppTheme.Dark ? DarkDictionaryUri : LightDictionaryUri;
            var newDict = new ResourceDictionary { Source = uri };

            if (_activeDictionary is not null)
                app.Resources.MergedDictionaries.Remove(_activeDictionary);

            // Colors must sit BEFORE the other theme dictionaries (Controls etc.)
            // reference them via DynamicResource. Inserting at the head guarantees
            // the lookup resolves to the swapped palette.
            app.Resources.MergedDictionaries.Insert(0, newDict);
            _activeDictionary = newDict;
        }

        CurrentTheme = theme;
        if (fired) ThemeChanged?.Invoke(this, theme);
    }
}
