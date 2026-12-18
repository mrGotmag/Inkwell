using Inkwell.Core.Documents;
using Inkwell.Core.Interfaces;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

namespace Inkwell.IO.Pdf;

public sealed class PdfDocumentExporter : IPdfDocumentExporter
{
    public Task ExportAsync(DocumentModel document, string filePath, CancellationToken cancellationToken = default)
    {
        using var pdf = new PdfDocument();
        var page = pdf.AddPage();
        var graphics = XGraphics.FromPdfPage(page);
        var font = new XFont("Arial", 11);

        var y = 40;
        foreach (var paragraph in document.Blocks)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var text = string.Concat(paragraph.Runs.Select(run => run.Text));
            graphics.DrawString(text, font, XBrushes.Black, new XRect(40, y, page.Width - 80, 20), XStringFormats.TopLeft);
            y += 24;
        }

        pdf.Save(filePath);
        return Task.CompletedTask;
    }
}
