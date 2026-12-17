using System.Runtime.InteropServices;

namespace KidsTraining.App.Presentation.WinForms;

// Called on the form's STA. Only the current request may notify the page.
// SAPI speaks asynchronously, so cancelling never waits for a sentence to end.
internal sealed class WindowsQuestionSpeech : IDisposable
{
    internal const string Prefix = "kidsTraining.read:";
    private const int AsyncPlainText = 1 | 2 | 16; // async, purge, not XML
    private object? voice;
    private sealed record Playback(int Id);
    private Playback? active;

    internal static bool TryParse(string message, out int id, out string text)
    {
        id = 0;
        text = "";
        if (!message.StartsWith(Prefix, StringComparison.Ordinal)) return false;
        var separator = message.IndexOf(':', Prefix.Length);
        if (separator <= Prefix.Length ||
            !int.TryParse(message.AsSpan(Prefix.Length, separator - Prefix.Length), out id) || id <= 0)
            return false;
        text = message[(separator + 1)..];
        return true;
    }

    internal async Task<bool?> HandleAsync(int id, string text)
    {
        if (text.Length == 0)
        {
            if (active?.Id == id) Stop();
            return null;
        }
        Stop();
        if (text.Length > 2048 || text.Contains('\0')) return false;
        try
        {
            voice ??= CreateVoice();
            if (voice is null) return false;
            var request = active = new Playback(id);
            dynamic speaker = voice;
            speaker.Speak(text, AsyncPlainText);
            var deadline = Environment.TickCount64 + 45000;
            while (Environment.TickCount64 < deadline)
            {
                await Task.Delay(100);
                if (!ReferenceEquals(active, request)) return null;
                if (speaker.WaitUntilDone(0))
                {
                    active = null;
                    return true;
                }
            }
            Stop();
        }
        catch (Exception ex) when (IsSpeechFailure(ex))
        {
            Stop();
        }
        return false;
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
        if (active is null) return;
        active = null;
        try { ((dynamic)voice!).Speak("", AsyncPlainText); }
        catch (Exception ex) when (IsSpeechFailure(ex)) { /* The audio device may already be gone. */ }
    }

    public void Dispose()
    {
        Stop();
        if (voice is not null) Marshal.ReleaseComObject(voice);
        voice = null;
    }
}
