using System.Net;
using System.Net.Http.Headers;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using KidsTraining.App.Infrastructure.Learning;

namespace KidsTraining.ArchitectureTests;

internal static class OpenAiReadingTests
{
    private const string Prompt = "１２ ひく ４ ひく ４ は いくつ？";
    private const string Start = """{"type":"response.created","response":{"id":"r"}}""";
    private const string Audio = """{"type":"response.output_audio.delta","response_id":"r","item_id":"m","content_index":0,"delta":"AQIDBA=="}""";
    private const string Complete = """{"type":"response.output_audio.done","response_id":"r","item_id":"m","content_index":0}""";
    private const string Transcript = """{"type":"response.output_audio_transcript.done","response_id":"r","item_id":"m","content_index":0,"transcript":"12引く4引く4はいくつ。"}""";
    private const string Done = """{"type":"response.done","response":{"id":"r","status":"completed"}}""";

    internal static void Run() => CheckAsync().WaitAsync(TimeSpan.FromSeconds(8)).GetAwaiter().GetResult();

    private static async Task CheckAsync()
    {
        using var request = JsonDocument.Parse(OpenAiReadingClient.CreateRequest(Prompt));
        var turn = request.RootElement.GetProperty("response");
        var output = turn.GetProperty("audio").GetProperty("output");
        Require(request.RootElement.GetProperty("type").GetString() == "response.create" &&
            turn.GetProperty("conversation").GetString() == "none" &&
            turn.GetProperty("tool_choice").GetString() == "none" &&
            turn.GetProperty("input")[0].GetProperty("content")[0].GetProperty("text").GetString() == Prompt &&
            output.GetProperty("format").GetProperty("type").GetString() == "audio/pcm" &&
            output.GetProperty("format").GetProperty("rate").GetInt32() == 24000 &&
            output.GetProperty("voice").GetString() == "marin", "Unexpected reading request.");

        var blocked = new Limited();
        using var http = new HttpMessageInvoker(blocked);
        var client = new OpenAiReadingClient(http);
        async Task<byte[]?> Read(params string[] events)
        {
            // Feed actual unmasked text frames from a memory stream, never a live socket.
            using var stream = new MemoryStream();
            foreach (var value in events)
            {
                var frame = Encoding.UTF8.GetBytes(value);
                stream.WriteByte(0x81);
                if (frame.Length < 126) stream.WriteByte((byte)frame.Length);
                else
                {
                    stream.WriteByte(126);
                    stream.WriteByte((byte)(frame.Length >> 8));
                    stream.WriteByte((byte)frame.Length);
                }
                stream.Write(frame);
            }
            stream.Position = 0;
            using var socket = WebSocket.CreateFromStream(stream, false, null, Timeout.InfiniteTimeSpan);
            return await client.ReadAudioAsync(socket, Prompt, CancellationToken.None);
        }

        var pcm = await Read(Start, Audio, Audio, Complete, Transcript, Done);
        Require(pcm != null && pcm.SequenceEqual(new byte[] { 1, 2, 3, 4, 1, 2, 3, 4 }), "PCM chunks did not round-trip.");
        Require(await Read(Start, Audio, Complete, Done) == null, "Missing transcript was accepted.");
        Require(await Read(Start, Audio, Transcript, Done) == null, "Partial audio was accepted.");
        Require(await Read(Start, Audio, Complete, Transcript.Replace("。", "。答えは4です。"), Done) == null,
            "An answer added to the question was accepted.");
        Require(await Read(Start, Audio, Complete, Transcript.Replace("12", "1.2"), Done) == null,
            "A changed number was accepted.");
        Require(await Read(Start, Audio, Complete, Transcript, Done.Replace("completed", "incomplete")) == null,
            "An interrupted reading was accepted.");
        Require(await Read(Start, Audio, Complete, Transcript.Replace("\"m\"", "\"other\""), Done) == null,
            "A different item vouched for the audio.");
        Require(await Read(Start, Audio.Replace("AQIDBA==", "AQ=="), Complete, Transcript, Done) == null,
            "A partial PCM sample was accepted.");

        var handler = new Limited();
        using var invoker = new HttpMessageInvoker(handler);
        var reader = new OpenAiReadingClient(invoker);
        var key = Guid.NewGuid().ToString("N");
        Require(await reader.SynthesizeAsync(key, new string('a', 2049), default) == null && handler.Calls == 0,
            "Oversize reading reached the provider.");
        Require(await reader.SynthesizeAsync(key, Prompt, default) == null &&
            await reader.SynthesizeAsync(key, Prompt, default) == null &&
            handler.Calls == 1 && handler.Authenticated, "Handshake or Retry-After policy failed.");
        await Read("""{"type":"error","error":{"code":"rate_limit_exceeded"}}""");
        Require(await client.SynthesizeAsync(key, Prompt, default) == null && blocked.Calls == 0, "Realtime rate limit was ignored.");
    }

    private static void Require(bool condition, string error)
    {
        if (!condition) throw new InvalidOperationException(error);
    }

    private sealed class Limited : HttpMessageHandler
    {
        public int Calls;
        public bool Authenticated;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellation)
        {
            Calls++;
            Authenticated = request.Headers.Authorization?.Scheme == "Bearer" &&
                request.RequestUri?.Host == "api.openai.com" && request.RequestUri.Query == "?model=gpt-realtime-2.1-mini";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests)
            {
                Headers = { RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(50)) }
            });
        }
    }
}
