using PromptNotesManager.Core.Enums;

namespace PromptNotesManager.Core.Interfaces;

public interface ILocalizationService
{
    AppLanguage CurrentLanguage { get; }
    bool IsRightToLeft { get; }
    event EventHandler<AppLanguage>? LanguageChanged;

    void SetLanguage(AppLanguage language);
    Task LoadAsync(CancellationToken ct = default);
    string Get(string key);
}
