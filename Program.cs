using System.Diagnostics;
using System.Security.Principal;

namespace KlaxTweaker;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Bypass admin check for development
        // For production, uncomment the admin check
        /*
        if (!IsAdministrator())
        {
            RestartAsAdministrator();
            return;
        }
        */

        Application.Run(new MainForm());
    }

    private static bool IsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);

        return principal.IsInRole(
            WindowsBuiltInRole.Administrator);
    }

    private static void RestartAsAdministrator()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = Application.ExecutablePath,
                UseShellExecute = true,
                Verb = "runas"
            });
        }
        catch
        {
            MessageBox.Show(
                "KLAX TWEAKER requires administrator privileges.",
                "KLAX TWEAKER",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}