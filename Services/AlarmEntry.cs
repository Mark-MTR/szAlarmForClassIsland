using Avalonia.Media.Imaging;
using SzAlarmPlugin.Models;

namespace SzAlarmPlugin.Services;

/// <summary>
/// 预警展示项：包装一条统一格式预警及其已加载的图标，供 XAML 直接绑定。
/// </summary>
public class AlarmEntry
{
    public AlarmItem Item { get; }
    public Bitmap? IconBitmap { get; }

    /// <summary>是否显示图标（= 设置开启图标 且 成功加载到图标）。</summary>
    public bool ShowIcon { get; }

    /// <summary>是否给预警名字（类型文字）上色。</summary>
    public bool ColorName { get; }

    /// <summary>是否给预警级别文字上色。</summary>
    public bool ColorLevel { get; }

    /// <summary>该条预警级别已解析出的色号（未知/白/蓝/黄/橙/红之一）。</summary>
    public string ResolvedHex { get; }

    public AlarmEntry(AlarmItem item, Bitmap? icon, bool showIcon, bool colorName, bool colorLevel, string resolvedHex)
    {
        Item = item;
        IconBitmap = icon;
        ShowIcon = showIcon && icon != null;
        ColorName = colorName;
        ColorLevel = colorLevel;
        ResolvedHex = resolvedHex;
    }
}
