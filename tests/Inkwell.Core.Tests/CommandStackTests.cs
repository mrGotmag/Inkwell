using Inkwell.Services.Commands;
using Xunit;

namespace Inkwell.Core.Tests;

public sealed class CommandStackTests
{
    [Fact]
    public void UndoAndRedoRestoreExecutedState()
    {
        var stack = new CommandStack();
        var command = new TestCommand();

        stack.Execute(command);
        Assert.True(command.Executed);

        stack.Undo();
        Assert.False(command.Executed);

        stack.Redo();
        Assert.True(command.Executed);
    }

    private sealed class TestCommand : IEditorCommand
    {
        public bool Executed { get; private set; }
        public string Description => "Test";

        public void Execute() => Executed = true;
        public void Undo() => Executed = false;
        public bool CanMergeWith(IEditorCommand previousCommand) => false;
    }
}
