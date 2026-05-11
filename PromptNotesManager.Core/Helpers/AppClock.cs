namespace PromptNotesManager.Core.Helpers;

public static class AppClock
{
    public static DateTime UtcNow => DateTime.UtcNow;

    public static string ToIso8601(DateTime value) =>
        value.ToUniversalTime().ToString("o", System.Globalization.CultureInfo.InvariantCulture);

    public static DateTime? FromIso8601(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return DateTime.TryParse(
            value,
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.RoundtripKind,
            out var dt)
            ? dt
            : null;
    }
}
