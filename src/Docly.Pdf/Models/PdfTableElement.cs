namespace Docly.Pdf.Models;

/// <summary>
/// 表示 PDF 表格元素
/// </summary>
public class PdfTableElement : IPdfElement
{
    private readonly string[,] _cells;

    /// <summary>
    /// 获取行数
    /// </summary>
    public int Rows { get; }

    /// <summary>
    /// 获取列数
    /// </summary>
    public int Columns { get; }

    /// <summary>
    /// 获取或设置 X 坐标
    /// </summary>
    public double X { get; set; }

    /// <summary>
    /// 获取或设置 Y 坐标
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// 获取或设置默认单元格宽度
    /// </summary>
    public double DefaultCellWidth { get; set; } = 100;

    /// <summary>
    /// 获取或设置默认单元格高度
    /// </summary>
    public double DefaultCellHeight { get; set; } = 30;

    /// <summary>
    /// 获取或设置边框宽度
    /// </summary>
    public double BorderWidth { get; set; } = 1;

    /// <summary>
    /// 获取或设置边框颜色
    /// </summary>
    public PdfColor BorderColor { get; set; } = PdfColor.Black;

    /// <summary>
    /// 获取或设置背景颜色
    /// </summary>
    public PdfColor? BackgroundColor { get; set; }

    /// <summary>
    /// 获取或设置表头背景颜色
    /// </summary>
    public PdfColor? HeaderBackgroundColor { get; set; }

    /// <summary>
    /// 获取元素类型
    /// </summary>
    public PdfElementType ElementType => PdfElementType.Table;

    /// <summary>
    /// 创建表格
    /// </summary>
    /// <param name="rows">行数</param>
    /// <param name="columns">列数</param>
    public PdfTableElement(int rows, int columns)
    {
        if (rows <= 0 || columns <= 0)
            throw new ArgumentException("行数和列数必须大于 0");

        Rows = rows;
        Columns = columns;
        _cells = new string[rows, columns];
    }

    /// <summary>
    /// 设置单元格内容
    /// </summary>
    /// <param name="row">行索引</param>
    /// <param name="column">列索引</param>
    /// <param name="value">单元格内容</param>
    public void SetCell(int row, int column, string value)
    {
        if (row < 0 || row >= Rows || column < 0 || column >= Columns)
            throw new ArgumentOutOfRangeException("行或列索引超出范围");

        _cells[row, column] = value;
    }

    /// <summary>
    /// 获取单元格内容
    /// </summary>
    /// <param name="row">行索引</param>
    /// <param name="column">列索引</param>
    /// <returns>单元格内容</returns>
    public string GetCell(int row, int column)
    {
        if (row < 0 || row >= Rows || column < 0 || column >= Columns)
            throw new ArgumentOutOfRangeException("行或列索引超出范围");

        return _cells[row, column] ?? string.Empty;
    }
}
