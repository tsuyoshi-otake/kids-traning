using Microsoft.Win32;

namespace KidsTraining.App.Presentation.WinForms;

// The tray calls this on its UI thread. Lock and disconnect can arrive in either
// order during a user switch. Do not launch until both conditions are clear.
internal sealed class SessionTrainingLaunch
{
    private bool locked;
    private bool disconnected;
    private int attempts;

    public int? DelayMilliseconds { get; private set; }

    public void Request()
    {
        if (!locked && !disconnected && DelayMilliseconds is null)
        {
            attempts = 0;
            DelayMilliseconds = 1000;
        }
    }

    public void Cancel() => DelayMilliseconds = null;

    public void SessionChanged(SessionSwitchReason reason)
    {
        switch (reason)
        {
            case SessionSwitchReason.SessionLock:
                locked = true;
                Cancel();
                return;
            case SessionSwitchReason.ConsoleDisconnect:
            case SessionSwitchReason.RemoteDisconnect:
            case SessionSwitchReason.SessionLogoff:
                disconnected = true;
                Cancel();
                return;
            case SessionSwitchReason.SessionUnlock:
                locked = false;
                break;
            case SessionSwitchReason.ConsoleConnect:
            case SessionSwitchReason.RemoteConnect:
                disconnected = false;
                break;
            case SessionSwitchReason.SessionLogon:
                locked = disconnected = false;
                break;
            default:
                return;
        }

        Request();
    }

    // False means the bounded retry budget was exhausted. A new login or
    // unlock gets a fresh budget. An intervening manual start consumes it.
    public bool TryLaunch(Func<bool> showTraining)
    {
        if (DelayMilliseconds is null)
        {
            return true;
        }

        attempts++;
        if (showTraining() || DelayMilliseconds is null)
        {
            Cancel();
            return true;
        }

        if (attempts >= 3)
        {
            Cancel();
            return false;
        }

        DelayMilliseconds = (1000 << attempts) + Random.Shared.Next(500);
        return true;
    }
}
