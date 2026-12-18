namespace Inkwell.Core.Selection;

public sealed class DocumentSelection
{
    public Guid? ParagraphId { get; set; }
    public TextRange Range { get; set; }
}
