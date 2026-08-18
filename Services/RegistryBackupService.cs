using Microsoft.Win32;
using KlaxTweaker.Models.Results;
using System.Text.Json;

namespace KlaxTweaker.Services;

public sealed class RegistryBackup
{
    public string Hive { get; set; } = "";
    public string Path { get; set; } = "";
    public string Name { get; set; } = "";
    public object? Value { get; set; }
    public RegistryValueKind Kind { get; set; }
    public bool Existed { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public static class RegistryBackupService
{
    private static readonly string DirectoryPath =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "NovaTweaker",
            "Backups");

    public static BackupResult Backup(
        string hive,
        string path,
        string name)
    {
        try
        {
            Directory.CreateDirectory(DirectoryPath);

            RegistryKey baseKey;

            switch (hive.ToUpperInvariant())
            {
                case "HKCU":
                    baseKey = Registry.CurrentUser;
                    break;

                case "HKLM":
                    baseKey = Registry.LocalMachine;
                    break;

                default:
                    return BackupResult.Failed(
                        $"Unsupported registry hive: {hive}");
            }

            using var key = baseKey.OpenSubKey(path);

            // Registry key does not exist.
            // We still create a backup record so RestoreLatest knows
            // that the value/key originally did not exist.
            if (key == null)
            {
                var backup = new RegistryBackup
                {
                    Hive = hive,
                    Path = path,
                    Name = name,
                    Existed = false,
                    Value = null,
                    Kind = RegistryValueKind.String,
                    Timestamp = DateTime.UtcNow
                };

                string safeName =
                    $"{DateTime.Now:yyyyMMdd_HHmmssfff}_{SanitizeFileName(hive)}_{SanitizeFileName(name)}.json";

                string fullPath =
                    Path.Combine(DirectoryPath, safeName);

                File.WriteAllText(
                    fullPath,
                    JsonSerializer.Serialize(
                        backup,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        }));

                return BackupResult.Successful(
                    fullPath,
                    hive,
                    path,
                    name);
            }

            object? value = key.GetValue(
                name,
                null,
                RegistryValueOptions.DoNotExpandEnvironmentNames);

            bool existed = value != null;

            RegistryValueKind kind = RegistryValueKind.String;

            if (existed)
            {
                try
                {
                    kind = key.GetValueKind(name);
                }
                catch
                {
                    kind = RegistryValueKind.String;
                }
            }

            var backupWithData = new RegistryBackup
            {
                Hive = hive,
                Path = path,
                Name = name,
                Existed = existed,
                Value = value,
                Kind = kind,
                Timestamp = DateTime.UtcNow
            };

            string safeNameWithData =
                $"{DateTime.Now:yyyyMMdd_HHmmssfff}_{SanitizeFileName(hive)}_{SanitizeFileName(name)}.json";

            string fullPathWithData =
                Path.Combine(DirectoryPath, safeNameWithData);

            File.WriteAllText(
                fullPathWithData,
                JsonSerializer.Serialize(
                    backupWithData,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }));

            return BackupResult.Successful(
                fullPathWithData,
                hive,
                path,
                name);
        }
        catch (UnauthorizedAccessException ex)
        {
            return BackupResult.Failed(
                "Access denied. Administrator privileges may be required.",
                ex);
        }
        catch (Exception ex)
        {
            return BackupResult.Failed(
                $"Failed to create backup: {ex.Message}",
                ex);
        }
    }

    public static RestoreResult RestoreLatest(
        string hive,
        string path,
        string name)
    {
        try
        {
            if (!Directory.Exists(DirectoryPath))
            {
                return RestoreResult.NotFound(
                    hive,
                    path,
                    name);
            }

            var files = Directory
                .GetFiles(DirectoryPath, "*.json")
                .OrderByDescending(File.GetCreationTimeUtc);

            foreach (var file in files)
            {
                RegistryBackup? backup;

                try
                {
                    backup = JsonSerializer.Deserialize<RegistryBackup>(
                        File.ReadAllText(file));
                }
                catch
                {
                    // Skip corrupt backup files.
                    continue;
                }

                if (backup == null)
                    continue;

                if (!string.Equals(
                        backup.Hive,
                        hive,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!string.Equals(
                        backup.Path,
                        path,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!string.Equals(
                        backup.Name,
                        name,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                RegistryKey baseKey;

                switch (hive.ToUpperInvariant())
                {
                    case "HKCU":
                        baseKey = Registry.CurrentUser;
                        break;

                    case "HKLM":
                        baseKey = Registry.LocalMachine;
                        break;

                    default:
                        return RestoreResult.Failed(
                            $"Unsupported registry hive: {hive}");
                }

                using var key = baseKey.CreateSubKey(path);

                if (key == null)
                {
                    return RestoreResult.Failed(
                        $"Failed to open or create registry key: {path}");
                }

                if (backup.Existed)
                {
                    object? restoreValue =
                        ConvertJsonValueForRegistry(
                            backup.Value,
                            backup.Kind);

                    if (restoreValue == null)
                    {
                        return RestoreResult.Failed(
                            $"Backup value for '{name}' could not be converted for registry restore.");
                    }

                    key.SetValue(
                        name,
                        restoreValue,
                        backup.Kind);
                }
                else
                {
                    try
                    {
                        key.DeleteValue(name, false);
                    }
                    catch (Exception ex) when (
                        ex is IOException ||
                        ex is System.Security.SecurityException)
                    {
                        // Value doesn't exist or cannot be deleted.
                        // This is acceptable when restoring a non-existing value.
                    }
                }

                return RestoreResult.Successful(
                    file,
                    hive,
                    path,
                    name);
            }

            return RestoreResult.NotFound(
                hive,
                path,
                name);
        }
        catch (UnauthorizedAccessException ex)
        {
            return RestoreResult.Failed(
                "Access denied. Administrator privileges may be required.",
                ex);
        }
        catch (Exception ex)
        {
            return RestoreResult.Failed(
                $"Failed to restore backup: {ex.Message}",
                ex);
        }
    }

    public static List<RegistryBackup> GetAllBackups()
    {
        var backups = new List<RegistryBackup>();

        try
        {
            if (!Directory.Exists(DirectoryPath))
                return backups;

            var files = Directory.GetFiles(
                DirectoryPath,
                "*.json");

            foreach (var file in files)
            {
                try
                {
                    var backup =
                        JsonSerializer.Deserialize<RegistryBackup>(
                            File.ReadAllText(file));

                    if (backup != null)
                    {
                        backups.Add(backup);
                    }
                }
                catch
                {
                    // Skip corrupt backup files.
                }
            }
        }
        catch
        {
            // Return an empty list if the backup directory
            // cannot be accessed.
        }

        return backups
            .OrderByDescending(b => b.Timestamp)
            .ToList();
    }

    public static bool ClearOldBackups(int daysToKeep = 30)
    {
        try
        {
            if (!Directory.Exists(DirectoryPath))
                return true;

            var cutoffDate =
                DateTime.UtcNow.AddDays(-daysToKeep);

            var files = Directory.GetFiles(
                DirectoryPath,
                "*.json");

            foreach (var file in files)
            {
                try
                {
                    var creationTime =
                        File.GetCreationTimeUtc(file);

                    if (creationTime < cutoffDate)
                    {
                        File.Delete(file);
                    }
                }
                catch
                {
                    // Skip files that cannot be deleted.
                }
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string SanitizeFileName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "unknown";

        foreach (char invalidChar in Path.GetInvalidFileNameChars())
        {
            value = value.Replace(
                invalidChar,
                '_');
        }

        return value;
    }

    private static object? ConvertJsonValueForRegistry(
        object? value,
        RegistryValueKind kind)
    {
        if (value == null)
            return null;

        if (value is not JsonElement element)
            return value;

        switch (kind)
        {
            case RegistryValueKind.String:
            case RegistryValueKind.ExpandString:
                return element.ValueKind == JsonValueKind.String
                    ? element.GetString()
                    : element.ToString();

            case RegistryValueKind.DWord:
                if (element.ValueKind == JsonValueKind.Number &&
                    element.TryGetInt32(out int dword))
                {
                    return dword;
                }

                if (int.TryParse(
                        element.ToString(),
                        out int parsedDword))
                {
                    return parsedDword;
                }

                return null;

            case RegistryValueKind.QWord:
                if (element.ValueKind == JsonValueKind.Number &&
                    element.TryGetInt64(out long qword))
                {
                    return qword;
                }

                if (long.TryParse(
                        element.ToString(),
                        out long parsedQword))
                {
                    return parsedQword;
                }

                return null;

            case RegistryValueKind.Binary:
                if (element.ValueKind == JsonValueKind.Array)
                {
                    var bytes = new List<byte>();

                    foreach (var item in element.EnumerateArray())
                    {
                        if (item.TryGetByte(out byte b))
                        {
                            bytes.Add(b);
                        }
                        else if (item.TryGetInt32(out int intValue) &&
                                 intValue >= byte.MinValue &&
                                 intValue <= byte.MaxValue)
                        {
                            bytes.Add((byte)intValue);
                        }
                    }

                    return bytes.ToArray();
                }

                return null;

            case RegistryValueKind.MultiString:
                if (element.ValueKind == JsonValueKind.Array)
                {
                    return element
                        .EnumerateArray()
                        .Select(x => x.GetString() ?? string.Empty)
                        .ToArray();
                }

                return new[]
                {
                    element.ToString()
                };

            case RegistryValueKind.None:
                return element.ToString();

            default:
                return element.ToString();
        }
    }
}