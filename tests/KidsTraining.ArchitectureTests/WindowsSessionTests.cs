using KidsTraining.App.Infrastructure.Lifecycle;
using KidsTraining.App.Presentation.WinForms;
using Microsoft.Win32;
using System.Windows.Forms;

namespace KidsTraining.ArchitectureTests;

internal static class WindowsSessionTests
{
    public static void LoginCommandAndSignOut()
    {
        const string folder = @"C:\Example User\AppData\Local\KidsTraining";
        var executable = Path.Combine(folder, "KidsTraining.App.exe");
        Assert(LoginStartup.InstalledCommand(executable, folder) == $"\"{executable}\" --auto-training",
            "A spaced install path must open fullscreen learning at every sign-in.");
        Assert(LoginStartup.InstalledCommand(null, folder) is null &&
            LoginStartup.InstalledCommand(@"D:\Build\KidsTraining.App.exe", folder) is null &&
            LoginStartup.InstalledCommand(Path.Combine(folder, "KidsTraining.UpdateRunner.exe"), folder) is null,
            "A development build or update helper offered to replace the installed login command.");

        foreach (var reason in Enum.GetValues<CloseReason>())
        {
            Assert(TrainingForm.ShouldBlockClose(false, reason) == (reason != CloseReason.WindowsShutDown),
                $"Only OS session shutdown may close a locked form: {reason}");
            Assert(!TrainingForm.ShouldBlockClose(true, reason), $"Approved closure blocked: {reason}");
        }
        Assert(TrainingForm.ShouldBlockClose(false, CloseReason.UserClosing),
            "A cancelled sign-out must not unlock the training window.");
    }

    public static void ReconnectAndUnlock()
    {
        var launch = new SessionTrainingLaunch();
        int opens = 0;
        bool Open() { opens++; return true; }

        launch.SessionChanged(SessionSwitchReason.SessionRemoteControl);
        Assert(launch.DelayMilliseconds is null, "A control change started training.");
        launch.Request();
        launch.SessionChanged(SessionSwitchReason.SessionLogon);
        launch.SessionChanged(SessionSwitchReason.ConsoleConnect);
        Assert(launch.DelayMilliseconds == 1000 && launch.TryLaunch(Open) && launch.TryLaunch(Open) && opens == 1,
            "Startup and connection notifications opened multiple windows.");

        launch.SessionChanged(SessionSwitchReason.SessionLock);
        launch.SessionChanged(SessionSwitchReason.ConsoleDisconnect);
        launch.SessionChanged(SessionSwitchReason.ConsoleConnect);
        Assert(launch.DelayMilliseconds is null, "Switching to a locked session started training behind the lock screen.");
        launch.SessionChanged(SessionSwitchReason.SessionUnlock);
        launch.SessionChanged(SessionSwitchReason.SessionUnlock);
        Assert(launch.TryLaunch(Open) && opens == 2, "The returning user did not get exactly one launch.");

        launch.SessionChanged(SessionSwitchReason.RemoteDisconnect);
        launch.SessionChanged(SessionSwitchReason.SessionLock);
        launch.SessionChanged(SessionSwitchReason.SessionUnlock);
        Assert(launch.DelayMilliseconds is null, "Unlock while disconnected opened a window.");
        launch.SessionChanged(SessionSwitchReason.RemoteConnect);
        Assert(launch.TryLaunch(Open) && opens == 3, "An unlocked reconnect did not request training.");

        launch.SessionChanged(SessionSwitchReason.ConsoleDisconnect);
        launch.SessionChanged(SessionSwitchReason.ConsoleConnect);
        Assert(launch.TryLaunch(Open) && opens == 4, "A console switch without a lock was missed.");
        launch.SessionChanged(SessionSwitchReason.SessionLock);
        launch.SessionChanged(SessionSwitchReason.SessionUnlock);
        launch.Cancel();
        Assert(launch.TryLaunch(Open) && opens == 4, "A parent stop was undone by a pending timer.");
        launch.Request();
        launch.SessionChanged(SessionSwitchReason.SessionLogoff);
        Assert(launch.TryLaunch(Open) && opens == 4, "A pending timer fired during sign-out.");
        launch.SessionChanged(SessionSwitchReason.SessionLogon);
        Assert(launch.TryLaunch(Open) && opens == 5, "A subsequent sign-in was ignored.");
    }

    public static void RetryAndCancellation()
    {
        var launch = new SessionTrainingLaunch();
        int attempts = 0;
        bool Fail() { attempts++; return false; }

        launch.Request();
        Assert(launch.TryLaunch(Fail) && launch.DelayMilliseconds is >= 2000 and < 2500, "Missing first backoff.");
        launch.SessionChanged(SessionSwitchReason.SessionUnlock);
        Assert(launch.TryLaunch(Fail) && launch.DelayMilliseconds is >= 4000 and < 4500, "Duplicate notice reset the retry budget.");
        Assert(!launch.TryLaunch(Fail) && launch.DelayMilliseconds is null, "The third failure must terminate the launch.");
        Assert(launch.TryLaunch(Fail) && attempts == 3, "An exhausted startup kept retrying.");

        launch.SessionChanged(SessionSwitchReason.SessionUnlock);
        Assert(launch.TryLaunch(Fail) && launch.DelayMilliseconds is >= 2000 and < 2500, "A fresh unlock did not reset the retry budget.");
        launch.SessionChanged(SessionSwitchReason.SessionLock);
        Assert(launch.TryLaunch(Fail) && attempts == 4, "The retry fired while locked.");
        launch.SessionChanged(SessionSwitchReason.SessionUnlock);
        Assert(launch.TryLaunch(() => true) && launch.DelayMilliseconds is null, "Successful launch left a retry queued.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
