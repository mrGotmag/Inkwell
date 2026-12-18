namespace Inkwell.Core.Selection;

public readonly record struct TextRange(int Start, int End)
{
    public int Length => Math.Max(0, End - Start);
}
