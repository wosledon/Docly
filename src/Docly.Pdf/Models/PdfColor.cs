namespace Docly.Pdf.Models;

/// <summary>
/// 表示 PDF 颜色
/// </summary>
public record PdfColor(byte R, byte G, byte B, byte A = 255)
{
    /// <summary>
    /// 黑色
    /// </summary>
    public static readonly PdfColor Black = new(0, 0, 0);

    /// <summary>
    /// 白色
    /// </summary>
    public static readonly PdfColor White = new(255, 255, 255);

    /// <summary>
    /// 红色
    /// </summary>
    public static readonly PdfColor Red = new(255, 0, 0);

    /// <summary>
    /// 绿色
    /// </summary>
    public static readonly PdfColor Green = new(0, 255, 0);

    /// <summary>
    /// 蓝色
    /// </summary>
    public static readonly PdfColor Blue = new(0, 0, 255);

    /// <summary>
    /// 灰色
    /// </summary>
    public static readonly PdfColor Gray = new(128, 128, 128);

    /// <summary>
    /// 从 RGB 值创建颜色
    /// </summary>
    /// <param name="red">红色分量 (0-255)</param>
    /// <param name="green">绿色分量 (0-255)</param>
    /// <param name="blue">蓝色分量 (0-255)</param>
    /// <returns>PDF 颜色</returns>
    public static PdfColor FromRgb(byte red, byte green, byte blue) => new(red, green, blue);

    /// <summary>
    /// 从 RGBA 值创建颜色
    /// </summary>
    /// <param name="red">红色分量 (0-255)</param>
    /// <param name="green">绿色分量 (0-255)</param>
    /// <param name="blue">蓝色分量 (0-255)</param>
    /// <param name="alpha">透明度 (0-255)</param>
    /// <returns>PDF 颜色</returns>
    public static PdfColor FromRgba(byte red, byte green, byte blue, byte alpha) => new(red, green, blue, alpha);

    /// <summary>
    /// 从十六进制字符串创建颜色
    /// </summary>
    /// <param name="hex">十六进制颜色值（如 "#FF0000" 或 "FF0000"）</param>
    /// <returns>PDF 颜色</returns>
    public static PdfColor FromHex(string hex)
    {
        hex = hex.TrimStart('#');

        if (hex.Length != 6 && hex.Length != 8)
            throw new ArgumentException("无效的十六进制颜色值");

        var red = Convert.ToByte(hex.Substring(0, 2), 16);
        var green = Convert.ToByte(hex.Substring(2, 2), 16);
        var blue = Convert.ToByte(hex.Substring(4, 2), 16);
        var alpha = hex.Length == 8 ? Convert.ToByte(hex.Substring(6, 2), 16) : (byte)255;

        return new PdfColor(red, green, blue, alpha);
    }

    /// <summary>
    /// 转换为十六进制字符串
    /// </summary>
    /// <returns>十六进制颜色值</returns>
    public string ToHex()
    {
        if (A == 255)
            return $"#{R:X2}{G:X2}{B:X2}";
        
        return $"#{R:X2}{G:X2}{B:X2}{A:X2}";
    }
}
