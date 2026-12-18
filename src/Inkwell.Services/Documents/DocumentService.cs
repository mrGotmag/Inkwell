using Inkwell.Core.Documents;
using Inkwell.Core.Interfaces;

namespace Inkwell.Services.Documents;

public sealed class DocumentService : IDocumentService
{
    private readonly IDocumentReader _reader;
    private readonly IDocumentWriter _writer;

    public DocumentService(IDocumentReader reader, IDocumentWriter writer)
    {
        _reader = reader;
        _writer = writer;
    }

    public DocumentModel Document { get; private set; } = new();

    public async Task OpenAsync(string filePath, CancellationToken cancellationToken = default)
    {
        Document = await _reader.ReadAsync(filePath, cancellationToken);
    }

    public Task SaveAsync(string filePath, CancellationToken cancellationToken = default)
    {
        return _writer.WriteAsync(Document, filePath, cancellationToken);
    }
}
