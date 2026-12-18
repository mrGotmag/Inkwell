using Inkwell.Core.Documents;

namespace Inkwell.Core.Interfaces;

public interface IPdfDocumentExporter
{
    Task ExportAsync(DocumentModel document, string filePath, CancellationToken cancellationToken = default);
}
