using Docly.Pdf.Models;

namespace Docly.Pdf.Editors;

/// <summary>
/// PDF 文档编辑器
/// </summary>
public class PdfDocumentEditor
{
    private readonly PdfDocument _document;

    /// <summary>
    /// 创建 PDF 文档编辑器
    /// </summary>
    /// <param name="document">要编辑的文档</param>
    public PdfDocumentEditor(PdfDocument document)
    {
        _document = document ?? throw new ArgumentNullException(nameof(document));
    }

    /// <summary>
    /// 合并两个 PDF 文档
    /// </summary>
    /// <param name="otherDocument">要合并的文档</param>
    public void Merge(PdfDocument otherDocument)
    {
        if (otherDocument == null)
            throw new ArgumentNullException(nameof(otherDocument));

        foreach (var page in otherDocument.Pages)
        {
            _document.Pages.Add(page);
        }
    }

    /// <summary>
    /// 插入页面
    /// </summary>
    /// <param name="index">插入位置</param>
    /// <param name="page">要插入的页面</param>
    public void InsertPage(int index, PdfPage page)
    {
        if (index < 0 || index > _document.Pages.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        _document.Pages.Insert(index, page);
    }

    /// <summary>
    /// 移动页面
    /// </summary>
    /// <param name="fromIndex">源索引</param>
    /// <param name="toIndex">目标索引</param>
    public void MovePage(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= _document.Pages.Count)
            throw new ArgumentOutOfRangeException(nameof(fromIndex));

        if (toIndex < 0 || toIndex >= _document.Pages.Count)
            throw new ArgumentOutOfRangeException(nameof(toIndex));

        var page = _document.Pages[fromIndex];
        _document.Pages.RemoveAt(fromIndex);
        _document.Pages.Insert(toIndex, page);
    }

    /// <summary>
    /// 提取指定范围的页面到新文档
    /// </summary>
    /// <param name="startIndex">起始索引</param>
    /// <param name="endIndex">结束索引</param>
    /// <returns>包含提取页面的新文档</returns>
    public PdfDocument Extract(int startIndex, int endIndex)
    {
        if (startIndex < 0 || startIndex >= _document.Pages.Count)
            throw new ArgumentOutOfRangeException(nameof(startIndex));

        if (endIndex < startIndex || endIndex >= _document.Pages.Count)
            throw new ArgumentOutOfRangeException(nameof(endIndex));

        var newDocument = new PdfDocument
        {
            Title = _document.Title,
            Author = _document.Author,
            Subject = _document.Subject,
            Keywords = _document.Keywords
        };

        for (int i = startIndex; i <= endIndex; i++)
        {
            newDocument.Pages.Add(_document.Pages[i]);
        }

        return newDocument;
    }

    /// <summary>
    /// 拆分文档为多个单页文档
    /// </summary>
    /// <returns>单页文档集合</returns>
    public List<PdfDocument> Split()
    {
        var documents = new List<PdfDocument>();

        foreach (var page in _document.Pages)
        {
            var newDocument = new PdfDocument
            {
                Title = _document.Title,
                Author = _document.Author,
                Subject = _document.Subject,
                Keywords = _document.Keywords
            };

            newDocument.Pages.Add(page);
            documents.Add(newDocument);
        }

        return documents;
    }

    /// <summary>
    /// 旋转页面
    /// </summary>
    /// <param name="pageIndex">页面索引</param>
    /// <param name="angle">旋转角度（90、180、270）</param>
    public void RotatePage(int pageIndex, int angle)
    {
        if (pageIndex < 0 || pageIndex >= _document.Pages.Count)
            throw new ArgumentOutOfRangeException(nameof(pageIndex));

        if (angle != 90 && angle != 180 && angle != 270 && angle != 0)
            throw new ArgumentException("旋转角度必须是 0、90、180 或 270 度", nameof(angle));

        // 实际的旋转逻辑需要底层 PDF 库支持
        // 这里只是预留接口
    }

    /// <summary>
    /// 添加水印
    /// </summary>
    /// <param name="watermarkText">水印文本</param>
    /// <param name="fontSize">字体大小</param>
    /// <param name="color">水印颜色</param>
    /// <param name="opacity">透明度（0-1）</param>
    public void AddWatermark(string watermarkText, double fontSize = 48, PdfColor? color = null, double opacity = 0.3)
    {
        color ??= PdfColor.Gray;

        foreach (var page in _document.Pages)
        {
            var watermark = new PdfTextElement
            {
                Text = watermarkText,
                FontSize = fontSize,
                Color = color,
                X = page.Width / 2,
                Y = page.Height / 2
            };

            page.Elements.Add(watermark);
        }
    }
}
