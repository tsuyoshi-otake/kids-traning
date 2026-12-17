using System.Runtime.InteropServices;

namespace KidsTraining.App.Presentation.WinForms;

// Call and dispose on the form's STA. The in-process recognizer is private to
// one question. It never starts or changes Windows' shared voice recognizer.
internal sealed class WindowsQuestionListener : IDisposable
{
    private readonly object? audioInputStream;
    private Dictation? active;
    private bool disposed;

    internal WindowsQuestionListener() { }

    // An explicit SAPI stream (e.g. synthetic speech) never falls back to a microphone.
    internal WindowsQuestionListener(object audioInputStream) =>
        this.audioInputStream = audioInputStream ?? throw new ArgumentNullException(nameof(audioInputStream));

    internal async Task<string?> ListenAsync(CancellationToken cancellation, bool numbersOnly = false)
    {
        cancellation.ThrowIfCancellationRequested();
        if (disposed || active is not null) return null;
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        deadline.CancelAfter(TimeSpan.FromSeconds(12));
        using var dictation = new Dictation();
        active = dictation;
        try
        {
            var text = await dictation.Start(audioInputStream, numbersOnly, deadline.Token).WaitAsync(deadline.Token);
            cancellation.ThrowIfCancellationRequested();
            return disposed || deadline.IsCancellationRequested ? null : text;
        }
        catch (OperationCanceledException) when (!cancellation.IsCancellationRequested) { return null; }
        catch (Exception ex) when (DeviceFailure(ex)) { return null; }
        finally { active = null; }
    }

    public void Dispose()
    {
        disposed = true;
        active?.Dispose();
    }

    private static bool DeviceFailure(Exception ex) =>
        ex is COMException or InvalidComObjectException or InvalidCastException or UnauthorizedAccessException
            or System.Reflection.TargetInvocationException or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException;

    private sealed class Dictation : IDisposable
    {
        // _ISpeechRecoContextEvents, from the Windows SDK's sapiaut.idl.
        private static readonly Guid Events = new("7B8FCB42-0E9D-4F00-A048-7B04D6179D3D");
        private const int EndStream = 2, Recognition = 7, FalseRecognition = 11;
        private const int EventMask = 1 | (1 << 4) | (1 << 9);
        private const int Active = 1, InactiveWithPurge = 3;

        // A completion belongs only to this capture. Never tear down a COM
        // connection from inside the callback that is using it.
        private readonly TaskCompletionSource<string?> completion =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly Stack<object> objects = new();
        private object? recognizer;
        private object? context;

        private bool numbersOnly;

        internal Task<string?> Start(object? stream, bool numbersOnly, CancellationToken cancellation)
        {
            this.numbersOnly = numbersOnly;
            var type = Type.GetTypeFromProgID("SAPI.SpInprocRecognizer");
            if (type is null || Activator.CreateInstance(type) is not { } instance) return Task.FromResult<string?>(null);
            recognizer = Own(instance);
            dynamic engine = recognizer;
            dynamic japanese = Own(engine.GetRecognizers("Language=411", ""));
            if (japanese.Count == 0) return Task.FromResult<string?>(null);
            engine.Recognizer = Own(japanese.Item(0));
            cancellation.ThrowIfCancellationRequested();
            if (stream is not null)
                engine.AudioInputStream = stream;
            else
            {
                dynamic inputs = Own(engine.GetAudioInputs("", ""));
                if (inputs.Count == 0) return Task.FromResult<string?>(null);
                engine.AudioInput = Own(inputs.Item(0));
            }

            context = Own(engine.CreateRecoContext());
            dynamic source = context;
            source.EventInterests = EventMask;
            ComEventsHelper.Combine(context, Events, Recognition, (Action<int, object, int, object>)Recognized);
            ComEventsHelper.Combine(context, Events, FalseRecognition, (Action<int, object, object>)Rejected);
            ComEventsHelper.Combine(context, Events, EndStream, (Action<int, object, bool>)Ended);
            dynamic grammar = Own(source.CreateGrammar(1));
            if (numbersOnly)
            {
                // Isolate short numeric replies from Japanese dictation. The
                // grammar is identical for every problem, including wrong answers.
                const int TopLevelDynamic = 1 | (1 << 5), Lexical = 1;
                dynamic rules = Own(grammar.Rules);
                dynamic rule = Own(rules.Add("numbers", TopLevelDynamic, 1));
                dynamic start = Own(rule.InitialState);
                foreach (var phrase in NumberWords.Value.Keys)
                {
                    cancellation.ThrowIfCancellationRequested();
                    start.AddWordTransition(null, phrase, " ", Lexical);
                }
                rules.Commit();
                cancellation.ThrowIfCancellationRequested();
                grammar.CmdSetRuleState("numbers", Active);
            }
            else
            {
                grammar.DictationLoad("", 0);
                cancellation.ThrowIfCancellationRequested();
                grammar.DictationSetState(Active);
            }
            return completion.Task;
        }

        private static readonly Lazy<Dictionary<string, string>> NumberWords = new(() =>
        {
            string[] digits = ["", "いち", "に", "さん", "よん", "ご", "ろく", "なな", "はち", "きゅう"];
            var words = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var n = 0; n < 100; n++)
            {
                int tens = n / 10, ones = n % 10;
                var ten = tens == 0 ? "" : (tens == 1 ? "" : digits[tens]) + "じゅう";
                var reading = n == 0 ? "ぜろ" : ten + digits[ones];
                var pieces = ones switch
                {
                    1 => ten + "いっこ", 6 => ten + "ろっこ", 8 => ten + "はっこ",
                    0 when n > 0 => ten[..^1] + "っこ", _ => reading + "こ"
                };
                var value = n.ToString(System.Globalization.CultureInfo.InvariantCulture);
                words[reading] = words[reading + "です"] = value;
                words[pieces] = words[pieces + "です"] = value + "こ";
            }
            return words;
        });

        private object Own(object value)
        {
            objects.Push(value);
            return value;
        }

        private void Recognized(int number, object position, int flags, object result)
        {
            if (completion.Task.IsCompleted) return;
            try
            {
                dynamic phrase = Own(((dynamic)result).PhraseInfo);
                string text = phrase.GetText(0, -1, true);
                if (numbersOnly)
                {
                    completion.TrySetResult(NumberWords.Value.GetValueOrDefault(text.Trim()));
                    return;
                }
                completion.TrySetResult(string.IsNullOrWhiteSpace(text) ? null : text.Trim());
            }
            catch (Exception ex) when (DeviceFailure(ex)) { completion.TrySetResult(null); }
        }

        private void Rejected(int number, object position, object result) => completion.TrySetResult(null);
        private void Ended(int number, object position, bool released) => completion.TrySetResult(null);

        public void Dispose()
        {
            completion.TrySetResult(null);
            if (recognizer is { } engine) Cleanup(() => ((dynamic)engine).State = InactiveWithPurge);
            recognizer = null;
            if (context is { } source)
            {
                Cleanup(() => ComEventsHelper.Remove(source, Events, Recognition, (Action<int, object, int, object>)Recognized));
                Cleanup(() => ComEventsHelper.Remove(source, Events, FalseRecognition, (Action<int, object, object>)Rejected));
                Cleanup(() => ComEventsHelper.Remove(source, Events, EndStream, (Action<int, object, bool>)Ended));
                context = null;
            }
            while (objects.TryPop(out var item)) Cleanup(() => Marshal.ReleaseComObject(item));
        }

        private static void Cleanup(Action release)
        {
            try { release(); }
            catch (Exception ex) when (DeviceFailure(ex)) { /* Continue releasing resources if the device is gone. */ }
        }
    }
}
