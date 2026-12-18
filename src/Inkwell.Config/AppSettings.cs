namespace Inkwell.Config;

public sealed class AppSettings
{
    public EditorSettings Editor { get; init; } = new();
    public HotkeySettings Hotkeys { get; init; } = new();
    public AiModelSettings AI { get; init; } = new();
}

public sealed class EditorSettings
{
    public bool AutoSave { get; set; }
    public int AutoSaveIntervalSeconds { get; set; } = 60;
}

public sealed class HotkeySettings
{
    public IDictionary<string, string> Commands { get; } = new Dictionary<string, string>();
}

public sealed class AiModelSettings
{
    public string? BackgroundRemovalModelPath { get; set; }
    public string? ObjectRemovalModelPath { get; set; }
}
