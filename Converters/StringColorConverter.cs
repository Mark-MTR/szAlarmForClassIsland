using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace SzAlarmPlugin.Converters;

/// <summary>
/// 十六进制色号字符串（如 #FF9800）与 Avalonia Color 之间双向转换，
/// 用于设置面板里把 ColorPicker 的 Color 属性绑定到字符串型设置项。
/// </summary>
public class StringColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string s && AlarmTextBrushConverter.TryParseHex(s, out var color))
            return color;
        return Colors.Transparent;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Color c)
            return $"#{c.R:X2}{c.G:X2}{c.B:X2}";
        return "#000000";
    }
}
