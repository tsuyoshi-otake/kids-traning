using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using KidsTraining.App.Application.Learning;
using KidsTraining.App.Application.ParentControl;

namespace KidsTraining.App.Infrastructure.Learning;

internal sealed class FileLearningPagePreparer(
    LearningPageBuilder pageBuilder,
    IParentPinProvider parentPinProvider,
    IUserProfileNameProvider profileNameProvider,
    LearningPagePreparationPaths? paths = null) : ILearningPagePreparer
{
    private const int CacheSchemaVersion = 1;
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);
    private readonly object prepareGate = new();
    private readonly LearningPagePreparationPaths paths = paths ?? LearningPagePreparationPaths.Default;

    public LearningPagePreparationResult Prepare()
    {
        lock (prepareGate)
        {
            try
            {
                if (!File.Exists(paths.HtmlTemplatePath))
                {
                    return LearningPagePreparationResult.Failed(
                        $"Learning HTML template was not found: {paths.HtmlTemplatePath}");
                }

                if (!File.Exists(paths.LearningAppDefinitionPath))
                {
                    return LearningPagePreparationResult.Failed(
                        $"Learning app definition was not found: {paths.LearningAppDefinitionPath}");
                }

                var htmlTemplate = File.ReadAllText(paths.HtmlTemplatePath);
                var appDefinition = File.ReadAllText(paths.LearningAppDefinitionPath);
                var profileName = profileNameProvider.GetProfileName();
                var parentPin = parentPinProvider.GetCurrentPin();
                var inputHash = ComputeInputHash(htmlTemplate, appDefinition, profileName, parentPin.Value);
                if (IsCacheHit(TryReadManifest(), inputHash))
                {
                    return LearningPagePreparationResult.PreparedFromCache(paths.RuntimeHtmlPath);
                }

                WriteAtomically(
                    paths.RuntimeHtmlPath,
                    pageBuilder.Build(htmlTemplate, appDefinition, profileName, parentPin));
                var manifest = new RuntimeCacheManifest(
                    CacheSchemaVersion,
                    inputHash,
                    ComputeFileHash(paths.RuntimeHtmlPath),
                    new FileInfo(paths.RuntimeHtmlPath).Length,
                    DateTime.UtcNow);
                try
                {
                    WriteAtomically(paths.CacheManifestPath, JsonSerializer.Serialize(manifest));
                }
                catch (Exception exception)
                {
                    UpdateLogger.Error("Could not persist the learning runtime cache manifest", exception);
                }

                return LearningPagePreparationResult.PreparedFresh(paths.RuntimeHtmlPath);
            }
            catch (Exception exception)
            {
                return LearningPagePreparationResult.Failed(exception.Message);
            }
        }
    }

    private static string ComputeInputHash(
        string htmlTemplate,
        string appDefinition,
        string profileName,
        string parentPin)
    {
        string[] values =
        [
            CacheSchemaVersion.ToString(CultureInfo.InvariantCulture),
            typeof(FileLearningPagePreparer).Module.ModuleVersionId.ToString(),
            htmlTemplate,
            appDefinition,
            profileName.Trim(),
            parentPin,
        ];
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var value in values)
        {
            var bytes = Utf8NoBom.GetBytes(value);
            hash.AppendData(BitConverter.GetBytes(bytes.Length));
            hash.AppendData(bytes);
        }

        return Convert.ToHexString(hash.GetHashAndReset());
    }

    private bool IsCacheHit(RuntimeCacheManifest? manifest, string inputHash) =>
        manifest is { SchemaVersion: CacheSchemaVersion } &&
        manifest.InputHash == inputHash &&
        File.Exists(paths.RuntimeHtmlPath) &&
        new FileInfo(paths.RuntimeHtmlPath).Length == manifest.OutputLength &&
        ComputeFileHash(paths.RuntimeHtmlPath) == manifest.OutputHash;

    private static string ComputeFileHash(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    private RuntimeCacheManifest? TryReadManifest()
    {
        try
        {
            return JsonSerializer.Deserialize<RuntimeCacheManifest>(File.ReadAllText(paths.CacheManifestPath));
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static void WriteAtomically(string targetPath, string content)
    {
        var directory = Path.GetDirectoryName(targetPath) ??
            throw new InvalidOperationException($"A parent directory is required: {targetPath}");
        Directory.CreateDirectory(directory);
        var temporaryPath = Path.Combine(directory, $".{Path.GetFileName(targetPath)}.{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllText(temporaryPath, content, Utf8NoBom);
            File.Move(temporaryPath, targetPath, true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private sealed record RuntimeCacheManifest(
        int SchemaVersion,
        string InputHash,
        string OutputHash,
        long OutputLength,
        DateTime GeneratedAtUtc);
}

internal sealed record LearningPagePreparationPaths(
    string HtmlTemplatePath,
    string LearningAppDefinitionPath,
    string RuntimeHtmlPath,
    string CacheManifestPath)
{
    public static LearningPagePreparationPaths Default { get; } = new(
        AppPaths.HtmlTemplatePath,
        AppPaths.LearningAppDefinitionPath,
        AppPaths.RuntimeHtmlPath,
        AppPaths.LearningRuntimeCacheManifestPath);
}
