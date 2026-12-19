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

    [Fact]
    public void MergedCommandsUndoAndRedoAsOneOperation()
    {
        var stack = new CommandStack();
        var state = string.Empty;

        stack.Execute(new TextCommand(value => state = value, state, "a"));
        stack.Execute(new TextCommand(value => state = value, state, "ab"));
        stack.Execute(new TextCommand(value => state = value, state, "abc"));

        stack.Undo();
        Assert.Equal(string.Empty, state);

        stack.Redo();
        Assert.Equal("abc", state);
    }

    private sealed class TestCommand : IEditorCommand
    {
        public bool Executed { get; private set; }
        public string Description => "Test";

        public void Execute() => Executed = true;
        public void Undo() => Executed = false;
        public bool CanMergeWith(IEditorCommand nextCommand) => false;
        public void MergeWith(IEditorCommand nextCommand)
        {
            throw new InvalidOperationException("Test command is not mergeable.");
        }
    }

    private sealed class TextCommand : IEditorCommand
    {
        private readonly Action<string> _setState;
        private readonly string _previousText;
        private string _nextText;

        public TextCommand(Action<string> setState, string previousText, string nextText)
        {
            _setState = setState;
            _previousText = previousText;
            _nextText = nextText;
        }

        public string Description => "Text";
        public void Execute() => _setState(_nextText);
        public void Undo() => _setState(_previousText);
        public bool CanMergeWith(IEditorCommand nextCommand) => nextCommand is TextCommand;

        public void MergeWith(IEditorCommand nextCommand)
        {
            _nextText = ((TextCommand)nextCommand)._nextText;
        }
    }
}
