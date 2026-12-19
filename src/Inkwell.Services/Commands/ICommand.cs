namespace Inkwell.Services.Commands;

public interface IEditorCommand
{
    string Description { get; }
    void Execute();
    void Undo();
    bool CanMergeWith(IEditorCommand nextCommand);
    void MergeWith(IEditorCommand nextCommand);
}
