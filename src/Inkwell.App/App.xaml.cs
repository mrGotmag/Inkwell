using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Inkwell.AI.Onnx;
using Inkwell.Config;
using Inkwell.Core.Interfaces;
using Inkwell.IO.Docx;
using Inkwell.IO.Pdf;
using Inkwell.Services.Commands;
using Inkwell.Services.Documents;
using Inkwell.Services.Styles;
using Inkwell.Services.TableOfContents;
using Inkwell.Services.TextEditing;
using Inkwell.Services.Tables;
using Microsoft.Extensions.DependencyInjection;

namespace Inkwell.App;

public partial class App : Application
{
    public IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();
        services.AddSingleton<CommandStack>();
        services.AddSingleton<IDocumentReader, DocxDocumentReader>();
        services.AddSingleton<IDocumentWriter, DocxDocumentWriter>();
        services.AddSingleton<IPdfDocumentExporter, PdfDocumentExporter>();
        services.AddSingleton<IDocumentService, DocumentService>();
        services.AddSingleton<IStyleService, StyleService>();
        services.AddSingleton<ITableOfContentsService, TableOfContentsService>();
        services.AddSingleton<TextEditingService>();
        services.AddSingleton<TableEditingService>();
        services.AddSingleton<IImageModel, OnnxInferenceService>();
        services.AddSingleton<ISettingsStore>(_ =>
        {
            var settingsDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Inkwell");
            return new JsonSettingsStore(Path.Combine(settingsDirectory, "settings.json"));
        });
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
        Services = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Exit += (_, _) => (Services as IDisposable)?.Dispose();
            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.DataContext = Services.GetRequiredService<MainViewModel>();
            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}

