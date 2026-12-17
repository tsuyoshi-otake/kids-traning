namespace KidsTraining.App.Domain.Learning;

internal static partial class CurriculumPolicy
{
    // High-school subjects have course sequences, not one nationally fixed year.
    // Grade 10..12 are a suggested order. Unit practice can open any enabled course.
    private const string HighJapaneseSource = "https://www.mext.go.jp/content/20250410-mxt_kyoiku01-100002620_02.pdf";
    private const string HighSocialSource = "https://www.mext.go.jp/content/20220802-mxt_kyoiku02-100002620_03.pdf";
    private const string HighCivicsSource = "https://www.mext.go.jp/content/20211102-mxt_kyoiku02-100002620_04.pdf";
    private const string HighMathematicsSource = "https://www.mext.go.jp/content/20260115-mxt_kyoiku02-100002620_04.pdf";
    private const string HighScienceSource = "https://www.mext.go.jp/content/20250311-mxt_kyoiku02-100002620_05.pdf";
    private const string HighEnglishSource = "https://www.mext.go.jp/content/1407073_09_1_2.pdf";
    private const string HighInformationSource = "https://www.mext.go.jp/content/1407073_11_1_2.pdf";
    private const string HighInquirySource = "https://www.mext.go.jp/content/20260115-mxt__kyoiku01_2_9.pdf";

    private static void AddHighSchool(Action<string, string, int, string, string, string, CurriculumQuestion[]> add)
    {
        AddHighMath(add);
        AddHighJapanese(add);
        AddHighScience(add);
        AddHighSocial(add);
        AddHighEnglish(add);
        AddHighActivities(add);
    }
}
