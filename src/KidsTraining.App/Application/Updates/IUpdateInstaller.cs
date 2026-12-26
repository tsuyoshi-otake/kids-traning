using KidsTraining.App.Domain.Updates;

namespace KidsTraining.App.Application.Updates;

internal interface IUpdateInstaller
{
    // Preparation may be canceled. The returned action synchronously starts the installer.
    Task<Action> PrepareAsync(ReleaseAsset asset, Version releaseVersion, CancellationToken cancellationToken);
}
