using System.IO;
using DoclyDocument = Docly.Pdf.Models.PdfDocument;
using PdfSharpDoc = PdfSharpCore.Pdf.PdfDocument;
using PdfSharpCore.Pdf.IO;

namespace Docly.Pdf.Readers.PdfSharp;

/// <summary>
/// 基于 PdfSharpCore 的 PDF 文档读取器
/// </summary>
public class PdfSharpDocumentReader : IPdfDocumentReader
{
    /// <inheritdoc />
    public DoclyDocument Load(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentNullException(nameof(filePath));

        using var stream = File.OpenRead(filePath);
        return Load(stream);
    }

    /// <inheritdoc />
    public DoclyDocument Load(Stream stream)
    {
        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        stream.Seek(0, SeekOrigin.Begin);
        var pdf = PdfReader.Open(stream, PdfDocumentOpenMode.ReadOnly);
        return BuildDocument(pdf);
    }

    /// <inheritdoc />
    public DoclyDocument Load(byte[] data)
    {
        if (data == null || data.Length == 0)
            throw new ArgumentNullException(nameof(data));

        using var stream = new MemoryStream(data);
        return Load(stream);
    }

    private static DoclyDocument BuildDocument(PdfSharpDoc pdf)
    {
        var document = new DoclyDocument
        {
            Title = pdf.Info.Title,
            Author = pdf.Info.Author,
            Subject = pdf.Info.Subject,
            Keywords = pdf.Info.Keywords
        };

        foreach (var page in pdf.Pages)
        {
            var pdfPage = document.AddPage(page.Width, page.Height);
            // 目前只同步页面尺寸和基本属性
        }

        return document;
    }
}
