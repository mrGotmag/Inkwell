namespace Inkwell.Core.Tables;

public sealed class TableRow
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public IList<TableCell> Cells { get; } = new List<TableCell>();
}
