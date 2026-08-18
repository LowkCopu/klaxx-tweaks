namespace KlaxTweaker.Services;

public static class Logger
{
    private static readonly string DirectoryPath =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "NovaTweaker");

    private static readonly string FilePath =
        Path.Combine(DirectoryPath, "nova.log");

    public static void Write(string message)
    {
        Directory.CreateDirectory(DirectoryPath);

        File.AppendAllText(
            FilePath,
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
    }
}