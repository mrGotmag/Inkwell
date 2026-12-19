using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Inkwell.Core.Documents;
using Inkwell.Core.Interfaces;

namespace Inkwell.IO.Docx;

public sealed class DocxDocumentReader : IDocumentReader
{
    public async Task<DocumentModel> ReadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var packageBytes = await File.ReadAllBytesAsync(filePath, cancellationToken);
        var document = new DocumentModel
        {
            Title = Path.GetFileName(filePath),
            OriginalDocxPackage = packageBytes
        };

        using var stream = new MemoryStream(packageBytes, writable: false);
        using var package = WordprocessingDocument.Open(stream, false);
        var body = package.MainDocumentPart?.Document.Body;
        if (body is null)
        {
            return document;
        }

        var sourceIndex = 0;
        foreach (var paragraphXml in body.Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var paragraph = new Inkwell.Core.Documents.Paragraph { SourceIndex = sourceIndex++ };
            foreach (var text in paragraphXml.Descendants<Text>())
            {
                paragraph.Runs.Add(new TextRun { Text = text.Text });
            }

            document.Blocks.Add(paragraph);
        }

        return document;
    }
}
