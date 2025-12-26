namespace Docly.Pdf;

/// <summary>
/// PDF 库的主入口类
/// </summary>
public static class PdfLibrary
{
    /// <summary>
    /// 创建新的 PDF 文档
    /// </summary>
    /// <returns>新的 PDF 文档实例</returns>
    public static Models.PdfDocument CreateDocument()
    {
        return new Models.PdfDocument();
    }

    /// <summary>
    /// 加载 PDF 文档
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <param name="reader">PDF 读取器（可选）</param>
    /// <returns>PDF 文档实例</returns>
    public static Models.PdfDocument LoadDocument(string filePath, Readers.IPdfDocumentReader? reader = null)
    {
        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentNullException(nameof(filePath));

        if (!File.Exists(filePath))
            throw new FileNotFoundException("文件不存在", filePath);

        // 如果未提供读取器，抛出异常提示用户需要实现
        if (reader == null)
            throw new InvalidOperationException("需要提供 IPdfDocumentReader 实现来加载 PDF 文件");

        return reader.Load(filePath);
    }

    /// <summary>
    /// 保存 PDF 文档
    /// </summary>
    /// <param name="document">PDF 文档</param>
    /// <param name="filePath">文件路径</param>
    /// <param name="writer">PDF 写入器（可选）</param>
    public static void SaveDocument(Models.PdfDocument document, string filePath, Writers.IPdfDocumentWriter? writer = null)
    {
        if (document == null)
            throw new ArgumentNullException(nameof(document));

        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentNullException(nameof(filePath));

        // 如果未提供写入器，抛出异常提示用户需要实现
        if (writer == null)
            throw new InvalidOperationException("需要提供 IPdfDocumentWriter 实现来保存 PDF 文件");

        writer.Save(document, filePath);
    }

    /// <summary>
    /// 创建 PDF 编辑器
    /// </summary>
    /// <param name="document">要编辑的文档</param>
    /// <returns>PDF 编辑器实例</returns>
    public static Editors.PdfDocumentEditor CreateEditor(Models.PdfDocument document)
    {
        return new Editors.PdfDocumentEditor(document);
    }

    /// <summary>
    /// 创建 PDF 转换器
    /// </summary>
    /// <returns>PDF 转换器实例</returns>
    public static PdfTransformer CreateConverter()
    {
        return new PdfTransformer();
    }
}
