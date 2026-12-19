namespace Inkwell.Core.Documents;

public sealed class DocumentModel
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public byte[]? OriginalDocxPackage { get; set; }
    public IList<DocumentSection> Sections { get; } = new List<DocumentSection>();
    public IList<Paragraph> Blocks { get; } = new List<Paragraph>();
    public StyleCollection Styles { get; } = new StyleCollection();
}
