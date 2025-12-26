namespace Docly.Pdf.Models;

/// <summary>
/// 表示 PDF 文档中的一个页面
/// </summary>
public class PdfPage
{
    /// <summary>
    /// 标准页面大小：A4
    /// </summary>
    public static readonly PdfPageSize A4 = new(595.28, 841.89);

    /// <summary>
    /// 标准页面大小：Letter
    /// </summary>
    public static readonly PdfPageSize Letter = new(612, 792);

    /// <summary>
    /// 标准页面大小：Legal
    /// </summary>
    public static readonly PdfPageSize Legal = new(612, 1008);

    /// <summary>
    /// 获取或设置页面宽度（点）
    /// </summary>
    public double Width { get; set; }

    /// <summary>
    /// 获取或设置页面高度（点）
    /// </summary>
    public double Height { get; set; }

    /// <summary>
    /// 获取页面元素集合
    /// </summary>
    public List<IPdfElement> Elements { get; } = new();

    /// <summary>
    /// 创建默认大小（A4）的页面
    /// </summary>
    public PdfPage() : this(A4.Width, A4.Height)
    {
    }

    /// <summary>
    /// 创建指定大小的页面
    /// </summary>
    /// <param name="width">页面宽度（点）</param>
    /// <param name="height">页面高度（点）</param>
    public PdfPage(double width, double height)
    {
        Width = width;
        Height = height;
    }

    /// <summary>
    /// 添加文本元素
    /// </summary>
    /// <param name="text">文本内容</param>
    /// <param name="x">X 坐标</param>
    /// <param name="y">Y 坐标</param>
    /// <returns>文本元素</returns>
    public PdfTextElement AddText(string text, double x, double y)
    {
        var element = new PdfTextElement
        {
            Text = text,
            X = x,
            Y = y
        };
        Elements.Add(element);
        return element;
    }

    /// <summary>
    /// 添加图像元素
    /// </summary>
    /// <param name="imagePath">图像文件路径</param>
    /// <param name="x">X 坐标</param>
    /// <param name="y">Y 坐标</param>
    /// <param name="width">图像宽度</param>
    /// <param name="height">图像高度</param>
    /// <returns>图像元素</returns>
    public PdfImageElement AddImage(string imagePath, double x, double y, double width, double height)
    {
        var element = new PdfImageElement
        {
            ImagePath = imagePath,
            X = x,
            Y = y,
            Width = width,
            Height = height
        };
        Elements.Add(element);
        return element;
    }

    /// <summary>
    /// 添加表格元素
    /// </summary>
    /// <param name="x">X 坐标</param>
    /// <param name="y">Y 坐标</param>
    /// <param name="rows">行数</param>
    /// <param name="columns">列数</param>
    /// <returns>表格元素</returns>
    public PdfTableElement AddTable(double x, double y, int rows, int columns)
    {
        var element = new PdfTableElement(rows, columns)
        {
            X = x,
            Y = y
        };
        Elements.Add(element);
        return element;
    }

    /// <summary>
    /// 移除元素
    /// </summary>
    /// <param name="element">要移除的元素</param>
    public void RemoveElement(IPdfElement element)
    {
        Elements.Remove(element);
    }

    /// <summary>
    /// 清除所有元素
    /// </summary>
    public void ClearElements()
    {
        Elements.Clear();
    }
}

/// <summary>
/// 表示 PDF 页面大小
/// </summary>
public record PdfPageSize(double Width, double Height);
