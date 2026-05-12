using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PromptNotesManager.Converters;

public sealed class BoolToVisibilityConverter : IValueConverter
{
    public Visibility TrueValue  { get; set; } = Visibility.Visible;
    public Visibility FalseValue { get; set; } = Visibility.Collapsed;

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var flag = value is bool b && b;
        return flag ? TrueValue : FalseValue;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Visibility v) return v == TrueValue;
        return false;
    }
}
