namespace Docly.Pdf.Models;

/// <summary>
/// PDF 元素接口
/// </summary>
public interface IPdfElement
{
    /// <summary>
    /// 获取或设置元素的 X 坐标
    /// </summary>
    double X { get; set; }

    /// <summary>
    /// 获取或设置元素的 Y 坐标
    /// </summary>
    double Y { get; set; }

    /// <summary>
    /// 获取元素类型
    /// </summary>
    PdfElementType ElementType { get; }
}

/// <summary>
/// PDF 元素类型
/// </summary>
public enum PdfElementType
{
    /// <summary>
    /// 文本元素
    /// </summary>
    Text,

    /// <summary>
    /// 图像元素
    /// </summary>
    Image,

    /// <summary>
    /// 表格元素
    /// </summary>
    Table,

    /// <summary>
    /// 形状元素
    /// </summary>
    Shape
}
