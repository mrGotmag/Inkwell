using Inkwell.Core.Documents;
using Inkwell.Core.Interfaces;
using Inkwell.Services.Commands;
using Inkwell.Services.Documents;
using Xunit;

namespace Inkwell.Core.Tests;

public sealed class DocumentServiceTextTests
{
    [Fact]
    public async Task SetTextUpdatesParagraphsAndTracksNewParagraphs()
    {
        var document = new DocumentModel();
        var originalParagraph = new Paragraph { SourceIndex = 0 };
        originalParagraph.Runs.Add(new TextRun { Text = "Original" });
        document.Blocks.Add(originalParagraph);
        var service = new DocumentService(new StubReader(document), new StubWriter());
        await service.OpenAsync("document.docx");

        service.SetText("Edited\nAdded");

        Assert.Equal("Edited" + Environment.NewLine + "Added", service.Text);
        Assert.Equal(0, document.Blocks[0].SourceIndex);
        Assert.Null(document.Blocks[1].SourceIndex);
    }

    [Fact]
    public void TextEditsUndoAndRedoAgainstTheDocumentModel()
    {
        var service = new DocumentService(new StubReader(new DocumentModel()), new StubWriter());
        var stack = new CommandStack();

        stack.Execute(new ReplaceDocumentTextCommand(service, service.Text, "First"));
        stack.Execute(new ReplaceDocumentTextCommand(service, service.Text, "First edit"));

        stack.Undo();
        Assert.Equal(string.Empty, service.Text);

        stack.Redo();
        Assert.Equal("First edit", service.Text);
    }

    private sealed class StubReader : IDocumentReader
    {
        private readonly DocumentModel _document;

        public StubReader(DocumentModel document)
        {
            _document = document;
        }

        public Task<DocumentModel> ReadAsync(string filePath, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_document);
        }
    }

    private sealed class StubWriter : IDocumentWriter
    {
        public Task WriteAsync(
            DocumentModel document,
            string filePath,
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}
