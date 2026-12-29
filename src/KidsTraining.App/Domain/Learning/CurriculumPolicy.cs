namespace KidsTraining.App.Domain.Learning;

internal sealed record CurriculumQuestionDisplay(
    string? Prompt = null,
    string? Answer = null,
    IReadOnlyList<string>? Choices = null,
    string? Explanation = null,
    string? ActivityPrompt = null);

internal sealed record CurriculumDiagram(string Kind, params int[] Values);

internal sealed record CurriculumQuestion(
    int Stage,
    string Prompt,
    string Answer,
    IReadOnlyList<string> Distractors,
    string Explanation,
    string? ActivityPrompt = null,
    CurriculumQuestionDisplay? Display = null,
    bool WrittenArithmetic = false,
    CurriculumFigure? Figure = null,
    string? ReadingTarget = null,
    CurriculumDiagram? Diagram = null,
    string? Skill = null,
    ReadingGuide? Reading = null,
    bool Late = false);

internal sealed record CurriculumUnit(
    string Id,
    string SubjectId,
    string TopicId,
    string Label,
    int Grade,
    int Order,
    IReadOnlyList<string> Prerequisites,
    string GeneratorKey,
    string AssessmentMode,
    string SourceReference,
    IReadOnlyList<CurriculumQuestion> Questions,
    IReadOnlyDictionary<int, string[]>? LateSkills = null);

internal static partial class CurriculumPolicy
{
    private const string JapaneseSource = "https://www.mext.go.jp/content/20220606-mxt_kyoiku02-100002607_002.pdf";
    private const string MathematicsSource = "https://www.mext.go.jp/content/20211102-mxt_kyoiku02-100002607_04.pdf";
    private const string SocialSource = "https://www.mext.go.jp/content/20230308-mxt_kyoiku02-100002607_003.pdf";
    private const string ScienceSource = "https://www.mext.go.jp/content/20211020-mxt_kyoiku02-100002607_05.pdf";
    private const string EnglishSource = "https://www.mext.go.jp/content/20220614-mxt_kyoiku02-100002607_11.pdf";
    private const string GeneralSource = "https://www.mext.go.jp/a_menu/shotou/new-cs/1384661.htm";
    private const string MiddleJapaneseSource = "https://www.mext.go.jp/component/a_menu/education/micro_detail/__icsFiles/afieldfile/2019/03/18/1387018_002.pdf";
    private const string MiddleMathematicsSource = "https://www.mext.go.jp/component/a_menu/education/micro_detail/__icsFiles/afieldfile/2019/03/18/1387018_004.pdf";
    private const string MiddleSocialSource = "https://www.mext.go.jp/component/a_menu/education/micro_detail/__icsFiles/afieldfile/2019/03/18/1387018_003.pdf";
    private const string MiddleScienceSource = "https://www.mext.go.jp/content/20210830-mxt_kyoiku01-100002608_05.pdf";
    private const string MiddleEnglishSource = "https://www.mext.go.jp/content/20210531-mxt_kyoiku01-100002608_010.pdf";
    private const string MiddleTechnologyHomeSource = "https://www.mext.go.jp/component/a_menu/education/micro_detail/__icsFiles/afieldfile/2019/03/18/1387018_009.pdf";
    private const string MiddleGeneralSource = "https://www.mext.go.jp/a_menu/shotou/new-cs/1387016.htm";

    private static readonly string[] TopicKeys =
    [
        "add", "sub", "mul", "clock", "kokugo", "hissan", "moji", "measure", "kazu", "shape", "div",
        "frac", "chart", "story", "bun", "goi", "dokkai", "eigo", "money", "groups", "order", "keyboard",
        "soroban", "shakai", "rika", "gijutsu", "sougou"
    ];

    private static readonly IReadOnlyList<CurriculumUnit> Units = BuildUnits();
    private static readonly IReadOnlyDictionary<string, CurriculumUnit> UnitsById =
        Units.ToDictionary(static unit => unit.Id, StringComparer.Ordinal);
    private static readonly IReadOnlyList<IReadOnlyList<string>> SubjectLanes =
        Units.GroupBy(static unit => unit.SubjectId, StringComparer.Ordinal)
            .Select(static group => (IReadOnlyList<string>)group.OrderBy(static unit => unit.Order).Select(static unit => unit.Id).ToArray())
            .ToArray();

    public const int MaximumGrade = 12;

    public static int NormalizeGrade(int grade) => Math.Clamp(grade, 1, MaximumGrade);

    public static IReadOnlyList<IReadOnlyList<string>> CurriculumLanes => SubjectLanes;

    public static IReadOnlyList<CurriculumUnit> AllUnits => Units;

    public static IReadOnlyList<string> AllTopics => TopicKeys;

    public static CurriculumUnit Unit(string unitId) =>
        UnitsById.TryGetValue(unitId, out var unit)
            ? unit
            : throw new KeyNotFoundException($"Unknown curriculum unit: {unitId}");

    public static bool IsAvailable(int grade, string topic) =>
        Units.Any(unit => unit.Grade == NormalizeGrade(grade) && string.Equals(unit.TopicId, topic, StringComparison.Ordinal));

    public static IReadOnlyList<string> TopicsForGrade(int grade) =>
        Units.Where(unit => unit.Grade == NormalizeGrade(grade))
            .Select(static unit => unit.TopicId)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

    public static IReadOnlyList<CurriculumUnit> UnitsForGrade(int grade) =>
        Units.Where(unit => unit.Grade == NormalizeGrade(grade)).ToArray();

    private static IReadOnlyList<CurriculumUnit> BuildUnits()
    {
        var units = new List<CurriculumUnit>();
        var previousBySubject = new Dictionary<string, string>(StringComparer.Ordinal);
        var orderBySubject = new Dictionary<string, int>(StringComparer.Ordinal);

        void Add(
            string subject,
            string topic,
            int grade,
            string slug,
            string label,
            string source,
            string generator,
            string assessment,
            IReadOnlyList<CurriculumQuestion>? questions = null)
        {
            var id = $"{subject}.g{grade}.{slug}";
            var prerequisites = previousBySubject.TryGetValue(subject, out var previous) ? new[] { previous } : [];
            var order = orderBySubject.TryGetValue(subject, out var currentOrder) ? currentOrder + 1 : 1;
            units.Add(new CurriculumUnit(
                id,
                subject,
                topic,
                label,
                grade,
                order,
                prerequisites,
                generator,
                assessment,
                source,
                questions ?? []));
            previousBySubject[subject] = id;
            orderBySubject[subject] = order;
        }

        void AddLegacyLane(string subject, int grade, string source, params string[] topics)
        {
            foreach (var topic in topics)
            {
                Add(subject, topic, grade, topic, $"{grade}年 {TopicLabel(topic)}", source, topic, "auto");
            }
        }

        void AddBank(
            string subject,
            string topic,
            int grade,
            string slug,
            string label,
            string source,
            params CurriculumQuestion[] questions) =>
            Add(
                subject,
                topic,
                grade,
                slug,
                label,
                source,
                "curriculum-bank",
                questions.Any(static question => question.ActivityPrompt is not null) ? "auto+activity" : "auto",
                questions);

        AddLegacyLane("math", 1, MathematicsSource, "kazu", "shape", "add", "sub", "clock", "measure", "story", "money", "groups", "chart");
        AddLegacyLane("japanese", 1, JapaneseSource, "moji", "bun", "kokugo", "goi", "dokkai");
        AddLegacyLane("keyboard", 1, GeneralSource, "keyboard");

        AddLegacyLane("math", 2, MathematicsSource, "chart", "clock", "add", "sub", "measure", "hissan", "story", "kazu", "money", "order", "groups", "mul", "shape", "frac");
        AddLegacyLane("japanese", 2, JapaneseSource, "kokugo", "bun", "goi", "dokkai", "moji");
        AddLegacyLane("keyboard", 2, GeneralSource, "keyboard");

        AddLegacyLane("math", 3, MathematicsSource, "mul", "div", "shape", "hissan", "kazu", "soroban", "add", "sub", "clock", "measure", "story", "order", "chart", "frac", "money", "groups");
        AddLegacyLane("japanese", 3, JapaneseSource, "kokugo", "bun", "goi", "dokkai", "moji");
        AddLegacyLane("social", 3, SocialSource, "shakai");
        AddLegacyLane("science", 3, ScienceSource, "rika");
        AddLegacyLane("english", 3, EnglishSource, "eigo");
        AddLegacyLane("integrated", 3, GeneralSource, "sougou");
        AddLegacyLane("keyboard", 3, GeneralSource, "keyboard");

        AddUpperGradeUnits(AddBank, Add);
        AddMiddleCore(AddBank);
        AddMiddleActivities(AddBank);
        AddDataFigureQuestions(units);
        AddHighSchool(AddBank);
        AddApplications(units);
        AddExtendedReading(units);
        MarkLateHalves(units);
        return units;
    }

    private static void AddApplications(List<CurriculumUnit> units)
    {
        var additions = UpperApplications().Concat(MiddleApplications()).Concat(HighApplications())
            .GroupBy(row => row.UnitId)
            .ToDictionary(group => group.Key, group => group.Select(row => row.Question).ToArray());
        for (var index = 0; index < units.Count; index++)
        {
            var unit = units[index];
            if (!additions.Remove(unit.Id, out var examples)) continue;
            var skills = unit.Questions.Select(q => (q.Stage, q.Skill)).ToHashSet();
            foreach (var q in examples)
            {
                if (string.IsNullOrWhiteSpace(q.Skill) || !skills.Contains((q.Stage, q.Skill)))
                    throw new InvalidOperationException($"Unknown application skill {unit.Id}/{q.Stage}/{q.Skill}");
            }
            units[index] = unit with
            {
                Questions = [.. unit.Questions, .. examples],
                AssessmentMode = examples.Any(q => q.ActivityPrompt is not null) ? "auto+activity" : unit.AssessmentMode
            };
        }
        if (additions.Count != 0)
            throw new InvalidOperationException($"Unknown application units: {string.Join(", ", additions.Keys)}");
    }

    private static void AddUpperGradeUnits(
        Action<string, string, int, string, string, string, CurriculumQuestion[]> addBank,
        Action<string, string, int, string, string, string, string, string, IReadOnlyList<CurriculumQuestion>?> add)
    {
        AddUpperMathematics(addBank);
        AddUpperJapanese(addBank, add);
        AddUpperScience(addBank);
        AddUpperSocial(addBank);
        AddUpperEnglish(addBank);
        AddUpperActivities(addBank);
    }

    private static void AddUpperMathematics(Action<string, string, int, string, string, string, CurriculumQuestion[]> add)
    {
        add("math", "kazu", 4, "number-calculation", "4年 大きな数・除法・小数・分数・概数・そろばん", MathematicsSource,
        [
            Q(1, "1億は 1万の いくつ分？", "10000", ["100", "1000", "100000"], "1億は10000万。1万が10000こ集まった数だよ。", skill: "large-unit-count"),
            Q(1, "1000万は 100万の いくつ分？", "10", ["100", "5", "1000"], "100万を10こ集めると1000万。1000÷100=10。", skill: "large-unit-count"),
            Q(1, "9000は 1000の いくつ分？", "9", ["90", "3", "900"], "1000が9こで9000。9000÷1000=9。", skill: "large-unit-count"),
            Q(1, "1兆は1億の何倍？", "10000倍", ["10倍", "100倍", "1000倍"], "万、億、兆と進むごとに10000倍。1億を10000こ集めると1兆だよ。", skill: "large-unit-count"),
            Q(1, "3億は1000万の何倍？", "30倍", ["3倍", "300倍", "3000倍"], "1億は1000万が10こ。3億なら10×3=30こ分だよ。", skill: "large-unit-count"),
            Q(1, "1万を250こ集めた数は？", "250万", ["25万", "2500万", "2億5000万"], "万を1つのまとまりとして数えよう。1万が250こなら250万だよ。", skill: "large-unit-compose"),
            Q(1, "2億と300万を合わせた数は？", "20300万", ["23000万", "2300万", "500万"], "1億は10000万。2億を20000万に直すと、20000万+300万=20300万。", skill: "large-unit-compose"),
            Q(2, "864÷24は？", "36", ["34", "38", "42"], "86に24は3回。86−72=14。4を下ろすと144。144÷24=6なので、答えは36。", writtenArithmetic: true, skill: "divide-two-digit"),
            Q(2, "775÷25は？", "31", ["29", "33", "35"], "77に25は3回。77−75=2。5を下ろすと25。25÷25=1なので、答えは31。", writtenArithmetic: true, skill: "divide-two-digit"),
            Q(2, "912÷24は？", "38", ["36", "39", "42"], "91に24は3回。91−72=19。2を下ろすと192。192÷24=8なので、答えは38。", writtenArithmetic: true, skill: "divide-two-digit"),
            Q(2, "936÷26は？", "36", ["32", "34", "46"], "93に26は3回。93−78=15。6を下ろすと156。26×6=156だから、答えは36。", writtenArithmetic: true, skill: "divide-two-digit"),
            Q(2, "672÷16は？", "42", ["41", "43", "52"], "67に16は4回。67−64=3。2を下ろすと32。32÷16=2なので、答えは42。", writtenArithmetic: true, skill: "divide-two-digit"),
            Q(2, "945÷35は？", "27", ["23", "25", "37"], "35×3は105で94をこえるよ。十の位に2を立て、94−70=24。245÷35=7なので27。", writtenArithmetic: true, skill: "divide-two-digit"),
            Q(2, "756÷14は？", "54", ["45", "52", "56"], "75に14は5回。75−70=5。6を下ろすと56。56÷14=4なので、答えは54。", writtenArithmetic: true, skill: "divide-two-digit"),
            Q(3, "3.6×4は？", "14.4", ["1.44", "7.2", "144"], "3.6を10倍して36×4=144。積を10で割って14.4。", writtenArithmetic: true, skill: "decimal-times-integer"),
            Q(3, "2.7×3は？", "8.1", ["8.7", "0.81", "81"], "2.7を10倍して27×3=81。積を10で割って8.1。", writtenArithmetic: true, skill: "decimal-times-integer"),
            Q(3, "3.48+1.7は？", "5.18", ["3.65", "4.18", "5.08"], "小数点をそろえよう。1.7は1.70。3.48+1.70=5.18。", writtenArithmetic: true, skill: "decimal-add"),
            Q(3, "6.2-0.85は？", "5.35", ["6.13", "5.45", "5.65"], "6.2を6.20と書こう。0.01が620こから85こへると535こ。答えは5.35。", writtenArithmetic: true, skill: "decimal-subtract"),
            Q(3, "8.4-1.76は？", "6.64", ["6.74", "7.64", "8.24"], "小数点をそろえて8.40と書くよ。0.01をもとにすると840−176=664。0.01が664こで6.64。", writtenArithmetic: true, skill: "decimal-subtract"),
            Q(3, "7.2÷3は？", "2.4", ["0.24", "24", "2.04"], "0.1が72こあるよ。3等分すると72÷3=24こ。0.1が24こで2.4。", writtenArithmetic: true, skill: "decimal-by-integer"),
            Q(3, "4.85+2.6は？", "7.45", ["5.11", "6.45", "7.41"], "小数点をそろえて2.6を2.60と書こう。0.85+0.60=1.45だから、4+2+1.45=7.45。", writtenArithmetic: true, skill: "decimal-add"),
            Q(3, "9.6÷4は？", "2.4", ["24", "0.24", "2.1"], "9.6は0.1が96こ。4等分すると96÷4=24こ。0.1が24こで2.4だよ。", writtenArithmetic: true, skill: "decimal-by-integer"),
            Q(4, "3/8と同じ大きさは？", "6/16", ["3/16", "6/8", "9/16"], "1つの部分をさらに2つに分けよう。分子と分母を2倍すると、3/8と6/16は同じ大きさ。", diagram: new("equivalent", 3, 8)),
            Q(4, "2/5と同じ大きさは？", "4/10", ["2/10", "4/5", "6/10"], "1つの部分をさらに2つに分けよう。分子と分母を2倍すると、2/5と4/10は同じ大きさ。", diagram: new("equivalent", 2, 5)),
            Q(4, "1/4と同じ大きさは？", "2/8", ["1/8", "2/4", "3/8"], "1つの部分をさらに2つに分けよう。分子と分母を2倍すると、1/4と2/8は同じ大きさ。", diagram: new("equivalent", 1, 4)),
            Q(4, "2/7+3/7は？", "5/7", ["5/14", "6/7", "1/7"], "1/7が2こと3こ。合わせて5こになるので5/7。", diagram: new("sum", 2, 7, 3, 7, 7)),
            Q(4, "5/8-2/8は？", "3/8", ["2/8", "7/8", "3/16"], "1/8が5こあるよ。2こ取ると3このこるので3/8。", diagram: new("difference", 5, 8, 2, 8, 8)),
            Q(4, "水が1/6Lと4/6Lある。合わせて何L？", "5/6L", ["5/12L", "3/6L", "4/6L"], "1/6Lを1つ分と見ると、1こ分と4こ分。合わせて5こ分で5/6Lだよ。", diagram: new("sum", 1, 6, 4, 6, 6)),
            Q(4, "7/9mのひもから2/9m切り取った。残りは何m？", "5/9m", ["5/18m", "2/9m", "1m"], "1/9mが7こ分あるよ。2こ分を取ると7−2=5こ分だから、残りは5/9m。", diagram: new("difference", 7, 9, 2, 9, 9)),
            Q(5, "3987を四捨五入して千の位までの概数にすると？", "4000", ["3000", "3900", "3980"], "千の位のすぐ右、百の位は9だよ。5以上なので千の位を3から4に上げ、下の3けたを0にして4000。", skill: "round-place"),
            Q(5, "6521を四捨五入して百の位までの概数にすると？", "6500", ["6600", "6000", "6520"], "百の位のすぐ右、十の位は2だね。5より小さいので百の位は5のまま、下の2けたを0にして6500。", skill: "round-place"),
            Q(5, "4382を四捨五入して十の位までの概数にすると？", "4380", ["4390", "4400", "4370"], "十の位のすぐ右、一の位は2だね。5より小さいので十の位は8のまま、一の位を0にして4380。", skill: "round-place"),
            Q(5, "そろばんの図が表す数は？ 真ん中が一の位だよ。", "12.6", ["126", "1.26", "12.1"], "左から十の位が1、一の位が2。右の位は0.1が5こと1こで0.6。合わせて12.6だよ。", diagram: new("decimalAbacus", 1, 2, 6)),
            Q(5, "図のそろばんで、一の位は真ん中だよ。どの数を表している？", "47.3", ["42.3", "4.73", "473"], "十の位は4、一の位は上のたま1こと下のたま2こで7。右の位は0.1が3こ。合わせて47.3だよ。", diagram: new("decimalAbacus", 4, 7, 3)),
            Q(5, "そろばんの図に0.2をたすといくつ？ 真ん中が一の位だよ。", "35.3", ["37.1", "35.1", "35.2"], "図の数は35.1。右の位で、下のたまをあと2こ上げよう。0.1が3こになるので35.3。", diagram: new("decimalAbacus", 3, 5, 1, 2), skill: "abacus-add"),
            Q(5, "そろばんの図に0.3をたすといくつ？ 真ん中が一の位だよ。", "26.4", ["29.1", "26.3", "26.1"], "図の数は26.1。右の位にある0.1が1こから4こに増えるよ。十と一の位はそのままで26.4だね。", diagram: new("decimalAbacus", 2, 6, 1, 3), skill: "abacus-add"),
            Q(5, "本が2450冊ある。四捨五入して百の位までの概数にすると？", "2500冊", ["2400冊", "2000冊", "2450冊"], "百の位の1つ右、十の位を見るよ。5なので切り上げて2500冊。", skill: "round-place"),
            Q(5, "買い物の代金は749円。四捨五入して百の位までの概数にすると？", "700円", ["750円", "800円", "740円"], "十の位は4だから切り捨てよう。一の位から順に丸めず、十の位を見て決めるよ。", skill: "round-place")
        ]);
        add("math", "shape", 4, "geometry-measurement", "4年 面積・角・四角形・直方体", MathematicsSource,
        [
            Q(1, "たて8cm、横6cmの長方形の面積は？", "48cm²", ["14cm²", "28cm²", "96cm²"], "1cm²のますが横に6こ、たてに8列。面積は8×6=48cm²。", diagram: new("area", 8, 6)),
            Q(1, "たて5cm、横9cmの長方形の面積は？", "45cm²", ["14cm²", "28cm²", "90cm²"], "1cm²のますが横に9こ、たてに5列。面積は5×9=45cm²。", diagram: new("area", 5, 9)),
            Q(1, "1辺が7cmの正方形の面積は？", "49cm²", ["14cm²", "28cm²", "98cm²"], "1cm²のますが横に7こ、たてに7列。面積は7×7=49cm²。", diagram: new("area", 7, 7)),
            Q(1, "たて3cm、横8cmの長方形の紙の面積は？", "24cm²", ["11cm²", "22cm²", "48cm²"], "1cm²のますを横に8こならべると1列。3列で3×8=24cm²だよ。", diagram: new("area", 3, 8)),
            Q(1, "1辺が6cmの正方形のタイルの面積は？", "36cm²", ["12cm²", "24cm²", "18cm²"], "正方形はたても横も6cm。1cm²のますが6列に6こずつで6×6=36cm²。", diagram: new("area", 6, 6)),
            Q(1, "たて4cm、横7cmの長方形の面積を求める式は？", "4×7", ["4+7", "(4+7)×2", "4×4"], "横に7こ分のますがたてに4列あるよ。面積はたて×横で4×7。", diagram: new("area", 4, 7)),
            Q(1, "たて6cm、横9cmの長方形を1cm²の正方形でしきつめる。何こいる？", "54こ", ["15こ", "30こ", "27こ"], "横に9こずつ、たてに6列ならぶよ。6×9=54だから54こいるね。", diagram: new("area", 6, 9)),
            Q(2, "1m²は何cm²？", "10000cm²", ["100cm²", "1000cm²", "100000cm²"], "1mは100cm。たても横も100cmだから、100×100=10000cm²。", diagram: new("squareUnits", 1, 100), skill: "area-to-small-unit"),
            Q(2, "1km²は何m²？", "1000000m²", ["1000m²", "10000m²", "100000m²"], "1kmは1000m。たても横も1000mだから、1000×1000=1000000m²。", diagram: new("squareUnits", 1, 1000), skill: "area-to-small-unit"),
            Q(2, "50000cm²は何m²？", "5m²", ["50m²", "500m²", "0.5m²"], "1m²は100×100=10000cm²。50000÷10000=5だから5m²。", diagram: new("squareUnits", 5, 100), skill: "area-to-large-unit"),
            Q(2, "3m²のマットの面積は何cm²？", "30000cm²", ["300cm²", "3000cm²", "300000cm²"], "1m²は100cm×100cmで10000cm²。3つ分なら10000×3=30000cm²。", diagram: new("squareUnits", 3, 100, 1), skill: "area-to-small-unit"),
            Q(2, "2km²の森の面積は何m²？", "2000000m²", ["2000m²", "20000m²", "200000m²"], "1km²は1辺が1000mの正方形の面積。1000×1000×2=2000000m²だよ。", diagram: new("squareUnits", 2, 1000, 1), skill: "area-to-small-unit"),
            Q(2, "広さが4000000m²の湖は何km²？", "4km²", ["40km²", "400km²", "4000km²"], "1km²は1000×1000=1000000m²。4000000m²はその4つ分だよ。", diagram: new("squareUnits", 4, 1000), skill: "area-to-large-unit"),
            Q(2, "70000cm²のじゅうたんは何m²？", "7m²", ["70m²", "700m²", "0.7m²"], "1m²は10000cm²。70000の中に10000が7つあるので7m²だよ。", diagram: new("squareUnits", 7, 100), skill: "area-to-large-unit"),
            Q(3, "直角は何度？", "90度", ["45度", "180度", "360度"], "1回転の4分の1が直角。360÷4=90度。", diagram: new("turn", 90)),
            Q(3, "平角(一直線)は何度？", "180度", ["90度", "270度", "360度"], "一直線まで回ると、直角が2つ分。90×2=180度。", diagram: new("turn", 180)),
            Q(3, "1回転した角の大きさは何度？", "360度", ["90度", "180度", "270度"], "一回転は直角4つ分なので90×4=360度。", diagram: new("turn", 360)),
            Q(3, "2本の直線が直角に交わるとき、どんな関係？", "垂直", ["平行", "合同", "対称"], "交わってできる角が90度なら、2本の直線は垂直だよ。", diagram: new("perpendicular")),
            Q(3, "2本の直線が垂直に交わっている。交わるところの角は何度？", "90度", ["45度", "120度", "180度"], "小さな四角のしるしは直角を表すよ。垂直な2本の直線の間にできる角は、どれも90度だよ。", diagram: new("perpendicular")),
            Q(3, "一直線になるまで回ると、直角のいくつ分？", "2つ分", ["1つ分", "3つ分", "4つ分"], "直角は90度、一直線になる角は180度。180÷90=2つ分だよ。", diagram: new("turn", 180), skill: "right-angle-count"),
            Q(3, "時計の長いはりが12から3まで進むと、何度回る？", "90度", ["30度", "120度", "180度"], "12から3までは1回転の4分の1。360÷4=90度で、直角と同じだよ。", diagram: new("turn", 90)),
            Q(3, "時計の長いはりが1回転すると、直角のいくつ分？", "4つ分", ["2つ分", "3つ分", "12こ分"], "1回転は360度。直角の90度がいくつ入るか考えると360÷90=4つ分。", diagram: new("turn", 360), skill: "right-angle-count"),
            Q(4, "向かい合う2組の辺が平行な四角形は？", "平行四辺形", ["正三角形", "台形", "直角三角形"], "向かい合う辺を2組とも見よう。どちらも平行なので平行四辺形。", diagram: new("parallel"), skill: "parallel-sides"),
            Q(4, "4つの辺の長さがすべて等しい四角形は？", "ひし形", ["台形", "長方形", "三角形"], "同じしるしの辺は同じ長さ。4辺すべてが等しいのがひし形。", diagram: new("rhombus")),
            Q(4, "同じ長さのぼう4本で、直角のない四角形を作った。何という形？", "ひし形", ["長方形", "正方形", "五角形"], "ぼうが4本とも同じ長さだから、4つの辺がすべて等しいね。図のような形はひし形だよ。", diagram: new("rhombus")),
            Q(4, "1組の辺だけが平行な四角形は？", "台形", ["平行四辺形", "ひし形", "正方形"], "上と下は平行。左と右は平行ではないので、1組だけが平行な台形だよ。", diagram: new("trapezoid"), skill: "parallel-sides"),
            Q(4, "平行四辺形で、向かい合う辺の長さはどうなる？", "等しい", ["一方が2倍になる", "一方が半分になる", "それぞれちがう"], "上と下、左と右をそれぞれくらべよう。向かい合う辺はどちらの組も同じ長さだよ。", diagram: new("parallel")),
            Q(4, "図の平行四辺形で、上の辺が7cmなら下の辺は何cm？", "7cm", ["14cm", "3.5cm", "28cm"], "上と下は向かい合う辺だよ。平行四辺形では向かい合う辺の長さが等しいので、下の辺も7cmだよ。", diagram: new("parallel", 7)),
            Q(4, "1辺が5cmのひし形。まわりの長さは？", "20cm", ["10cm", "15cm", "25cm"], "ひし形は4つの辺の長さがみんな同じ。5cmが4本分なので5×4=20cm。", diagram: new("rhombus", 5), skill: "rhombus-perimeter"),
            Q(4, "1辺が8cmのひし形の紙を、まわりにそってひもで1周する。ひもは何cmいる？", "32cm", ["16cm", "24cm", "64cm"], "1周すると同じ長さの辺を4本通るよ。8+8+8+8=32なので、ひもは32cmいるね。", diagram: new("rhombus", 8), skill: "rhombus-perimeter"),
            Q(4, "図の台形で、上の辺と平行なのはどの辺？", "下の辺", ["左の辺", "右の辺", "左と右の辺"], "上の辺と下の辺をどこまでものばしてみよう。交わらず、はばが同じだから平行だよ。", diagram: new("trapezoid"), skill: "parallel-sides"),
            Q(4, "図のひし形で、向かい合う辺が平行な組はいくつ？", "2組", ["1組", "3組", "0組"], "向かい合う辺を1組ずつ見ると、2組とも平行だよ。ひし形は平行四辺形のなかまだね。", diagram: new("rhombus", 0, 1), skill: "parallel-sides"),
            Q(5, "直方体の面の数は？", "6", ["4", "8", "12"], "上と下、前と後ろ、左と右。2面ずつ3組あるので2×3=6面。", diagram: new("box")),
            Q(5, "直方体の箱のすべての面に、1枚ずつ紙をはる。紙は何枚いる？", "6枚", ["4枚", "8枚", "12枚"], "上と下に2枚、前と後ろに2枚、左と右に2枚。全部で2+2+2=6枚だよ。", diagram: new("box")),
            Q(5, "直方体の辺の数は？", "12", ["6", "8", "10"], "たて、横、高さの向きに4本ずつ。見えない辺も合わせて4×3=12本。", diagram: new("edges")),
            Q(5, "直方体の形を、辺1つにつき1本のぼうで作る。ぼうは全部で何本いる？", "12本", ["4本", "6本", "8本"], "上の面のまわりに4本、下の面のまわりに4本。上下をつなぐ4本も足すと12本だよ。", diagram: new("edges")),
            Q(5, "直方体の頂点の数は？", "8", ["4", "6", "12"], "手前の面に4つ、おくの面に4つ。合わせて4+4=8つ。", diagram: new("vertices")),
            Q(5, "直方体の箱の頂点に、1こずつシールをはる。シールは全部で何こいる？", "8こ", ["4こ", "6こ", "12こ"], "上の面のかどに4こ、下の面のかどにも4こ。見えないかどにもはるので4+4=8こだよ。", diagram: new("vertices")),
            Q(5, "左下の点から右へ3ます、上へ2ます進んだ点は？", "B", ["A", "C", "D"], "まず右へ3ます進もう。そこから上へ2ます進むとBだよ。", diagram: new("position", 3, 2)),
            Q(5, "左下の黒い点から、右へ2ます、上へ3ます進むとどの点に着く？", "A", ["B", "C", "D"], "横に2ます進んだところから、上へ3ます数えよう。横とたての数を入れかえずに進むとAだよ。", diagram: new("position", 2, 3)),
            Q(5, "直方体の箱で、上の面と平行な面はどれ？", "下の面", ["前の面", "右の面", "左の面"], "上の面と向かい合うのは下の面。2つの面はどこまで広げても交わらないよ。", diagram: new("box", 1), skill: "parallel-faces"),
            Q(5, "直方体の箱の下の面に紙をはった。紙をはった面に平行なのはどの面？", "上の面", ["前の面", "後ろの面", "右の面"], "下の面と辺を共有する4つの面は、下の面と交わるよ。向かい合って交わらないのは上の面だね。", diagram: new("box", 1), skill: "parallel-faces"),
            Q(5, "直方体の1つの頂点に集まる辺は何本？", "3本", ["2本", "4本", "6本"], "箱のかどを1つ選ぼう。たて、横、高さの3つの向きに1本ずつ辺があるよ。", diagram: new("vertices", 1), skill: "vertex-edges"),
            Q(5, "直方体の箱の左上手前の頂点から、辺にそって線を引く。最初に進める向きはいくつ？", "3つ", ["2つ", "4つ", "8つ"], "しるしのある頂点から、右へ、下へ、おくへと進めるよ。1つの頂点には3本の辺が集まっているね。", diagram: new("vertices", 1), skill: "vertex-edges"),
            Q(5, "直方体の辺のうち、高さを表すたて向きの辺は何本？", "4本", ["2本", "6本", "8本"], "上の面の4つの頂点から下へ向かう辺を数えよう。見えない辺も入れて4本だよ。", diagram: new("edges", 1), skill: "height-edges"),
            Q(5, "直方体の箱の上と下の面をつなぐ辺に、1本ずつテープをはる。何本いる？", "4本", ["3本", "6本", "12本"], "上の面の4つのかどを見よう。それぞれのかどから下の面まで1本ずつ辺があるから、テープは4本だよ。", diagram: new("edges", 1), skill: "height-edges")
        ]);
        add("math", "chart", 4, "relations-data", "4年 変化・表・折れ線グラフ・二次元表", MathematicsSource,
        [
            Q(1, "時刻と気温の変化を表すのに向くグラフは？", "折れ線グラフ", ["円グラフ", "絵グラフ", "帯グラフ"], "時間による変化は折れ線グラフで捉えやすい。", skill: "line-chart-purpose"),
            Q(1, "折れ線グラフのたてじくに書くものは？", "調べる量と単位", ["調べた人の名前", "グラフの色", "紙の大きさ"], "たてじくには調べる量と単位、よこじくには時こくなどを書く。", skill: "line-chart-axes"),
            Q(1, "月ごとの気温を折れ線グラフにする目的は？", "変化の様子を捉えるため", ["合計を大きく見せるため", "月の名前を覚えるため", "一つの月をくわしく見るため"], "折れ線グラフは時間による変化を捉えやすい。", skill: "line-chart-purpose"),
            Q(1, "気温を1時間ごとに調べた。折れ線グラフの横じくに書くのは？", "時こく", ["気温の単位", "最高気温", "平均の気温"], "いつ調べたかを横じくに、何度だったかをたてじくに表すと、変化が読み取れるよ。", skill: "line-chart-axes"),
            Q(1, "たてじくの10度から20度までが5ます。1ますは何度？", "2度", ["1度", "4度", "5度"], "10度から20度までの差は10度。5ますに等しく分けるので10÷5=2度。", skill: "line-chart-scale"),
            Q(1, "折れ線グラフで1ますは2cm。10cmの線から上に3ますの点は？", "16cm", ["13cm", "6cm", "20cm"], "3ます分は2×3=6cm。10cmの線から数えるので、10+6=16cmだよ。", skill: "line-chart-scale"),
            Q(1, "朝8時から昼12時まで1時間ごとに気温を調べる。両はしの時こくも入れると点はいくつ？", "5つ", ["3つ", "4つ", "6つ"], "8時、9時、10時、11時、12時の5回だよ。間は4つでも、点は5つあるね。", skill: "count-time-points"),
            Q(1, "午後1時から午後4時まで、1時間ごとに水温を調べた。はじめと終わりも入れると点はいくつ？", "4つ", ["2つ", "3つ", "5つ"], "午後1時、2時、3時、4時に調べるよ。3時間の間に、はじめの点も入れて4つの点ができるね。", skill: "count-time-points"),
            Q(2, "1個120円の品を□個買う代金を表す式は？", "120×□", ["120+□", "□÷120", "120-□"], "1個分×個数で全体の代金になる。", skill: "product-expression"),
            Q(2, "1本80円のえんぴつを□本買う代金を表す式は？", "80×□", ["80+□", "□÷80", "80-□"], "1本分×本数で全体の代金になる。", skill: "product-expression"),
            Q(2, "1人に△個ずつ配るとき、5人分の個数を表す式は？", "△×5", ["△+5", "5÷△", "△-5"], "1人分×人数で全体の個数になる。", skill: "product-expression"),
            Q(2, "赤いひもは6cmから12cmに、青いひもは4cmから12cmになった。もとの何倍かが大きいのは？", "青いひも", ["赤いひも", "同じ", "くらべられない"], "赤は12÷6=2倍、青は12÷4=3倍。同じ12cmでも、もとの長さがちがうね。", diagram: new("multiple", 6, 4, 12)),
            Q(2, "赤いひもは3cmから18cmに、青いひもは6cmから18cmになった。もとの何倍かが大きいのは？", "赤いひも", ["青いひも", "同じ", "くらべられない"], "赤は18÷3=6倍、青は18÷6=3倍だね。もとの長さが短い赤の方が、もとの何倍かは大きくなるよ。", diagram: new("multiple", 3, 6, 18)),
            Q(2, "40ページの本を□ページ読んだ。残りのページ数を表す式は？", "40-□", ["40+□", "□-40", "40÷□"], "全部の40ページから読んだ分を引こう。たとえば10ページ読めば40−10=30ページだよ。", skill: "remainder-expression"),
            Q(2, "60枚の色紙から□枚を使った。残りの枚数を表す式は？", "60-□", ["□-60", "60+□", "60÷□"], "はじめにあった60枚から使った分を引くよ。たとえば8枚を使うと60−8=52枚残るね。", skill: "remainder-expression"),
            Q(2, "24このあめを□人で同じ数ずつ分ける。1人分の数を表す式は？", "24÷□", ["□÷24", "24×□", "24-□"], "全部の数を人数で割るよ。たとえば4人なら24÷4=6こずつだね。", skill: "share-expression"),
            Q(2, "長さ36cmのテープを同じ長さに□等分する。1本分の長さをcmで表す式は？", "36÷□", ["□÷36", "36×□", "36-□"], "全部の長さを分ける数で割るよ。たとえば3等分なら36÷3=12cmになるね。", skill: "share-expression"),
            Q(2, "はじめに水が5Lある。毎分2Lずつ入れると、□分後の水の量を表す式は？", "5+2×□", ["(5+2)×□", "5×□+2", "5+2+□"], "□分間に入る水は2×□L。はじめの5Lを1回だけ足すよ。", skill: "multiple-and-offset"),
            Q(2, "箱にカードが8枚ある。毎日3枚ずつ入れると、□日後の枚数を表す式は？", "8+3×□", ["(8+3)×□", "8×□+3", "8+3+□"], "□日で増えるカードは3×□枚。はじめの8枚は、増えた枚数に1回だけ足すよ。", skill: "multiple-and-offset"),
            Q(3, "2つの条件で人数を分類する表は？", "二次元表", ["年表", "時刻表", "数直線"], "行と列に別々の条件を置く。", skill: "classify-two-ways"),
            Q(3, "好きな教科と学年を同時に分類する表は？", "二次元表", ["折れ線グラフ", "数直線", "えグラフ"], "行と列に2つの条件を置いて整理する。", skill: "classify-two-ways"),
            Q(3, "二次元表の交わるますに書く数は？", "両方の条件に当てはまる人数", ["一方の条件に当てはまる人数", "調べた全員の人数", "どちらにも当てはまらない人数"], "行と列の条件を両方満たす人数を書く。", skill: "classify-two-ways"),
            Q(3, "犬が好きな人が12人。そのうち、ねこも好きな人が5人。犬だけが好きな人は？", "7人", ["5人", "12人", "17人"], "犬が好きな12人を、ねこも好きな人とそうでない人に分けよう。12−5=7人。", skill: "table-missing-part"),
            Q(3, "1組で本を借りた人は9人、借りなかった人は16人。1組の合計は？", "25人", ["7人", "16人", "26人"], "借りた人と借りなかった人で1組の全員になるよ。9+16=25人。", skill: "table-group-total"),
            Q(3, "赤組と白組で走った人は全部で18人。赤組で走った人が11人なら、白組で走った人は？", "7人", ["6人", "9人", "29人"], "走った人だけを見よう。合計の18人から赤組の11人を引くと白組は7人。", skill: "table-missing-part"),
            Q(3, "2クラスで本を読んだのは1組が8人、2組が10人。読まなかったのは合わせて7人。読んだ人の合計は？", "18人", ["15人", "17人", "25人"], "表の「読んだ」の列だけをたてに足そう。8+10=18人。読まなかった7人は入れないよ。", skill: "table-group-total"),
            Q(4, "折れ線が右上がりの区間で分かることは？", "値が増えている", ["値が減っている", "値が同じ", "値が0"], "右へ進むほど点が高いので値は増える。", skill: "line-chart-direction"),
            Q(4, "折れ線が右下がりの区間で分かることは？", "値が減っている", ["値が増えている", "値が同じ", "値が0"], "右へ進むほど点が低いので値は減る。", skill: "line-chart-direction"),
            Q(4, "折れ線が水平な区間で分かることは？", "値が変わらない", ["値が増えている", "値が減っている", "値が消える"], "高さが同じなら値は変わらない。", skill: "line-chart-direction"),
            Q(4, "気温が9時に14度、10時に18度。折れ線はどのように変わる？", "4度上がる", ["4度下がる", "2度上がる", "変わらない"], "後の18度の方が高いよ。18−14=4だから、折れ線は右上がりで4度上がるよ。", skill: "line-chart-change"),
            Q(4, "気温は1時に25度、2時に22度、3時に21度。1時から3時までに何度下がった？", "4度", ["1度", "3度", "5度"], "はじめと終わりの気温をくらべよう。25−21=4度。3度と1度に分けても同じだね。", skill: "line-chart-change"),
            Q(4, "水温が8時に10度、9時に12度、10時に17度、11時に18度。いちばん上がったのは？", "9時から10時", ["8時から9時", "10時から11時", "どれも同じ"], "1時間ごとに2度、5度、1度と上がったよ。5度上がったところがいちばん急な右上がりだね。", skill: "line-chart-change"),
            Q(4, "草の高さが月曜に7cm、火曜に9cm、水曜に9cm、木曜に10cm。折れ線が水平なのは？", "火曜から水曜", ["月曜から火曜", "水曜から木曜", "月曜から木曜"], "火曜と水曜はどちらも9cm。点の高さが同じなので、結ぶ線は水平になるよ。", skill: "line-chart-direction"),
            Q(5, "表の縦と横の合計を確かめる理由は？", "分類漏れを見つけるため", ["人数の単位を変えるため", "表の順番を入れかえるため", "いちばん多い数を消すため"], "合計を照合すると重複や漏れに気付きやすい。", skill: "table-check-totals"),
            Q(5, "アンケート結果を表にまとめる利点は？", "全体の傾向を比べやすい", ["答えた人の名前が分かる", "答えた理由がくわしく分かる", "答えた時こくが分かる"], "表にすると数の多さや傾向を比較しやすい。", skill: "table-purpose"),
            Q(5, "みんなの好きな遊びを、遊びごとの人数の表にした。この表から何が分かる？", "いちばん人気の遊び", ["それぞれの人の名前", "遊んだ時間", "遊びを選んだ理由"], "同じ遊びを選んだ人数がまとまっているよ。数をくらべれば、いちばん多くの人が選んだ遊びが分かるね。", skill: "table-purpose"),
            Q(5, "二次元表で行と列の合計が一致しないとき考えられることは？", "数え間違いがある", ["天気が悪い", "グラフの色が違う", "人気がない"], "合計が合わないときは集計ミスを疑う。", skill: "table-check-totals"),
            Q(5, "30人を1人1回ずつ数えたはずが、表の合計は28人。合計は何人分少ない？", "2人分", ["1人分", "3人分", "58人分"], "正しい合計は30人。30−28=2人分少ないから、数え忘れがないか調べよう。", skill: "table-check-totals"),
            Q(5, "1組24人と2組26人を分けた表。列の合計を全部足すと何人になるはず？", "50人", ["2人", "24人", "52人"], "どの列にも1人を1回だけ数えるなら、行と列で全員の数は同じ。24+26=50人だよ。", skill: "table-group-total"),
            Q(5, "赤組は18人、白組は22人。全員を1人1回ずつ好きな色で分けた表で、色ごとの人数の合計は？", "40人", ["4人", "20人", "44人"], "組で分けても、色で分けても、全員の数は変わらないよ。赤組と白組を足すと18+22=40人だね。", skill: "table-group-total"),
            Q(5, "40人が赤、白、青から1色ずつ選んだ。赤が15人、白が11人なら、青は何人？", "14人", ["4人", "25人", "26人"], "赤と白で15+11=26人。全員の40人から26人を引くと、青は14人だよ。", skill: "table-missing-part"),
            Q(5, "36人が好きなくだものを1つずつ選んだ。りんごが13人、みかんが9人で、残りはバナナ。バナナは何人？", "14人", ["4人", "22人", "23人"], "りんごとみかんで13+9=22人。全員の36人から22人を引くと、バナナを選んだ人は14人だよ。", skill: "table-missing-part"),
            Q(5, "32人が1つずつ選んだはずが、表の合計は35人。表の合計は何人分多い？", "3人分", ["2人分", "7人分", "67人分"], "35−32=3人分多いね。同じ人を2回数えていないか、もとの記録と見くらべよう。", skill: "table-check-totals")
        ]);

        add("math", "kazu", 5, "number-calculation", "5年 整数の性質・小数の乗除・分数", MathematicsSource,
        [
            Q(1, "24の約数はどれ？", "6", ["5", "7", "10"], "24÷6=4で割り切れる。", skill: "find-divisors"),
            Q(1, "18の約数はどれ？", "9", ["8", "7", "5"], "18÷9=2で割り切れる。", skill: "find-divisors"),
            Q(1, "30の約数ではないものは？", "7", ["5", "6", "10"], "30の約数は1,2,3,5,6,10,15,30。7は入っていない。", skill: "find-divisors"),
            Q(1, "36このあめを同じ数ずつ、余りなく分けられる人数は？", "9人", ["5人", "7人", "8人"], "36を割り切れる数をさがそう。36÷9=4なので、9人に4こずつ配れるね。", skill: "find-divisors"),
            Q(1, "20の約数を小さい順に並べた。1、2、4、□、10、20。□は？", "5", ["3", "6", "8"], "かけて20になる組は1と20、2と10、4と5。4と組になる5が入るよ。", skill: "find-divisors"),
            Q(1, "ある数の約数が1と7の2つだけ。その数は？", "7", ["1", "14", "49"], "どんな正の整数も自分自身を約数にもつよ。いちばん大きい約数はその数自身だから7。", skill: "find-divisors"),
            Q(1, "16と28の両方の約数はどれ？", "4", ["6", "7", "8"], "16÷4=4、28÷4=7。どちらも割り切れるので4は共通の約数だよ。", skill: "common-divisors"),
            Q(1, "18と30の公約数はどれ？", "6", ["5", "9", "12"], "両方を割り切れる数を選ぼう。18÷6=3、30÷6=5。6はどちらの約数にもなっているよ。", skill: "common-divisors"),
            Q(2, "4と6の最小公倍数は？", "12", ["10", "18", "24"], "4と6の最初の共通する倍数は12。", skill: "least-common-multiple"),
            Q(2, "3と5の最小公倍数は？", "15", ["8", "10", "30"], "3と5の最初の共通する倍数は15。", skill: "least-common-multiple"),
            Q(2, "6と8の最小公倍数は？", "24", ["14", "48", "16"], "6と8の最初の共通する倍数は24。", skill: "least-common-multiple"),
            Q(2, "赤い光は4秒ごと、青い光は10秒ごとに光る。今、同時に光った。次にそろうのは何秒後？", "20秒後", ["10秒後", "14秒後", "40秒後"], "10の倍数を順に調べよう。10は4で割れないけれど、20は4で割り切れるよ。", skill: "least-common-multiple"),
            Q(2, "8と12の最小公倍数は？", "24", ["4", "20", "48"], "12、24、36と12の倍数を調べよう。最初に8で割り切れる数は24だよ。", skill: "least-common-multiple"),
            Q(2, "赤い花12本と白い花18本を使い切る。どの組も色ごとに同じ本数にすると、最大で何組作れる？", "6組", ["3組", "9組", "12組"], "12と18の両方を割り切れる最大の数は6。赤2本、白3本ずつで6組作れるよ。", skill: "common-divisors"),
            Q(2, "えんぴつ16本とノート24冊を余りなく分ける。どの人もえんぴつの本数とノートの冊数がそれぞれ同じになるとき、最大で何人に配れる？", "8人", ["4人", "12人", "16人"], "16と24の公約数は1、2、4、8。最大の8人に配ると、1人分はえんぴつ2本とノート3冊だよ。", skill: "common-divisors"),
            Q(2, "たて6cm、横9cmの同じタイルを向きをそろえてしきつめる。最小の正方形の1辺は？", "18cm", ["3cm", "15cm", "54cm"], "たては6の倍数、横は9の倍数だよ。最初にそろうのは6×3=9×2=18cm。", skill: "least-common-multiple"),
            Q(3, "2.4×0.5は？", "1.2", ["0.12", "2.9", "12"], "0.5倍は半分なので1.2。", writtenArithmetic: true, skill: "decimal-times-decimal"),
            Q(3, "1.5×0.4は？", "0.6", ["0.06", "6", "0.9"], "15×4=60として小数点を2けた戻す。", writtenArithmetic: true, skill: "decimal-times-decimal"),
            Q(3, "3.2×0.25は？", "0.8", ["0.08", "8", "1.28"], "32×25=800として小数点を3けた戻す。", writtenArithmetic: true, skill: "decimal-times-decimal"),
            Q(3, "1.8×0.6は？", "1.08", ["10.8", "0.108", "1.8"], "18×6=108。両方の数を10倍して計算したので、積を100で割って1.08。", writtenArithmetic: true, skill: "decimal-times-decimal"),
            Q(3, "2.3×1.2は？", "2.76", ["27.6", "0.276", "2.36"], "23×12=276。小数部分は合わせて2けた。小数点を左へ2けた動かして2.76。", writtenArithmetic: true, skill: "decimal-times-decimal"),
            Q(3, "0.7×0.8は？", "0.56", ["5.6", "0.056", "1.5"], "7×8=56を100で割ると0.56。1より小さい0.8をかけるので、0.7より小さくなるよ。", writtenArithmetic: true, skill: "decimal-times-decimal"),
            Q(3, "4.5×0.4は？", "1.8", ["18", "0.18", "4.9"], "45×4=180。小数点を左へ2けた動かすと1.80。最後の0を取って1.8だよ。", writtenArithmetic: true, skill: "decimal-times-decimal"),
            Q(4, "3.6÷0.9は？", "4", ["0.4", "3", "40"], "両方を10倍して36÷9。", writtenArithmetic: true, skill: "decimal-by-decimal"),
            Q(4, "4.8÷0.6は？", "8", ["0.8", "80", "48"], "両方を10倍して48÷6。", writtenArithmetic: true, skill: "decimal-by-decimal"),
            Q(4, "2.7÷0.3は？", "9", ["0.9", "90", "27"], "両方を10倍して27÷3。", writtenArithmetic: true, skill: "decimal-by-decimal"),
            Q(4, "5.6÷0.8は？", "7", ["0.7", "8", "70"], "両方を10倍して56÷8=7。0.8×7=5.6でも確かめられるよ。", writtenArithmetic: true, skill: "decimal-by-decimal"),
            Q(4, "4.2÷0.7は？", "6", ["0.6", "7", "60"], "0.1を単位にすると、42この中に7こずつのまとまりが42÷7=6組あるよ。", writtenArithmetic: true, skill: "decimal-by-decimal"),
            Q(4, "6.3÷0.9は？", "7", ["0.7", "9", "70"], "割る数を整数にするために、両方を10倍しよう。63÷9=7だよ。", writtenArithmetic: true, skill: "decimal-by-decimal"),
            Q(4, "1.6÷0.4は？", "4", ["0.4", "6", "40"], "1.6の中に0.4がいくつ入るかな。両方を10倍すると16÷4=4だよ。", writtenArithmetic: true, skill: "decimal-by-decimal"),
            Q(5, "2/3+1/4は？", "11/12", ["3/7", "3/12", "8/12"], "分母を12にそろえよう。2/3は8/12、1/4は3/12。分子を足すと11/12。", diagram: new("sum", 2, 3, 1, 4, 12)),
            Q(5, "5/6-1/4は？", "7/12", ["4/2", "4/12", "9/12"], "分母を12にそろえよう。5/6は10/12、1/4は3/12。分子を引くと7/12。", diagram: new("difference", 5, 6, 1, 4, 12)),
            Q(5, "1/2+1/3は？", "5/6", ["2/5", "2/6", "3/6"], "分母を6にそろえよう。1/2は3/6、1/3は2/6。分子を足すと5/6。", diagram: new("sum", 1, 2, 1, 3, 6)),
            Q(5, "3/4+1/6は？", "11/12", ["4/10", "4/12", "2/3"], "分母を12にそろえよう。3/4は9/12、1/6は2/12。分子を足すと11/12。", diagram: new("sum", 3, 4, 1, 6, 12)),
            Q(5, "2/5Lの水と1/2Lの水を合わせると何L？", "9/10L", ["3/7L", "3/10L", "7/10L"], "1/10Lをもとにしよう。2/5Lは4こ分、1/2Lは5こ分。合わせて9こ分だよ。", diagram: new("sum", 2, 5, 1, 2, 10)),
            Q(5, "3/4mのひもを1/3m使った。残りは何m？", "5/12m", ["2/7m", "2/12m", "7/12m"], "4と3の最小公倍数は12。3/4は9/12、1/3は4/12。9/12−4/12=5/12だよ。", diagram: new("difference", 3, 4, 1, 3, 12)),
            Q(5, "5/6-1/2は？", "1/3", ["2/3", "1/6", "4/8"], "1/2を3/6に直すと5/6−3/6=2/6。分子と分母を2で割って1/3。", diagram: new("difference", 5, 6, 1, 2, 6))
        ]);
        add("math", "shape", 5, "geometry-measurement", "5年 体積・合同・多角形・円周・面積", MathematicsSource,
        [
            Q(1, "たて4cm、横3cm、高さ5cmの直方体の体積は？", "60cm³", ["12cm³", "20cm³", "120cm³"], "底面積は4×3=12cm²。高さは5cmだから体積は12×5=60cm³。", diagram: new("volume", 4, 3, 5)),
            Q(1, "たて7cm、横4cm、高さ3cmの直方体の体積は？", "84cm³", ["14cm³", "28cm³", "168cm³"], "底面積は7×4=28cm²。高さは3cmだから体積は28×3=84cm³。", diagram: new("volume", 7, 4, 3)),
            Q(1, "1辺が4cmの立方体の体積は？", "64cm³", ["12cm³", "16cm³", "48cm³"], "底面積は4×4=16cm²。高さは4cmだから体積は16×4=64cm³。", diagram: new("volume", 4, 4, 4)),
            Q(1, "たて3cm、横5cm、高さ2cmの箱と同じ大きさを、1cm³の積み木で作る。何こいる？", "30こ", ["10こ", "15こ", "20こ"], "1段に3×5=15こならぶよ。2段重ねるので15×2=30こ。", diagram: new("volume", 3, 5, 2)),
            Q(1, "1辺が3cmの立方体の体積は？", "27cm³", ["9cm³", "18cm³", "36cm³"], "底面は1辺3cmの正方形。面積は3×3=9cm²。高さも3cmだから9×3=27cm³。", diagram: new("volume", 3, 3, 3)),
            Q(1, "たて5cm、横6cm、高さ4cmの直方体の体積は？", "120cm³", ["15cm³", "30cm³", "60cm³"], "高さ1cm分の体積は5×6×1=30cm³。その4段分なので30×4=120cm³。", diagram: new("volume", 5, 6, 4)),
            Q(1, "たて2cm、横6cm、高さ5cmの直方体の体積を求める式は？", "2×6×5", ["2+6+5", "2×6+5", "(2+6)×5"], "底面積は2×6。高さ5cm分を積み重ねるので、さらに5をかけるよ。", diagram: new("volume", 2, 6, 5)),
            Q(2, "1Lは何cm³？", "1000cm³", ["100cm³", "10000cm³", "10cm³"], "1Lは1辺10cmの立方体の体積。10×10×10=1000cm³。", diagram: new("capacity", 1000), skill: "capacity-to-volume"),
            Q(2, "1mLは何cm³？", "1cm³", ["10cm³", "100cm³", "1000cm³"], "1Lは1000mLで1000cm³。どちらも1000で割ると、1mLは1cm³。", diagram: new("capacity", 1), skill: "capacity-to-volume"),
            Q(2, "2.5Lは何cm³？", "2500cm³", ["250cm³", "25000cm³", "2050cm³"], "1Lは1000cm³。2Lと0.5Lに分けて2000+500=2500cm³。", diagram: new("capacity", 2500), skill: "capacity-to-volume"),
            Q(2, "1.5Lの水の体積は何cm³？", "1500cm³", ["150cm³", "1050cm³", "15000cm³"], "1Lは1000cm³。0.5Lはその半分の500cm³。合わせて1500cm³だよ。", diagram: new("capacity", 1500), skill: "capacity-to-volume"),
            Q(2, "水そうに水が4000cm³入っている。何L？", "4L", ["0.4L", "40L", "400L"], "1Lは1000cm³。4000cm³の中に1000cm³が4つ入るから4Lだよ。", diagram: new("capacity", 4, 1000), skill: "volume-to-capacity"),
            Q(2, "350mLのジュースを2本合わせると何cm³？", "700cm³", ["350cm³", "70cm³", "7000cm³"], "1mLは1cm³。1本の体積は350cm³だから、2本分は350×2=700cm³。", diagram: new("capacity", 350, 2), skill: "capacity-to-volume"),
            Q(2, "内側のたて10cm、横20cmの直方体の水そうに、深さ5cmまで水を入れた。水は何L？", "1L", ["0.1L", "10L", "100L"], "水の体積は10×20×5=1000cm³。1000cm³は1Lだよ。", diagram: new("capacity", 10, 20, 5), skill: "volume-to-capacity"),
            Q(3, "形も大きさも同じ図形を何という？", "合同", ["相似", "平行", "対称"], "向きを変えても、ぴったり重ねられる2つの図形を合同という。", diagram: new("congruent")),
            Q(3, "合同な図形で対応する辺の長さは？", "等しい", ["2倍になる", "半分になる", "変わることがある"], "同じしるしのついた辺を重ねよう。両方の端がそろうから長さが等しい。", diagram: new("congruent")),
            Q(3, "もとの三角形と合同な三角形をかきたい。次のうち、それだけで形と大きさが決まるのは？", "3辺の長さ", ["1辺の長さ", "面積", "3つの角の大きさ"], "まず1辺をかこう。その両はしから、残りの2辺の長さをコンパスでとって交わった点が、もう1つの頂点だよ。", diagram: new("congruent")),
            Q(3, "正六角形の中心のまわりを6等分した角は何度？", "60度", ["30度", "90度", "120度"], "中心のまわりは360度。6つの角が等しいので360÷6=60度。", diagram: new("regular", 6)),
            Q(3, "五角形の1つの頂点から対角線を引いて三角形に分けると、いくつになる？", "3つ", ["2つ", "4つ", "5つ"], "となり合う頂点には対角線を引けないよ。1つの頂点から2本引くと、三角形が3つできるよ。", diagram: new("triangulate", 5)),
            Q(3, "図の六角形で、しるしのある頂点から引ける対角線を全部引いた。三角形はいくつできる？", "4つ", ["2つ", "3つ", "6つ"], "となりの2点をのぞくと、対角線を引ける頂点は3つ。3本の対角線で三角形が4つできるよ。", diagram: new("triangulate", 6)),
            Q(3, "正八角形の中心ととなり合う2つの頂点を結ぶ。中心にできる小さい方の角は？", "45度", ["30度", "60度", "135度"], "中心のまわりの360度を8等分しよう。360÷8=45度だよ。", diagram: new("regular", 8)),
            Q(3, "合同な三角形の一方の角が65度。もう一方の対応する角は？", "65度", ["25度", "115度", "130度"], "ぴったり重ねると対応する角の開き方も同じ。向きが変わっても65度だよ。", diagram: new("congruent", 65), skill: "same-angle"),
            Q(3, "図の2つの三角形は合同だよ。左の図で75度の角に対応する右の図の角は？", "75度", ["15度", "105度", "150度"], "右の三角形を半回転して重ねよう。左の75度の角とぴったり重なるので、対応する角も75度だよ。", diagram: new("congruent", 75), skill: "same-angle"),
            Q(4, "直径10cmの円のまわりの長さは？ 円周率は3.14とする。", "31.4cm", ["15.7cm", "62.8cm", "78.5cm"], "円周は直径の約3.14倍。直径が10cmなので10×3.14=31.4cm。", diagram: new("circle", 5, 1), skill: "circle-circumference"),
            Q(4, "底辺8cm、高さ4cmの平行四辺形の面積は？", "32cm²", ["16cm²", "24cm²", "12cm²"], "左の三角形を右に移すと長方形になるよ。底辺×高さで8×4=32cm²。", diagram: new("polygonArea", 8, 4, 8), skill: "parallelogram-area"),
            Q(4, "底辺が9cm、高さが5cmの平行四辺形の紙。面積は何cm²？", "45cm²", ["14cm²", "22.5cm²", "28cm²"], "左はしの三角形を切って右へ移すと、横9cm、たて5cmの長方形になるよ。9×5=45cm²。", diagram: new("polygonArea", 9, 5, 9), skill: "parallelogram-area"),
            Q(4, "底辺8cm、高さ5cmの三角形の面積は？", "20cm²", ["40cm²", "13cm²", "26cm²"], "同じ三角形を2つ合わせると平行四辺形。面積はその半分なので8×5÷2=20cm²。", diagram: new("polygonArea", 8, 5, 0), skill: "triangle-area"),
            Q(4, "上底4cm、下底8cm、高さ5cmの台形の面積は？", "30cm²", ["60cm²", "20cm²", "40cm²"], "同じ台形を2つ合わせると底辺12cmの平行四辺形。面積はその半分で(4+8)×5÷2=30cm²。", diagram: new("polygonArea", 8, 5, 4), skill: "trapezoid-area"),
            Q(4, "上底5cm、下底9cm、高さ6cmの台形の面積は？", "42cm²", ["30cm²", "54cm²", "84cm²"], "同じ台形をもう1つ合わせると底辺が5+9=14cmの平行四辺形になるよ。1つ分は14×6÷2=42cm²。", diagram: new("polygonArea", 9, 6, 5), skill: "trapezoid-area"),
            Q(4, "対角線の長さが8cmと6cmのひし形の面積は？", "24cm²", ["48cm²", "14cm²", "28cm²"], "対角線をたてと横にした長方形を考えよう。ひし形の面積はその半分で8×6÷2=24cm²。", diagram: new("diamondArea", 8, 6)),
            Q(4, "2本の対角線が12cmと9cmのひし形の面積は？", "54cm²", ["21cm²", "42cm²", "108cm²"], "対角線の長さを横とたてにした長方形の面積は12×9=108cm²。ひし形はその半分だから54cm²だよ。", diagram: new("diamondArea", 12, 9)),
            Q(4, "半径3cmの円のまわりの長さは？ 円周率は3.14とする。", "18.84cm", ["9.42cm", "28.26cm", "37.68cm"], "直径は半径の2倍で6cm。円周は直径×円周率だから6×3.14=18.84cm。", diagram: new("circle", 3, 0), skill: "circle-circumference"),
            Q(4, "底辺9cm、高さ6cmの三角形の面積は？", "27cm²", ["15cm²", "30cm²", "54cm²"], "同じ三角形を2枚合わせると、面積が9×6=54cm²の平行四辺形。1枚はその半分だよ。", diagram: new("polygonArea", 9, 6, 0), skill: "triangle-area"),
            Q(5, "三角柱の底面は何形？", "三角形", ["四角形", "円", "五角形"], "三角柱は合同な三角形を2つ底面にもつ。", diagram: new("prism", 3)),
            Q(5, "四角柱の底面は何形？", "四角形", ["三角形", "円", "五角形"], "四角柱は合同な四角形を2つ底面にもつ。", diagram: new("prism", 4)),
            Q(5, "円柱の底面は何形？", "円", ["四角形", "三角形", "五角形"], "円柱は合同な円を2つ底面にもつ。", diagram: new("prism", 0)),
            Q(5, "六角形の内側の角の大きさを全部足すと何度？", "720度", ["360度", "540度", "1080度"], "1つの頂点から対角線を引くと三角形が4つできるよ。三角形の角の和は180度。180×4=720度。", diagram: new("triangulate", 6), skill: "angle-sum"),
            Q(5, "三角柱の側面はいくつ？", "3つ", ["2つ", "5つ", "6つ"], "底面の三角形の辺に1つずつ側面がついているよ。辺は3本なので側面は3つ。", diagram: new("prism", 3, 1), skill: "prism-face-count"),
            Q(5, "四角柱の面は、底面と側面を合わせていくつ？", "6つ", ["4つ", "5つ", "8つ"], "上下の底面は2つ。底面の4つの辺に側面が1つずつあるので、2+4=6つだよ。", diagram: new("prism", 4, 2), skill: "prism-face-count"),
            Q(5, "五角形の内側の角の大きさを全部足すと何度？", "540度", ["180度", "360度", "900度"], "1つの頂点から対角線を2本引くと三角形が3つできるよ。180×3=540度。", diagram: new("triangulate", 5), skill: "angle-sum")
        ]);
        add("math", "chart", 5, "rate-statistics", "5年 平均・速さ・割合・円グラフ・帯グラフ", MathematicsSource,
        [
            Q(1, "6, 8, 10の平均は？", "8", ["6", "9", "24"], "3つの数の合計は6+8+10=24。3つに等しく分けると24÷3=8。", skill: "mean-value"),
            Q(1, "8と12の平均は？", "10", ["2", "4", "20"], "8と12の合計は20。2つに等しく分けると20÷2=10。", skill: "mean-value"),
            Q(1, "5, 7, 9, 11の平均は？", "8", ["7", "9", "32"], "5+7+9+11=32。4つに等しく分けると32÷4=8。", skill: "mean-value"),
            Q(1, "3, 5, 4, 8の平均は？", "5", ["4", "20", "6"], "3+5+4+8=20。4つの数の平均は20÷4=5。", skill: "mean-value"),
            Q(1, "4日間に読んだ本は2冊、0冊、3冊、3冊。1日平均は？", "2冊", ["3冊", "4冊", "8冊"], "合計は2+0+3+3=8冊。0冊の日も入れて4日間なので、8÷4=2冊だよ。", skill: "mean-value"),
            Q(1, "2本のえんぴつの長さは11cmと14cm。平均の長さは？", "12.5cm", ["12cm", "13cm", "25cm"], "合計は11+14=25cm。2本で等しく分けると25÷2=12.5cmだよ。", skill: "mean-value"),
            Q(2, "240kmを3時間で進む平均の速さは？", "80km/h", ["60km/h", "120km/h", "720km/h"], "3時間で240km。1時間あたりの道のりは240÷3=80km。時速80km。", diagram: new("speed", 240, 3)),
            Q(2, "180kmを2時間で進む平均の速さは？", "90km/h", ["60km/h", "120km/h", "360km/h"], "2時間で180km。1時間あたりの道のりは180÷2=90km。時速90km。", diagram: new("speed", 180, 2)),
            Q(2, "2時間で320km進む列車の時速は？", "160km/h", ["80km/h", "640km/h", "120km/h"], "2時間で320km。1時間あたりの道のりは320÷2=160km。時速160km。", diagram: new("speed", 320, 2)),
            Q(2, "水が毎分3Lずつ入る。空の水そうに入れ始めて、時間が2倍、3倍になると水の量は？", "2倍、3倍になる", ["3倍、4倍になる", "半分になる", "変わらない"], "1分で3L、2分で6L、3分で9L。水の量は時間に比例するよ。", skill: "direct-proportion"),
            Q(2, "1冊の重さが80gの同じノートを重ねる。冊数を2倍、3倍にすると、全部の重さは？", "2倍、3倍になる", ["3倍、4倍になる", "半分になる", "変わらない"], "1冊で80g、2冊で160g、3冊で240g。1冊分が同じなので、全部の重さは冊数に比例するよ。", skill: "direct-proportion"),
            Q(2, "自転車で45kmを3時間で走った。平均の時速は？", "15km/h", ["12km/h", "42km/h", "135km/h"], "道のりを時間で割ると1時間分になるよ。45÷3=15だから時速15km。", diagram: new("speed", 45, 3)),
            Q(2, "分速60mで8分歩くと何m進む？", "480m", ["68m", "420m", "540m"], "1分で60mずつ進むね。8分間の道のりは60×8=480m。", skill: "speed-distance"),
            Q(2, "時速70kmの速さで3時間進むと、道のりは何km？", "210km", ["73km", "140km", "280km"], "1時間に70km進むよ。3時間分の道のりは70×3=210kmだね。", skill: "speed-distance"),
            Q(2, "時速50kmで150km進むのにかかる時間は？", "3時間", ["2時間", "5時間", "30時間"], "1時間で50km。150kmの中に50kmがいくつあるか考えると150÷50=3時間。", skill: "speed-time"),
            Q(2, "分速80mで歩く。学校までの道のりが560mなら、何分かかる？", "7分", ["6分", "8分", "70分"], "1分に進む80mが、560mの中にいくつあるか考えよう。560÷80=7だから7分だよ。", skill: "speed-time"),
            Q(3, "3回のテストの平均が80点。3回の合計は？", "240点", ["83点", "160点", "320点"], "平均は同じ点数にならしたもの。80点が3回分なので80×3=240点。", skill: "mean-to-total"),
            Q(3, "3日間の平均は1日6km。1日目に4km、2日目に6km歩いた。3日目は？", "8km", ["6km", "10km", "18km"], "合計は6×3=18km。2日間で4+6=10kmだから、3日目は18−10=8km。", skill: "mean-to-total"),
            Q(3, "50人の20%は何人？", "10人", ["5人", "20人", "25人"], "20%は0.2。もとの50人に割合をかけると50×0.2=10人。", diagram: new("percent", 50, 20), skill: "percent-part"),
            Q(3, "80人の25%は何人？", "20人", ["16人", "25人", "40人"], "25%は全体の1/4。80人を4つに等しく分けると80÷4=20人。", diagram: new("percent", 80, 25), skill: "percent-part"),
            Q(3, "200円の30%は何円？", "60円", ["30円", "70円", "170円"], "30%は0.3。もとの200円に割合をかけると200×0.3=60円。", diagram: new("percent", 200, 30), skill: "percent-part"),
            Q(3, "120ページの本の25%を読んだ。何ページ読んだ？", "30ページ", ["25ページ", "40ページ", "90ページ"], "25%は100%を4等分した1つ分。120÷4=30ページだよ。", diagram: new("percent", 120, 25), skill: "percent-part"),
            Q(3, "300本の木のうち、10%がさくら。さくらは何本？", "30本", ["3本", "10本", "270本"], "10%は0.1。300本を10等分した1つ分だから300×0.1=30本だよ。", diagram: new("percent", 300, 10), skill: "percent-part"),
            Q(3, "60人のうち30%がバスで通う。バスで通う人は？", "18人", ["6人", "20人", "30人"], "10%は60÷10=6人。30%はその3つ分だから6×3=18人だよ。", diagram: new("percent", 60, 30), skill: "percent-part"),
            Q(3, "450円の20%は何円？", "90円", ["45円", "20円", "360円"], "20%は0.2。450×0.2=90円。全体を5等分しても同じだよ。", diagram: new("percent", 450, 20), skill: "percent-part"),
            Q(4, "全体に対する部分の割合を表すのに向くグラフは？", "円グラフ", ["折れ線グラフ", "数直線", "散布図"], "円全体を100%として割合を示す。", skill: "percent-chart-type"),
            Q(4, "割合を長方形の帯で表すグラフは？", "帯グラフ", ["折れ線グラフ", "円グラフ", "二次元表"], "帯グラフは全体を100%とした帯で割合を表す。", skill: "percent-chart-type"),
            Q(4, "円グラフ全体は360度。50%の部分は何度？", "180度", ["90度", "120度", "270度"], "50%は全体の半分。360度を2つに等しく分けると360÷2=180度。", diagram: new("halfPie"), skill: "pie-chart-angle"),
            Q(4, "円グラフの25%の部分。中心の角は何度？", "90度", ["25度", "45度", "180度"], "円全体は360度。25%は全体の4分の1だから、360÷4=90度だよ。", skill: "pie-chart-angle"),
            Q(4, "帯グラフで左はしから35%までが赤、そこから60%までが青。青は全体の何%？", "25%", ["35%", "60%", "95%"], "青の帯のはじまりは35%、終わりは60%。差をとると60−35=25%だよ。", skill: "band-chart-part"),
            Q(4, "帯グラフで赤が40%、青が35%、残りは白。白は何%？", "25%", ["5%", "65%", "75%"], "赤と青で40+35=75%。帯全体の100%から引くと白は25%だよ。", skill: "band-chart-part"),
            Q(4, "40人のクラスの円グラフで、給食が好きな人は円の半分。何人？", "20人", ["10人", "30人", "50人"], "円の半分は50%。全体の40人を2等分した1つ分なので、40÷2=20人。", diagram: new("halfPie", 40), skill: "percent-part"),
            Q(4, "32人のクラスで、読書が好きな人の割合は円グラフの50%。読書が好きな人は何人？", "16人", ["8人", "24人", "32人"], "円全体が32人だよ。50%はちょうど半分だから、32÷2=16人だね。", diagram: new("halfPie", 32), skill: "percent-part"),
            Q(5, "比べる量を求める式は？", "もとにする量×割合", ["もとにする量÷割合", "割合-もとにする量", "割合÷もとにする量"], "たとえば40人の25%を考えよう。もとにする40人に0.25をかけると10人だよ。", skill: "percent-part"),
            Q(5, "割合を求める式は？", "比べる量÷もとにする量", ["もとにする量÷比べる量", "比べる量×もとにする量", "比べる量-もとにする量"], "40人のうち10人なら、10÷40=0.25。もとにする40人で割るよ。", skill: "percent-rate"),
            Q(5, "もとにする量を求める式は？", "比べる量÷割合", ["比べる量×割合", "割合÷比べる量", "比べる量+割合"], "全体の25%が10人なら、□×0.25=10。全体は10÷0.25=40人。", skill: "percent-whole"),
            Q(5, "40問のうち32問正解した。正解した割合は何%？", "80%", ["8%", "20%", "32%"], "もとにする量は全部の40問。32÷40=0.8。百分率で表すと80%だよ。", skill: "percent-rate"),
            Q(5, "全体の20%が12人。全体は何人？", "60人", ["24人", "32人", "120人"], "20%が12人なら100%はその5倍。12×5=60人。12÷0.2でも求められるよ。", skill: "percent-whole"),
            Q(5, "800円の品を25%引きで買う。支払う金額は？", "600円", ["200円", "775円", "1000円"], "支払うのは100−25=75%。800×0.75=600円。200円は安くなった分だよ。", skill: "percent-part"),
            Q(5, "去年の花の数は50本。今年は去年の120%。今年は何本？", "60本", ["10本", "70本", "120本"], "120%は1.2倍。50×1.2=60本だよ。去年より20%分の10本が増えたね。", skill: "percent-part")
        ]);

        add("math", "frac", 6, "fraction-expression", "6年 分数の乗除・文字式", MathematicsSource,
        [
            Q(1, "2/3×3/5は？", "2/5", ["5/8", "6/8", "1/5"], "分子どうし、分母どうしを掛けると6/15。どちらも3で割ると2/5。", display: D(
                prompt: @"\(\frac{2}{3}\times\frac{3}{5}\) は？",
                answer: @"\(\frac{2}{5}\)",
                choices: [@"\(\frac{5}{8}\)", @"\(\frac{6}{8}\)", @"\(\frac{1}{5}\)"],
                explanation: @"分子どうし・分母どうしを掛けると \(\frac{6}{15}\)。どちらも3で割ると、**答えは \(\frac{2}{5}\) です。**"), diagram: new("product", 2, 3, 3, 5)),
            Q(1, "1/2×2/3は？", "1/3", ["2/3", "3/4", "7/6"], "分子は1×2=2、分母は2×3=6。2/6を2で約分して1/3。", diagram: new("product", 1, 2, 2, 3)),
            Q(1, "2/3×3/4は？", "1/2", ["5/7", "1/4", "3/2"], "分子は2×3=6、分母は3×4=12。6/12を6で約分して1/2。", diagram: new("product", 2, 3, 3, 4)),
            Q(1, "3/4×2/5は？", "3/10", ["5/9", "6/9", "3/20"], "分子は3×2=6、分母は4×5=20。6/20を2で約分して3/10。", diagram: new("product", 3, 4, 2, 5)),
            Q(1, "2/5×1/3は？", "2/15", ["3/8", "2/8", "6/5"], "2/5を3等分した1つ分だよ。分母は5×3=15、分子は2×1=2だから2/15。", diagram: new("product", 2, 5, 1, 3)),
            Q(1, "4/5×3/4は？", "3/5", ["7/9", "4/15", "3/20"], "分子の4と分母の4を先に約分しよう。残った分子は3、分母は5なので3/5。", diagram: new("product", 4, 5, 3, 4)),
            Q(1, "たて2/3m、横1/2mの長方形の面積は？", "1/3m²", ["3/5m²", "2/5m²", "4/3m²"], "1m²をたてに3等分、横に2等分した6ますのうち2ます分。2/6を約分すると1/3m²だよ。", diagram: new("product", 1, 2, 2, 3)),
            Q(2, "3/4÷2/5は？", "15/8", ["6/20", "5/6", "8/15"], "割る数2/5の逆数は5/2。3/4×5/2=15/8。", display: D(
                prompt: @"\(\frac{3}{4}\div\frac{2}{5}\) は？",
                answer: @"\(\frac{15}{8}\)",
                choices: [@"\(\frac{6}{20}\)", @"\(\frac{5}{6}\)", @"\(\frac{8}{15}\)"],
                explanation: @"割る数の逆数 \(\frac{5}{2}\) を掛けます。\(\frac{3}{4}\times\frac{5}{2}=\frac{15}{8}\) です。"), diagram: new("quotient", 3, 4, 2, 5)),
            Q(2, "2/3÷1/4は？", "8/3", ["3/8", "1/6", "6/4"], "割る数1/4の逆数は4。2/3×4=8/3。", diagram: new("quotient", 2, 3, 1, 4)),
            Q(2, "5/6÷1/3は？", "5/2", ["5/18", "2/5", "5/9"], "割る数1/3の逆数は3。5/6×3=15/6。3で約分して5/2。", diagram: new("quotient", 5, 6, 1, 3)),
            Q(2, "3/5÷1/2は？", "6/5", ["3/10", "5/6", "2/5"], "割る数1/2の逆数は2。3/5×2=6/5。半分を1つ分とすると、もとの数の2倍になるよ。", diagram: new("quotient", 3, 5, 1, 2)),
            Q(2, "1/2÷2/3は？", "3/4", ["1/3", "4/3", "2/5"], "1/2は3/6、2/3は4/6。4ますを1つ分とすると3ますはその3/4だよ。", diagram: new("quotient", 1, 2, 2, 3)),
            Q(2, "2/5÷3/4は？", "8/15", ["6/20", "15/8", "5/12"], "割る数3/4を逆数の4/3にしてかけよう。2/5×4/3=8/15。", diagram: new("quotient", 2, 5, 3, 4)),
            Q(2, "3/4Lの水を1/8Lずつコップに分ける。何杯分？", "6杯分", ["3杯分", "4杯分", "8杯分"], "3/4Lを1/8Lの何こ分かで見よう。3/4Lは6/8Lなので、1/8Lが6杯分だよ。", diagram: new("quotient", 3, 4, 1, 8)),
            Q(3, "1個x円の品を6個買う代金は？", "x×6円", ["x+6円", "x÷6円", "6-x円"], "1個の値段はx円。同じ値段の品を6個買うので、xに6をかけるよ。", skill: "product-expression"),
            Q(3, "1本y円のジュースを4本買う代金は？", "y×4円", ["y+4円", "y÷4円", "4-y円"], "1本の値段はy円。4本分はy×4。たとえばyが80なら80×4=320円。", skill: "product-expression"),
            Q(3, "1冊a円のノートを3冊買う代金は？", "a×3円", ["a+3円", "a÷3円", "3-a円"], "1冊の値段はa円。3冊分はa×3。たとえばaが90なら90×3=270円。", skill: "product-expression"),
            Q(3, "x枚の紙を5人で同じ枚数ずつ分ける。1人分の枚数を表す式は？", "x÷5", ["5÷x", "x×5", "x-5"], "全部の枚数を人数で割るよ。xが30なら30÷5=6枚だね。", skill: "share-expression"),
            Q(3, "長さa mのリボンを4本に等分する。1本分の長さをmで表す式は？", "a÷4", ["4÷a", "a×4", "a-4"], "全部の長さaを4等分するのでa÷4だよ。たとえば12mなら、12÷4=3mずつになるね。", skill: "share-expression"),
            Q(3, "長さa cmのひもから12cm切り取った。残りの長さをcmで表す式は？", "a-12", ["12-a", "a+12", "a÷12"], "もとの長さはa cm。使った12cmをそこから引くのでa−12だよ。", skill: "remainder-expression"),
            Q(3, "xページある本を25ページ読んだ。残りのページ数を表す式は？", "x-25", ["25-x", "x+25", "x÷25"], "全部のページ数を表すxから、読んだ25ページを引こう。xが100なら100−25=75ページ残るよ。", skill: "remainder-expression"),
            Q(3, "1辺がx cmの正方形。面積をcm²で表す式は？", "x×x", ["x×4", "x+x", "x÷2"], "面積はたて×横。正方形はどちらもx cmだよ。x×4はまわりの長さだね。", skill: "square-area-expression"),
            Q(3, "1辺がa mの正方形の花だんがある。面積をm²で表す式は？", "a×a", ["a+a", "a×4", "a÷4"], "面積はたて×横だよ。たても横もa mだからa×a。1辺が3mなら3×3=9m²になるね。", skill: "square-area-expression"),
            Q(3, "1冊120円のノートをx冊買う。xが5のときの代金は？", "600円", ["125円", "24円", "500円"], "代金を表す式は120×x。xに5を入れると120×5=600円だよ。", skill: "product-expression"),
            Q(4, "分数で割るときに行うことは？", "逆数を掛ける", ["分母だけ足す", "分子だけ引く", "小数点を消す"], "割る数の分子と分母を入れかえて掛ける。たとえば2/3で割るときは3/2を掛ける。", skill: "divide-by-reciprocal"),
            Q(4, "2/3÷4/5を計算するときにかける数は？", "5/4", ["4/5", "3/2", "2/1"], "割る数4/5の逆数5/4を掛ける。", skill: "divide-by-reciprocal"),
            Q(4, "3を分母が1の分数で表すと？", "3/1", ["1/3", "3/2", "1/1"], "整数は分母が1の分数にできる。3÷1=3なので3/1だよ。", skill: "whole-to-fraction"),
            Q(4, "整数8と同じ大きさで、分母が1の分数は？", "8/1", ["1/8", "8/2", "1/1"], "分数の線は割り算を表すよ。8÷1は8のままなので、8を分数にすると8/1だよ。", skill: "whole-to-fraction"),
            Q(4, "7/9にかけると1になる数は？", "9/7", ["7/9", "2/9", "1/7"], "かけて1になる数が逆数だよ。7/9×9/7=63/63=1になるね。", skill: "find-reciprocal"),
            Q(4, "整数5の逆数は？", "1/5", ["5/1", "5/5", "1/4"], "5は分数で表すと5/1。分子と分母を入れかえると1/5。5×1/5=1だよ。", skill: "find-reciprocal"),
            Q(4, "4/7÷2/3と同じ答えになる式は？", "4/7×3/2", ["7/4×2/3", "4/7×2/3", "7/4×3/2"], "割る数の2/3だけを逆数にしよう。割られる数4/7はそのままにして、3/2をかけるよ。", skill: "divide-by-reciprocal"),
            Q(4, "0.4の逆数は？", "5/2", ["2/5", "1/4", "4/1"], "0.4を分数にすると4/10=2/5。分子と分母を入れかえると5/2だよ。", skill: "find-reciprocal"),
            Q(5, "1本x円のペンを3本買い、500円を出した。おつりを表す式は？", "500-x×3", ["x×3-500", "500-x-3", "500÷3-x"], "代金はx×3円。出した500円から代金を引くよ。", skill: "multiple-and-offset"),
            Q(5, "1mで120円のリボンを3/4m買う。代金は？", "90円", ["160円", "30円", "40円"], "1/4mは120÷4=30円。3つ分なので30×3=90円。", skill: "fraction-price"),
            Q(5, "3/4mで90円のリボン。1mの代金は？", "120円", ["90円", "30円", "360円"], "1/4mは90÷3=30円。1mはその4つ分なので30×4=120円。", skill: "fraction-unit-price"),
            Q(5, "1kgで600円の米を2/3kg買う。代金は？", "400円", ["200円", "300円", "900円"], "1/3kgは600÷3=200円。2/3kgはその2倍なので200×2=400円だよ。", skill: "fraction-price"),
            Q(5, "2/5mで80円のテープ。1mでは何円？", "200円", ["32円", "40円", "400円"], "1/5mは80÷2=40円。1mはその5倍なので40×5=200円。80÷2/5と同じだね。", skill: "fraction-unit-price"),
            Q(5, "1本x円のペン2本と150円のノート1冊を買う。代金を表す式は？", "x×2+150", ["(x+150)×2", "x+150×2", "x+2+150"], "2本買うのはペンだけ。ペン2本の代金x×2にノート1冊分の150を足そう。", skill: "multiple-and-offset"),
            Q(5, "水がx Lある。その3/5を使った。残りの水の量をLで表す式は？", "x×2/5", ["x×3/5", "x÷2/5", "x-3/5"], "全部を1とすると残る割合は1−3/5=2/5。水の量xに残る割合をかけよう。", skill: "fraction-remaining"),
            Q(5, "a mのリボンの2/7を使った。残りの長さをmで表す式は？", "a×5/7", ["a×2/7", "a÷5/7", "a-2/7"], "リボン全体を7等分して2つ分使うと、5つ分が残るね。全体の長さaに5/7をかけるよ。", skill: "fraction-remaining")
        ]);
        add("math", "shape", 6, "geometry-measurement", "6年 対称・拡大縮小・面積・体積", MathematicsSource,
        [
            Q(1, "1本の直線で折ると重なる図形は？", "線対称", ["点対称", "合同でない", "平行"], "折り目になる直線が対称の軸。", diagram: new("fold")),
            Q(1, "線対称な図形で対称の軸に関して対応する点を結ぶと軸と？", "垂直に交わる", ["平行になる", "ぴったり重なる", "ななめに交わる"], "対応する点を結ぶ線分は対称の軸と垂直に交わる。", diagram: new("fold")),
            Q(1, "正方形の対称の軸の数は？", "4", ["1", "2", "8"], "たてと横の真ん中で折ると2本。対角線で折るとさらに2本で、合わせて4本。", diagram: new("axes")),
            Q(1, "線対称な図形で、ある点は対称の軸から3cmのところにある。対応する点は軸から何cm？", "3cm", ["1.5cm", "6cm", "9cm"], "軸で折ると2つの点は重なるよ。軸の反対側に同じ3cmだけ進んだところだよ。", diagram: new("fold", 3, 1), skill: "symmetry-distance"),
            Q(1, "線対称な図形で、対応する2点を結ぶ線分は8cm。片方の点から対称の軸までの長さは？", "4cm", ["2cm", "8cm", "16cm"], "対称の軸は線分をちょうど半分に分けるよ。8÷2=4cmだね。", diagram: new("fold", 8, 2), skill: "symmetry-distance"),
            Q(1, "正方形の対称の軸のうち、頂点を通るものは何本？", "2本", ["1本", "3本", "4本"], "頂点を通る折り目は、向かい合う頂点を結ぶ2本の対角線だよ。", diagram: new("axes", 1)),
            Q(1, "正方形の対称の軸のうち、辺の真ん中を通るものは何本？", "2本", ["1本", "4本", "8本"], "向かい合う辺の真ん中を結ぼう。たてと横に1本ずつ、合わせて2本だよ。", diagram: new("axes", 2)),
            Q(2, "1つの点を中心に180度回すと重なる図形は？", "点対称", ["線対称", "拡大図", "縮図"], "中心を対称の中心という。", diagram: new("rotation")),
            Q(2, "点対称な図形で対応する点と対称の中心を結んだ長さの関係は？", "対称の中心から等しい距離にある", ["一方がもう一方の2倍になる", "長さの間に決まりはない", "対称の中心に近い方が長い"], "対応する点は対称の中心から等距離にある。", diagram: new("rotation"), skill: "symmetry-distance"),
            Q(2, "平行四辺形は点対称な図形と言えるか？", "言える", ["言えない", "線対称のときだけ言える", "正方形のときだけ言える"], "平行四辺形は対角線の交点を中心に点対称である。", diagram: new("rotation")),
            Q(2, "点対称な図形で、対応する2点を結ぶ線分の真ん中にあるのは？", "対称の中心", ["辺のはし", "図形の外の点", "必ず頂点"], "180度回すと2点が入れかわるよ。回転の中心は2点を結ぶ線分のちょうど真ん中だよ。", diagram: new("rotation"), skill: "rotation-center"),
            Q(2, "点対称な図形で、ある頂点から対称の中心までは4cmです。この頂点から、対応する頂点までの長さは何cm？", "8cm", ["2cm", "4cm", "16cm"], "中心から反対側へさらに4cm進むと、対応する頂点だよ。4+4=8cmになるね。", diagram: new("rotation", 4, 1), skill: "symmetry-distance"),
            Q(2, "平行四辺形の対称の中心はどこ？", "対角線の交点", ["1つの頂点", "1辺の真ん中", "1辺の外側"], "2本の対角線はそれぞれの真ん中で交わるよ。そこを中心に半回転すると、向かい合う頂点が重なるね。", diagram: new("rotation"), skill: "rotation-center"),
            Q(2, "点対称な図形で、対応する2点の間は12cm。1つの点から対称の中心までは何cm？", "6cm", ["3cm", "12cm", "24cm"], "対称の中心は2点を結ぶ線分の真ん中。12cmを2等分するから6cmだよ。", diagram: new("rotation", 12, 2), skill: "symmetry-distance"),
            Q(3, "半径4cmの円の面積を表す式は？", "4×4×3.14", ["4×2×3.14", "4×3.14", "8×8"], "半径は4cm。円の面積は半径×半径×円周率。4×4×3.14=50.24cm²。", diagram: new("circle", 4, 0)),
            Q(3, "半径5cmの円の面積を表す式は？", "5×5×3.14", ["5×2×3.14", "5×3.14", "10×10"], "半径は5cm。円の面積は半径×半径×円周率。5×5×3.14=78.5cm²。", diagram: new("circle", 5, 0)),
            Q(3, "直径8cmの円の面積を表す式は？", "4×4×3.14", ["8×8×3.14", "4×3.14", "8×3.14"], "半径は直径の半分なので8÷2=4cm。面積は4×4×3.14=50.24cm²。", diagram: new("circle", 4, 1)),
            Q(3, "池をたて約20m、横 約30mの長方形とみると、面積はおよそ何m²？", "600m²", ["50m²", "100m²", "300m²"], "出た部分とへこんだ部分をならして長方形とみよう。20×30=600なので、およそ600m²。", diagram: new("estimate", 20, 30)),
            Q(3, "半径3cmの円の面積は？ 円周率は3.14とする。", "28.26cm²", ["9.42cm²", "18.84cm²", "56.52cm²"], "半径を2回かけてから円周率をかけよう。3×3×3.14=9×3.14=28.26cm²。", diagram: new("circle", 3, 0)),
            Q(3, "直径12cmの円の面積は？ 円周率は3.14とする。", "113.04cm²", ["37.68cm²", "56.52cm²", "452.16cm²"], "半径は12÷2=6cm。面積は6×6×3.14=113.04cm²だよ。", diagram: new("circle", 6, 1)),
            Q(3, "池をたて約12m、横が約18mの長方形とみると、面積はおよそ何m²？", "216m²", ["30m²", "60m²", "108m²"], "池のふちのでこぼこをならして長方形とみるよ。12×18=216だからおよそ216m²。", diagram: new("estimate", 12, 18)),
            Q(4, "底面積12cm²、高さ5cmの角柱の体積は？", "60cm³", ["17cm³", "34cm³", "120cm³"], "底面積は12cm²。高さ5cmなので体積は12×5=60cm³。", diagram: new("base", 12, 5)),
            Q(4, "底面積20cm²、高さ6cmの角柱の体積は？", "120cm³", ["26cm³", "52cm³", "240cm³"], "底面積は20cm²。高さ6cmなので体積は20×6=120cm³。", diagram: new("base", 20, 6)),
            Q(4, "底面積15cm²、高さ4cmの角柱の体積は？", "60cm³", ["19cm³", "38cm³", "240cm³"], "底面積は15cm²。高さ4cmなので体積は15×4=60cm³。", diagram: new("base", 15, 4)),
            Q(4, "底面の半径が2cm、高さが5cmの円柱の体積は？ 円周率は3.14とする。", "62.8cm³", ["12.56cm³", "31.4cm³", "125.6cm³"], "底面は円なので、面積は2×2×3.14=12.56cm²。高さをかけると12.56×5=62.8cm³。", diagram: new("cylinderVolume", 2, 5)),
            Q(4, "底面積18cm²、高さ3cmの角柱の体積は？", "54cm³", ["21cm³", "36cm³", "108cm³"], "高さ1cm分の体積は18cm³。その3つ分なので18×3=54cm³だよ。", diagram: new("base", 18, 3)),
            Q(4, "底面の半径が3cm、高さが4cmの円柱の体積は？ 円周率は3.14とする。", "113.04cm³", ["28.26cm³", "37.68cm³", "75.36cm³"], "底面積は3×3×3.14=28.26cm²。高さをかけると28.26×4=113.04cm³。", diagram: new("cylinderVolume", 3, 4)),
            Q(4, "底面積24cm²、高さ5cmの角柱の体積を求める式は？", "24×5", ["24+5", "24×5÷2", "24÷5"], "底面積はすでに分かっているね。高さ1cm分の体積24cm³が5つ分あるよ。", diagram: new("base", 24, 5)),
            Q(5, "もとの図で3cmの辺は、2倍の拡大図では何cm？", "6cm", ["1.5cm", "3cm", "9cm"], "もとの長さ3cmを2倍にするよ。3×2＝6cm。拡大図だから、もとより長くなるね。", diagram: new("scale", 3, 2, 1), skill: "scale-enlarge"),
            Q(5, "もとの図で2cmの辺は、3倍の拡大図では何cm？", "6cm", ["1.5cm", "2cm", "5cm"], "もとの長さ2cmが3つ分。2×3＝6cmだよ。拡大図の辺はもとより長いね。", diagram: new("scale", 2, 3, 1), skill: "scale-enlarge"),
            Q(5, "もとの図で8cmの辺は、1/2の縮図では何cm？", "4cm", ["16cm", "2cm", "6cm"], "縮図の長さは、もとの8cmを2等分した1つ分。8÷2＝4cmで、もとより短くなるね。", diagram: new("scale", 8, 1, 2), skill: "scale-reduce"),
            Q(5, "1辺が4cmの正方形を3倍に拡大すると、1辺は何cm？", "12cm", ["7cm", "8cm", "16cm"], "対応する辺はどれも3倍。4cmが3つ分で4×3=12cmだよ。", diagram: new("scale", 4, 3, 1), skill: "scale-enlarge"),
            Q(5, "長さ9cmの辺を1/3の縮図にかくと何cm？", "3cm", ["6cm", "9cm", "27cm"], "もとの長さを3等分した1つ分だよ。9×1/3=3cmになるね。", diagram: new("scale", 9, 1, 3), skill: "scale-reduce"),
            Q(5, "長さ6cmの辺を3/2倍の拡大図にかくと何cm？", "9cm", ["3cm", "4cm", "12cm"], "6cmの半分は3cm。その3つ分にするから6÷2×3=9cmだよ。", diagram: new("scale", 6, 3, 2), skill: "scale-enlarge"),
            Q(5, "1辺20cmの正方形を1/5の縮図にする。縮図の1辺は？", "4cm", ["5cm", "15cm", "100cm"], "もとの1辺の長さに1/5をかけるよ。20×1/5=4cmになるね。", diagram: new("scale", 20, 1, 5), skill: "scale-reduce")
        ]);
        add("math", "chart", 6, "ratio-data", "6年 比・比例・データ・場合の数", MathematicsSource,
        [
            Q(1, "12:18を最も簡単な比にすると？", "2:3", ["3:2", "6:9", "12:6"], "両方を6で割ろう。12÷6=2、18÷6=3。最も簡単な比は2:3。", diagram: new("ratio", 12, 18, 6)),
            Q(1, "15:25を最も簡単な比にすると？", "3:5", ["5:3", "5:15", "15:5"], "両方を5で割ろう。15÷5=3、25÷5=5。最も簡単な比は3:5。", diagram: new("ratio", 15, 25, 5)),
            Q(1, "8:20を最も簡単な比にすると？", "2:5", ["5:2", "4:10", "2:20"], "両方を4で割ろう。8÷4=2、20÷4=5。最も簡単な比は2:5。", diagram: new("ratio", 8, 20, 4)),
            Q(1, "赤い玉18こと白い玉12こ。赤と白の個数の比を最も簡単にすると？", "3:2", ["2:3", "9:6", "6:4"], "赤と白を6こずつまとめよう。赤は3組、白は2組なので、赤と白の順に3:2だよ。", diagram: new("ratio", 18, 12, 6)),
            Q(1, "10:25を最も簡単な比にすると？", "2:5", ["5:2", "2:25", "1:5"], "両方を5で割ると10÷5=2、25÷5=5。2と5はこれ以上同じ整数で小さくできないよ。", diagram: new("ratio", 10, 25, 5)),
            Q(1, "牛乳16mLと水20mL。牛乳と水の体積の比を最も簡単にすると？", "4:5", ["5:4", "8:10", "4:20"], "共通の単位4mLで考えると、牛乳は4つ分、水は5つ分。比は4:5だよ。", diagram: new("ratio", 16, 20, 4)),
            Q(1, "21:14を最も簡単な比にすると？", "3:2", ["2:3", "7:2", "3:7"], "21と14の最大公約数は7。両方を7で割ると、左は3、右は2だよ。", diagram: new("ratio", 21, 14, 7)),
            Q(2, "yがxに比例し、x=3でy=12。x=5では？", "20", ["14", "15", "60"], "yをxで割ると12÷3=4。比例するので、xが5のときも5×4=20。", diagram: new("proportion", 3, 12, 5), skill: "direct-proportion"),
            Q(2, "yがxに比例し、x=2でy=8。x=6では？", "24", ["12", "16", "48"], "yをxで割ると8÷2=4。比例するので、xが6のときも6×4=24。", diagram: new("proportion", 2, 8, 6), skill: "direct-proportion"),
            Q(2, "yがxに比例し、x=4でy=20。x=7では？", "35", ["23", "28", "140"], "yをxで割ると20÷4=5。比例するので、xが7のときも7×5=35。", diagram: new("proportion", 4, 20, 7), skill: "direct-proportion"),
            Q(2, "yがxに反比例し、x=2でy=12。x=6では？", "4", ["36", "6", "16"], "反比例ではx×yが一定。2×12=24なので、6×□=24。24÷6=4。", diagram: new("inverse", 2, 12, 6), skill: "inverse-proportion"),
            Q(2, "水を毎分同じ量ずつ入れる。3分で15L入った。8分で何L入る？", "40L", ["20L", "24L", "120L"], "1分に入る水は15÷3=5L。時間に比例するので8分では5×8=40Lだよ。", diagram: new("proportion", 3, 15, 8), skill: "direct-proportion"),
            Q(2, "面積が36cm²の長方形。たてが4cmのとき横は9cm。たてを6cmにすると横は何cm？", "6cm", ["3cm", "11cm", "13.5cm"], "たてと横の長さは反比例するよ。積はいつも36だから、横は36÷6=6cm。", diagram: new("inverse", 4, 9, 6), skill: "inverse-proportion"),
            Q(2, "yがxに反比例し、x=3でy=8。x=2のときのyは？", "12", ["4", "7", "16"], "x×yは3×8=24で一定。xが2ならyは24÷2=12。xが小さくなるとyは大きくなるよ。", diagram: new("inverse", 3, 8, 2), skill: "inverse-proportion"),
            Q(3, "2, 3, 3, 7, 10の最頻値は？", "3", ["2", "5", "10"], "最も多く現れる値は3。", skill: "mode-value"),
            Q(3, "4, 5, 5, 5, 8, 9の最頻値は？", "5", ["4", "8", "9"], "最も多く現れる値は5。", skill: "mode-value"),
            Q(3, "1, 2, 2, 6, 6, 6, 9の最頻値は？", "6", ["2", "9", "1"], "最も多く現れる値は6。", skill: "mode-value"),
            Q(3, "5人の読書の記録は4冊、1冊、7冊、4冊、9冊。最頻値は？", "4冊", ["1冊", "5冊", "9冊"], "4冊だけが2人で、ほかは1人ずつ。最も多く出た4冊が最頻値だよ。", skill: "mode-value"),
            Q(3, "6人の得点は8点、3点、6点、8点、5点、8点。最頻値は？", "8点", ["3点", "5点", "6点"], "8点が3人、ほかは1人ずつ。3は人数で、最頻値はその人たちの得点の8点だよ。", skill: "mode-value"),
            Q(3, "0、5、0、2、7、2、0の最頻値は？", "0", ["2", "3", "7"], "0も1つの値として数えるよ。0は3回、2は2回、ほかは1回なので最頻値は0だよ。", skill: "mode-value"),
            Q(3, "くつのサイズが21cmの人は3人、22cmは6人、23cmは4人。最頻値は？", "22cm", ["21cm", "23cm", "6cm"], "いちばん多いのは6人のところ。人数に対応するくつのサイズを読むので22cmだよ。", skill: "mode-value"),
            Q(4, "データを小さい順に並べた中央の値は？", "中央値", ["平均値", "最頻値", "最大値"], "小さい順に並べ、両はしから同じ数ずつ取りのぞく。中央が2つなら、その2つの平均が中央値。", skill: "median-value"),
            Q(4, "4人の記録は9秒、5秒、11秒、7秒。中央値は何秒？", "8秒", ["7秒", "9秒", "10秒"], "小さい順に5、7、9、11と並べるよ。中央の2つの平均は(7+9)÷2=8秒。", skill: "median-value"),
            Q(4, "資料の合計をデータの個数で割った値は？", "平均値", ["中央値", "最頻値", "最大値"], "合計÷個数で求めるのは平均値。", skill: "mean-value"),
            Q(4, "最も多く現れる値を何という？", "最頻値", ["中央値", "平均値", "範囲"], "最も多く現れる値を最頻値という。", skill: "mode-value"),
            Q(4, "記録が6回、9回、6回、12回、7回のとき、最頻値はどれ？", "6回", ["7回", "9回", "12回"], "最頻値は最も多く出る値のこと。6回という記録が2つあり、ほかは1つずつだから、最頻値は6回だよ。", skill: "mode-value"),
            Q(4, "5人の得点は8点、2点、10点、5点、4点。中央値は？", "5点", ["4点", "8点", "10点"], "小さい順に2、4、5、8、10と並べよう。5人なので真ん中の3番目、5点だよ。", skill: "median-value"),
            Q(4, "6人の記録は2回、8回、3回、12回、5回、10回。中央値は？", "6.5回", ["5回", "8回", "7回"], "2、3、5、8、10、12と並べるよ。中央の5と8を平均すると(5+8)÷2=6.5回。", skill: "median-value"),
            Q(4, "4人が読んだ本は1冊、2冊、3冊、14冊。平均値は？", "5冊", ["2.5冊", "3冊", "14冊"], "合計は1+2+3+14=20冊。4人でならすと20÷4=5冊。中央の2つの平均は中央値だよ。", skill: "mean-value"),
            Q(5, "表が比例か確かめる見方は？", "y÷xが一定", ["x+yが一定", "y-xが必ず0", "xだけを見る"], "xが0でないところで、対応するyをxで割ろう。比例なら商はいつも同じ数になる。", skill: "direct-proportion"),
            Q(5, "A、B、Cの3人から、1番と2番を1人ずつ決める。何通り？", "6通り", ["3通り", "9通り", "2通り"], "1番は3人から、2番はのこりの2人から選ぶよ。1番と2番が逆なら別なので3×2=6通り。", diagram: new("cases", 1), skill: "ordered-choices"),
            Q(5, "A、B、Cの3人から、班長と副班長を1人ずつ選ぶ。1人が両方はできないとき、何通り？", "6通り", ["2通り", "3通り", "9通り"], "班長がAなら副班長はBかC。班長を選ぶ3通りのそれぞれに2通りあるね。役がちがうので3×2=6通りだよ。", diagram: new("cases", 1), skill: "ordered-choices"),
            Q(5, "A、B、Cの3人から、2人の組を作る。順番を考えないと何通り？", "3通り", ["6通り", "9通り", "2通り"], "ABとBAは同じ組なので1回だけ数えよう。AB、AC、BCの3通り。", diagram: new("cases", 0), skill: "unordered-pairs"),
            Q(5, "xが2倍、3倍になるとyも2倍、3倍になるとき、xとyは？", "比例している", ["反比例している", "無関係である", "比例していない"], "xの倍数分だけyも増えるのは比例の性質。", skill: "direct-proportion"),
            Q(5, "反比例の表で確かめる見方は？", "x×yが一定", ["x+yが一定", "y÷xが一定", "xだけが一定"], "反比例ではx×yが一定になる。", skill: "inverse-proportion"),
            Q(5, "xが2、4、8と変わると、yは12、6、3になった。反比例を確かめる計算はどれ？", "2×12=4×6=8×3", ["2+12=4+6=8+3", "12÷2=6÷4=3÷8", "12-2=6-4=3-8"], "同じ組のxとyをかけるよ。2×12も4×6も8×3も24で、積が一定になっているね。", skill: "inverse-proportion"),
            Q(5, "4人から2人の組を作る。順番を考えないと何通り？", "6通り", ["4通り", "8通り", "12通り"], "1人目は4通り、2人目は3通り。同じ組を2回ずつ数えているので4×3÷2=6通り。", skill: "unordered-pairs"),
            Q(5, "上着が3種類、ズボンが2種類ある。1つずつ選ぶ組み合わせは何通り？", "6通り", ["2通り", "3通り", "5通り"], "上着1種類につき、ズボンを2種類から選べるよ。上着は3種類あるので3×2=6通り。", skill: "independent-choices"),
            Q(5, "パンが4種類、飲み物が3種類ある。パンと飲み物を1種類ずつ選ぶと何通り？", "12通り", ["4通り", "7通り", "16通り"], "どのパンを選んでも、飲み物は3通りから選べるよ。パンは4種類だから4×3=12通りだね。", skill: "independent-choices")
        ]);
    }

    private static CurriculumQuestion Q(
        int stage,
        string prompt,
        string answer,
        IReadOnlyList<string> distractors,
        string explanation,
        string? activity = null,
        CurriculumQuestionDisplay? display = null,
        bool writtenArithmetic = false,
        string? readingTarget = null,
        CurriculumDiagram? diagram = null,
        string? skill = null) =>
        new(stage, prompt, answer, distractors, explanation, activity, display, writtenArithmetic, ReadingTarget: readingTarget, Diagram: diagram, Skill: skill);

    private static CurriculumQuestionDisplay D(
        string? prompt = null,
        string? answer = null,
        IReadOnlyList<string>? choices = null,
        string? explanation = null,
        string? activityPrompt = null) =>
        new(prompt, answer, choices, explanation, activityPrompt);

    private static string TopicLabel(string topic) => topic switch
    {
        "add" => "たし算",
        "sub" => "ひき算",
        "mul" => "かけ算",
        "clock" => "時刻と時間",
        "kokugo" => "漢字",
        "hissan" => "筆算",
        "moji" => "文字",
        "measure" => "単位",
        "kazu" => "数",
        "shape" => "図形",
        "div" => "わり算",
        "frac" => "分数",
        "chart" => "表とグラフ",
        "story" => "文章題",
        "bun" => "文",
        "goi" => "言葉",
        "dokkai" => "読解",
        "eigo" => "外国語",
        "money" => "お金",
        "groups" => "同じ数のまとまり",
        "order" => "式の順序",
        "keyboard" => "キーボード",
        "soroban" => "そろばん",
        "shakai" => "社会",
        "rika" => "理科",
        "gijutsu" => "技術",
        "sougou" => "総合",
        _ => topic
    };

    private static partial void AddUpperJapanese(
        Action<string, string, int, string, string, string, CurriculumQuestion[]> addBank,
        Action<string, string, int, string, string, string, string, string, IReadOnlyList<CurriculumQuestion>?> add);

    private static partial void AddUpperScience(Action<string, string, int, string, string, string, CurriculumQuestion[]> add);

    private static partial void AddUpperSocial(Action<string, string, int, string, string, string, CurriculumQuestion[]> add);

    private static partial void AddUpperEnglish(Action<string, string, int, string, string, string, CurriculumQuestion[]> add);


    private static partial void AddUpperActivities(Action<string, string, int, string, string, string, CurriculumQuestion[]> add);

    private static partial void AddMiddleCore(Action<string, string, int, string, string, string, CurriculumQuestion[]> add);

    private static partial void AddMiddleActivities(Action<string, string, int, string, string, string, CurriculumQuestion[]> add);
}
