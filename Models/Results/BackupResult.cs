namespace KlaxTweaker.Models.Results;

public sealed class BackupResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = "";
    public Exception? Exception { get; init; }
    public string? BackupPath { get; init; }
    public string? RegistryHive { get; init; }
    public string? RegistryPath { get; init; }
    public string? RegistryName { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public static BackupResult Successful(string backupPath, string hive, string path, string name)
    {
        return new BackupResult
        {
            Success = true,
            Message = "Backup created successfully.",
            BackupPath = backupPath,
            RegistryHive = hive,
            RegistryPath = path,
            RegistryName = name
        };
    }

    public static BackupResult Failed(string message, Exception? exception = null)
    {
        return new BackupResult
        {
            Success = false,
            Message = message,
            Exception = exception
        };
    }
}