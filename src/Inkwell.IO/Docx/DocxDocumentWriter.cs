using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Inkwell.Core.Documents;
using Inkwell.Core.Interfaces;

namespace Inkwell.IO.Docx;

public sealed class DocxDocumentWriter : IDocumentWriter
{
    public Task WriteAsync(DocumentModel document, string filePath, CancellationToken cancellationToken = default)
    {
        using var package = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
        var mainPart = package.AddMainDocumentPart();
        mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
        var body = mainPart.Document.AppendChild(new Body());

        foreach (var sourceParagraph in document.Blocks)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var paragraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
            foreach (var run in sourceParagraph.Runs)
            {
                paragraph.AppendChild(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text(run.Text)));
            }

            body.AppendChild(paragraph);
        }

        mainPart.Document.Save();
        return Task.CompletedTask;
    }
}
