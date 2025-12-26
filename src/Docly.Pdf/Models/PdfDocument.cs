namespace Docly.Pdf.Models;

/// <summary>
/// 表示一个 PDF 文档
/// </summary>
public class PdfDocument : IDisposable
{
    /// <summary>
    /// 获取或设置文档标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置文档作者
    /// </summary>
    public string Author { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置文档主题
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置文档关键词
    /// </summary>
    public string Keywords { get; set; } = string.Empty;

    /// <summary>
    /// 获取文档创建时间
    /// </summary>
    public DateTime CreationDate { get; set; } = DateTime.Now;

    /// <summary>
    /// 获取或设置文档修改时间
    /// </summary>
    public DateTime ModificationDate { get; set; } = DateTime.Now;

    /// <summary>
    /// 获取文档页面集合
    /// </summary>
    public List<PdfPage> Pages { get; } = new();

    /// <summary>
    /// 获取文档页数
    /// </summary>
    public int PageCount => Pages.Count;

    /// <summary>
    /// 添加新页面
    /// </summary>
    /// <returns>新创建的页面</returns>
    public PdfPage AddPage()
    {
        var page = new PdfPage();
        Pages.Add(page);
        return page;
    }

    /// <summary>
    /// 添加指定大小的新页面
    /// </summary>
    /// <param name="width">页面宽度（点）</param>
    /// <param name="height">页面高度（点）</param>
    /// <returns>新创建的页面</returns>
    public PdfPage AddPage(double width, double height)
    {
        var page = new PdfPage(width, height);
        Pages.Add(page);
        return page;
    }

    /// <summary>
    /// 移除指定页面
    /// </summary>
    /// <param name="page">要移除的页面</param>
    public void RemovePage(PdfPage page)
    {
        Pages.Remove(page);
    }

    /// <summary>
    /// 移除指定索引的页面
    /// </summary>
    /// <param name="index">页面索引</param>
    public void RemovePageAt(int index)
    {
        if (index >= 0 && index < Pages.Count)
        {
            Pages.RemoveAt(index);
        }
    }

    /// <summary>
    /// 保存文档到文件
    /// </summary>
    /// <param name="filePath">文件路径</param>
    public void Save(string filePath)
    {
        // 由具体的 PdfDocumentWriter 实现
        throw new NotImplementedException("需要使用 PdfDocumentWriter 保存文档");
    }

    /// <summary>
    /// 保存文档到流
    /// </summary>
    /// <param name="stream">输出流</param>
    public void Save(Stream stream)
    {
        // 由具体的 PdfDocumentWriter 实现
        throw new NotImplementedException("需要使用 PdfDocumentWriter 保存文档");
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        Pages.Clear();
        GC.SuppressFinalize(this);
    }
}
