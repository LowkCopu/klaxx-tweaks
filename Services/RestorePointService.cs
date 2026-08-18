using System.Management;

namespace KlaxTweaker.Services;

public static class RestorePointService
{
    public static bool Create(string description)
    {
        try
        {
            using var managementClass = new ManagementClass(
                @"root\default",
                "SystemRestore",
                null);

            managementClass.InvokeMethod(
                "CreateRestorePoint",
                new object[]
                {
                    description,
                    100,
                    7
                });

            Logger.Write(
                $"Restore point created: {description}");

            return true;
        }
        catch (Exception ex)
        {
            Logger.Write(
                $"Restore point failed: {ex.Message}");

            return false;
        }
    }
}