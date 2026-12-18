using Inkwell.Core.Tables;

namespace Inkwell.Services.Tables;

public sealed class TableEditingService
{
    public void Merge(TableModel table, int startRow, int startColumn, int rowCount, int columnCount)
    {
        if (startRow < 0 || startColumn < 0 || rowCount < 1 || columnCount < 1
            || startRow + rowCount > table.Rows.Count
            || startColumn + columnCount > table.Grid.ColumnWidthsMillimeters.Count)
        {
            throw new ArgumentOutOfRangeException();
        }

        var cell = table.Rows[startRow].Cells[startColumn];
        cell.ColumnSpan = columnCount;
        cell.RowSpan = rowCount;
    }
}
