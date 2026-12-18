using Inkwell.Core.Layout;

namespace Inkwell.Core.Documents;

public sealed class DocumentSection
{
    public PageSettings Page { get; init; } = new();
    public Margins Margins { get; init; } = new();
    public HeaderFooterSet HeaderFooter { get; init; } = new();
}
