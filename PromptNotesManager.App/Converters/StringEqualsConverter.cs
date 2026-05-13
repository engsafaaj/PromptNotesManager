using System.Globalization;
using System.Windows.Data;

namespace PromptNotesManager.Converters;

// Returns true when the bound value (string) is case-insensitively equal
// to the ConverterParameter. Used by the color picker swatches to drive
// IsChecked from a single shared ColorKey string on the ViewModel.
public sealed class StringEqualsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var a = value?.ToString() ?? string.Empty;
        var b = parameter?.ToString() ?? string.Empty;
        return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}
