using System.Windows;
using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;

namespace PromptNotesManager.Services;

public sealed class LocalizationService : ILocalizationService
{
    private const string SettingKey = "language";

    private static readonly Uri ArabicDictionaryUri =
        new("pack://application:,,,/Localization/Strings.ar.xaml", UriKind.Absolute);
    private static readonly Uri EnglishDictionaryUri =
        new("pack://application:,,,/Localization/Strings.en.xaml", UriKind.Absolute);

    private readonly ISettingsRepository? _settings;
    private ResourceDictionary? _activeDictionary;

    public LocalizationService(ISettingsRepository? settings = null)
    {
        _settings = settings;
    }

    public AppLanguage CurrentLanguage { get; private set; } = AppLanguage.Arabic;
    public bool IsRightToLeft => CurrentLanguage == AppLanguage.Arabic;
    public event EventHandler<AppLanguage>? LanguageChanged;

    public void SetLanguage(AppLanguage language)
    {
        ApplyLanguageInternal(language);

        // Persist last; don't block the UI on the IO.
        _ = _settings?.SetAsync(SettingKey, language.ToCultureCode());
    }

    public async Task LoadAsync(CancellationToken ct = default)
    {
        AppLanguage language = AppLanguage.Arabic;
        if (_settings is not null)
        {
            var raw = await _settings.GetAsync(SettingKey, ct).ConfigureAwait(false);
            language = AppLanguageExtensions.FromCultureCode(raw);
        }

        // We're typically on a non-UI thread here (startup) — marshal back.
        var app = Application.Current;
        if (app is null)
        {
            ApplyLanguageInternal(language);
            return;
        }

        await app.Dispatcher.InvokeAsync(() => ApplyLanguageInternal(language));
    }

    public string Get(string key)
    {
        if (_activeDictionary?.Contains(key) == true && _activeDictionary[key] is string s)
            return s;

        var app = Application.Current;
        if (app?.Resources.Contains(key) == true && app.Resources[key] is string s2)
            return s2;

        return key;
    }

    private void ApplyLanguageInternal(AppLanguage language)
    {
        var fired = CurrentLanguage != language || _activeDictionary is null;

        var app = Application.Current;
        if (app is not null)
        {
            var uri = language == AppLanguage.Arabic ? ArabicDictionaryUri : EnglishDictionaryUri;
            var newDict = new ResourceDictionary { Source = uri };

            if (_activeDictionary is not null)
                app.Resources.MergedDictionaries.Remove(_activeDictionary);

            app.Resources.MergedDictionaries.Add(newDict);
            _activeDictionary = newDict;

            var flow = language == AppLanguage.Arabic
                ? FlowDirection.RightToLeft
                : FlowDirection.LeftToRight;

            foreach (Window window in app.Windows)
                window.FlowDirection = flow;
        }

        CurrentLanguage = language;
        if (fired) LanguageChanged?.Invoke(this, language);
    }
}
