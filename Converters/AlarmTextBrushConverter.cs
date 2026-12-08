using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using SzAlarmPlugin.Services;

namespace SzAlarmPlugin.Converters;

/// <summary>
/// 预警文字上色：根据 AlarmEntry 的上色开关与已解析色号返回画刷；
/// 未开启或解析失败时返回 UnsetValue（保持默认前景色）。
/// </summary>
public class AlarmTextBrushConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not AlarmEntry entry) return AvaloniaProperty.UnsetValue;

        var isLevel = string.Equals(parameter as string, "Level", StringComparison.Ordinal);
        var enabled = isLevel ? entry.ColorLevel : entry.ColorName;
        if (!enabled) return AvaloniaProperty.UnsetValue;

        if (TryParseHex(entry.ResolvedHex, out var color))
            return new SolidColorBrush(color);

        return AvaloniaProperty.UnsetValue;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => AvaloniaProperty.UnsetValue;

    internal static bool TryParseHex(string? hex, out Color color)
    {
        color = default;
        if (string.IsNullOrWhiteSpace(hex)) return false;
        try
        {
            color = Color.Parse(hex.Trim());
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
