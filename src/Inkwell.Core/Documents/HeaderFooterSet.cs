namespace Inkwell.Core.Documents;

public sealed class HeaderFooterSet
{
    public Header Header { get; } = new();
    public Footer Footer { get; } = new();
}

public sealed class Header
{
    public IList<Paragraph> Paragraphs { get; } = new List<Paragraph>();
}

public sealed class Footer
{
    public IList<Paragraph> Paragraphs { get; } = new List<Paragraph>();
}
