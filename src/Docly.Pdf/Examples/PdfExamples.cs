using Docly.Pdf;
using Docly.Pdf.Models;

namespace Docly.Pdf.Examples;

/// <summary>
/// Docly.Pdf 库使用示例
/// </summary>
public class PdfExamples
{
    /// <summary>
    /// 示例 1: 创建简单的 PDF 文档
    /// </summary>
    public static void Example1_CreateSimpleDocument()
    {
        // 创建新文档
        var document = PdfLibrary.CreateDocument();
        document.Title = "我的第一个 PDF";
        document.Author = "Docly";
        document.Subject = "PDF 创建示例";

        // 添加页面
        var page = document.AddPage();

        // 添加标题文本
        var title = page.AddText("欢迎使用 Docly.Pdf", 50, 50);
        title.FontSize = 32;
        title.Color = PdfColor.Blue;
        title.IsBold = true;

        // 添加正文文本
        var content = page.AddText("这是一个使用 Docly.Pdf 创建的示例文档。", 50, 100);
        content.FontSize = 14;
        content.Color = PdfColor.Black;

        // 注意: 需要实现 IPdfDocumentWriter 才能保存文档
        // PdfLibrary.SaveDocument(document, "example1.pdf", writer);
    }

    /// <summary>
    /// 示例 2: 创建带有多个页面的文档
    /// </summary>
    public static void Example2_CreateMultiPageDocument()
    {
        var document = PdfLibrary.CreateDocument();
        document.Title = "多页文档示例";

        // 添加第一页
        var page1 = document.AddPage();
        page1.AddText("第一页", 50, 50).FontSize = 24;

        // 添加第二页
        var page2 = document.AddPage();
        page2.AddText("第二页", 50, 50).FontSize = 24;

        // 添加第三页
        var page3 = document.AddPage();
        page3.AddText("第三页", 50, 50).FontSize = 24;

        Console.WriteLine($"创建了包含 {document.PageCount} 页的文档");
    }

    /// <summary>
    /// 示例 3: 创建表格
    /// </summary>
    public static void Example3_CreateTable()
    {
        var document = PdfLibrary.CreateDocument();
        var page = document.AddPage();

        // 添加标题
        page.AddText("员工信息表", 50, 50).FontSize = 20;

        // 创建 4x3 表格
        var table = page.AddTable(50, 100, 4, 3);
        table.DefaultCellWidth = 150;
        table.DefaultCellHeight = 40;
        table.BorderColor = PdfColor.Black;
        table.BorderWidth = 1;
        table.HeaderBackgroundColor = PdfColor.FromHex("#4CAF50");

        // 填充表头
        table.SetCell(0, 0, "姓名");
        table.SetCell(0, 1, "职位");
        table.SetCell(0, 2, "部门");

        // 填充数据行
        table.SetCell(1, 0, "张三");
        table.SetCell(1, 1, "工程师");
        table.SetCell(1, 2, "研发部");

        table.SetCell(2, 0, "李四");
        table.SetCell(2, 1, "设计师");
        table.SetCell(2, 2, "设计部");

        table.SetCell(3, 0, "王五");
        table.SetCell(3, 1, "产品经理");
        table.SetCell(3, 2, "产品部");
    }

    /// <summary>
    /// 示例 4: 使用不同颜色
    /// </summary>
    public static void Example4_UseColors()
    {
        var document = PdfLibrary.CreateDocument();
        var page = document.AddPage();

        double y = 50;
        double lineHeight = 30;

        // 预定义颜色
        var text1 = page.AddText("这是黑色文本", 50, y);
        text1.Color = PdfColor.Black;
        y += lineHeight;

        var text2 = page.AddText("这是红色文本", 50, y);
        text2.Color = PdfColor.Red;
        y += lineHeight;

        var text3 = page.AddText("这是蓝色文本", 50, y);
        text3.Color = PdfColor.Blue;
        y += lineHeight;

        var text4 = page.AddText("这是绿色文本", 50, y);
        text4.Color = PdfColor.Green;
        y += lineHeight;

        // RGB 颜色
        var text5 = page.AddText("自定义 RGB 颜色", 50, y);
        text5.Color = PdfColor.FromRgb(255, 165, 0); // 橙色
        y += lineHeight;

        // 十六进制颜色
        var text6 = page.AddText("十六进制颜色", 50, y);
        text6.Color = PdfColor.FromHex("#9C27B0"); // 紫色
    }

    /// <summary>
    /// 示例 5: 文档编辑 - 合并和拆分
    /// </summary>
    public static void Example5_EditDocument()
    {
        // 创建第一个文档
        var doc1 = PdfLibrary.CreateDocument();
        doc1.Title = "文档 1";
        doc1.AddPage().AddText("这是文档 1", 50, 50);

        // 创建第二个文档
        var doc2 = PdfLibrary.CreateDocument();
        doc2.Title = "文档 2";
        doc2.AddPage().AddText("这是文档 2", 50, 50);

        // 合并文档
        var editor = PdfLibrary.CreateEditor(doc1);
        editor.Merge(doc2);

        Console.WriteLine($"合并后的文档有 {doc1.PageCount} 页");

        // 拆分文档
        var splitDocs = editor.Split();
        Console.WriteLine($"拆分为 {splitDocs.Count} 个文档");

        // 提取页面范围
        if (doc1.PageCount > 1)
        {
            var extracted = editor.Extract(0, 0);
            Console.WriteLine($"提取的文档有 {extracted.PageCount} 页");
        }
    }

    /// <summary>
    /// 示例 6: 添加水印
    /// </summary>
    public static void Example6_AddWatermark()
    {
        var document = PdfLibrary.CreateDocument();
        
        // 添加几页内容
        for (int i = 1; i <= 3; i++)
        {
            var page = document.AddPage();
            page.AddText($"第 {i} 页内容", 50, 50).FontSize = 16;
        }

        // 为所有页面添加水印
        var editor = PdfLibrary.CreateEditor(document);
        editor.AddWatermark("机密", fontSize: 60, color: PdfColor.Gray, opacity: 0.2);

        Console.WriteLine("已为所有页面添加水印");
    }

    /// <summary>
    /// 示例 7: PDF 转换
    /// </summary>
    public static void Example7_ConvertPdf()
    {
        var converter = PdfLibrary.CreateConverter();

        // 转换选项
        var options = new ConversionOptions
        {
            Dpi = 300,
            Quality = 90,
            IncludeImages = true,
            StartPage = 1,
            EndPage = 10
        };

        // 注意: 以下转换需要实际的 PDF 文件和底层库支持
        try
        {
            // converter.Convert("input.pdf", "output.png", PdfConverter.OutputFormat.Png, options);
            // converter.Convert("input.pdf", "output.txt", PdfConverter.OutputFormat.Text);
            // converter.Convert("input.pdf", "output.html", PdfConverter.OutputFormat.Html);
            
            Console.WriteLine("转换功能需要底层 PDF 库支持");
        }
        catch (NotImplementedException)
        {
            Console.WriteLine("转换功能尚未实现,需要添加底层 PDF 库");
        }
    }

    /// <summary>
    /// 示例 8: 使用不同页面大小
    /// </summary>
    public static void Example8_DifferentPageSizes()
    {
        var document = PdfLibrary.CreateDocument();
        document.Title = "不同页面大小示例";

        // A4 页面
        var a4Page = document.AddPage(PdfPage.A4.Width, PdfPage.A4.Height);
        a4Page.AddText("A4 页面", 50, 50).FontSize = 20;

        // Letter 页面
        var letterPage = document.AddPage(PdfPage.Letter.Width, PdfPage.Letter.Height);
        letterPage.AddText("Letter 页面", 50, 50).FontSize = 20;

        // Legal 页面
        var legalPage = document.AddPage(PdfPage.Legal.Width, PdfPage.Legal.Height);
        legalPage.AddText("Legal 页面", 50, 50).FontSize = 20;

        // 自定义大小
        var customPage = document.AddPage(800, 600);
        customPage.AddText("自定义大小页面 (800x600)", 50, 50).FontSize = 20;

        Console.WriteLine($"创建了 {document.PageCount} 个不同大小的页面");
    }

    /// <summary>
    /// 运行所有示例
    /// </summary>
    public static void RunAllExamples()
    {
        Console.WriteLine("=== Docly.Pdf 使用示例 ===\n");

        Console.WriteLine("示例 1: 创建简单的 PDF 文档");
        Example1_CreateSimpleDocument();
        Console.WriteLine("完成\n");

        Console.WriteLine("示例 2: 创建多页文档");
        Example2_CreateMultiPageDocument();
        Console.WriteLine("完成\n");

        Console.WriteLine("示例 3: 创建表格");
        Example3_CreateTable();
        Console.WriteLine("完成\n");

        Console.WriteLine("示例 4: 使用不同颜色");
        Example4_UseColors();
        Console.WriteLine("完成\n");

        Console.WriteLine("示例 5: 文档编辑");
        Example5_EditDocument();
        Console.WriteLine("完成\n");

        Console.WriteLine("示例 6: 添加水印");
        Example6_AddWatermark();
        Console.WriteLine("完成\n");

        Console.WriteLine("示例 7: PDF 转换");
        Example7_ConvertPdf();
        Console.WriteLine("完成\n");

        Console.WriteLine("示例 8: 不同页面大小");
        Example8_DifferentPageSizes();
        Console.WriteLine("完成\n");

        Console.WriteLine("=== 所有示例执行完成 ===");
    }
}
