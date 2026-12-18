using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Inkwell.Core.Interfaces;
using Inkwell.Services.Commands;

namespace Inkwell.App;

public partial class MainViewModel : ObservableObject
{
    private readonly IDocumentService _documentService;
    private readonly IPdfDocumentExporter _pdfExporter;
    private readonly CommandStack _commandStack;

    [ObservableProperty]
    private string _documentText = string.Empty;

    [ObservableProperty]
    private string _status = "Готово";

    public MainViewModel(
        IDocumentService documentService,
        IPdfDocumentExporter pdfExporter,
        CommandStack commandStack)
    {
        _documentService = documentService;
        _pdfExporter = pdfExporter;
        _commandStack = commandStack;
    }

    public async Task OpenDocumentAsync(string filePath)
    {
        await _documentService.OpenAsync(filePath);
        DocumentText = string.Join(
            Environment.NewLine,
            _documentService.Document.Blocks.Select(paragraph =>
                string.Concat(paragraph.Runs.Select(run => run.Text))));
        Status = $"Открыт: {filePath}";
    }

    public async Task SaveDocumentAsync(string filePath)
    {
        await _documentService.SaveAsync(filePath);
        Status = $"Сохранён: {filePath}";
    }

    public async Task ExportPdfAsync(string filePath)
    {
        await _pdfExporter.ExportAsync(_documentService.Document, filePath);
        Status = $"Экспортирован: {filePath}";
    }

    [RelayCommand]
    private void Undo()
    {
        _commandStack.Undo();
        Status = "Отмена выполнена";
    }

    [RelayCommand]
    private void Redo()
    {
        _commandStack.Redo();
        Status = "Повтор выполнен";
    }
}
