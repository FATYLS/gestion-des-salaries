using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace GestionSalaries.Converters;

public class EqualsToBoolConverter : IValueConverter
{
    public static readonly EqualsToBoolConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == null && parameter == null) return true;
        if (value == null || parameter == null) return false;
        return value.ToString() == parameter.ToString();
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
