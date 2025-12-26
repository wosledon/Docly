namespace Docly.Pdf.Models;

/// <summary>
/// 表示 PDF 文本元素
/// </summary>
public class PdfTextElement : IPdfElement
{
    /// <summary>
    /// 获取或设置文本内容
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置字体名称
    /// </summary>
    public string FontName { get; set; } = "Arial";

    /// <summary>
    /// 获取或设置字体大小
    /// </summary>
    public double FontSize { get; set; } = 12;

    /// <summary>
    /// 获取或设置文本颜色
    /// </summary>
    public PdfColor Color { get; set; } = PdfColor.Black;

    /// <summary>
    /// 获取或设置是否粗体
    /// </summary>
    public bool IsBold { get; set; }

    /// <summary>
    /// 获取或设置是否斜体
    /// </summary>
    public bool IsItalic { get; set; }

    /// <summary>
    /// 获取或设置是否下划线
    /// </summary>
    public bool IsUnderline { get; set; }

    /// <summary>
    /// 获取或设置文本对齐方式
    /// </summary>
    public TextAlignment Alignment { get; set; } = TextAlignment.Left;

    /// <summary>
    /// 获取或设置 X 坐标
    /// </summary>
    public double X { get; set; }

    /// <summary>
    /// 获取或设置 Y 坐标
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// 获取元素类型
    /// </summary>
    public PdfElementType ElementType => PdfElementType.Text;
}

/// <summary>
/// 文本对齐方式
/// </summary>
public enum TextAlignment
{
    /// <summary>
    /// 左对齐
    /// </summary>
    Left,

    /// <summary>
    /// 居中对齐
    /// </summary>
    Center,

    /// <summary>
    /// 右对齐
    /// </summary>
    Right,

    /// <summary>
    /// 两端对齐
    /// </summary>
    Justify
}
