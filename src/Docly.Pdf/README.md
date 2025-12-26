# Docly.Pdf

Docly.Pdf 是一个跨平台的 .NET PDF 文档处理库,提供了强大的 API 用于创建、编辑和转换 PDF 文件。它支持 Windows、macOS 和 Linux 平台。

## 功能特性

- ✅ **PDF 创建**:从零开始创建 PDF 文档
- ✅ **PDF 编辑**:修改现有 PDF 文档内容
- ✅ **PDF 转换**:将 PDF 转换为图像、文本、HTML、Markdown 等格式
- ✅ **文本处理**:添加和格式化文本内容
- ✅ **图像嵌入**:在 PDF 中插入图像
- ✅ **表格创建**:创建和管理表格
- ✅ **文档合并**:合并多个 PDF 文档
- ✅ **文档拆分**:将 PDF 拆分为多个文件
- ✅ **水印添加**:为 PDF 添加文本水印
- ✅ **跨平台**:支持 Windows、macOS 和 Linux

## 安装

使用 NuGet 包管理器安装:

```bash
dotnet add package Docly.Pdf
```

或在包管理器控制台中:

```powershell
Install-Package Docly.Pdf
```

## 快速开始

### 创建简单的 PDF 文档

```csharp
using Docly.Pdf;
using Docly.Pdf.Models;

// 创建新文档
var document = PdfLibrary.CreateDocument();
document.Title = "我的第一个 PDF";
document.Author = "Docly";

// 添加页面
var page = document.AddPage();

// 添加文本
var text = page.AddText("Hello, PDF!", 50, 50);
text.FontSize = 24;
text.Color = PdfColor.Blue;
text.IsBold = true;

// 保存文档(需要实现 IPdfDocumentWriter)
// PdfLibrary.SaveDocument(document, "output.pdf", writer);
```

### 添加图像

```csharp
var document = PdfLibrary.CreateDocument();
var page = document.AddPage();

// 添加图像
var image = page.AddImage("logo.png", 100, 100, 200, 150);
image.Opacity = 0.8;
```

### 创建表格

```csharp
var document = PdfLibrary.CreateDocument();
var page = document.AddPage();

// 创建 3x3 表格
var table = page.AddTable(50, 50, 3, 3);
table.DefaultCellWidth = 150;
table.DefaultCellHeight = 40;
table.BorderColor = PdfColor.Black;
table.HeaderBackgroundColor = PdfColor.FromHex("#E0E0E0");

// 填充表格数据
table.SetCell(0, 0, "姓名");
table.SetCell(0, 1, "年龄");
table.SetCell(0, 2, "城市");

table.SetCell(1, 0, "张三");
table.SetCell(1, 1, "25");
table.SetCell(1, 2, "北京");

table.SetCell(2, 0, "李四");
table.SetCell(2, 1, "30");
table.SetCell(2, 2, "上海");
```

### 编辑 PDF 文档

```csharp
// 加载现有文档(需要实现 IPdfDocumentReader)
// var document = PdfLibrary.LoadDocument("input.pdf", reader);

var document = PdfLibrary.CreateDocument();
var editor = PdfLibrary.CreateEditor(document);

// 添加水印
editor.AddWatermark("机密文档", fontSize: 48, opacity: 0.3);

// 合并其他文档
// var otherDoc = PdfLibrary.LoadDocument("other.pdf", reader);
// editor.Merge(otherDoc);

// 拆分文档
var splitDocs = editor.Split();

// 提取页面范围
var extracted = editor.Extract(0, 2); // 提取前 3 页
```

### PDF 格式转换

```csharp
var converter = PdfLibrary.CreateConverter();

// 转换为 PNG 图像
var options = new ConversionOptions
{
    Dpi = 300,
    StartPage = 1,
    EndPage = 5
};
converter.Convert("input.pdf", "output.png", PdfConverter.OutputFormat.Png, options);

// 转换为文本
converter.Convert("input.pdf", "output.txt", PdfConverter.OutputFormat.Text);

// 转换为 HTML
converter.Convert("input.pdf", "output.html", PdfConverter.OutputFormat.Html);

// 批量转换
var files = new[] { "file1.pdf", "file2.pdf", "file3.pdf" };
converter.BatchConvert(files, "output_directory", PdfConverter.OutputFormat.Jpeg);
```

### 使用颜色

```csharp
// 预定义颜色
var textElement = page.AddText("红色文本", 50, 50);
textElement.Color = PdfColor.Red;

// RGB 颜色
var customColor = PdfColor.FromRgb(100, 150, 200);

// 十六进制颜色
var hexColor = PdfColor.FromHex("#FF5733");

// 带透明度的颜色
var transparentColor = PdfColor.FromRgba(255, 0, 0, 128);
```

### 页面尺寸

```csharp
var document = PdfLibrary.CreateDocument();

// 使用标准页面大小
var a4Page = document.AddPage(PdfPage.A4.Width, PdfPage.A4.Height);
var letterPage = document.AddPage(PdfPage.Letter.Width, PdfPage.Letter.Height);
var legalPage = document.AddPage(PdfPage.Legal.Width, PdfPage.Legal.Height);

// 自定义页面大小(单位:点,1 英寸 = 72 点)
var customPage = document.AddPage(800, 600);
```

## 架构设计

### 核心类

- **PdfDocument**: 表示 PDF 文档的主类
- **PdfPage**: 表示文档中的单个页面
- **IPdfElement**: PDF 元素的基础接口
- **PdfTextElement**: 文本元素
- **PdfImageElement**: 图像元素
- **PdfTableElement**: 表格元素
- **PdfColor**: 颜色表示

### 扩展点

- **IPdfDocumentReader**: 实现此接口以支持从不同源加载 PDF
- **IPdfDocumentWriter**: 实现此接口以支持保存 PDF 到不同格式

### 示例实现

您需要选择一个底层 PDF 处理库(如 PdfSharpCore、iText7 或 QuestPDF)并实现读写接口:

```csharp
// 实现文档写入器
public class MyPdfWriter : IPdfDocumentWriter
{
    public void Save(PdfDocument document, string filePath)
    {
        // 使用底层库实现保存逻辑
    }

    public void Save(PdfDocument document, Stream stream)
    {
        // 使用底层库实现保存逻辑
    }
}

// 使用
var writer = new MyPdfWriter();
PdfLibrary.SaveDocument(document, "output.pdf", writer);
```

## 依赖项

项目中已注释了常用的 PDF 处理库选项:

- **PdfSharpCore**: 开源、轻量级
- **iText7**: 功能强大、商业友好
- **QuestPDF**: 现代化、高性能

根据您的需求在项目文件中取消注释相应的包引用。

目前 Docly.Pdf 已内置对 **PdfSharpCore 1.3.65** 的支持，旨在提供跨平台的 PDF 读写。
项目中除了核心库引用之外，还集成了 `PdfSharpCore.Fonts.OpenType` 以便渲染常用字体。
开发者可以直接使用 `Docly.Pdf.Readers.PdfSharp.PdfSharpDocumentReader` 和
`Docly.Pdf.Writers.PdfSharp.PdfSharpDocumentWriter` 来完成文件 IO，除非需要特殊的底层实现。

## 测试

测试项目 `Docly.Pdf.Tests` 使用 xUnit，覆盖了 PdfSharpCore 读写器的基本工作流程。
运行 `dotnet test tests/Docly.Pdf.Tests` 即可验证保存/加载的流程是否一致，测试会向临时目录写入 PDF 并读取。

## 跨平台支持

Docly.Pdf 完全支持跨平台:

- ✅ Windows (x64, x86, ARM64)
- ✅ macOS (x64, ARM64)
- ✅ Linux (x64, ARM64)

## 贡献

欢迎贡献代码!请查看我们的贡献指南。

## 许可证

MIT License

## 相关项目

- [Docly](../Docly) - 核心文档处理库

## 更新日志

### v1.0.0 (2025-12-26)
- 初始版本发布
- 支持 PDF 创建、编辑和转换
- 完整的文档和示例代码
