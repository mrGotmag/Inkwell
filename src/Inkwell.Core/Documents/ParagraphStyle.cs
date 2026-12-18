namespace Inkwell.Core.Documents;

public sealed class ParagraphStyle
{
    public string Name { get; init; } = "Normal";
    public string? BasedOn { get; set; }
    public int OutlineLevel { get; set; }
}
