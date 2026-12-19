using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace Inkwell.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private MainViewModel ViewModel => DataContext as MainViewModel
        ?? throw new InvalidOperationException("MainViewModel is not assigned to the window.");

    private async void OpenClick(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Открыть DOCX",
            AllowMultiple = false,
            FileTypeFilter = [new FilePickerFileType("Word documents") { Patterns = ["*.docx"] }]
        });

        if (files.Count == 0)
        {
            return;
        }

        await RunFileOperationAsync("открыть документ", () =>
            ViewModel.OpenDocumentAsync(GetLocalPath(files[0])));
    }

    private async void SaveClick(object? sender, RoutedEventArgs e)
    {
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Сохранить DOCX",
            SuggestedFileName = "document.docx",
            FileTypeChoices = [new FilePickerFileType("Word documents") { Patterns = ["*.docx"] }]
        });

        if (file is not null)
        {
            await RunFileOperationAsync("сохранить документ", () =>
                ViewModel.SaveDocumentAsync(GetLocalPath(file)));
        }
    }

    private async void ExportPdfClick(object? sender, RoutedEventArgs e)
    {
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Экспорт PDF",
            SuggestedFileName = "document.pdf",
            FileTypeChoices = [new FilePickerFileType("PDF documents") { Patterns = ["*.pdf"] }]
        });

        if (file is not null)
        {
            await RunFileOperationAsync("экспортировать PDF", () =>
                ViewModel.ExportPdfAsync(GetLocalPath(file)));
        }
    }

    private async Task RunFileOperationAsync(string operation, Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception exception) when (exception is IOException
            or UnauthorizedAccessException
            or InvalidDataException
            or InvalidOperationException
            or ArgumentException)
        {
            Trace.TraceError("Failed to {0}: {1}", operation, exception);
            ViewModel.Status = $"Не удалось {operation}: {exception.Message}";
        }
    }

    private static string GetLocalPath(IStorageItem item)
    {
        return item.TryGetLocalPath()
            ?? throw new InvalidOperationException("The selected storage item has no local file path.");
    }
}
