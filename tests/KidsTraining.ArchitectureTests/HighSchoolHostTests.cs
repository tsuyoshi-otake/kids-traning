using System.Text.Json;
using KidsTraining.App.Application.ParentControl;
using KidsTraining.App.Domain.ParentControl;
using KidsTraining.App.Infrastructure.Learning;
using KidsTraining.App.Infrastructure.ParentControl;
using KidsTraining.App.Infrastructure.Settings;

namespace KidsTraining.ArchitectureTests;

internal static class HighSchoolHostTests
{
    public static void Run()
    {
        var directory = Directory.CreateTempSubdirectory("KidsTraining.HighSchool.");
        try
        {
            var path = Path.Combine(directory.FullName, "settings.json");
            var historyPath = Path.Combine(directory.FullName, "history.json");
            const string oldSettings = """
                {"parentPassword":"8042","questionCount":30,"passLine":22,"schoolGrade":9,"pendingLearningReset":"history"}
                """;
            File.WriteAllText(path, oldSettings);
            var service = new ParentLearningSettingsService(new JsonParentSettingsStore(path));
            Check(service.GetCurrentSettings() == new LearningSessionSettings(30, 22, 9, false),
                "legacy grade 9 or the default preference changed");

            foreach (var grade in Enumerable.Range(1, 12))
            {
                var expected = new LearningSessionSettings(25, 21, grade, true);
                Check(service.Update(25, 21, grade, true).Success, $"grade {grade} was rejected");
                var restored = new JsonParentSettingsStore(path);
                Check(restored.ReadLearningSettings() == expected, $"settings lost grade {grade} after reopening");
                Check(restored.Read().Value == "8042" && restored.ReadPendingLearningReset() == LearningResetMode.HistoryOnly,
                    "a grade change modified the parent PIN or pending reset");

                var label = grade > 9 ? $"高校{grade - 9}年" : grade > 6 ? $"中学{grade - 6}年" : $"小学{grade}年";
                var page = ParentControlPageRenderer.Build([], false, expected);
                Check(page.Contains($"<option value=\"{grade}\" selected>{label}</option>", StringComparison.Ordinal),
                    $"the parent page did not select {label}");
                Check(page.Contains("grade < 1 || grade > 12", StringComparison.Ordinal) &&
                      page.Contains("小学1年〜高校3年", StringComparison.Ordinal), "the LAN grade limit or message is stale");

                if (grade < 10) continue;
                var payload = JsonSerializer.Serialize(new
                {
                    schemaVersion = 1,
                    settings = new { schoolGrade = grade, preferSchoolGrade = true },
                    progress = new { grade },
                    history = new[] { new { outcome = "independent", question = new { unitGrade = grade } } }
                });
                new JsonLearningHistoryStore(historyPath).WriteSnapshot(payload);
                Check(new JsonLearningHistoryStore(historyPath).ReadSnapshot() == payload,
                    $"history lost grade {grade} after reopening");
            }

            var lastSaved = File.ReadAllText(path);
            foreach (var invalid in new int?[] { null, 0, 13 })
            {
                var rejected = service.Update(20, 15, invalid, false);
                Check(!rejected.Success && rejected.Message.Contains("高校3年", StringComparison.Ordinal) &&
                      File.ReadAllText(path) == lastSaved, "invalid school grade changed the stored settings");
            }
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private static void Check(bool valid, string message)
    {
        if (!valid) throw new InvalidOperationException(message);
    }
}
