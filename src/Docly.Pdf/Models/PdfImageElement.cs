namespace Docly.Pdf.Models;

/// <summary>
/// 表示 PDF 图像元素
/// </summary>
public class PdfImageElement : IPdfElement
{
    /// <summary>
    /// 获取或设置图像文件路径
    /// </summary>
    public string ImagePath { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置图像数据
    /// </summary>
    public byte[]? ImageData { get; set; }

    /// <summary>
    /// 获取或设置 X 坐标
    /// </summary>
    public double X { get; set; }

    /// <summary>
    /// 获取或设置 Y 坐标
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// 获取或设置图像宽度
    /// </summary>
    public double Width { get; set; }

    /// <summary>
    /// 获取或设置图像高度
    /// </summary>
    public double Height { get; set; }

    /// <summary>
    /// 获取或设置图像透明度（0-1）
    /// </summary>
    public double Opacity { get; set; } = 1.0;

    /// <summary>
    /// 获取元素类型
    /// </summary>
    public PdfElementType ElementType => PdfElementType.Image;
}
