namespace WebWallpaper;

/// <summary>
/// 程序图标：打包进 exe 的多尺寸图标文件（16 到 256 像素各一档），
/// 托盘按当前屏幕的缩放取最贴近的一档，缩小也不发虚。
/// </summary>
internal static class AppIcon
{
    private const string ResourceName = "WebWallpaper.app.ico";

    /// <summary>取与 <paramref name="size"/> 最接近的一档；读不到就退回系统图标，不至于开不了。</summary>
    public static Icon Load(int size)
    {
        try
        {
            using var stream = typeof(AppIcon).Assembly.GetManifestResourceStream(ResourceName);
            if (stream != null) return new Icon(stream, new Size(size, size));
        }
        catch (Exception ex)
        {
            Log.Write("读取程序图标失败：" + ex.Message);
        }
        return SystemIcons.Application;
    }
}
