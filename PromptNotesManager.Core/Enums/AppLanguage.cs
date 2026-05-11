namespace PromptNotesManager.Core.Enums;

public enum AppLanguage
{
    Arabic,
    English
}

public static class AppLanguageExtensions
{
    public static string ToCultureCode(this AppLanguage language) => language switch
    {
        AppLanguage.Arabic  => "ar",
        AppLanguage.English => "en",
        _                   => "en"
    };

    public static AppLanguage FromCultureCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return AppLanguage.Arabic;
        return code.StartsWith("ar", StringComparison.OrdinalIgnoreCase)
            ? AppLanguage.Arabic
            : AppLanguage.English;
    }
}
