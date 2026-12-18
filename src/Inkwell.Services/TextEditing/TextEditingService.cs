using Inkwell.Core.Documents;
using Inkwell.Core.Selection;

namespace Inkwell.Services.TextEditing;

public sealed class TextEditingService
{
    public void InsertText(Paragraph paragraph, int offset, string text)
    {
        if (offset < 0 || offset > paragraph.Runs.Sum(run => run.Text.Length))
        {
            throw new ArgumentOutOfRangeException(nameof(offset));
        }

        if (paragraph.Runs.Count == 0)
        {
            paragraph.Runs.Add(new TextRun { Text = text });
            return;
        }

        var remainingOffset = offset;
        foreach (var run in paragraph.Runs)
        {
            if (remainingOffset <= run.Text.Length)
            {
                run.Text = run.Text.Insert(remainingOffset, text);
                return;
            }

            remainingOffset -= run.Text.Length;
        }

        paragraph.Runs[^1].Text += text;
    }
}
