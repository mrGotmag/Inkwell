using Inkwell.Core.Documents;

namespace Inkwell.Core.Footnotes;

public sealed class Footnote
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public IList<Paragraph> Paragraphs { get; } = new List<Paragraph>();
}
