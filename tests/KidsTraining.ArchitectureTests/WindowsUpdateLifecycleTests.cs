using KidsTraining.App.Application.Updates;
using KidsTraining.App.Domain.Updates;
using KidsTraining.App.Presentation.WinForms;

namespace KidsTraining.ArchitectureTests;

internal static class WindowsUpdateLifecycleTests
{
    private static readonly ReleaseInfo Latest = new("v2.0.0", false, false,
        [new ReleaseAsset("KidsTraining.msi", "https://example.invalid/KidsTraining.msi")]);

    public static void Run()
    {
        TrainingCancelsReleaseLookup().WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
        TrainingCancelsInstallerPreparation().WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
        HandoffBlocksTrainingAndRecoversOnFailure().WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
    }

    private static async Task TrainingCancelsReleaseLookup()
    {
        var releaseResponse = new TaskCompletionSource<ReleaseInfo?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseClient = new StubReleaseClient(releaseResponse.Task);
        var installer = new StubInstaller();
        var lifecycle = CreateLifecycle(releaseClient, installer);

        var check = lifecycle.CheckAsync();
        Assert(lifecycle.IsUpdating && !check.IsCompleted, "Release lookup did not remain pending.");
        Assert((await lifecycle.CheckAsync()).Status == UpdateCheckStatus.Cancelled && releaseClient.CallCount == 1,
            "A second release lookup was started while one was pending.");
        Assert(lifecycle.TryBeginTraining() && releaseClient.LastToken.IsCancellationRequested,
            "Learning did not cancel the pending release lookup.");

        // Return a late reply even though the client was asked to cancel.
        releaseResponse.SetResult(Latest);
        Assert((await check).Status == UpdateCheckStatus.Cancelled && installer.PrepareCount == 0,
            "A late release reply started installer preparation after learning started.");
        Assert(!lifecycle.IsUpdating && lifecycle.TryBeginTraining(), "The canceled lookup did not return to idle.");
        Assert((await lifecycle.CheckAsync()).Status == UpdateCheckStatus.UpdateStarted && installer.PrepareCount == 1,
            "A fresh update check could not proceed after cancellation.");
    }

    private static async Task TrainingCancelsInstallerPreparation()
    {
        var preparedInstaller = new TaskCompletionSource<Action>(TaskCreationOptions.RunContinuationsAsynchronously);
        var startCount = 0;
        var installer = new StubInstaller { Prepare = () => preparedInstaller.Task };
        var lifecycle = CreateLifecycle(new StubReleaseClient(Task.FromResult<ReleaseInfo?>(Latest)), installer);

        var check = lifecycle.CheckAsync();
        Assert(installer.PrepareCount == 1 && !check.IsCompleted, "Installer preparation did not remain pending.");
        Assert(lifecycle.TryBeginTraining() && installer.LastToken.IsCancellationRequested,
            "Learning did not cancel installer preparation.");

        // Complete the preparation anyway to exercise the final cancellation check.
        preparedInstaller.SetResult(() => startCount++);
        Assert((await check).Status == UpdateCheckStatus.Cancelled && startCount == 0,
            "An installer started after learning interrupted preparation.");
        Assert(!lifecycle.IsUpdating && lifecycle.TryBeginTraining(), "Canceled preparation did not return to idle.");
    }

    private static async Task HandoffBlocksTrainingAndRecoversOnFailure()
    {
        var installer = new StubInstaller();
        var lifecycle = CreateLifecycle(new StubReleaseClient(Task.FromResult<ReleaseInfo?>(Latest)), installer);
        var trainingAllowedDuringHandoff = true;
        var startCount = 0;
        installer.Prepare = () => Task.FromResult<Action>(() =>
        {
            startCount++;
            trainingAllowedDuringHandoff = lifecycle.TryBeginTraining();
            throw new IOException("Simulated update runner launch failure.");
        });

        var failed = await lifecycle.CheckAsync();
        Assert(failed.Status == UpdateCheckStatus.Failed && startCount == 1 && !trainingAllowedDuringHandoff,
            "Learning was allowed during update handoff or the launch failure was lost.");
        Assert(!lifecycle.IsUpdating && lifecycle.TryBeginTraining(), "Failed handoff did not return to idle.");

        installer.Prepare = () => Task.FromResult<Action>(() =>
        {
            startCount++;
            trainingAllowedDuringHandoff = lifecycle.TryBeginTraining();
        });
        Assert((await lifecycle.CheckAsync()).Status == UpdateCheckStatus.UpdateStarted && startCount == 2 &&
            !trainingAllowedDuringHandoff && !lifecycle.TryBeginTraining(),
            "Successful update handoff did not keep learning blocked until tray exit.");
    }

    private static TrayUpdateLifecycle CreateLifecycle(IReleaseClient releaseClient, IUpdateInstaller installer) =>
        new(new UpdateService(new Version(1, 0, 0, 0), releaseClient, installer), CancellationToken.None);

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private sealed class StubReleaseClient(Task<ReleaseInfo?> response) : IReleaseClient
    {
        public int CallCount { get; private set; }
        public CancellationToken LastToken { get; private set; }

        public Task<ReleaseInfo?> GetLatestAsync(CancellationToken cancellationToken)
        {
            CallCount++;
            LastToken = cancellationToken;
            return response;
        }
    }

    private sealed class StubInstaller : IUpdateInstaller
    {
        public Func<Task<Action>> Prepare { get; set; } = static () => Task.FromResult<Action>(static () => { });
        public int PrepareCount { get; private set; }
        public CancellationToken LastToken { get; private set; }

        public Task<Action> PrepareAsync(ReleaseAsset asset, Version releaseVersion, CancellationToken cancellationToken)
        {
            PrepareCount++;
            LastToken = cancellationToken;
            return Prepare();
        }
    }
}
