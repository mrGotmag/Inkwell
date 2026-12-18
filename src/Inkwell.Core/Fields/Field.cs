namespace Inkwell.Core.Fields;

public sealed class Field
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Instruction { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
}
