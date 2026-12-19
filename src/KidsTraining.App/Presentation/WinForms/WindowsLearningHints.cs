using System.Text.Json;
using System.Text.Json.Serialization;
using KidsTraining.App.Application.Learning;
using KidsTraining.App.Infrastructure.Learning;

namespace KidsTraining.App.Presentation.WinForms;

// One controller per WebView. Cancellation retires the message before awaiting
// network cleanup so a later navigation never receives the previous reply.
internal sealed class WindowsLearningHints(OpenAiHintClient client, Func<CancellationToken, bool, Task<string?>> listen)
{
    internal const string Prefix = "kidsTraining.hint:";
    private CancellationTokenSource? pending;
    private readonly Queue<string> sources = new();

    // Only links returned to this page by the native client can open the reader.
    internal bool IsSource(string url) => sources.Contains(url) && client.ReadSettings()?.UseWebSearch == true;

    [JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
    private sealed record Request(int Id, int Grade, string Prompt, string? Question = null, bool Listen = false,
        TutorTurn? Tutor = null, bool NumbersOnly = false);

    public void Cancel()
    {
        var current = pending;
        pending = null;
        current?.Cancel();
    }

    public async Task<string?> HandleAsync(string message)
    {
        if (!message.StartsWith(Prefix, StringComparison.Ordinal) || message.Length > 8192) return null;
        if (message == Prefix + "cancel")
        {
            Cancel();
            return null;
        }
        Request? request;
        try { request = JsonSerializer.Deserialize<Request>(message.AsSpan(Prefix.Length)); }
        catch (JsonException) { return null; }
        if (request is not { Id: > 0 } || request.NumbersOnly && !request.Listen) return null;
        if (pending != null) return Reply(request.Id, new("busy"));

        using var current = new CancellationTokenSource();
        pending = current;
        try
        {
            if (request.Listen)
            {
                if (client.ReadSettings()?.UseFreeQuestions != true) return Reply(request.Id, new("settings"));
                var question = (await listen(current.Token, request.NumbersOnly))?.Trim();
                if (current.IsCancellationRequested) return null;
                // Recognition is local only. Even a successful transcription
                // needs a separate, explicit submission from the lesson.
                if (string.IsNullOrEmpty(question)) return Reply(request.Id, new("unheard"));
                if (question.Length > HintQuestion.MaxLength) return Reply(request.Id, new("long"));
                return Reply(request.Id, new("confirm", question));
            }
            var result = await client.RequestAsync(request.Grade, request.Prompt, current.Token, request.Question, request.Tutor);
            if (current.IsCancellationRequested) return null;
            if (result.Source is { } source)
            {
                if (sources.Count == 16) sources.Dequeue();
                sources.Enqueue(source.AbsoluteUri);
            }
            return Reply(request.Id, result);
        }
        catch (OperationCanceledException) when (current.IsCancellationRequested) { return null; }
        finally { if (pending == current) pending = null; }
    }

    private static string Reply(int id, HintResult result) => Prefix + JsonSerializer.Serialize(
        new { id, status = result.Status, notice = result.Notice, step = result.Step, source = result.Source?.AbsoluteUri });
}
