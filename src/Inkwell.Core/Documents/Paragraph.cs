using Inkwell.Core.Selection;

namespace Inkwell.Core.Documents;

public sealed class Paragraph
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string StyleName { get; set; } = "Normal";
    public int? SourceIndex { get; set; }
    public IList<TextRun> Runs { get; } = new List<TextRun>();
}
