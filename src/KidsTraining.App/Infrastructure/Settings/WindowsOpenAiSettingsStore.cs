using System.Security.Cryptography;
using System.Text.Json;
using KidsTraining.App.Application.ParentControl;

namespace KidsTraining.App.Infrastructure.Settings;

internal sealed class WindowsOpenAiSettingsStore : IOpenAiSettingsStore
{
    // Bind the DPAPI blob to this purpose as well as the signed-in Windows user.
    private static readonly byte[] Purpose = "KidsTraining.OpenAI.Settings.v1"u8.ToArray();
    private static readonly JsonSerializerOptions JsonOptions = new() { RespectRequiredConstructorParameters = true };
    private readonly string path;

    public WindowsOpenAiSettingsStore() : this(Path.Combine(AppPaths.LocalAppDataRoot, "openai-settings.bin"))
    {
    }

    internal WindowsOpenAiSettingsStore(string path) => this.path = Path.GetFullPath(path);

    public OpenAiSettings? Read()
    {
        try
        {
            using var file = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            var size = file.Length;
            if (size is <= 0 or > 65536)
                throw new IOException("Invalid protected OpenAI settings size.");

            var encrypted = new byte[size];
            file.ReadExactly(encrypted);
            var bytes = ProtectedData.Unprotect(encrypted, Purpose, DataProtectionScope.CurrentUser);
            try
            {
                var settings = JsonSerializer.Deserialize<OpenAiSettings>(bytes, JsonOptions);
                if (settings is null || !IsValid(settings.ApiKey))
                    throw new IOException("Invalid protected OpenAI settings.");
                return settings;
            }
            finally
            {
                CryptographicOperations.ZeroMemory(bytes);
            }
        }
        catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
        catch (Exception e) when (e is CryptographicException or UnauthorizedAccessException or JsonException)
        {
            throw new IOException("Unable to read the protected OpenAI settings.", e);
        }
    }

    public void Save(OpenAiSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (!IsValid(settings.ApiKey))
            throw new ArgumentException("The API key must contain 1 to 4096 printable ASCII characters without spaces.", nameof(settings));

        var bytes = JsonSerializer.SerializeToUtf8Bytes(settings, JsonOptions);
        try
        {
            var encrypted = ProtectedData.Protect(bytes, Purpose, DataProtectionScope.CurrentUser);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var temporary = path + "." + Path.GetRandomFileName();
            try
            {
                File.WriteAllBytes(temporary, encrypted);
                File.Move(temporary, path, overwrite: true);
            }
            finally
            {
                File.Delete(temporary);
            }
        }
        catch (Exception e) when (e is CryptographicException or UnauthorizedAccessException)
        {
            throw new IOException("Unable to protect the OpenAI settings.", e);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(bytes);
        }
    }

    public void Delete()
    {
        try
        {
            File.Delete(path);
        }
        catch (DirectoryNotFoundException)
        {
            // A parent may disable OpenAI before the first save.
        }
        catch (UnauthorizedAccessException e)
        {
            throw new IOException("Unable to delete the protected OpenAI settings.", e);
        }
    }

    private static bool IsValid(string? key) =>
        key is { Length: > 0 and <= 4096 } && !key.AsSpan().ContainsAnyExceptInRange('!', '~');
}
