using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace SzAlarmPlugin.Converters;

/// <summary>
/// 把十六进制色号字符串（如 #FF9800）转换为画刷，用于设置面板里的颜色预览。
/// 解析失败返回透明画刷。
/// </summary>
public class HexToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string s && AlarmTextBrushConverter.TryParseHex(s, out var color))
            return new SolidColorBrush(color);
        return Brushes.Transparent;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => AvaloniaProperty.UnsetValue;
}
