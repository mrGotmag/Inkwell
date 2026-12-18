using Inkwell.Core.Documents;

namespace Inkwell.Core.Tables;

public sealed class TableCell
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public IList<Paragraph> Blocks { get; } = new List<Paragraph>();
    public IList<TableModel> NestedTables { get; } = new List<TableModel>();
    public int ColumnSpan { get; set; } = 1;
    public int RowSpan { get; set; } = 1;
    public TableCellBorders Borders { get; init; } = new();
}
