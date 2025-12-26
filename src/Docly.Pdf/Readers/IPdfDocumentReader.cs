using Docly.Pdf.Models;

namespace Docly.Pdf.Readers;

/// <summary>
/// PDF 文档读取器接口
/// </summary>
public interface IPdfDocumentReader
{
    /// <summary>
    /// 从文件加载 PDF 文档
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns>PDF 文档</returns>
    PdfDocument Load(string filePath);

    /// <summary>
    /// 从流加载 PDF 文档
    /// </summary>
    /// <param name="stream">输入流</param>
    /// <returns>PDF 文档</returns>
    PdfDocument Load(Stream stream);

    /// <summary>
    /// 从字节数组加载 PDF 文档
    /// </summary>
    /// <param name="data">PDF 数据</param>
    /// <returns>PDF 文档</returns>
    PdfDocument Load(byte[] data);
}
