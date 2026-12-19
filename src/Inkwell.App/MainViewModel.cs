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
    private bool _isLoadingDocument;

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
        _commandStack.Clear();
        _isLoadingDocument = true;
        try
        {
            DocumentText = _documentService.Text;
        }
        finally
        {
            _isLoadingDocument = false;
        }

        Status = $"Открыт: {filePath}";
    }

    partial void OnDocumentTextChanged(string value)
    {
        if (_isLoadingDocument || string.Equals(value, _documentService.Text, StringComparison.Ordinal))
        {
            return;
        }

        _commandStack.Execute(new ReplaceDocumentTextCommand(_documentService, _documentService.Text, value));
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
        DocumentText = _documentService.Text;
        Status = "Отмена выполнена";
    }

    [RelayCommand]
    private void Redo()
    {
        _commandStack.Redo();
        DocumentText = _documentService.Text;
        Status = "Повтор выполнен";
    }
}
