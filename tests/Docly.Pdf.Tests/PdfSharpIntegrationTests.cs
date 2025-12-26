using System;
using System.IO;
using Docly.Pdf;
using Docly.Pdf.Models;
using Docly.Pdf.Readers.PdfSharp;
using Docly.Pdf.Writers.PdfSharp;
using Xunit;

namespace Docly.Pdf.Tests;

public class PdfSharpIntegrationTests
{
    [Fact]
    public void Writer_ShouldPersistMetadataAndPageCount()
    {
        var document = PdfLibrary.CreateDocument();
        document.Title = "测试文档";
        document.Author = "Docly";
        document.AddPage();
        document.AddPage();

        var tempFile = Path.Combine(Path.GetTempPath(), $"docly_{Guid.NewGuid()}.pdf");
        var writer = new PdfSharpDocumentWriter();

        try
        {
            writer.Save(document, tempFile);
            var reader = new PdfSharpDocumentReader();
            var loaded = reader.Load(tempFile);

            Assert.Equal(document.Title, loaded.Title);
            Assert.Equal(document.Author, loaded.Author);
            Assert.Equal(document.PageCount, loaded.PageCount);
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }

    [Fact]
    public void Writer_SaveToStream_CanBeReadFromStream()
    {
        var document = PdfLibrary.CreateDocument();
        document.AddPage();

        using var stream = new MemoryStream();
        var writer = new PdfSharpDocumentWriter();
        writer.Save(document, stream);

        stream.Seek(0, SeekOrigin.Begin);
        var reader = new PdfSharpDocumentReader();
        var loaded = reader.Load(stream);

        Assert.Equal(document.PageCount, loaded.PageCount);
        Assert.Equal(document.Title, loaded.Title);
    }
}
