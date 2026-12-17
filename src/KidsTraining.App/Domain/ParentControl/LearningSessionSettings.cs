namespace KidsTraining.App.Domain.ParentControl;

internal sealed record LearningSessionSettings(
    int QuestionCount,
    int PassLine,
    int SchoolGrade,
    bool PreferSchoolGrade)
{
    public const int MinimumQuestionCount = 10;
    public const int MaximumQuestionCount = 50;
    public const int MinimumPassLine = 1;
    public const int MinimumSchoolGrade = 1;
    public const int MaximumSchoolGrade = 12;

    public static IEnumerable<int> SchoolGrades =>
        Enumerable.Range(MinimumSchoolGrade, MaximumSchoolGrade - MinimumSchoolGrade + 1);

    public static string SchoolGradeRange =>
        $"{FormatSchoolGrade(MinimumSchoolGrade)}〜{FormatSchoolGrade(MaximumSchoolGrade)}";

    // 23/30 keeps the pass ratio near the long-standing 15/20 (75%) default.
    public static LearningSessionSettings Default { get; } = new(30, 23, 1, false);

    public static LearningSessionSettings Normalize(
        int? questionCount,
        int? passLine,
        int? schoolGrade = null,
        bool? preferSchoolGrade = null)
    {
        var count = Math.Clamp(questionCount ?? Default.QuestionCount, MinimumQuestionCount, MaximumQuestionCount);
        var pass = Math.Clamp(passLine ?? Default.PassLine, MinimumPassLine, count);
        var grade = Math.Clamp(schoolGrade ?? Default.SchoolGrade, MinimumSchoolGrade, MaximumSchoolGrade);
        return new LearningSessionSettings(count, pass, grade, preferSchoolGrade ?? Default.PreferSchoolGrade);
    }

    public static string FormatSchoolGrade(int schoolGrade)
    {
        var grade = Math.Clamp(schoolGrade, MinimumSchoolGrade, MaximumSchoolGrade);
        return grade switch
        {
            <= 6 => $"小学{grade}年",
            <= 9 => $"中学{grade - 6}年",
            _ => $"高校{grade - 9}年",
        };
    }
}
