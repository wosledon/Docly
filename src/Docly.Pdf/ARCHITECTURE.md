# Docly.Pdf 项目结构

本文档说明 Docly.Pdf 库的完整结构和设计。

## 目录结构

```
Docly.Pdf/
├── Models/                         # 核心数据模型
│   ├── IPdfElement.cs             # PDF 元素接口
│   ├── PdfColor.cs                # 颜色表示类
│   ├── PdfDocument.cs             # PDF 文档类
│   ├── PdfImageElement.cs         # 图像元素类
│   ├── PdfPage.cs                 # PDF 页面类
│   ├── PdfTableElement.cs         # 表格元素类
│   └── PdfTextElement.cs          # 文本元素类
├── Editors/                        # 文档编辑功能
│   └── PdfDocumentEditor.cs       # 文档编辑器(合并、拆分、水印等)
├── Readers/                        # 文档读取接口
│   └── IPdfDocumentReader.cs      # 文档读取器接口
├── Writers/                        # 文档写入接口
│   └── IPdfDocumentWriter.cs      # 文档写入器接口
├── Examples/                       # 使用示例
│   └── PdfExamples.cs             # 完整的使用示例集合
├── PdfConverter.cs                 # PDF 格式转换器
├── PdfLibrary.cs                   # 库的主入口类
├── Docly.Pdf.csproj               # 项目配置文件
└── README.md                       # 项目文档
```

## 核心组件说明

### 1. Models - 数据模型

#### PdfDocument
- PDF 文档的主类
- 管理文档元数据(标题、作者、主题等)
- 管理页面集合
- 支持添加/删除页面

#### PdfPage
- 表示单个 PDF 页面
- 管理页面尺寸
- 管理页面元素(文本、图像、表格)
- 提供标准页面大小(A4、Letter、Legal)

#### IPdfElement 及其实现
- **IPdfElement**: 所有 PDF 元素的基础接口
- **PdfTextElement**: 文本元素,支持字体、颜色、样式设置
- **PdfImageElement**: 图像元素,支持路径和数据加载
- **PdfTableElement**: 表格元素,支持行列操作

#### PdfColor
- 颜色表示类
- 支持 RGB/RGBA 颜色
- 支持十六进制颜色
- 提供常用颜色预定义

### 2. Editors - 编辑功能

#### PdfDocumentEditor
- 文档合并(Merge)
- 文档拆分(Split)
- 页面提取(Extract)
- 页面插入/移动
- 添加水印
- 页面旋转

### 3. Readers & Writers - IO 接口

#### IPdfDocumentReader
- 定义文档加载接口
- 支持从文件、流、字节数组加载
- 需要具体实现(基于底层 PDF 库)

#### IPdfDocumentWriter
- 定义文档保存接口
- 支持保存到文件和流
- 需要具体实现(基于底层 PDF 库)

### 4. PdfConverter - 格式转换

支持的输出格式:
- 图像格式: PNG, JPEG, BMP, TIFF, GIF
- 文档格式: Text, HTML, Markdown

转换选项:
- DPI 设置
- 图像质量
- 页面范围
- 批量转换

### 5. PdfLibrary - 主入口

统一的 API 入口,提供:
- `CreateDocument()` - 创建文档
- `LoadDocument()` - 加载文档
- `SaveDocument()` - 保存文档
- `CreateEditor()` - 创建编辑器
- `CreateConverter()` - 创建转换器

## 设计特点

### 1. 分离关注点
- 模型层独立于 IO 操作
- 编辑功能独立封装
- 转换功能独立模块

### 2. 扩展性
- 通过接口支持多种底层实现
- 可插拔的读写器
- 易于添加新的元素类型

### 3. 易用性
- 流畅的 API 设计
- 链式调用支持
- 丰富的示例代码

### 4. 跨平台
- 纯 .NET 实现
- 支持 Windows、macOS、Linux
- 使用 .NET 10.0 目标框架

## 如何扩展

### 添加新的元素类型

1. 实现 `IPdfElement` 接口
2. 在 `PdfPage` 中添加便捷方法
3. 在写入器中实现渲染逻辑

```csharp
public class PdfShapeElement : IPdfElement
{
    public double X { get; set; }
    public double Y { get; set; }
    public PdfElementType ElementType => PdfElementType.Shape;
    // 添加形状特定属性
}
```

### 实现底层 PDF 处理

选择一个 PDF 库(如 PdfSharpCore):

```csharp
public class PdfSharpWriter : IPdfDocumentWriter
{
    public void Save(PdfDocument document, string filePath)
    {
        // 使用 PdfSharp 实现保存逻辑
        var pdfDoc = new PdfSharp.Pdf.PdfDocument();
        // 转换和保存...
    }
}
```

### 添加新的转换格式

在 `PdfConverter` 中:

1. 添加新的 `OutputFormat` 枚举值
2. 实现对应的转换方法
3. 在 `Convert` 方法中添加分支

## 下一步计划

- [ ] 实现基于 PdfSharpCore 的默认读写器
- [ ] 添加更多元素类型(线条、矩形、圆形等)
- [ ] 实现 PDF 注释功能
- [ ] 添加 PDF 表单支持
- [ ] 实现 PDF 加密和安全功能
- [ ] 添加 PDF 书签和目录
- [ ] 性能优化和大文件处理
- [ ] 完整的单元测试覆盖

## 许可证

MIT License - 详见 LICENSE 文件
