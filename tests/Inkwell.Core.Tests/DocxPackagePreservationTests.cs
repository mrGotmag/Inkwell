using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using Inkwell.IO.Docx;
using Xunit;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace Inkwell.Core.Tests;

public sealed class DocxPackagePreservationTests
{
    [Fact]
    public async Task WritingEditedTextPreservesTableAndHeaderParts()
    {
        var directory = Path.Combine(Path.GetTempPath(), "Inkwell.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var inputPath = Path.Combine(directory, "source.docx");
        var outputPath = Path.Combine(directory, "edited.docx");

        try
        {
            CreateSourceDocument(inputPath);

            var reader = new DocxDocumentReader();
            var document = await reader.ReadAsync(inputPath);
            document.Blocks[0].Runs[0].Text = "Edited paragraph";
            document.Blocks.RemoveAt(1);

            var writer = new DocxDocumentWriter();
            await writer.WriteAsync(document, outputPath);

            using var package = WordprocessingDocument.Open(outputPath, false);
            var mainPart = package.MainDocumentPart!;
            var body = mainPart.Document.Body!;
            Assert.Equal("Edited paragraph", body.Elements<W.Paragraph>().Single().InnerText);
            Assert.Equal(
                "Preserved table text",
                string.Concat(body.Descendants<W.Table>().Single().Descendants<W.Text>().Select(text => text.Text)));

            var headerReference = body.Elements<W.SectionProperties>()
                .Single()
                .Elements<W.HeaderReference>()
                .Single();
            var headerId = headerReference.Id?.Value
                ?? throw new InvalidOperationException("The test header reference has no relationship ID.");
            var headerPart = (HeaderPart)mainPart.GetPartById(headerId);
            Assert.Equal(
                "Preserved header text",
                string.Concat(headerPart.Header!.Descendants<W.Text>().Select(text => text.Text)));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static void CreateSourceDocument(string filePath)
    {
        using var package = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
        var mainPart = package.AddMainDocumentPart();
        mainPart.Document = new W.Document();
        var body = mainPart.Document.AppendChild(new W.Body());
        body.AppendChild(new W.Paragraph(new W.Run(new W.Text("Original paragraph"))));
        body.AppendChild(new W.Paragraph(new W.Run(new W.Text("Paragraph to delete"))));
        body.AppendChild(new W.Table(
            new W.TableRow(
                new W.TableCell(
                    new W.Paragraph(new W.Run(new W.Text("Preserved table text")))))));

        var headerPart = mainPart.AddNewPart<HeaderPart>();
        headerPart.Header = new W.Header(new W.Paragraph(new W.Run(new W.Text("Preserved header text"))));
        headerPart.Header.Save();
        body.AppendChild(new W.SectionProperties(new W.HeaderReference
        {
            Type = W.HeaderFooterValues.Default,
            Id = mainPart.GetIdOfPart(headerPart)
        }));
        mainPart.Document.Save();
    }
}
