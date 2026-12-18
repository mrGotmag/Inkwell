namespace Inkwell.Core.Tables;

public sealed class TableCellBorders
{
    public CellBorder Top { get; init; } = new();
    public CellBorder Bottom { get; init; } = new();
    public CellBorder Left { get; init; } = new();
    public CellBorder Right { get; init; } = new();
}

public sealed class CellBorder
{
    public double WidthPoints { get; set; } = 0.5;
    public string Color { get; set; } = "#000000";
}
