using System.Text.Json;
using System.Text.Json.Serialization;
using KidsTraining.App.Application.ParentControl;
using KidsTraining.App.Domain.ParentControl;

namespace KidsTraining.App.Infrastructure.Settings;

internal sealed class JsonParentSettingsStore : IParentPinStore, IParentLearningSettingsStore, IParentLearningResetStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly object gate = new();
    private readonly string? customPath;
    private string SettingsPath => customPath ?? AppPaths.ParentSettingsPath;

    public JsonParentSettingsStore(string? storagePath = null)
    {
        customPath = storagePath is null ? null : Path.GetFullPath(storagePath);
    }

    public ParentPin Read() => ParentPin.FromOrDefault(ReadStoredOrDefault().ParentPassword);

    public LearningSessionSettings ReadLearningSettings()
    {
        var stored = ReadStoredOrDefault();
        return LearningSessionSettings.Normalize(
            stored.QuestionCount,
            stored.PassLine,
            stored.SchoolGrade,
            stored.PreferSchoolGrade);
    }

    public LearningResetMode ReadPendingLearningReset() =>
        LearningResetModeValues.TryParse(ReadStoredOrDefault().PendingLearningReset, out var mode)
            ? mode
            : LearningResetMode.None;

    public void Write(ParentPin pin) => Update(
        current => current with { ParentPassword = pin.Value },
        "Could not write parent settings");

    public void WriteLearningSettings(LearningSessionSettings settings) => Update(
        current => current with
        {
            QuestionCount = settings.QuestionCount,
            PassLine = settings.PassLine,
            SchoolGrade = settings.SchoolGrade,
            PreferSchoolGrade = settings.PreferSchoolGrade
        },
        "Could not write learning settings");

    public void WritePendingLearningReset(LearningResetMode mode) => Update(
        current => current with { PendingLearningReset = mode.ToWireValue() },
        "Could not write pending learning reset");

    private StoredSettings ReadStoredOrDefault()
    {
        lock (gate)
        {
            try
            {
                if (File.Exists(SettingsPath) &&
                    JsonSerializer.Deserialize<StoredSettings>(File.ReadAllText(SettingsPath), JsonOptions) is { } stored)
                {
                    return stored;
                }
            }
            catch (Exception exception)
            {
                UpdateLogger.Error("Could not read parent settings", exception);
            }

            return new StoredSettings(ParentPin.Default.Value, null, null, null, null, null);
        }
    }

    private void Update(Func<StoredSettings, StoredSettings> change, string failureMessage)
    {
        lock (gate)
        {
            try
            {
                var settings = change(ReadStoredOrDefault());
                if (customPath is null)
                {
                    AppPaths.EnsureRuntimeDirectories();
                }
                else
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(customPath)!);
                }

                var tempPath = SettingsPath + ".tmp";
                File.WriteAllText(tempPath, JsonSerializer.Serialize(settings, JsonOptions));
                File.Move(tempPath, SettingsPath, overwrite: true);
            }
            catch (Exception exception)
            {
                UpdateLogger.Error(failureMessage, exception);
                throw;
            }
        }
    }

    private sealed record StoredSettings(
        [property: JsonPropertyName("parentPassword")] string? ParentPassword,
        [property: JsonPropertyName("questionCount")] int? QuestionCount,
        [property: JsonPropertyName("passLine")] int? PassLine,
        [property: JsonPropertyName("schoolGrade")] int? SchoolGrade,
        [property: JsonPropertyName("preferSchoolGrade")] bool? PreferSchoolGrade,
        [property: JsonPropertyName("pendingLearningReset")] string? PendingLearningReset);
}
