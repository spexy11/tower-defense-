using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace TowerDefense.App.Converters;

public class EnemyColorConverter : IValueConverter
{
    private static readonly Dictionary<string, IBrush> KnownColors = new(StringComparer.OrdinalIgnoreCase)
    {
        ["gobelin"] = new SolidColorBrush(Color.Parse("#4F7A28")),
        ["golem"] = new SolidColorBrush(Color.Parse("#77726B")),
        ["dragon"] = new SolidColorBrush(Color.Parse("#9C2A1E"))
    };

    private static readonly IBrush DefaultColor = new SolidColorBrush(Color.Parse("#5E1A1A"));

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string name && KnownColors.TryGetValue(name, out IBrush? brush))
            return brush;

        return DefaultColor;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}