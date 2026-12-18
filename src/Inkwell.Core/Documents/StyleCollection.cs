namespace Inkwell.Core.Documents;

public sealed class StyleCollection
{
    public IDictionary<string, ParagraphStyle> ParagraphStyles { get; } =
        new Dictionary<string, ParagraphStyle>(StringComparer.OrdinalIgnoreCase);

    public IDictionary<string, CharacterStyle> CharacterStyles { get; } =
        new Dictionary<string, CharacterStyle>(StringComparer.OrdinalIgnoreCase);
}
