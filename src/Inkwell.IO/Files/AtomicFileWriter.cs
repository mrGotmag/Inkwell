namespace Inkwell.IO.Files;

public sealed class AtomicFileWriter
{
    public void WriteAtomically(string targetPath, Action<string> writeAction)
    {
        var directory = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var temporaryPath = targetPath + $".{Guid.NewGuid():N}.tmp";
        try
        {
            writeAction(temporaryPath);
            File.Move(temporaryPath, targetPath, true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
