using PromptNotesManager.Core.Enums;
using PromptNotesManager.Core.Interfaces;

namespace PromptNotesManager.Services;

public sealed class ThemeService : IThemeService
{
    private const string SettingKey = "theme";

    private readonly ISettingsRepository? _settings;

    public ThemeService(ISettingsRepository? settings = null)
    {
        _settings = settings;
    }

    public AppTheme CurrentTheme { get; private set; } = AppTheme.Light;
    public event EventHandler<AppTheme>? ThemeChanged;

    public void SetTheme(AppTheme theme)
    {
        if (CurrentTheme == theme) return;
        CurrentTheme = theme;
        ThemeChanged?.Invoke(this, theme);

        // Persisting is fire-and-forget in this skeleton — Stage 7 will harden this.
        _ = _settings?.SetAsync(SettingKey, theme.ToString());
    }

    public async Task LoadAsync(CancellationToken ct = default)
    {
        if (_settings is null) return;
        var raw = await _settings.GetAsync(SettingKey, ct).ConfigureAwait(false);
        if (Enum.TryParse<AppTheme>(raw, out var theme))
            CurrentTheme = theme;
    }
}
