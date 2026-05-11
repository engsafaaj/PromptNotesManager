using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;

namespace PromptNotesManager.Services;

public sealed class LocalizationService : ILocalizationService
{
    private const string SettingKey = "language";

    private readonly ISettingsRepository? _settings;

    public LocalizationService(ISettingsRepository? settings = null)
    {
        _settings = settings;
    }

    public AppLanguage CurrentLanguage { get; private set; } = AppLanguage.Arabic;
    public bool IsRightToLeft => CurrentLanguage == AppLanguage.Arabic;
    public event EventHandler<AppLanguage>? LanguageChanged;

    public void SetLanguage(AppLanguage language)
    {
        if (CurrentLanguage == language) return;
        CurrentLanguage = language;
        LanguageChanged?.Invoke(this, language);

        // Persisting is fire-and-forget in this skeleton — Stage 3 wires resource swap, Stage 7 hardens persistence.
        _ = _settings?.SetAsync(SettingKey, language.ToCultureCode());
    }

    public async Task LoadAsync(CancellationToken ct = default)
    {
        if (_settings is null) return;
        var raw = await _settings.GetAsync(SettingKey, ct).ConfigureAwait(false);
        CurrentLanguage = AppLanguageExtensions.FromCultureCode(raw);
    }

    public string Get(string key)
    {
        // Stage 3 will replace this with real ResX/resource-dictionary lookups.
        return key;
    }
}
