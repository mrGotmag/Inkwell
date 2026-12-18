using Inkwell.Core.Documents;

namespace Inkwell.Core.Tables;

public sealed class TableModel
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public TableGrid Grid { get; } = new();
    public IList<TableRow> Rows { get; } = new List<TableRow>();
}
