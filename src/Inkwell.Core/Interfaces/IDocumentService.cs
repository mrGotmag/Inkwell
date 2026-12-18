using Inkwell.Core.Documents;

namespace Inkwell.Core.Interfaces;

public interface IDocumentService
{
    DocumentModel Document { get; }
    Task OpenAsync(string filePath, CancellationToken cancellationToken = default);
    Task SaveAsync(string filePath, CancellationToken cancellationToken = default);
}
