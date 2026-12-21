namespace KidsTraining.App.Domain.Learning;

// Passage length is observable. Depth describes what must be inferred, independently
// of length: 1 explicit, 2 connect clues, 3 infer intent or synthesize a conclusion.
internal sealed record ReadingGuide(string Focus, int Depth, string Scene, string First, string Second, string Link);

internal static partial class CurriculumPolicy
{
    private sealed record ReadingText(int Grade, int Stage, string Focus, int Depth,
        string Passage, string Question, string Answer, string[] Distractors, string Explanation,
        string Scene, string First, string Second, string Link)
    {
        public CurriculumQuestion ToQuestion()
        {
            if (Grade is < 4 or > 12 || Stage is < 1 or > 5 || Depth is < 1 or > 3 ||
                Focus is not ("detail" or "order" or "reason" or "reference" or "feeling" or "summary") ||
                Scene is not ("story" or "dialogue" or "order" or "compare" or "reason") ||
                !Passage.Contains("\n\n", StringComparison.Ordinal) || !Question.EndsWith('？'))
                throw new InvalidOperationException($"Invalid reading passage: {Grade}/{Stage} {Question}");

            var prompt = $"【本文】{Passage}\n{Question}";
            return new CurriculumQuestion(Stage, prompt, Answer, Distractors, Explanation,
                Skill: "passage-" + Focus, Reading: new(Focus, Depth, Scene, First, Second, Link));
        }
    }

    private static void AddExtendedReading(List<CurriculumUnit> units)
    {
        // Multiple passages share a practice skill so a missed question can
        // be retried with another text in the same course and stage.
        foreach (var grade in UpperReading().Concat(MiddleReading()).Concat(HighReading()).GroupBy(r => r.Grade))
        {
            var index = units.FindIndex(u => u.Grade == grade.Key && u.SubjectId == "japanese" &&
                u.TopicId == (u.Grade <= 6 ? "bun" : "dokkai"));
            if (index < 0) throw new InvalidOperationException($"No reading course for grade {grade.Key}");
            var unit = units[index];
            units[index] = unit with { Questions = [.. unit.Questions, .. grade.Select(r => r.ToQuestion())] };
        }
    }
}
