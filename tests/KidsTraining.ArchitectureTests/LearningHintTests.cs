using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using KidsTraining.App.Application.Learning;
using KidsTraining.App.Application.ParentControl;
using KidsTraining.App.Infrastructure.Learning;
using KidsTraining.App.Presentation.WinForms;

namespace KidsTraining.ArchitectureTests;

internal static class LearningHintTests
{
    public static void Run() => CheckAsync().WaitAsync(TimeSpan.FromSeconds(12)).GetAwaiter().GetResult();

    private static async Task CheckAsync()
    {
        var keys = new Keys();
        var handler = new Handler();
        using var http = new HttpClient(handler);
        var client = new OpenAiHintClient(keys, http);
        var listens = 0;
        const string spoken = "いっこめの4をひいたあと、また12からひいちゃうの？";
        var host = new WindowsLearningHints(client, (_, numbersOnly) =>
        {
            listens++;
            return Task.FromResult<string?>(numbersOnly ? "8こ" : spoken);
        });
        const string prefix = WindowsLearningHints.Prefix;
        const string request = prefix + """{"Id":9,"Grade":1,"Prompt":"8 + 7"}""";
        async Task Expect(string status)
        {
            var reply = await host.HandleAsync(request);
            Require(reply != null && reply.StartsWith(prefix) && !reply.Contains("private error") &&
                    (keys.Read() == null || !reply.Contains(keys.Read()!.ApiKey)), "Reply leaked private data.");
            using var result = JsonDocument.Parse(reply![prefix.Length..]);
            var root = result.RootElement;
            Require(root.GetProperty("id").GetInt32() == 9 && root.GetProperty("status").GetString() == status,
                "Unexpected hint outcome, expected " + status);
            if (status == "ok")
                Require(root.GetProperty("notice").GetString() == "あと いくつ？" &&
                        root.GetProperty("step").GetString() == "ふたつに わけよう。", "Hint steps missing.");
            else Require(root.GetProperty("notice").ValueKind == JsonValueKind.Null, "Invalid text reached the lesson.");
        }

        Require(client.ReadSettings() == null, "Hints must start disabled.");
        await Expect("settings");
        var key = Guid.NewGuid().ToString("N");
        keys.Save(new OpenAiSettings(key, true, true));
        const string listen = prefix + """{"Id":11,"Listen":true}""";
        await host.HandleAsync(listen);
        Require(listens == 0 && (await client.RequestAsync(2, "12 - 4 - 4", default, spoken)).Status == "settings",
            "Voice input was not authorized.");
        keys.Save(new OpenAiSettings(key, true, true, true));
        var confirmation = await host.HandleAsync(listen);
        using var ask = JsonDocument.Parse(confirmation![prefix.Length..]);
        var question = ask.RootElement.GetProperty("notice").GetString();
        Require(listens == 1 && question == spoken && ask.RootElement.GetProperty("status").GetString() == "confirm",
            "Keep the child's own words for local confirmation.");
        var number = await host.HandleAsync(prefix + """{"Id":12,"Listen":true,"NumbersOnly":true}""");
        using var answer = JsonDocument.Parse(number![prefix.Length..]);
        Require(listens == 2 && answer.RootElement.GetProperty("notice").GetString() == "8こ" &&
            answer.RootElement.GetProperty("status").GetString() == "confirm" && handler.Calls == 0,
            "Numeric recognition must stay local and wait for confirmation.");
        Require(await host.HandleAsync(prefix + """{"Id":13,"NumbersOnly":true}""") is null,
            "Number recognition must never turn into a paid hint.");
        foreach (var sensitive in new[] { "ぼくの なまえは テストです", "電話は０９０−００００−００００", "じゅうしょは東京都", key })
            Require((await client.RequestAsync(2, "12 - 4 - 4", default, sensitive)).Status == "private",
                "Check obvious personal details locally before sending.");
        Require((await client.RequestAsync(2, "12 - 4 - 4", default, "  ")).Status == "unheard" &&
            (await client.RequestAsync(2, "12 - 4 - 4", default, new string('あ', 401))).Status == "long",
            "An empty or oversized question must not silently become a generic hint.");
        foreach (var bad in new[] { "kidsTraining.unlock", prefix + "{", request.Replace("9,", "0,"),
                     request.Replace("9,", """9,"answer":"15","profileName":"private",""") })
            Require(await host.HandleAsync(bad) is null, "Invalid web message accepted.");
        foreach (var invalid in new[] { (0, "test"), (13, "test"), (1, " "), (1, new string('x', 1201)) })
            Require((await client.RequestAsync(invalid.Item1, invalid.Item2, default)).Status == "unavailable",
                "Invalid material accepted.");
        Require(handler.Calls == 0, "Unexpected network before request.");

        static HttpResponseMessage Completed(string text) => new(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { status = "completed", output = new object[] {
                new { type = "reasoning" }, new { type = "message", role = "assistant",
                content = new[] { new { type = "output_text", text } } } } })
        };
        handler.Reply = () => Completed("""{"notice":"あと いくつ？","step":"ふたつに わけよう。"}""");
        await Expect("ok");
        Require(handler.Calls == 1 && handler.Bearer == key, "Authentication failed.");
        using (var document = JsonDocument.Parse(handler.Body))
        {
            var payload = document.RootElement;
            Require(payload.GetProperty("model").GetString() == "gpt-6.3-astra" &&
                    !payload.GetProperty("store").GetBoolean() &&
                    payload.GetProperty("text").GetProperty("format").GetProperty("strict").GetBoolean() &&
                    payload.GetProperty("max_output_tokens").GetInt32() <= 1024, "Wrong request policy.");
            using var input = JsonDocument.Parse(payload.GetProperty("input").GetString()!);
            Require(input.RootElement.GetProperty("prompt").GetString() == "8 + 7" &&
                    input.RootElement.GetProperty("question").ValueKind == JsonValueKind.Null &&
                    !handler.Body.Contains(key) && !handler.Body.Contains("profileName"),
                "The key or learner data was in the request body.");
        }
        foreach (var edited in new[] { spoken, "4こずつ 2かいとるのと、いっぺんにとるのは おなじ？",
                     "ブロックをならべたらどこからどこまでを、\nかくせばいい？" })
        {
            var submit = prefix + JsonSerializer.Serialize(new { Id = 12, Grade = 2, Prompt = "12 - 4 - 4", Question = edited });
            var reply = await host.HandleAsync(submit);
            using var voiceRequest = JsonDocument.Parse(handler.Body);
            using var input = JsonDocument.Parse(voiceRequest.RootElement.GetProperty("input").GetString()!);
            var data = input.RootElement;
            Require(reply != null && data.EnumerateObject().Count() == 3 &&
                data.GetProperty("grade").GetInt32() == 2 && data.GetProperty("prompt").GetString() == "12 - 4 - 4" &&
                data.GetProperty("question").GetString() == edited, "The confirmed wording must reach the model verbatim.");
        }
        var turn = new TutorTurn(2, 2, "のこりから、もう 4こ とると？", "あめを うごかして みよう。");
        // Older lessons omit Approach. Explicit null and every supported
        // approach must produce the exact same model input as those lessons.
        string FollowUp(object tutor) => prefix + JsonSerializer.Serialize(new { Id = 13, Grade = 2, Prompt = "12 − 4 − 4",
            Question = spoken, Tutor = tutor });
        var followUp = FollowUp(new { turn.Index, turn.Count, turn.Task, turn.Previous });
        var response = await host.HandleAsync(followUp);
        string originalInput, originalInstructions;
        using (var payload = JsonDocument.Parse(handler.Body))
        using (var input = JsonDocument.Parse(payload.RootElement.GetProperty("input").GetString()!))
        {
            originalInput = payload.RootElement.GetProperty("input").GetString()!;
            originalInstructions = payload.RootElement.GetProperty("instructions").GetString()!;
            var data = input.RootElement;
            Require(response != null && data.EnumerateObject().Count() == 4 &&
                data.GetProperty("question").GetString() == spoken &&
                data.GetProperty("tutor").EnumerateObject().Count() == 4 &&
                data.GetProperty("tutor").Deserialize<TutorTurn>() == turn &&
                originalInstructions.Contains("家庭教師モード"),
                "The tutor must receive only the current step and the previous teacher message as context.");
        }
        foreach (var (approach, expected) in new (string? Code, string Instruction)[]
        {
            (null, ""), ("brief", "短い問いだけ"), ("concrete", "図の操作を一つだけ"),
            ("remainder", "残った分から"), ("clue", "文章から手がかりを一つ")
        })
        {
            var before = handler.Calls;
            var reply = await host.HandleAsync(FollowUp(turn with { Approach = approach }));
            using var payload = JsonDocument.Parse(handler.Body);
            var instructions = payload.RootElement.GetProperty("instructions").GetString()!;
            Require(reply != null && handler.Calls == before + 1 &&
                payload.RootElement.GetProperty("input").GetString() == originalInput &&
                (approach == null ? instructions == originalInstructions :
                    instructions.StartsWith(originalInstructions, StringComparison.Ordinal) &&
                    instructions.Contains(expected) && instructions.Contains("本人の今の質問を最優先") &&
                    instructions.Contains("言い切り、過去の学習への言及、本人へのラベル付けは禁止") &&
                    !instructions.Contains(approach, StringComparison.Ordinal)),
                "Tutor adaptation must change only the fixed teaching instruction.");
        }
        var prior = handler.Calls;
        foreach (var code in new[] { "", "BRIEF", " concrete", "remainder\n", "clue: private", "unknown" })
            Require((await client.RequestAsync(2, "12 − 4 − 4", default, spoken, turn with { Approach = code })).Status == "unavailable" &&
                handler.Calls == prior, "An invalid teaching approach reached the provider.");
        foreach (var invalid in new[] { turn with { Index = 0 }, turn with { Index = 3 }, turn with { Task = "" },
                     turn with { Previous = new string('あ', 401) } })
            Require((await client.RequestAsync(2, "12 − 4 − 4", default, spoken, invalid)).Status == "unavailable",
                "Invalid tutor turn reached the model.");
        Require((await client.RequestAsync(2, "12 − 4 − 4", default, null, turn)).Status == "unavailable" &&
            (await client.RequestAsync(2, "12 − 4 − 4", default, spoken, turn with { Previous = key })).Status == "private" &&
            (await client.RequestAsync(2, "12 − 4 − 4", default, spoken,
                turn with { Task = "ぼくの なまえは テスト" })).Status == "private", "Unconfirmed or private tutor request.");
        keys.Save(new OpenAiSettings(key, true, true));
        Require((await client.RequestAsync(2, "12 − 4 − 4", default, spoken, turn)).Status == "settings" &&
            handler.Calls == prior, "Free questions must be enabled before any tutor question can be sent.");
        keys.Save(new OpenAiSettings(key, true, true, true));
        foreach (var invalid in new[] { "bad", "{}", "null", """{"notice":"こたえは15","step":"ふたつ"}""",
                     """{"notice":"https://example.org","step":"ふたつ"}""",
                     JsonSerializer.Serialize(new { notice = key, step = "test" }) })
        {
            handler.Reply = () => Completed(invalid);
            await Expect("unavailable");
        }
        foreach (var body in new[] { "[]", """{"status":"incomplete"}""",
                     """{"status":"completed","output":[{"type":"message","role":"assistant","content":[{"type":"refusal"}]}]}""" })
        {
            handler.Reply = () => new(HttpStatusCode.OK) { Content = new StringContent(body) };
            await Expect("unavailable");
        }
        handler.Reply = () => new(HttpStatusCode.Unauthorized) { Content = new StringContent("private error") };
        await Expect("settings");
        handler.Reply = () => throw new HttpRequestException("private error");
        await Expect("offline");
        handler.Reply = () => throw new TaskCanceledException();
        await Expect("offline");

        handler.Pause = true;
        var pending = host.HandleAsync(request);
        int sent = handler.Calls;
        await Expect("busy");
        Require(handler.Calls == sent, "Parallel API request.");
        await host.HandleAsync(prefix + "cancel");
        Require(await pending is null, "Cancelled reply reached the lesson.");
        handler.Pause = false;
        handler.Reply = () => new(HttpStatusCode.TooManyRequests)
        {
            Headers = { RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromMinutes(1)) }
        };
        await Expect("limited");
        await Expect("limited");
        Require(handler.Calls == sent + 1, "Retry-After was ignored.");
        keys.Delete();
        Require(client.ReadSettings() == null, "Deleted key still enabled.");
    }

    private static void Require(bool valid, string failure)
    {
        if (!valid) throw new InvalidOperationException(failure);
    }

    private sealed class Keys : IOpenAiSettingsStore
    {
        private OpenAiSettings? key;
        public OpenAiSettings? Read() => key;
        public void Save(OpenAiSettings settings) => key = settings;
        public void Delete() => key = null;
    }

    private sealed class Handler : HttpMessageHandler
    {
        public int Calls;
        public string? Bearer;
        public string Body = "";
        public bool Pause;
        public Func<HttpResponseMessage> Reply = () => throw new InvalidOperationException("Unexpected API call.");
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Calls++;
            Require(request.Method == HttpMethod.Post &&
                    request.RequestUri?.AbsoluteUri == "https://api.openai.com/v1/responses" &&
                    request.Headers.Authorization?.Scheme == "Bearer", "Unexpected API destination.");
            Bearer = request.Headers.Authorization!.Parameter;
            Body = await request.Content!.ReadAsStringAsync(token);
            if (Pause) await Task.Delay(TimeSpan.FromSeconds(5), token);
            return Reply();
        }
    }
}
