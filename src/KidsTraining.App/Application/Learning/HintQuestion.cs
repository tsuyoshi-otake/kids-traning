using System.Text;
using System.Text.RegularExpressions;

namespace KidsTraining.App.Application.Learning;

// One current task and at most one prior teacher message. Grading, raw
// conversation history and the solution stay out of the API request.
internal sealed record TutorTurn(int Index, int Count, string Task, string? Previous, string? Approach = null)
{
    public bool IsValid() => Count is >= 1 and <= 12 && Index >= 1 && Index <= Count &&
        !string.IsNullOrWhiteSpace(Task) && Task.Length <= 400 &&
        (Previous is null || Previous.Length <= 400) &&
        Approach is null or "brief" or "concrete" or "remainder" or "clue";
}

// Check the confirmed text locally. Recognizable contact details should never
// reach the network. This heuristic cannot identify all personal information.
internal static class HintQuestion
{
    public const int MaxLength = 400;

    private static readonly Regex PersonalDetails = new(
        @"@|https?://|www\.|〒|(?:\d[-ー−().]*){10}|(?:私|わたし|ぼく|僕|俺|おれ)の(?:名前|なまえ|住所|じゅうしょ|学校|がっこう|電話|でんわ)|" +
        @"(?:小学校|中学校|高校)の?\d年\d組|(?:住所|じゅうしょ|電話番号|でんわばんごう|メールアドレス|パスワード)(?:は|が|:)|丁目\d|番地\d",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.NonBacktracking);

    public static bool ContainsPersonalDetails(string text)
    {
        var normalized = text.Normalize(NormalizationForm.FormKC);
        return PersonalDetails.IsMatch(string.Concat(normalized.Where(c => !char.IsWhiteSpace(c))));
    }
}
