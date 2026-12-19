using Inkwell.Core.Interfaces;

namespace Inkwell.Services.Commands;

public sealed class ReplaceDocumentTextCommand : IEditorCommand
{
    private readonly IDocumentService _documentService;
    private readonly string _previousText;
    private string _nextText;

    public ReplaceDocumentTextCommand(IDocumentService documentService, string previousText, string nextText)
    {
        _documentService = documentService;
        _previousText = previousText;
        _nextText = nextText;
    }

    public string Description => "Изменение текста";

    public void Execute() => _documentService.SetText(_nextText);

    public void Undo() => _documentService.SetText(_previousText);

    public bool CanMergeWith(IEditorCommand nextCommand)
    {
        return nextCommand is ReplaceDocumentTextCommand next
            && ReferenceEquals(_documentService, next._documentService);
    }

    public void MergeWith(IEditorCommand nextCommand)
    {
        if (!CanMergeWith(nextCommand))
        {
            throw new InvalidOperationException("Only text changes for the same document can be merged.");
        }

        _nextText = ((ReplaceDocumentTextCommand)nextCommand)._nextText;
    }
}
