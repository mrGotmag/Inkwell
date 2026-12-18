using Inkwell.Core.Documents;

namespace Inkwell.Core.Interfaces;

public interface IDocumentReader
{
    Task<DocumentModel> ReadAsync(string filePath, CancellationToken cancellationToken = default);
}
