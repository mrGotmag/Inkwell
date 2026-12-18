using Inkwell.Core.Documents;

namespace Inkwell.Core.Interfaces;

public interface IDocumentWriter
{
    Task WriteAsync(DocumentModel document, string filePath, CancellationToken cancellationToken = default);
}
