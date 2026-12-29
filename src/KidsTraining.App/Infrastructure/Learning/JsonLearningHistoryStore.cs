using System.Text;
using System.Text.Json;

namespace KidsTraining.App.Infrastructure.Learning;

internal sealed class JsonLearningHistoryStore
{
    private const int SchemaVersion = 1;
    private const int MaximumHistoryRecords = 500;
    private const int MaximumPayloadBytes = 4 * 1024 * 1024;
    // Bound synchronization memory while sharing exclusion across instances for a path.
    // Windows replacements can conflict even when staging filenames are unique.
    private static readonly object[] StorageGates = Enumerable.Range(0, 16).Select(_ => new object()).ToArray();
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly HashSet<string> SecretPropertyNames =
        new(StringComparer.OrdinalIgnoreCase) { "parentPin", "parentPassword", "password" };
    private readonly object gate;
    private readonly string storagePath;
    private readonly LearningAnswerLog answerLog;

    public JsonLearningHistoryStore(string? storagePath = null)
    {
        this.storagePath = Path.GetFullPath(string.IsNullOrWhiteSpace(storagePath)
            ? AppPaths.LearningHistoryPath
            : storagePath);
        answerLog = new LearningAnswerLog(Path.ChangeExtension(this.storagePath, null) + "-log");
        gate = StorageGates[(uint)StringComparer.OrdinalIgnoreCase.GetHashCode(this.storagePath) % (uint)StorageGates.Length];
    }

    public string ReadSnapshot()
    {
        lock (gate)
        {
            try
            {
                if (File.Exists(storagePath))
                {
                    // Readers keep the opened snapshot while another store atomically replaces it.
                    // Disallow in-place writers so the length bound also holds during the read.
                    using var stream = new FileStream(storagePath, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
                    if (stream.Length <= MaximumPayloadBytes)
                    {
                        using var reader = new StreamReader(stream);
                        var payload = reader.ReadToEnd();
                        if (IsValidSnapshot(payload))
                        {
                            return payload;
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                UpdateLogger.Error("Could not read the learning-history snapshot", exception);
            }

            return EmptySnapshot();
        }
    }

    /// <summary>The latest snapshot with the answers that have already left its recent window put back in front.</summary>
    public string ReadExport()
    {
        lock (gate)
        {
            using var snapshot = JsonDocument.Parse(ReadSnapshot());
            using var buffer = new MemoryStream();
            using (var writer = new Utf8JsonWriter(buffer))
            {
                // Raw values keep Japanese text as it is; the default encoder would escape it.
                writer.WriteStartObject();
                foreach (var property in snapshot.RootElement.EnumerateObject().Where(property => property.Name != "history"))
                {
                    writer.WritePropertyName(property.Name);
                    writer.WriteRawValue(property.Value.GetRawText(), skipInputValidation: true);
                }

                writer.WriteStartArray("history");
                var written = new HashSet<string>(StringComparer.Ordinal);
                foreach (var (id, answer) in answerLog.Read())
                {
                    if (HasSafeProperties(answer) && written.Add(id))
                    {
                        writer.WriteRawValue(answer.GetRawText(), skipInputValidation: true);
                    }
                }

                if (snapshot.RootElement.TryGetProperty("history", out var recent))
                {
                    foreach (var answer in recent.EnumerateArray())
                    {
                        if (LearningAnswerLog.IdOf(answer) is not { } id || written.Add(id))
                        {
                            writer.WriteRawValue(answer.GetRawText(), skipInputValidation: true);
                        }
                    }
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            }

            return Encoding.UTF8.GetString(buffer.GetBuffer(), 0, (int)buffer.Length);
        }
    }

    public void WriteSnapshot(string payload)
    {
        lock (gate)
        {
            if (!IsValidSnapshot(payload))
            {
                throw new InvalidDataException("The learning-history snapshot is invalid or too large.");
            }

            if (Path.GetDirectoryName(storagePath) is { } directory)
            {
                Directory.CreateDirectory(directory);
            }

            // Training and tray adapters can own separate store instances for the same path.
            // Each writer owns its staging file; the final rename publishes one whole snapshot.
            var temporaryPath = $"{storagePath}.{Guid.NewGuid():N}.tmp";
            try
            {
                using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream))
                {
                    writer.Write(payload);
                }

                File.Move(temporaryPath, storagePath, overwrite: true);
            }
            finally
            {
                try
                {
                    if (File.Exists(temporaryPath))
                    {
                        File.Delete(temporaryPath);
                    }
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    // Preserve the original write failure if cleanup also fails.
                    UpdateLogger.Error("Could not remove a temporary learning-history snapshot", exception);
                }
            }

            LogAnswers(payload);
        }
    }

    // The snapshot is already committed and still holds these answers, so a failure here only
    // delays them: the next save appends everything after the last logged answer.
    private void LogAnswers(string payload)
    {
        try
        {
            using var document = JsonDocument.Parse(payload);
            if (document.RootElement.TryGetProperty("history", out var history))
            {
                answerLog.Append(history);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            UpdateLogger.Error("Could not append to the long-term answer log", exception);
        }
    }

    public void Clear()
    {
        lock (gate)
        {
            try
            {
                if (File.Exists(storagePath))
                {
                    File.Delete(storagePath);
                }

                answerLog.Clear();
            }
            catch (Exception exception)
            {
                UpdateLogger.Error("Could not clear the learning-history snapshot", exception);
                throw;
            }
        }
    }

    private static bool IsValidSnapshot(string payload)
    {
        if (string.IsNullOrWhiteSpace(payload) || Encoding.UTF8.GetByteCount(payload) > MaximumPayloadBytes)
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(payload);
            var root = document.RootElement;
            return root.ValueKind == JsonValueKind.Object &&
                root.TryGetProperty("schemaVersion", out var schemaVersion) &&
                schemaVersion.ValueKind == JsonValueKind.Number &&
                schemaVersion.TryGetInt32(out var version) && version == SchemaVersion &&
                HasSafeProperties(root) &&
                (!root.TryGetProperty("history", out var history) ||
                    history.ValueKind == JsonValueKind.Array && history.GetArrayLength() <= MaximumHistoryRecords);
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            return false;
        }
    }

    private static bool HasSafeProperties(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return element.ValueKind != JsonValueKind.Array || element.EnumerateArray().All(HasSafeProperties);
        }

        var names = new HashSet<string>(StringComparer.Ordinal);
        return element.EnumerateObject().All(property =>
            names.Add(property.Name) &&
            !SecretPropertyNames.Contains(property.Name) &&
            HasSafeProperties(property.Value));
    }

    private static string EmptySnapshot() => JsonSerializer.Serialize(
        new
        {
            schemaVersion = SchemaVersion,
            exportedAt = DateTimeOffset.UtcNow,
            settings = new { },
            progress = new { },
            history = Array.Empty<object>(),
            activeSession = (object?)null,
        },
        JsonOptions);
}
