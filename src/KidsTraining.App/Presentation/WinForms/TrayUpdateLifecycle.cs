using KidsTraining.App.Application.Updates;
using KidsTraining.App.Domain.Updates;

namespace KidsTraining.App.Presentation.WinForms;

// The tray calls this on its UI thread. Once the handoff is reserved, the
// installer starts synchronously and the tray exits on the successful result.
internal sealed class TrayUpdateLifecycle(UpdateService updateService, CancellationToken lifetime)
{
    private CancellationTokenSource? checkCancellation;
    private bool handingOffInstallation;

    public bool IsUpdating => checkCancellation is not null || handingOffInstallation;

    public bool TryBeginTraining()
    {
        if (handingOffInstallation || lifetime.IsCancellationRequested)
        {
            return false;
        }

        checkCancellation?.Cancel();
        return true;
    }

    public async Task<UpdateCheckResult> CheckAsync()
    {
        if (IsUpdating || lifetime.IsCancellationRequested)
        {
            return UpdateCheckResult.Cancelled("An update check cannot start now.");
        }

        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(lifetime);
        checkCancellation = cancellation;
        var updateStarted = false;
        try
        {
            var result = await updateService.CheckAndInstallLatestAsync(
                TryBeginInstallationHandoff, cancellation.Token).ConfigureAwait(true);
            updateStarted = result.Status == UpdateCheckStatus.UpdateStarted;
            return result;
        }
        finally
        {
            checkCancellation = null;
            handingOffInstallation = updateStarted;
        }
    }

    private bool TryBeginInstallationHandoff()
    {
        if (checkCancellation is not { IsCancellationRequested: false })
        {
            return false;
        }

        handingOffInstallation = true;
        return true;
    }
}
