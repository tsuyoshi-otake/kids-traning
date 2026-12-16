using Microsoft.Win32;

namespace KidsTraining.App.Infrastructure.Lifecycle;

// Only the MSI installation belongs in Run. A build, updater or portable copy
// must never take over the installed user's login command.
internal static class LoginStartup
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    internal static string? InstalledCommand(string? processPath, string installDirectory)
    {
        var installed = Path.Combine(installDirectory, "KidsTraining.App.exe");
        if (!string.Equals(processPath, installed, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var command = $"\"{installed}\" --auto-training";
        return command.Length <= 260 ? command : null;
    }

    public static string? CurrentCommand() =>
        InstalledCommand(Environment.ProcessPath, AppPaths.LocalAppDataRoot);

    public static bool IsRegistered(string command)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        return string.Equals(key?.GetValue(AppPaths.AppName) as string, command, StringComparison.OrdinalIgnoreCase);
    }

    // Called only by a user-confirmed repair. Windows owns the enabled/disabled
    // preference separately and it must not be reset by this application.
    public static void Repair()
    {
        var command = CurrentCommand() ?? throw new InvalidOperationException("Not running the installed application.");
        using (var key = Registry.CurrentUser.CreateSubKey(RunKey))
        {
            key.SetValue(AppPaths.AppName, command, RegistryValueKind.String);
        }

        if (!IsRegistered(command))
        {
            throw new IOException("Login startup registration could not be verified.");
        }
    }
}
