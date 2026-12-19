namespace Inkwell.Services.Commands;

public sealed class CommandStack
{
    private readonly Stack<IEditorCommand> _undo = new();
    private readonly Stack<IEditorCommand> _redo = new();

    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;

    public void Execute(IEditorCommand command)
    {
        command.Execute();

        if (_undo.TryPeek(out var previous) && previous.CanMergeWith(command))
        {
            previous.MergeWith(command);
            _redo.Clear();
            return;
        }

        _undo.Push(command);
        _redo.Clear();
    }

    public void Undo()
    {
        if (!_undo.TryPop(out var command))
        {
            return;
        }

        command.Undo();
        _redo.Push(command);
    }

    public void Redo()
    {
        if (!_redo.TryPop(out var command))
        {
            return;
        }

        command.Execute();
        _undo.Push(command);
    }

    public void Clear()
    {
        _undo.Clear();
        _redo.Clear();
    }
}
