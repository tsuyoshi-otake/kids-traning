using System.Globalization;
using System.Text;
using System.Text.Json;

namespace KidsTraining.App.Infrastructure.Learning;

/// <summary>
/// Keeps answers after they leave the recent snapshot: one JSON object per line, one file per UTC month.
/// Files are only appended to, and expire as whole months. The owning store serializes access.
/// </summary>
internal sealed class LearningAnswerLog(string directory)
{
    private const int RetainedPastMonths = 12;
    private const string MonthFormat = "yyyy-MM";
    private const string Extension = ".jsonl";

    public static string? IdOf(JsonElement answer) =>
        answer.ValueKind == JsonValueKind.Object &&
        answer.TryGetProperty("eventId", out var id) &&
        id.ValueKind == JsonValueKind.String
            ? id.GetString()
            : null;

    /// <summary>
    /// Appends the answers that follow the last logged one. When that answer is not in the window,
    /// the whole window is appended, so readers must drop repeated identifiers.
    /// </summary>
    public void Append(JsonElement recentAnswers)
    {
        var answers = recentAnswers.EnumerateArray().Where(answer => IdOf(answer) is not null).ToList();
        var now = DateTime.UtcNow;
        var month = MonthName(now);
        var path = Path.Combine(directory, month + Extension);
        var isNewMonth = !File.Exists(path);
        // A clock that was once ahead leaves a later month behind, which is not where the last save went.
        var lastId = LastId(Files().LastOrDefault(file => string.CompareOrdinal(Path.GetFileNameWithoutExtension(file), month) <= 0));
        var added = answers.Skip(answers.FindLastIndex(answer => IdOf(answer) == lastId) + 1).ToList();
        if (added.Count == 0)
        {
            return;
        }

        // A torn line from an interrupted write must not swallow the next answer.
        var lines = new StringBuilder(EndsInsideLine(path) ? "\n" : string.Empty);
        foreach (var answer in added)
        {
            // Raw line breaks can only be whitespace between JSON tokens.
            lines.Append(answer.GetRawText().Replace('\r', ' ').Replace('\n', ' ')).Append('\n');
        }

        Directory.CreateDirectory(directory);
        File.AppendAllText(path, lines.ToString());
        if (isNewMonth)
        {
            var oldest = MonthName(now.AddMonths(-RetainedPastMonths));
            foreach (var expired in Files().Where(file => string.CompareOrdinal(Path.GetFileNameWithoutExtension(file), oldest) < 0))
            {
                File.Delete(expired);
            }
        }
    }

    /// <summary>Reads every logged answer, oldest first. An element is valid only until the next one is read.</summary>
    public IEnumerable<(string Id, JsonElement Answer)> Read()
    {
        foreach (var line in Files().SelectMany(File.ReadLines))
        {
            using var document = TryParse(line);
            if (document is not null && IdOf(document.RootElement) is { } id)
            {
                yield return (id, document.RootElement);
            }
        }
    }

    public void Clear()
    {
        foreach (var file in Files())
        {
            File.Delete(file);
        }

        if (Directory.Exists(directory) && !Directory.EnumerateFileSystemEntries(directory).Any())
        {
            Directory.Delete(directory);
        }
    }

    private static string MonthName(DateTime time) => time.ToString(MonthFormat, CultureInfo.InvariantCulture);

    private string[] Files() => Directory.Exists(directory)
        ? Directory.GetFiles(directory, "*" + Extension)
            .Where(file => DateTime.TryParseExact(Path.GetFileNameWithoutExtension(file), MonthFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            .Order(StringComparer.Ordinal)
            .ToArray()
        : [];

    // Reads backwards from the end, so the cost of saving an answer does not grow with the month.
    private static string? LastId(string? path)
    {
        if (path is null)
        {
            return null;
        }

        using var stream = File.OpenRead(path);
        for (var size = 64L * 1024; ; size *= 4)
        {
            var start = Math.Max(0, stream.Length - size);
            stream.Position = start;
            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
            foreach (var line in reader.ReadToEnd().Split('\n').Skip(start == 0 ? 0 : 1).Reverse())
            {
                using var document = TryParse(line);
                if (document is not null && IdOf(document.RootElement) is { } id)
                {
                    return id;
                }
            }

            if (start == 0)
            {
                return null;
            }
        }
    }

    private static bool EndsInsideLine(string path)
    {
        if (!File.Exists(path))
        {
            return false;
        }

        using var stream = File.OpenRead(path);
        if (stream.Length == 0)
        {
            return false;
        }

        stream.Seek(-1, SeekOrigin.End);
        return stream.ReadByte() != '\n';
    }

    private static JsonDocument? TryParse(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        try
        {
            return JsonDocument.Parse(line);
        }
        catch (JsonException)
        {
            // Only an interrupted write leaves a line like this; the next save appends that answer again.
            return null;
        }
    }
}
