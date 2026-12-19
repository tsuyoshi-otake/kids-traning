using System.Text;
using KidsTraining.App.Application.ParentControl;
using KidsTraining.App.Infrastructure.Settings;

namespace KidsTraining.ArchitectureTests;

internal static class WindowsOpenAiSettingsStoreTests
{
    public static void Run()
    {
        var directory = Directory.CreateTempSubdirectory("KidsTraining.OpenAiSettings-");
        var path = Path.Combine(directory.FullName, "isolated", "settings.bin");
        var store = new WindowsOpenAiSettingsStore(path);
        try
        {
            store.Delete();
            Assert(store.Read() is null, "A new store returned a key.");

            var first = Guid.NewGuid().ToString("N");
            var other = new WindowsOpenAiSettingsStore(path);
            var old = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new
            {
                ApiKey = first, UseHints = true, UseSpeech = true, UseVoiceQuestions = true
            });
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, System.Security.Cryptography.ProtectedData.Protect(old,
                "KidsTraining.OpenAI.Settings.v1"u8.ToArray(), System.Security.Cryptography.DataProtectionScope.CurrentUser));
            Assert(store.Read() is { UseHints: true, UseSpeech: true, UseFreeQuestions: false, UseWebSearch: false } legacy &&
                legacy.ApiKey == first, "Preset-question consent must not enable free text on upgrade.");
            foreach (var (hints, speech) in new[] { (false, false), (true, true), (false, true), (true, false) })
            {
                var settings = new OpenAiSettings(first, hints, speech, true, !speech);
                Assert(settings.ToString()?.Contains(first) != true, "The settings text reveals the key.");
                store.Save(settings);
                var read = other.Read();
                Assert(read is not null && read.ApiKey == first && read.UseHints == hints && read.UseSpeech == speech &&
                    read.UseFreeQuestions == hints && read.UseWebSearch == (hints && !speech),
                    "A fresh instance failed to read the independent choices with their key.");
            }
            var encrypted = File.ReadAllBytes(path);
            Assert(encrypted.AsSpan().IndexOf(Encoding.UTF8.GetBytes(first)) < 0, "The key was written in plaintext.");

            foreach (var invalid in new[] { "", "a b", "a\r\nb", "あ", new string('x', 4097) })
                Expect<ArgumentException>(() => store.Save(new OpenAiSettings(invalid, false, true)));
            using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                Expect<IOException>(() => store.Read());
                Expect<IOException>(() => store.Save(new OpenAiSettings(Guid.NewGuid().ToString("N"), false, true)));
                Expect<IOException>(store.Delete);
            }
            Assert(store.Read() is { UseHints: true, UseSpeech: false } saved && saved.ApiKey == first,
                "A failed operation replaced the prior settings.");
            Assert(Directory.GetFiles(Path.GetDirectoryName(path)!).Length == 1, "Temporary key file leaked.");

            encrypted[0] ^= 1;
            File.WriteAllBytes(path, encrypted);
            Expect<IOException>(() => store.Read());
            var replacement = new string('~', 4096);
            store.Save(new OpenAiSettings(replacement, false, true));
            Assert(other.Read() is { UseHints: false, UseSpeech: true } replaced && replaced.ApiKey == replacement,
                "Could not replace corrupt settings.");
            store.Delete();
            other.Delete();
            Assert(store.Read() is null && !File.Exists(path), "Deletion left a saved key.");
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private static void Expect<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new InvalidOperationException($"Expected {typeof(T).Name}.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
