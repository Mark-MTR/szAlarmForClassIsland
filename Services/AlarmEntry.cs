using Avalonia.Media.Imaging;
using SzAlarmPlugin.Models;

namespace SzAlarmPlugin.Services;

/// <summary>
<<<<<<< HEAD
/// 预警展示项：包装一条预警信号及其已加载的图标，供 XAML 直接绑定。
/// </summary>
public class AlarmEntry
{
    public SzAlarmItem Item { get; }
=======
/// 预警展示项：包装一条统一格式预警及其已加载的图标，供 XAML 直接绑定。
/// </summary>
public class AlarmEntry
{
    public AlarmItem Item { get; }
>>>>>>> 9df6c4a37d4fad2269ae18387ca75776109f3444
    public Bitmap? IconBitmap { get; }

    /// <summary>是否显示图标（= 设置开启图标 且 成功加载到图标）。</summary>
    public bool ShowIcon { get; }

<<<<<<< HEAD
    public AlarmEntry(SzAlarmItem item, Bitmap? icon, bool showIcon)
=======
    public AlarmEntry(AlarmItem item, Bitmap? icon, bool showIcon)
>>>>>>> 9df6c4a37d4fad2269ae18387ca75776109f3444
    {
        Item = item;
        IconBitmap = icon;
        ShowIcon = showIcon && icon != null;
    }
}
