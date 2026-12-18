using Inkwell.Core.Documents;
using Inkwell.Core.Interfaces;

namespace Inkwell.Services.Styles;

public sealed class StyleService : IStyleService
{
    public ParagraphStyle ResolveParagraphStyle(DocumentModel document, string styleName)
    {
        if (document.Styles.ParagraphStyles.TryGetValue(styleName, out var style))
        {
            return style;
        }

        return new ParagraphStyle { Name = styleName };
    }
}
