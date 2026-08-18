namespace KlaxTweaker.Models.Results;

public sealed class RestoreResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = "";
    public Exception? Exception { get; init; }
    public string? BackupPath { get; init; }
    public string? RegistryHive { get; init; }
    public string? RegistryPath { get; init; }
    public string? RegistryName { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public static RestoreResult Successful(string backupPath, string hive, string path, string name)
    {
        return new RestoreResult
        {
            Success = true,
            Message = "Restore completed successfully.",
            BackupPath = backupPath,
            RegistryHive = hive,
            RegistryPath = path,
            RegistryName = name
        };
    }

    public static RestoreResult Failed(string message, Exception? exception = null)
    {
        return new RestoreResult
        {
            Success = false,
            Message = message,
            Exception = exception
        };
    }

    public static RestoreResult NotFound(string hive, string path, string name)
    {
        return new RestoreResult
        {
            Success = false,
            Message = "No backup found for the specified registry value.",
            RegistryHive = hive,
            RegistryPath = path,
            RegistryName = name
        };
    }
}