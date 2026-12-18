using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Inkwell.Core.Documents;
using Inkwell.Core.Interfaces;

namespace Inkwell.IO.Docx;

public sealed class DocxDocumentReader : IDocumentReader
{
    public Task<DocumentModel> ReadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var document = new DocumentModel { Title = Path.GetFileName(filePath) };

        using var package = WordprocessingDocument.Open(filePath, false);
        var body = package.MainDocumentPart?.Document.Body;
        if (body is null)
        {
            return Task.FromResult(document);
        }

        foreach (var paragraphXml in body.Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
        {
            var paragraph = new Inkwell.Core.Documents.Paragraph();
            foreach (var text in paragraphXml.Descendants<Text>())
            {
                paragraph.Runs.Add(new TextRun { Text = text.Text });
            }

            document.Blocks.Add(paragraph);
        }

        return Task.FromResult(document);
    }
}
