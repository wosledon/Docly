using Docly.Pdf.Models;

namespace Docly.Pdf.Writers;

/// <summary>
/// PDF 文档写入器接口
/// </summary>
public interface IPdfDocumentWriter
{
    /// <summary>
    /// 将 PDF 文档保存到文件
    /// </summary>
    /// <param name="document">PDF 文档</param>
    /// <param name="filePath">文件路径</param>
    void Save(PdfDocument document, string filePath);

    /// <summary>
    /// 将 PDF 文档保存到流
    /// </summary>
    /// <param name="document">PDF 文档</param>
    /// <param name="stream">输出流</param>
    void Save(PdfDocument document, Stream stream);
}
