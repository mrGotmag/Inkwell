using Inkwell.Core.Documents;

namespace Inkwell.Core.Interfaces;

public interface IStyleService
{
    ParagraphStyle ResolveParagraphStyle(DocumentModel document, string styleName);
}
