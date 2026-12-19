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

    public string Text => string.Join(
        Environment.NewLine,
        Document.Blocks.Select(paragraph => string.Concat(paragraph.Runs.Select(run => run.Text))));

    public void SetText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var lines = text.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Split('\n');

        for (var index = 0; index < lines.Length; index++)
        {
            if (index == Document.Blocks.Count)
            {
                Document.Blocks.Add(new Paragraph());
            }

            var paragraph = Document.Blocks[index];
            if (paragraph.Runs.Count == 0)
            {
                paragraph.Runs.Add(new TextRun { Text = lines[index] });
                continue;
            }

            paragraph.Runs[0].Text = lines[index];
            for (var runIndex = 1; runIndex < paragraph.Runs.Count; runIndex++)
            {
                paragraph.Runs[runIndex].Text = string.Empty;
            }
        }

        while (Document.Blocks.Count > lines.Length)
        {
            Document.Blocks.RemoveAt(Document.Blocks.Count - 1);
        }
    }

    public async Task OpenAsync(string filePath, CancellationToken cancellationToken = default)
    {
        Document = await _reader.ReadAsync(filePath, cancellationToken);
    }

    public Task SaveAsync(string filePath, CancellationToken cancellationToken = default)
    {
        return _writer.WriteAsync(Document, filePath, cancellationToken);
    }
}
