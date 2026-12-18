namespace Inkwell.Core.Documents;

public sealed class CharacterStyle
{
    public string FontFamily { get; set; } = "Calibri";
    public double FontSize { get; set; } = 11;
    public bool Bold { get; set; }
    public bool Italic { get; set; }
    public bool Underlined { get; set; }
    public string Foreground { get; set; } = "#000000";
}
