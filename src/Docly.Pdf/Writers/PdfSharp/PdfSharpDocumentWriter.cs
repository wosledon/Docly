using System.IO;
using DoclyDocument = Docly.Pdf.Models.PdfDocument;
using DoclyImageElement = Docly.Pdf.Models.PdfImageElement;
using DoclyPage = Docly.Pdf.Models.PdfPage;
using DoclyTextAlignment = Docly.Pdf.Models.TextAlignment;
using DoclyTableElement = Docly.Pdf.Models.PdfTableElement;
using DoclyTextElement = Docly.Pdf.Models.PdfTextElement;
using DoclyColor = Docly.Pdf.Models.PdfColor;
using PdfSharpDoc = PdfSharpCore.Pdf.PdfDocument;
using PdfSharpPage = PdfSharpCore.Pdf.PdfPage;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

namespace Docly.Pdf.Writers.PdfSharp;

/// <summary>
/// 使用 PdfSharpCore 实现的 PDF 文档写入器
/// </summary>
public class PdfSharpDocumentWriter : IPdfDocumentWriter
{
    /// <inheritdoc />
    public void Save(DoclyDocument document, string filePath)
    {
        if (document == null)
            throw new ArgumentNullException(nameof(document));

        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentNullException(nameof(filePath));

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        using var pdf = BuildDocument(document);
        pdf.Save(filePath);
    }

    /// <inheritdoc />
    public void Save(DoclyDocument document, Stream stream)
    {
        if (document == null)
            throw new ArgumentNullException(nameof(document));

        if (stream == null)
            throw new ArgumentNullException(nameof(stream));

        using var pdf = BuildDocument(document);
        pdf.Save(stream, false);
    }

    private PdfSharpDoc BuildDocument(DoclyDocument document)
    {
        var pdf = new PdfSharpDoc
        {
            Info =
            {
                Title = document.Title,
                Author = document.Author,
                Subject = document.Subject,
                Keywords = document.Keywords
            }
        };

        foreach (var page in document.Pages)
        {
            var pdfPage = pdf.AddPage();
            pdfPage.Width = page.Width;
            pdfPage.Height = page.Height;
            RenderPage(pdfPage, page);
        }

        return pdf;
    }

    private void RenderPage(PdfSharpPage targetPage, DoclyPage page)
    {
        using var gfx = XGraphics.FromPdfPage(targetPage);

        foreach (var element in page.Elements)
        {
            switch (element)
            {
                case DoclyTextElement text:
                    RenderText(gfx, text, page.Height);
                    break;
                case DoclyImageElement image:
                    RenderImage(gfx, image, page.Height);
                    break;
                case DoclyTableElement table:
                    RenderTable(gfx, table, page.Height);
                    break;
            }
        }
    }

    private void RenderText(XGraphics gfx, DoclyTextElement text, double pageHeight)
    {
        var fontStyle = XFontStyle.Regular;
        if (text.IsBold && text.IsItalic)
        {
            fontStyle = XFontStyle.BoldItalic;
        }
        else if (text.IsBold)
        {
            fontStyle = XFontStyle.Bold;
        }
        else if (text.IsItalic)
        {
            fontStyle = XFontStyle.Italic;
        }

        var font = new XFont(text.FontName, Math.Max(1, text.FontSize), fontStyle);
        var brush = new XSolidBrush(ToXColor(text.Color));
        var format = new XStringFormat
        {
            Alignment = text.Alignment switch
            {
                DoclyTextAlignment.Center => XStringAlignment.Center,
                DoclyTextAlignment.Right => XStringAlignment.Far,
                _ => XStringAlignment.Near
            },
            LineAlignment = XLineAlignment.Near
        };

        var y = pageHeight - text.Y;
        gfx.DrawString(text.Text, font, brush, new XPoint(text.X, y), format);
    }

    private void RenderImage(XGraphics gfx, DoclyImageElement image, double pageHeight)
    {
        if (image == null)
            return;

        using var xImage = LoadImage(image);
        if (xImage == null)
            return;

        var y = pageHeight - image.Y - image.Height;
        gfx.DrawImage(xImage, image.X, y, image.Width, image.Height);
    }

    private void RenderTable(XGraphics gfx, DoclyTableElement table, double pageHeight)
    {
        var borderPen = new XPen(ToXColor(table.BorderColor), table.BorderWidth);
        var cellHeight = table.DefaultCellHeight;
        var cellWidth = table.DefaultCellWidth;

        for (var row = 0; row < table.Rows; row++)
        {
            for (var column = 0; column < table.Columns; column++)
            {
                var x = table.X + column * cellWidth;
                var y = pageHeight - table.Y - (row + 1) * cellHeight;
                var bounds = new XRect(x, y, cellWidth, cellHeight);

                if (row == 0 && table.HeaderBackgroundColor is not null)
                {
                    gfx.DrawRectangle(ToXSolidBrush(table.HeaderBackgroundColor), bounds);
                }
                else if (table.BackgroundColor is not null)
                {
                    gfx.DrawRectangle(ToXSolidBrush(table.BackgroundColor), bounds);
                }

                gfx.DrawRectangle(borderPen, bounds);

                var text = table.GetCell(row, column);
                if (!string.IsNullOrEmpty(text))
                {
                    var textBrush = new XSolidBrush(XColors.Black);
                    var textFormat = new XStringFormat
                    {
                        Alignment = XStringAlignment.Near,
                        LineAlignment = XLineAlignment.Near
                    };

                    gfx.DrawString(text, new XFont("Arial", 10), textBrush, bounds, textFormat);
                }
            }
        }
    }

    private static XColor ToXColor(DoclyColor color)
    {
        return XColor.FromArgb(color.A, color.R, color.G, color.B);
    }

    private static XSolidBrush ToXSolidBrush(DoclyColor color)
    {
        return new XSolidBrush(ToXColor(color));
    }

    private static XImage? LoadImage(DoclyImageElement element)
    {
        if (element.ImageData != null && element.ImageData.Length > 0)
        {
            return XImage.FromStream(() => new MemoryStream(element.ImageData));
        }

        if (!string.IsNullOrEmpty(element.ImagePath) && File.Exists(element.ImagePath))
        {
            return XImage.FromFile(element.ImagePath);
        }

        return null;
    }
}
