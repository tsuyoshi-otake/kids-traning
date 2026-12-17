using System.Runtime.InteropServices;
using System.Media;
using KidsTraining.App.Application.ParentControl;
using KidsTraining.App.Infrastructure.Learning;

namespace KidsTraining.App.Presentation.WinForms;

// Called on the form's STA. Only the current request may notify the page.
// SAPI speaks asynchronously, so cancelling never waits for a sentence to end.
internal sealed class WindowsQuestionSpeech(IOpenAiSettingsStore? settings = null) : IDisposable
{
    internal const string Prefix = "kidsTraining.read:";
    internal const string AiPrefix = "kidsTraining.readAi:";
    private readonly OpenAiReadingClient reading = new();
    private (string Text, byte[] Audio)? cached;
    private const int AsyncPlainText = 1 | 2 | 16; // async, purge, not XML
    private object? voice;
    private sealed record Playback(int Id, CancellationTokenSource Cancellation);
    private Playback? active;

    internal static bool TryParse(string message, out int id, out string text)
    {
        id = 0;
        text = "";
        var prefix = message.StartsWith(AiPrefix, StringComparison.Ordinal) ? AiPrefix : Prefix;
        if (!message.StartsWith(prefix, StringComparison.Ordinal)) return false;
        var separator = message.IndexOf(':', prefix.Length);
        if (separator <= prefix.Length ||
            !int.TryParse(message.AsSpan(prefix.Length, separator - prefix.Length), out id) || id <= 0)
            return false;
        text = message[(separator + 1)..];
        return true;
    }

    internal async Task<bool?> HandleAsync(int id, string text, bool useAi = false)
    {
        if (text.Length == 0)
        {
            if (active?.Id == id) Stop();
            return null;
        }
        Stop();
        if (text.Length > 2048 || text.Contains('\0')) return false;
        using var stop = new CancellationTokenSource();
        var request = active = new Playback(id, stop);
        try
        {
            if (useAi && await TryReadOnline(text, stop.Token)) return true;
            if (active != request) return null;
            voice ??= CreateVoice();
            if (voice is null) return false;
            dynamic speaker = voice;
            speaker.Speak(text, AsyncPlainText);
            var deadline = Environment.TickCount64 + 45000;
            while (Environment.TickCount64 < deadline)
            {
                await Task.Delay(100);
                if (!ReferenceEquals(active, request)) return null;
                if (speaker.WaitUntilDone(0))
                {
                    return true;
                }
            }
            Stop();
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { return null; }
        catch (Exception ex) when (IsSpeechFailure(ex))
        {
            if (active == request) Stop();
        }
        finally { if (active == request) active = null; }
        return false;
    }

    private async Task<bool> TryReadOnline(string text, CancellationToken token)
    {
        try
        {
            if (settings?.Read() is not { UseSpeech: true } current) return false;
            var audio = cached is { } last && last.Text == text ? last.Audio :
                await reading.SynthesizeAsync(current.ApiKey, text, token);
            token.ThrowIfCancellationRequested();
            if (audio is null) return false;
            cached = (text, audio);
            using var wave = CreateWave(audio);
            using var player = new SoundPlayer(wave);
            player.Play();
            try { await Task.Delay(TimeSpan.FromSeconds(audio.Length / 48000d), token); }
            finally { if (token.IsCancellationRequested) player.Stop(); }
            return true;
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or
            System.ComponentModel.Win32Exception or TimeoutException)
        {
            return false;
        }
    }

    // Realtime supplies mono, signed 16-bit little-endian PCM at 24 kHz.
    internal static MemoryStream CreateWave(byte[] audio)
    {
        var wave = new MemoryStream(44 + audio.Length);
        using var writer = new BinaryWriter(wave, System.Text.Encoding.UTF8, leaveOpen: true);
        writer.Write("RIFF"u8);
        writer.Write(36 + audio.Length);
        writer.Write("WAVEfmt "u8);
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(24000);
        writer.Write(48000);
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write("data"u8);
        writer.Write(audio.Length);
        writer.Write(audio);
        wave.Position = 0;
        return wave;
    }

    private static bool IsSpeechFailure(Exception ex) =>
        ex is COMException or InvalidCastException or System.Reflection.TargetInvocationException
            or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException;

    private static object? CreateVoice()
    {
        var type = Type.GetTypeFromProgID("SAPI.SpVoice");
        if (type is null || Activator.CreateInstance(type) is not { } instance) return null;
        try
        {
            dynamic speaker = instance;
            dynamic japanese = speaker.GetVoices("Language=411");
            if (japanese.Count > 0)
            {
                speaker.Voice = japanese.Item(0);
                speaker.Rate = -1;
                return instance;
            }
        }
        catch
        {
            Marshal.ReleaseComObject(instance);
            throw;
        }
        Marshal.ReleaseComObject(instance);
        return null;
    }

    internal void Stop()
    {
        if (active is not { } request) return;
        active = null;
        request.Cancellation.Cancel();
        if (voice is null) return;
        try { ((dynamic)voice!).Speak("", AsyncPlainText); }
        catch (Exception ex) when (IsSpeechFailure(ex)) { /* The audio device may already be gone. */ }
    }

    public void Dispose()
    {
        Stop();
        cached = null;
        if (voice is not null) Marshal.ReleaseComObject(voice);
        voice = null;
    }
}
