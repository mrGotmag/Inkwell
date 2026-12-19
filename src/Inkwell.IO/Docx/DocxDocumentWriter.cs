using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Inkwell.Core.Documents;
using Inkwell.Core.Interfaces;
using Inkwell.IO.Files;
using CoreParagraph = Inkwell.Core.Documents.Paragraph;

namespace Inkwell.IO.Docx;

public sealed class DocxDocumentWriter : IDocumentWriter
{
    public Task WriteAsync(DocumentModel document, string filePath, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var stream = new MemoryStream();

        if (document.OriginalDocxPackage is { Length: > 0 } originalPackage)
        {
            stream.Write(originalPackage);
            stream.Position = 0;
            using (var package = WordprocessingDocument.Open(stream, true))
            {
                PatchOriginalPackage(package, document, cancellationToken);
            }
        }
        else
        {
            using (var package = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
            {
                var mainPart = package.AddMainDocumentPart();
                mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
                var body = mainPart.Document.AppendChild(new Body());

                foreach (var sourceParagraph in document.Blocks)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    body.AppendChild(CreateParagraph(sourceParagraph));
                }

                mainPart.Document.Save();
            }
        }

        var content = stream.ToArray();
        new AtomicFileWriter().WriteAtomically(filePath, temporaryPath => File.WriteAllBytes(temporaryPath, content));
        return Task.CompletedTask;
    }

    private static void PatchOriginalPackage(
        WordprocessingDocument package,
        DocumentModel document,
        CancellationToken cancellationToken)
    {
        var body = package.MainDocumentPart?.Document.Body
            ?? throw new InvalidDataException("The DOCX package does not contain a document body.");
        var sourceParagraphs = body.Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>().ToArray();
        var currentParagraphs = document.Blocks
            .Where(paragraph => paragraph.SourceIndex.HasValue)
            .ToDictionary(paragraph => paragraph.SourceIndex!.Value);

        foreach (var paragraph in document.Blocks.Where(paragraph => paragraph.SourceIndex.HasValue))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var sourceIndex = paragraph.SourceIndex!.Value;
            if (sourceIndex >= sourceParagraphs.Length)
            {
                throw new InvalidDataException("The document model references a missing source paragraph.");
            }

            SetParagraphText(sourceParagraphs[sourceIndex], GetParagraphText(paragraph));
        }

        for (var index = 0; index < sourceParagraphs.Length; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!currentParagraphs.ContainsKey(index))
            {
                if (ContainsUnsupportedContent(sourceParagraphs[index]))
                {
                    throw new InvalidOperationException(
                        "A removed paragraph contains unsupported content and cannot be deleted without data loss.");
                }

                sourceParagraphs[index].Remove();
            }
        }

        var insertionAnchor = sourceParagraphs.LastOrDefault();
        foreach (var paragraph in document.Blocks.Where(paragraph => !paragraph.SourceIndex.HasValue))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var newParagraph = CreateParagraph(paragraph);
            if (insertionAnchor is not null)
            {
                body.InsertAfter(newParagraph, insertionAnchor);
            }
            else if (body.Elements<SectionProperties>().LastOrDefault() is { } sectionProperties)
            {
                body.InsertBefore(newParagraph, sectionProperties);
            }
            else
            {
                body.AppendChild(newParagraph);
            }

            insertionAnchor = newParagraph;
        }

        package.MainDocumentPart!.Document.Save();
    }

    private static DocumentFormat.OpenXml.Wordprocessing.Paragraph CreateParagraph(CoreParagraph sourceParagraph)
    {
        var paragraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
        foreach (var run in sourceParagraph.Runs)
        {
            paragraph.AppendChild(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text(run.Text)));
        }

        return paragraph;
    }

    private static string GetParagraphText(CoreParagraph paragraph)
    {
        return string.Concat(paragraph.Runs.Select(run => run.Text));
    }

    private static bool ContainsUnsupportedContent(
        DocumentFormat.OpenXml.Wordprocessing.Paragraph paragraph)
    {
        return paragraph.ChildElements.Any(child =>
                child is not ParagraphProperties && child is not Run)
            || paragraph.Elements<Run>().Any(run => run.ChildElements.Any(child =>
                child is not RunProperties && child is not DocumentFormat.OpenXml.Wordprocessing.Text));
    }

    private static void SetParagraphText(
        DocumentFormat.OpenXml.Wordprocessing.Paragraph paragraph,
        string text)
    {
        var textNodes = paragraph.Descendants<DocumentFormat.OpenXml.Wordprocessing.Text>().ToArray();
        if (textNodes.Length == 0)
        {
            if (text.Length > 0)
            {
                paragraph.AppendChild(new Run(new DocumentFormat.OpenXml.Wordprocessing.Text(text)));
            }

            return;
        }

        for (var index = 0; index < textNodes.Length; index++)
        {
            textNodes[index].Text = index == 0 ? text : string.Empty;
        }

        if (text.Length > 0 && (text[0] == ' ' || text[^1] == ' '))
        {
            textNodes[0].Space = SpaceProcessingModeValues.Preserve;
        }
    }
}
