using Inkwell.Core.Documents;

namespace Inkwell.Core.Interfaces;

public interface ITableOfContentsService
{
    IReadOnlyList<Paragraph> FindHeadings(DocumentModel document);
    string BuildText(DocumentModel document);
}
