namespace Inkwell.Services.Commands;

public sealed class CommandTransaction : IEditorCommand
{
    private readonly IReadOnlyList<IEditorCommand> _commands;

    public CommandTransaction(IReadOnlyList<IEditorCommand> commands)
    {
        _commands = commands;
    }

    public string Description => "Transaction";

    public void Execute()
    {
        foreach (var command in _commands)
        {
            command.Execute();
        }
    }

    public void Undo()
    {
        for (var index = _commands.Count - 1; index >= 0; index--)
        {
            _commands[index].Undo();
        }
    }

    public bool CanMergeWith(IEditorCommand nextCommand) => false;

    public void MergeWith(IEditorCommand nextCommand)
    {
        throw new InvalidOperationException("Command transactions cannot be merged.");
    }
}
