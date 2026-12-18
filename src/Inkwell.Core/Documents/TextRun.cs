namespace Inkwell.Core.Documents;

public sealed class TextRun
{
    public string Text { get; set; } = string.Empty;
    public CharacterStyle Style { get; init; } = new();
}
