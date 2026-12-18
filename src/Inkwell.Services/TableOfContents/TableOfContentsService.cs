using Inkwell.Core.Documents;
using Inkwell.Core.Interfaces;

namespace Inkwell.Services.TableOfContents;

public sealed class TableOfContentsService : ITableOfContentsService
{
    public IReadOnlyList<Paragraph> FindHeadings(DocumentModel document)
    {
        return document.Blocks
            .Where(paragraph =>
                document.Styles.ParagraphStyles.TryGetValue(paragraph.StyleName, out var style)
                && style.OutlineLevel > 0)
            .ToArray();
    }

    public string BuildText(DocumentModel document)
    {
        return string.Join(Environment.NewLine, FindHeadings(document).Select(paragraph =>
            paragraph.Runs.Count == 0 ? string.Empty : string.Concat(paragraph.Runs.Select(run => run.Text))));
    }
}
