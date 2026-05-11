using PromptNotesManager.Core.Enums;

namespace PromptNotesManager.Core.Interfaces;

public interface IThemeService
{
    AppTheme CurrentTheme { get; }
    event EventHandler<AppTheme>? ThemeChanged;

    void SetTheme(AppTheme theme);
    Task LoadAsync(CancellationToken ct = default);
}
