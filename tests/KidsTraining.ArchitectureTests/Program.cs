using KidsTraining.App.Application.Learning;
using KidsTraining.App.Application.ParentControl;
using KidsTraining.App.Application.Updates;
using KidsTraining.App.Domain.ParentControl;
using KidsTraining.App.Domain.Learning;
using KidsTraining.App.Domain.Updates;
using KidsTraining.App.Infrastructure.Lifecycle;
using KidsTraining.App.Infrastructure.Learning;
using KidsTraining.App.Infrastructure.ParentControl;
using KidsTraining.App.Presentation.WinForms;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace KidsTraining.ArchitectureTests;

internal static class Program
{
    private static readonly List<string> Failures = [];
    private static int TestCount;

    private static int Main(string[] args)
    {
        if (args.Length != 1 || !Directory.Exists(args[0]))
        {
            Console.Error.WriteLine("Usage: KidsTraining.ArchitectureTests <repository-root>");
            return 2;
        }

        var repositoryRoot = Path.GetFullPath(args[0]);
        Run("ParentPin accepts exactly four digits", TestParentPin);
        Run("Windows protects OpenAI settings per account and distinguishes unavailable data", WindowsOpenAiSettingsStoreTests.Run);
        Run("OpenAI hints bound requests, filter output and retire cancelled replies", LearningHintTests.Run);
        Run("OpenAI Japanese readings require complete matching audio and respect backoff", OpenAiReadingTests.Run);
        Run("Learning page builder preserves required behavior", () => TestBuilder(repositoryRoot));
        Run("Curriculum lanes follow implemented grade scope", () => TestCurriculumPolicy(repositoryRoot));
        Run("Learning evidence separates outcomes and readiness", TestLearningEvidence);
        Run("Review schedule uses bounded spaced intervals", TestReviewSchedule);
        Run("Learning markup contains evidence-based progression", () => TestEducationalProgressionMarkup(repositoryRoot));
        Run("Arithmetic drill mode is selectable from the start screen", () => TestDrillModeMarkup(repositoryRoot));
        Run("Drill runs are logged and listed on the child's record screen", () => TestDrillRecordMarkup(repositoryRoot));
        Run("Sound toggle sits at the top right of every child screen", () => TestSoundToggleMarkup(repositoryRoot));
        Run("Windows question speech distinguishes text, cancellation and unrelated messages", TestWindowsQuestionSpeech);
        Run("Learning hot paths retain bounded-work performance contracts", () => TestPerformanceContracts(repositoryRoot));
        Run("Generated learning algorithms keep bounded operation counts", () => TestAlgorithmPerformanceAudit(repositoryRoot));
        Run("Generated questions satisfy curriculum invariants", () => TestGeneratedQuestionAudit(repositoryRoot));
        Run("Learning page builder rejects missing placeholder", () => TestMissingPlaceholder(repositoryRoot));
        Run("Learning page builder rejects duplicate placeholder", () => TestDuplicatePlaceholder(repositoryRoot));
        Run("Learning markup reports a missing required anchor", () => TestMissingRequiredAnchor(repositoryRoot));
        Run("Learning markup rejects a duplicate required anchor", () => TestDuplicateRequiredAnchor(repositoryRoot));
        Run("Preparation result has explicit terminal states", TestPreparationTerminals);
        Run("Learning runtime preparation reuses a validated cache", () => TestLearningRuntimeCache(repositoryRoot));
        Run("Legacy storage migration retries are bounded across startups", TestLegacyStorageMigrationState);
        Run("Parent password changes reach explicit terminal states", TestPasswordServiceTerminals);
        Run("Parent learning settings reach explicit terminal states", TestLearningSettingsServiceTerminals);
        Run("Parent learning resets reach explicit terminal states", TestLearningResetServiceTerminals);
        Run("Update checks reach explicit terminal states", TestUpdateServiceTerminals);
        Run("Windows updates yield to training before installation handoff", WindowsUpdateLifecycleTests.Run);
        Run("Parent control server awaits actions and shuts down cleanly", TestParentControlServerLifecycle);
        Run("High-school grades survive host settings and history", HighSchoolHostTests.Run);
        Run("Learning history snapshots round-trip and clear", LearningHistoryStoreTests.RoundTripAndClear);
        Run("Learning history rejects credentials and ambiguous JSON", LearningHistoryStoreTests.RejectUnsafeSnapshots);
        Run("Learning history enforces record and UTF-8 byte limits", LearningHistoryStoreTests.EnforceLimits);
        Run("Learning history handles invalid and unavailable disk data", LearningHistoryStoreTests.ReadInvalidDiskData);
        Run("Learning history preserves committed data after write failures", LearningHistoryStoreTests.WriteFailurePreservesSnapshot);
        Run("Learning history supports concurrent store instances", LearningHistoryStoreTests.ConcurrentStores);
        Run("Learning history export keeps every answer beyond the recent window", LearningHistoryStoreTests.ExportKeepsOlderAnswers);
        Run("Learning history log catches up after missed, torn, and refused writes", LearningHistoryStoreTests.LogCatchesUp);
        Run("Learning history log drops expired months and obeys a reset", LearningHistoryStoreTests.LogExpiresAndClears);
        Run("Single-instance requests reach the primary instance", TestSingleInstanceCoordinator);
        Run("Windows login command and sign-out preserve the training lock", WindowsSessionTests.LoginCommandAndSignOut);
        Run("Windows unlock and session reconnect coalesce into one launch", WindowsSessionTests.ReconnectAndUnlock);
        Run("Automatic training retries are bounded and cancellable", WindowsSessionTests.RetryAndCancellation);

        if (Failures.Count == 0)
        {
            Console.WriteLine($"Architecture tests passed: {TestCount}");
            return 0;
        }

        foreach (var failure in Failures)
        {
            Console.Error.WriteLine(failure);
        }

        return 1;
    }

    private static void TestParentPin()
    {
        Assert(ParentPin.TryCreate(" 4456 ", out var pin) && pin.Value == "4456", "valid PIN was rejected");
        Assert(!ParentPin.TryCreate("abcd", out _), "letters were accepted");
        Assert(!ParentPin.TryCreate("12345", out _), "five digits were accepted");
        Assert(ParentPin.FromOrDefault(null) == ParentPin.Default, "missing PIN did not reach the default terminal value");
    }

    private static void TestBuilder(string repositoryRoot)
    {
        var (template, appDefinition) = ReadLearningSource(repositoryRoot);
        var html = new LearningPageBuilder().Build(
            template,
            appDefinition,
            "Architecture Test",
            ParentPin.FromOrDefault("4456"));

        var runtimeOutput = Environment.GetEnvironmentVariable("KIDS_TRAINING_RUNTIME_OUTPUT");
        if (!string.IsNullOrWhiteSpace(runtimeOutput))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(runtimeOutput))!);
            File.WriteAllText(runtimeOutput, html, new UTF8Encoding(false));
        }

        Assert(!html.Contains("<!--__KIDS_TRAINING_APP__-->", StringComparison.Ordinal), "placeholder remained");
        Assert(html.Contains("localStorage.getItem('kt_parent_pin_v1')||'4456'", StringComparison.Ordinal), "parent PIN patch is missing");
        Assert(html.Contains("kids-training/scripts/runtime.js", StringComparison.Ordinal), "external runtime reference is missing");
        var failures = GeneratedLearningRuntimeContractValidator.Validate(html, "Architecture Test");
        Assert(
            failures.Count == 0,
            "generated runtime contract failed: " +
            string.Join("; ", failures.Select(static failure => $"{failure.Code}: {failure.Message}")));

        var missingUnlockMessage = html.Replace(
            "kidsTraining.unlock",
            "kidsTraining.missingUnlock",
            StringComparison.Ordinal);
        var explicitFailures =
            GeneratedLearningRuntimeContractValidator.Validate(missingUnlockMessage, "Architecture Test");
        Assert(
            explicitFailures.Any(static failure => failure.Code == "unlock-message"),
            "a missing generated runtime marker did not produce an explicit contract failure");

        Assert(
            html.Contains("role=\"img\" aria-label=\"{{ mrow.ariaLabel }}\"", StringComparison.Ordinal) &&
            html.Contains("<div aria-hidden=\"true\" style=\"{{ mcell.style }}\">", StringComparison.Ordinal),
            "visual learning aids do not expose one concise accessible description while hiding decorative cells");
        Assert(
            html.Contains("role=\"img\" aria-label=\"{{ fr.ariaLabel }}\"", StringComparison.Ordinal) &&
            html.Contains("<div aria-hidden=\"true\" style=\"{{ fr.boxStyle }}\">", StringComparison.Ordinal),
            "addition and subtraction ten-frames lack an accessible description or expose decorative dots");
        Assert(
            html.Contains("width:100%; max-width:720px; min-width:0;", StringComparison.Ordinal) &&
            html.Contains("overflow-x:auto;", StringComparison.Ordinal),
            "wide visual learning aids can escape the question area instead of using a bounded local scroller");
        Assert(
            html.Contains("width: min(240px,72vw)", StringComparison.Ordinal) &&
            html.Contains("Number(q.h)", StringComparison.Ordinal) &&
            html.Contains("Number(q.m)", StringComparison.Ordinal) &&
            html.Contains("aria-label=\"時計。{{ clockAria }}\"", StringComparison.Ordinal) &&
            html.Contains("{{ clockAskLabel }}</div>", StringComparison.Ordinal) &&
            !html.Contains("分を示す時計。", StringComparison.Ordinal),
            "the clock should describe hand positions separately from its visible guidance");
        Assert(
            html.Contains(".kt-choice-stage:has(> .kt-clock-visual)", StringComparison.Ordinal) &&
            html.Contains("div:has(> .kt-placement-figure .kt-clock-visual)", StringComparison.Ordinal) &&
            html.Contains(".kt-clock-label { grid-area: 2 / 2;", StringComparison.Ordinal) &&
            html.Contains(":has(.kt-clock-face) .kt-choice-grid { grid-column: 1 / -1;", StringComparison.Ordinal),
            "clock questions need room for the two-line guide and all four choices in practice and placement");
        var figureStart = html.IndexOf("class=\"kt-placement-figure\"", StringComparison.Ordinal);
        var figureEnd = html.IndexOf("{{ calibIsWritten }}", StringComparison.Ordinal);
        Assert(figureStart > 0 && figureEnd > figureStart &&
            html[figureStart..figureEnd].Contains("{{ clockDiagram }}", StringComparison.Ordinal) &&
            html[figureStart..figureEnd].Contains("{{ measureRows }}", StringComparison.Ordinal),
            "placement omitted a clock or counting diagram needed to answer the question");
        Assert(
            html.Contains("{{ shapeDiagram }}", StringComparison.Ordinal) &&
            html.Contains("{{ showExplanation }}", StringComparison.Ordinal) &&
            html.Contains("{{ fbDiagram }}", StringComparison.Ordinal),
            "questions and explanations must both bind their learning diagrams");
        Assert(
            html.Contains("measureRows.push(this.numberFigureRow(figure))", StringComparison.Ordinal) &&
            html.Contains("ariaLabel:(order?'左から、':'')+description", StringComparison.Ordinal) &&
            html.Contains("if(q.isFracViz)row.ariaLabel=", StringComparison.Ordinal) &&
            html.Contains("if(q.isTape)row.ariaLabel=", StringComparison.Ordinal),
            "order, fraction, or tape-diagram visuals are missing answer-relevant accessible descriptions");
        Assert(
            html.Contains("modeWrittenSteps:modeWrittenSteps", StringComparison.Ordinal) &&
            html.Contains("submitWrittenStep(val)", StringComparison.Ordinal) &&
            html.Contains("writtenArithmeticPlan(q)", StringComparison.Ordinal),
            "written multiplication and division are not routed through an interactive step controller");
        Assert(
            html.Contains("class=\"kt-written-step-board\" data-density=\"{{ writtenDensity }}\" role=\"img\" aria-label=\"{{ writtenAria }}\"", StringComparison.Ordinal) &&
            html.Contains("class=\"kt-written-step-line\" data-tone=\"{{ line.tone }}\" aria-hidden=\"true\"", StringComparison.Ordinal) &&
            html.Contains("role=\"status\" aria-live=\"polite\" aria-atomic=\"true\"", StringComparison.Ordinal),
            "written-work progress does not expose one answer-safe description and a live active-step announcement");
        Assert(
            html.Contains("const arithmeticLines=lines.filter(line=>line.tone!==\'caption\')", StringComparison.Ordinal) &&
            html.Contains("line.text=String(line.text).padEnd(boardWidth,\' \')", StringComparison.Ordinal) &&
            html.Contains(".kt-written-step-line{width:max-content;min-width:0;margin-inline:auto;white-space:pre;text-align:left;}", StringComparison.Ordinal) &&
            !html.Contains("← \'+iteration.nextDigit+\'を下ろす", StringComparison.Ordinal) &&
            !html.Contains("← \'+(row+1)+\'段目", StringComparison.Ordinal) &&
            !html.Contains("const blank=\'□\'", StringComparison.Ordinal),
            "written-work rows are not a clean shared column grid or still show placeholder/inline annotations");
        Assert(
            html.Contains("class=\"kt-written-step-controls\"", StringComparison.Ordinal) &&
            html.Contains("@media (min-width:761px) and (max-height:1000px)", StringComparison.Ordinal) &&
            html.Contains(".kt-written-step-board{min-height:0", StringComparison.Ordinal) &&
            html.Contains("height:clamp(48px,7.2vh,64px)!important", StringComparison.Ordinal),
            "written-work does not use a viewport-height-aware control column and compact board");
        Assert(
            html.Contains("aria-label=\"{{ k.ariaLabel }}\" onclick=\"{{ k.onClick }}\"", StringComparison.Ordinal) &&
            html.Contains("min-width:44px;min-height:44px", StringComparison.Ordinal) &&
            html.Contains(":focus-visible{outline:4px solid #155eef", StringComparison.Ordinal) &&
            html.Contains("@media (prefers-reduced-motion:reduce)", StringComparison.Ordinal),
            "written-work controls lack keyboard semantics, target size, focus indication, or reduced-motion handling");
        Assert(
            html.Contains("class=\"kt-written-step-controls\"", StringComparison.Ordinal) &&
            html.Contains("@media (min-width:761px) and (max-height:700px)", StringComparison.Ordinal) &&
            html.Contains("@media (max-width:760px) and (max-height:900px)", StringComparison.Ordinal) &&
            html.Contains("div:has(> .kt-written-step-shell) > .kt-question-metadata{display:grid!important", StringComparison.Ordinal) &&
            html.Contains("writtenDensity=writtenView.lines.length>10?'ultra':writtenView.lines.length>7?'dense':'normal'", StringComparison.Ordinal) &&
            html.Contains(".kt-written-step-board[data-density=\"ultra\"]", StringComparison.Ordinal) &&
            html.Contains("max-height:248px;overflow:auto", StringComparison.Ordinal) &&
            html.Contains("height:44px!important;min-height:44px!important", StringComparison.Ordinal) &&
            html.Contains(".kt-written-step-controls:has(.kt-written-step-choices) .kt-written-step-pad{display:none;}", StringComparison.Ordinal),
            "written-work controls do not compact into one no-scroll desktop viewport");
        Assert(
            html.Contains("const roleButton=!!(e.target&&e.target.getAttribute", StringComparison.Ordinal) &&
            html.Contains("if(roleButton&&(e.key==='Enter'||e.key===' '))return", StringComparison.Ordinal) &&
            !html.Contains("if(e.target&&e.target.getAttribute&&e.target.getAttribute('role')==='button')return", StringComparison.Ordinal),
            "numeric keyboard input is blocked whenever focus remains on an on-screen keypad button");
        var notationPatchSource = File.ReadAllText(Path.Combine(
            repositoryRoot,
            "src",
            "KidsTraining.App",
            "Application",
            "Learning",
            "Markup",
            "LearningNotationPatch.cs"));
        Assert(
            html.Contains("withRichText(source,skipFurigana=false,protectedWords=[],assessmentReading=null)", StringComparison.Ordinal) &&
            html.Contains("withRichInline(source,skipFurigana=false,protectedWords=[],assessmentReading=null)", StringComparison.Ordinal) &&
            html.Contains("questionRich(q,field,fallback)", StringComparison.Ordinal) &&
            html.Contains("questionChoiceRich(q,index,fallback,skipFurigana)", StringComparison.Ordinal) &&
            html.Contains("className:'kt-math kt-rich-math'", StringComparison.Ordinal),
            "safe Markdown and TeX display helpers are not present in the generated learning runtime");
        Assert(
            html.Contains("@media (min-width:761px) and (max-height:700px)", StringComparison.Ordinal) &&
            html.Contains(":has(.kt-question-prompt .kt-rich-math)", StringComparison.Ordinal) &&
            html.Contains("height:44px!important; min-height:44px!important", StringComparison.Ordinal) &&
            html.Contains(".kt-feedback-screen:has(.kt-feedback-explanation .kt-rich-math) { box-sizing:border-box!important; min-height:100dvh!important; padding:12px", StringComparison.Ordinal),
            "rich mathematics questions do not compact into one low-height desktop viewport");
        Assert(
            notationPatchSource.Contains("React.createElement", StringComparison.Ordinal) &&
            !notationPatchSource.Contains("dangerouslySetInnerHTML", StringComparison.Ordinal) &&
            !notationPatchSource.Contains(".innerHTML", StringComparison.Ordinal),
            "rich content rendering is not constrained to escaped React nodes");
        Assert(
            html.Contains("const authored=[item.answer].concat(item.distractors||[])", StringComparison.Ordinal) &&
            html.Contains("displayChoices=q.choices.map", StringComparison.Ordinal) &&
            html.Contains("onClick:()=>this.submit(c)", StringComparison.Ordinal) &&
            html.Contains("onSpeak:()=>this.speakEnglish(c)", StringComparison.Ordinal) &&
            html.Contains("['choices','explanation','display','sessionRole','difficulty','half','practiceStep','skill']", StringComparison.Ordinal),
            "rich choice labels can drift from canonical grading, speech, or question identity data");
    }

    private static void TestCurriculumPolicy(string repositoryRoot)
    {
        Assert(
            Math.Abs(LearningDefaults.BeginnerMastery - 0.05) < double.Epsilon,
            "beginner mastery is not represented as a structured domain value");
        Assert(CurriculumPolicy.NormalizeGrade(0) == 1, "grades below the implemented range were not clamped");
        Assert(CurriculumPolicy.NormalizeGrade(13) == 12 && CurriculumPolicy.MaximumGrade == LearningSessionSettings.MaximumSchoolGrade, "grades above the implemented range were not clamped");

        var units = CurriculumPolicy.AllUnits;
        Assert(units.Count > 0, "the curriculum catalog is empty");
        Assert(units.Select(static unit => unit.Id).Distinct(StringComparer.Ordinal).Count() == units.Count, "curriculum unit IDs are not unique");
        Assert(
            Enumerable.Range(1, 12).All(grade => units.Any(unit => unit.Grade == grade)),
            "one or more grades from elementary 1 through high-school 3 have no curriculum units");
        Assert(
            units.All(static unit =>
                !string.IsNullOrWhiteSpace(unit.SubjectId) &&
                !string.IsNullOrWhiteSpace(unit.TopicId) &&
                !string.IsNullOrWhiteSpace(unit.GeneratorKey) &&
                !string.IsNullOrWhiteSpace(unit.AssessmentMode) &&
                Uri.TryCreate(unit.SourceReference, UriKind.Absolute, out _)),
            "a curriculum unit is missing subject, area, generator, assessment, or official source metadata");
        Assert(
            units.Where(static unit => unit.GeneratorKey == "curriculum-bank").All(static unit => unit.Questions.Count > 0),
            "a curriculum-bank unit has no questions");
        Assert(
            units.All(static unit => unit.Grade is >= 1 and <= 12 && unit.Order > 0),
            "a curriculum unit has an invalid grade or order");

        var ids = units.Select(static unit => unit.Id).ToHashSet(StringComparer.Ordinal);
        Assert(
            units.SelectMany(static unit => unit.Prerequisites).All(ids.Contains),
            "the curriculum graph references an unknown prerequisite unit");
        var visiting = new HashSet<string>(StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        bool IsAcyclic(string unitId)
        {
            if (visited.Contains(unitId)) return true;
            if (!visiting.Add(unitId)) return false;
            foreach (var prerequisite in CurriculumPolicy.Unit(unitId).Prerequisites)
            {
                if (!IsAcyclic(prerequisite)) return false;
            }
            visiting.Remove(unitId);
            visited.Add(unitId);
            return true;
        }

        Assert(ids.All(IsAcyclic), "the curriculum prerequisite graph contains a cycle");
        Assert(
            CurriculumPolicy.CurriculumLanes.SelectMany(static lane => lane).ToHashSet(StringComparer.Ordinal).SetEquals(ids),
            "subject lanes do not cover every curriculum unit exactly once");
        Assert(
            units.Any(static unit => unit.Grade == 6 && unit.SubjectId == "math") &&
            units.Any(static unit => unit.Grade == 6 && unit.SubjectId == "japanese") &&
            units.Any(static unit => unit.Grade == 6 && unit.SubjectId == "science") &&
            units.Any(static unit => unit.Grade == 6 && unit.SubjectId == "social") &&
            units.Any(static unit => unit.Grade == 6 && unit.SubjectId == "english"),
            "the grade 4-6 core curriculum is incomplete");
        Assert(
            new[] { "math", "japanese", "science", "social", "english", "technology", "integrated" }
                .All(subject => Enumerable.Range(7, 6).All(grade => units.Any(unit => unit.Grade == grade && unit.SubjectId == subject))),
            "the junior and senior high school curriculum is incomplete");
        Assert(
            !CurriculumPolicy.AllTopics.Contains("ongaku", StringComparer.Ordinal) &&
            !CurriculumPolicy.AllTopics.Contains("taiiku", StringComparer.Ordinal) &&
            !CurriculumPolicy.AllTopics.Contains("zukou", StringComparer.Ordinal),
            "an explicitly excluded subject entered the curriculum");
        var removedTopics = new[] { "kateika", "doutoku", "tokubetsu", "seikatsu", "jouhou", "thinking" };
        Assert(removedTopics.All(topic => !CurriculumPolicy.AllTopics.Contains(topic) &&
            Enumerable.Range(1, 12).All(grade => !CurriculumPolicy.IsAvailable(grade, topic))) &&
            units.All(unit => !removedTopics.Contains(unit.TopicId)), "retired topics remain selectable or gate progression");
        var alignment = File.ReadAllText(Path.Combine(repositoryRoot, "docs", "curriculum-alignment.md"));
        Assert(
            units.All(unit => alignment.Contains($"`{unit.Id}`", StringComparison.Ordinal)),
            "the curriculum alignment document does not enumerate every stable unit ID");
    }

    private static void TestLearningEvidence()
    {
        var now = new DateTimeOffset(2026, 7, 13, 0, 0, 0, TimeSpan.Zero);
        var evidence = new SkillEvidence();
        evidence = evidence.Record(LearningOutcome.Incorrect, now);
        evidence = evidence.Record(LearningOutcome.Revealed, now.AddMinutes(1));
        Assert(evidence.Errors == 2 && evidence.AssistedCorrect == 1, "revealed and incorrect outcomes were not recorded separately");
        Assert(evidence.IndependentCorrect == 0, "helped work counted as independent evidence");

        for (var index = 0; index < 10; index++)
        {
            evidence = evidence.Record(LearningOutcome.IndependentCorrect, now.AddMinutes(index + 2));
        }

        var lastAnswer = now.AddMinutes(11);
        Assert(
            evidence.Attempts == 12 && Math.Abs(evidence.IndependentAccuracy - (10d / 12d)) < 0.0001,
            "evidence totals are incorrect");
        Assert(evidence.IsQualifiedForRetention && !evidence.IsAchievement, "stage-five evidence did not qualify for retention or created mastery too early");

        evidence = evidence.StartRetention(lastAnswer);
        Assert(evidence.IsRetentionActive && evidence.RetentionStep == 0, "the sixth retention stage did not start");
        Assert(evidence.NextReviewAt == lastAnswer && !evidence.IsReady(lastAnswer), "retention did not open its first confirmation immediately");

        var firstReview = evidence.NextReviewAt.GetValueOrDefault();
        evidence = evidence.RecordRetentionReview(LearningOutcome.IndependentCorrect, firstReview);
        Assert(evidence.RetentionStep == 1 && evidence.NextReviewAt == firstReview, "the first retention confirmation did not leave the next one open");
        Assert(!evidence.IsAchievement, "one confirmation created mastery too early");

        var secondReview = evidence.NextReviewAt.GetValueOrDefault();
        evidence = evidence.RecordRetentionReview(LearningOutcome.IndependentCorrect, secondReview);
        Assert(evidence.RetentionStep == 2 && evidence.NextReviewAt == secondReview, "the second retention confirmation did not leave the next one open");
        // The star is earned by practising, never by waiting: no confirmation is behind a clock.
        Assert(secondReview == lastAnswer, "a confirmation gap put the star behind the clock again");

        var thirdReview = evidence.NextReviewAt.GetValueOrDefault();
        evidence = evidence.RecordRetentionReview(LearningOutcome.IndependentCorrect, thirdReview);
        Assert(evidence.RetentionStep == SkillEvidence.RequiredRetentionConfirmations, "three delayed successes did not complete retention");
        Assert(evidence.IsAchievement && evidence.IsReady(thirdReview), "completed retention did not create readiness and a sticky achievement");
        Assert(evidence.NextReviewAt == thirdReview.AddDays(21) && !evidence.IsReady(evidence.NextReviewAt.Value), "the continuing 21-day review did not make current readiness expire");
        Assert(evidence.IsAchievement, "an overdue review erased the historical achievement");

        var maintenanceReview = evidence.NextReviewAt.GetValueOrDefault();
        var failedReview = evidence.RecordRetentionReview(LearningOutcome.Incorrect, maintenanceReview);
        Assert(failedReview.IsAchievement && failedReview.RetentionStep == 0, "a failed review should reset current retention without erasing the achievement");
        Assert(failedReview.NextReviewAt == maintenanceReview, "a failed review did not leave its reconfirmation open");
        Assert(!failedReview.IsReady(maintenanceReview), "failed retention remained currently ready");
        for (var confirmation = 0; confirmation < SkillEvidence.RequiredRetentionConfirmations; confirmation++)
        {
            var dueAt = failedReview.NextReviewAt.GetValueOrDefault();
            failedReview = failedReview.RecordRetentionReview(LearningOutcome.IndependentCorrect, dueAt);
        }
        Assert(failedReview.IsAchievement && failedReview.IsReady(failedReview.LastAttemptAt.GetValueOrDefault()), "three delayed reconfirmations did not restore current readiness");

        var assisted = new SkillEvidence().Record(LearningOutcome.AssistedCorrect, now);
        Assert(assisted.IndependentCorrect == 0 && assisted.IsDue(now), "assistance was counted as independent or was not scheduled immediately");
    }

    private static void TestReviewSchedule()
    {
        var now = new DateTimeOffset(2026, 7, 13, 0, 0, 0, TimeSpan.Zero);
        var expectedDays = new[] { 1, 3, 7, 21, 21 };
        var evidence = new SkillEvidence();
        foreach (var days in expectedDays)
        {
            evidence = evidence.Record(LearningOutcome.IndependentCorrect, now);
            Assert(evidence.NextReviewAt == now.AddDays(days), $"review interval was not {days} days");
            now = evidence.NextReviewAt.GetValueOrDefault();
        }

        // Retention does not run on the review ladder: the confirmations that earn a star are spaced
        // by sessions, so none of them is behind a clock. The long gap belongs to the maintenance
        // review that follows mastery.
        var expectedRetention = new[]
        {
            TimeSpan.Zero,
            TimeSpan.Zero,
            TimeSpan.Zero,
            TimeSpan.FromDays(21)
        };
        var untilStar = TimeSpan.Zero;
        for (var step = 0; step < expectedRetention.Length; step++)
        {
            Assert(
                ReviewSchedule.RetentionIntervalAt(step) == expectedRetention[step],
                $"retention interval {step} was not {expectedRetention[step]}");
            if (step < SkillEvidence.RequiredRetentionConfirmations)
            {
                untilStar += ReviewSchedule.RetentionIntervalAt(step);
            }
        }

        Assert(untilStar == TimeSpan.Zero, "earning a star requires waiting instead of practising");
        Assert(
            ReviewSchedule.RetentionIntervalAt(SkillEvidence.RequiredRetentionConfirmations) >= TimeSpan.FromDays(7),
            "the post-mastery maintenance review became a short retention gap");
    }

    private static void TestDrillModeMarkup(string repositoryRoot)
    {
        var (template, appDefinition) = ReadLearningSource(repositoryRoot);
        var html = new LearningPageBuilder().Build(template, appDefinition, "Drill Test", ParentPin.Default);

        const string resumeDaily = "this.restoreLearningCheckpoint();";
        var practice = KidsTraining.RuntimeExport.MobileDrillOnlyPatch.Apply(html);
        Assert(
            html.Contains(resumeDaily, StringComparison.Ordinal) &&
            !practice.Contains(resumeDaily, StringComparison.Ordinal),
            "only the full app should resume a paused daily session on startup");

        // The courses are offered as hero cards next to "いまの にがて", sharing that card design.
        var heroRowAt = html.IndexOf("<div class=\"kt-hero-row\">", StringComparison.Ordinal);
        var weakCardAt = html.IndexOf("いまの にがて", StringComparison.Ordinal);
        var entryAt = html.IndexOf("class=\"kt-hero-card kt-drill-card\"", StringComparison.Ordinal);
        var startAt = html.IndexOf("class=\"kt-session-start\"", StringComparison.Ordinal);
        var heroRowEndAt = html.IndexOf("<!-- end hero row -->", StringComparison.Ordinal);
        Assert(
            heroRowAt >= 0 && weakCardAt > heroRowAt && startAt > weakCardAt && entryAt > startAt && heroRowEndAt > entryAt,
            "the daily session must be reachable before the drill grid inside the start screen card row");
        Assert(
            html.Contains("<sc-for list=\"{{ drillCards }}\" as=\"d\" hint-placeholder-count=\"19\">", StringComparison.Ordinal) &&
            html.Contains("onStart:()=>this.selectDrillCourse(c.id)", StringComparison.Ordinal),
            "the start screen does not list every drill course as its own selectable card");
        Assert(
            html.Contains("<div class=\"kt-drill-card-body\" role=\"button\" tabindex=\"0\"", StringComparison.Ordinal),
            "the drill course card is not keyboard reachable");
        // A long drill list must not stretch the daily session (#98). In a desktop
        // viewport the independent columns share the same keyboard order as mobile.
        var actionsAt = html.IndexOf("<div class=\"kt-home-actions\">", StringComparison.Ordinal);
        var coursesAt = html.IndexOf("<div class=\"kt-home-courses\">", StringComparison.Ordinal);
        var unitEntryAt = html.IndexOf("class=\"kt-unit-entry\"", StringComparison.Ordinal);
        Assert(
            actionsAt > heroRowAt && actionsAt < weakCardAt && unitEntryAt > startAt &&
            coursesAt > unitEntryAt && coursesAt < entryAt &&
            html.Contains(".kt-home-actions,.kt-home-courses{display:contents;", StringComparison.Ordinal) &&
            html.Contains(".kt-home-courses{grid-column:2;grid-row:1/-1}", StringComparison.Ordinal),
            "the daily session and drill courses need independent desktop columns and a single mobile flow");
        Assert(
            html.Contains(".kt-drill-grid{flex:1 1 100%;min-width:0;display:grid;grid-template-columns:repeat(auto-fill,minmax(min(100%,228px),1fr));", StringComparison.Ordinal) &&
            html.Contains("cardTitle:'ひっ算',cardTag:'くりあがり なし'", StringComparison.Ordinal) &&
            html.Contains("cardTitle:'ひっ算',cardTag:'くりあがり あり'", StringComparison.Ordinal) &&
            html.Contains("<div class=\"kt-drill-card-title\">{{ d.cardTitle }}<span class=\"kt-drill-card-tag\" style=\"{{ d.tagStyle }}\">{{ d.cardTag }}</span></div>", StringComparison.Ordinal) &&
            html.Contains("tagStyle:c.cardTag?'':'display:none;'", StringComparison.Ordinal),
            "the start-screen drill cards lost their responsive grid or separate title tags");
        Assert(
            html.Contains("<sc-if value=\"{{ isDrill }}\" hint-placeholder-val=\"{{ false }}\">", StringComparison.Ordinal) &&
            html.Contains("isDrill:sc==='drill'", StringComparison.Ordinal),
            "the drill runs inside the session screens instead of a separate screen");
        Assert(
            html.Contains("<sc-if value=\"{{ isDrillMode }}\" hint-placeholder-val=\"{{ false }}\">", StringComparison.Ordinal) &&
            html.Contains("isDrillMode:sc==='drill-mode'", StringComparison.Ordinal) &&
            html.Contains("aria-label=\"{{ drillModeView.firstAria }}\"", StringComparison.Ordinal) &&
            html.Contains("aria-label=\"{{ drillModeView.secondAria }}\"", StringComparison.Ordinal) &&
            html.Contains("firstAria:kanjiMode?'1ばん、読みを選ぶ':'1ばん、数字を入力'", StringComparison.Ordinal) &&
            html.Contains("secondAria:kanjiMode?'2ばん、漢字を選ぶ':'2ばん、こたえをえらぶ'", StringComparison.Ordinal),
            "the arithmetic and kanji drills do not offer keyboard-reachable answer-mode choices before starting");
        // A course is asked one 25-question stage at a time, chosen before the answer mode, and a
        // stage opens once every stage before it has finished a run (issue #117; every, not just the
        // one before, since a reordered record can hold a finished stage behind an unfinished one, #127).
        Assert(
            html.Contains("<sc-if value=\"{{ isDrillStage }}\" hint-placeholder-val=\"{{ false }}\">", StringComparison.Ordinal) &&
            html.Contains("isDrillStage:sc==='drill-stage'", StringComparison.Ordinal) &&
            html.Contains("this.setState({screen:'drill-stage',drillAsk:'',drillCourseChoice:id,drillStageChoice:0});", StringComparison.Ordinal) &&
            html.Contains("this.setState({screen:'drill-mode',drillStageChoice:s,drillPracticeChoice:false});", StringComparison.Ordinal) &&
            html.Contains("drillStageSize(){return 25;}", StringComparison.Ordinal) &&
            html.Contains("drillStageOpen(record,stage){const rows=record&&Array.isArray(record.stages)?record.stages:[];for(let s=0;s<stage;s++)if(!(rows[s]&&rows[s].runs>0))return false;return true;}", StringComparison.Ordinal) &&
            html.Contains("<div class=\"kt-drill-stage-options\" aria-label=\"ステージ\" data-many=\"{{ drillStageView.many }}\">", StringComparison.Ordinal) &&
            html.Contains("<button type=\"button\" class=\"kt-drill-stage-option\" style=\"{{ t.style }}\" aria-disabled=\"{{ t.ariaDisabled }}\" aria-label=\"{{ t.ariaLabel }}\" onclick=\"{{ t.onClick }}\">", StringComparison.Ordinal) &&
            html.Contains("this.startDrill(id,false,mode,this.state.drillStageChoice);", StringComparison.Ordinal),
            "the drill courses are not split into keyboard-reachable stages chosen before the answer mode");
        // The sc renderer keeps a node for an empty binding, so the section pill is hidden by style
        // when no question names a section (the finish screen showed an empty pill, issue #119).
        Assert(
            html.Contains("<span class=\"kt-drill-section\" style=\"{{ drillView.sectionStyle }}\">{{ drillView.section }}</span>", StringComparison.Ordinal) &&
            html.Contains("sectionStyle:dq&&dq.sec?'':'display:none;'", StringComparison.Ordinal),
            "the drill header can show an empty section pill");
        Assert(
            html.Contains("title:'たしざん・ひきざん'", StringComparison.Ordinal) &&
            html.Contains("title:'かけざん（九九）'", StringComparison.Ordinal) &&
            html.Contains("title:'わりざん'", StringComparison.Ordinal) &&
            html.Contains("{id:'d3',grade:3", StringComparison.Ordinal) &&
            html.Contains("title:'ひっ算（くりあがりなし）'", StringComparison.Ordinal) &&
            html.Contains("{id:'h2n',grade:2", StringComparison.Ordinal) &&
            html.Contains("title:'ひっ算（くりあがりあり）'", StringComparison.Ordinal) &&
            html.Contains("{id:'h2',grade:2", StringComparison.Ordinal) &&
            html.Contains("title:'（ ）の ある けいさん'", StringComparison.Ordinal) &&
            html.Contains("{id:'p2',grade:2", StringComparison.Ordinal) &&
            html.Contains("{id:'k1',grade:1", StringComparison.Ordinal) &&
            html.Contains("{id:'k2',grade:2", StringComparison.Ordinal),
            "the arithmetic and kanji courses are not all defined for grade 1 and grade 2");

        // A reading cannot be typed on the keypad, so the kanji courses answer by choosing, and
        // the drill screen has to offer that choice instead of the pad.
        Assert(
            html.Contains("this.kanjiCurriculumEntries().filter(e=>e.g===grade)", StringComparison.Ordinal) &&
            html.Contains("drillChoose(value){this.drillAnswerWith(value);}", StringComparison.Ordinal),
            "the kanji courses do not read their questions from the shared kanji curriculum");
        Assert(
            html.Contains("<sc-if value=\"{{ drillView.showPick }}\" hint-placeholder-val=\"{{ false }}\">", StringComparison.Ordinal) &&
            html.Contains("<div class=\"kt-drill-pick-btn\" role=\"button\" tabindex=\"0\"", StringComparison.Ordinal),
            "the drill screen does not offer the reading choices as keyboard reachable buttons");
        Assert(
            html.Contains("drillStorageKey(){return 'kt_drill_v1';}", StringComparison.Ordinal) &&
            html.Contains("writeDrillProgress(map)", StringComparison.Ordinal),
            "drill progress is not persisted under its own storage key");
        Assert(
            html.Contains("this._drillKeyHandler", StringComparison.Ordinal) &&
            html.Contains("kanji?'reading':'input'", StringComparison.Ordinal) &&
            html.Contains("kanji?'writing':'choice'", StringComparison.Ordinal) &&
            html.Contains("if(this.drillLetterKeys(e,dq))return;", StringComparison.Ordinal) &&
            html.Contains("e.preventDefault();this.drillSubmit();", StringComparison.Ordinal) &&
            html.Contains("document.addEventListener('keydown',this._drillKeyHandler);", StringComparison.Ordinal),
            "the drill screen does not accept physical keyboard input");
        Assert(
            html.Contains("drillNumericChoices(d,q)", StringComparison.Ordinal) &&
            html.Contains("drillChoiceOrder(total,seed)", StringComparison.Ordinal) &&
            html.Contains("choiceSeed=this.rand(1,2147483646),choiceOrder=this.drillChoiceOrder", StringComparison.Ordinal) &&
            html.Contains("options.splice(this.drillChoicePosition(d,q,count),0,answer)", StringComparison.Ordinal) &&
            html.Contains("d.answerMode==='choice'?this.drillNumericChoices(d,q):[]", StringComparison.Ordinal),
            "the arithmetic drill does not build stable shuffled answer positions");
        // The dial that scales each question's option count lives in the same course record:
        // a first-attempt correct answer steps it up, a first-attempt miss steps it down,
        // and the whole record is validated on every read (issues #87 and #89).
        Assert(
            html.Contains("drillOptionCount(d,q)", StringComparison.Ordinal) &&
            html.Contains("drillBumpOption(d,q,correct)", StringComparison.Ordinal) &&
            html.Contains("opts[no]=!correct?{c:Math.max(2,count-1)}:count<6?{c:count+1}:run+1>=3?{c:6,t:3,r:Math.floor(Number(d&&d.run))||0}:{c:6,t:run+1}", StringComparison.Ordinal) &&
            html.Contains("this.drillOptionCount(next,this.drillQuestionAt(next,next.idx))", StringComparison.Ordinal),
            "the arithmetic drill does not adapt per-question option counts from first-attempt results");
        // At six options the dial counts first-attempt answers instead, and three in a row retire
        // the question from later runs; the run itself skips retired positions (issue #104).
        Assert(
            html.Contains("drillRetiredIndexes(opts,runs,from,to)", StringComparison.Ordinal) &&
            html.Contains("skip=this.drillRetiredIndexes(record.opts,run,from,to)", StringComparison.Ordinal) &&
            html.Contains("next.idx=this.drillActiveFrom(d.skip,d.idx+1,end)", StringComparison.Ordinal),
            "the arithmetic drill does not retire questions answered three times in a row at six options");
        Assert(
            html.Contains("drillKanjiWritingChoices(d,q)", StringComparison.Ordinal) &&
            html.Contains("d.answerMode!=='writing'", StringComparison.Ordinal) &&
            html.Contains("ただしい かんじを えらんでね", StringComparison.Ordinal),
            "the kanji drill does not reverse readings into four-choice spelling questions");
        Assert(
            html.Contains("drillKanjiWords(grade)", StringComparison.Ordinal) &&
            html.Contains("type:'word'", StringComparison.Ordinal) &&
            html.Contains("kanjiWord:target.type==='word'", StringComparison.Ordinal) &&
            html.Contains("'\\u3053\\u3068\\u3070'", StringComparison.Ordinal),
            "the kanji drill does not include cumulative learned-kanji word questions");

        // Drilling is deliberate extra practice, so it must never write curriculum evidence.
        var drillScriptAt = html.IndexOf("drillStorageKey(){", StringComparison.Ordinal);
        var drillScriptEnd = html.IndexOf("  renderVals(){", StringComparison.Ordinal);
        Assert(drillScriptAt >= 0 && drillScriptEnd > drillScriptAt, "the drill methods are not installed before the view model");
        var drillScript = html[drillScriptAt..drillScriptEnd];
        foreach (var forbidden in new[] { "mastery", "recordOutcome", "unitStats", "topicStat", ".xp", ".stars" })
        {
            Assert(
                !drillScript.Contains(forbidden, StringComparison.Ordinal),
                $"the drill touches curriculum evidence through {forbidden}");
        }
    }

    // Every finished drill stage run is logged with its first-pass misses, and the record screen
    // (きろく) lists the runs; the audit (GeneratedQuestionAudit, issue #123) drives the behavior,
    // this test pins the wiring that the audit cannot see: the entry, the keys and the phone page.
    private static void TestDrillRecordMarkup(string repositoryRoot)
    {
        var (template, appDefinition) = ReadLearningSource(repositoryRoot);
        var html = new LearningPageBuilder().Build(template, appDefinition, "Record Test", ParentPin.Default);
        const string entry = "<div class=\"kt-log-entry\" role=\"button\" tabindex=\"0\" aria-label=\"これまでの きろくを みる\" onclick=\"{{ goDrillLog }}\">";
        var entryAt = html.IndexOf(entry, StringComparison.Ordinal);

        Assert(
            html.Contains("drillLogKey(){return 'kt_drill_log_v1';}", StringComparison.Ordinal) &&
            html.Contains("drillLogLimit(){return 200;}", StringComparison.Ordinal) &&
            html.Contains("if(countRun)this.recordDrillRun(next);", StringComparison.Ordinal) &&
            html.Contains("this.writeDrillProgress(progress);this.clearDrillRunMisses(id,from,to);}", StringComparison.Ordinal) &&
            html.Contains("if(miss===1&&d.idx<this.drillEnd(d))this.noteDrillRunMiss(d);", StringComparison.Ordinal),
            "the drill does not report its runs and first-pass misses to the run log");
        Assert(
            entryAt > html.IndexOf("<div class=\"kt-drill-grid\">", StringComparison.Ordinal) &&
            entryAt < html.IndexOf("<!-- end hero row -->", StringComparison.Ordinal) &&
            html.Contains("<sc-if value=\"{{ isDrillLog }}\" hint-placeholder-val=\"{{ false }}\">", StringComparison.Ordinal) &&
            html.Contains("isDrillLog:sc==='drill-log'", StringComparison.Ordinal),
            "the record screen is not reachable from under the drill courses on the start screen");
        // Esc on Windows and the Android back key (MainActivity clicks .kt-drill-mode-back) leave it.
        Assert(
            html.Contains("this._drillLogKeyHandler=e=>{if(e.key!=='Escape'||this.state.screen!=='drill-log')return;e.preventDefault();this.closeDrillLog();};", StringComparison.Ordinal) &&
            html.Contains("if(this._drillLogKeyHandler)document.removeEventListener('keydown',this._drillLogKeyHandler);", StringComparison.Ordinal) &&
            html.Contains("<button type=\"button\" class=\"kt-drill-mode-back\" aria-label=\"はじめの がめんに もどる\" onclick=\"{{ drillLogView.onBack }}\">← もどる</button>", StringComparison.Ordinal),
            "the record screen cannot be left with Esc or the Android back key");
        var phone = KidsTraining.RuntimeExport.MobileDrillOnlyPatch.Apply(html);
        Assert(
            phone.IndexOf(entry, StringComparison.Ordinal) > phone.IndexOf("<div class=\"kt-mobile-panel\"", StringComparison.Ordinal),
            "the drill-only phone page hides the record screen entry");
    }

    private static void TestWindowsQuestionSpeech()
    {
        const string prefix = "kidsTraining.read:";
        Assert(WindowsQuestionSpeech.TryParse(prefix + "18:いま 9:30 です。", out var id, out var text)
            && id == 18 && text == "いま 9:30 です。", "speech lost the time in a question");
        Assert(WindowsQuestionSpeech.TryParse(prefix + "18:", out id, out text)
            && id == 18 && text == "", "stop must address the original request");
        foreach (var message in new[] { "kidsTraining.unlock", prefix, prefix + "-1:文", prefix + "1", prefix + "?:文" })
            Assert(!WindowsQuestionSpeech.TryParse(message, out _, out _), "invalid speech request accepted");
        using var speaker = new WindowsQuestionSpeech();
        Assert(WindowsQuestionSpeech.TryParse(WindowsQuestionSpeech.AiPrefix + "11:ひく", out id, out text) &&
            id == 11 && text == "ひく", "AI reading route lost the Japanese text");
        using var wav = WindowsQuestionSpeech.CreateWave([0, 0, 1, 0]);
        var data = wav.ToArray();
        Assert(wav.Position == 0 && data.Length == 48 && BitConverter.ToInt32(data, 24) == 24000 &&
            BitConverter.ToInt32(data, 40) == 4 && data[46] == 1, "invalid 24 kHz speech WAV");
        using var listener = new WindowsQuestionListener(new object());
        listener.Dispose();
        Assert(listener.ListenAsync(default).GetAwaiter().GetResult() is null, "disposed listener restarted");
        Assert(speaker.HandleAsync(1, "").GetAwaiter().GetResult() is null, "stale stop triggered a reply");
        Assert(speaker.HandleAsync(2, new string('あ', 2049)).GetAwaiter().GetResult() is false,
            "oversized speech request accepted");
    }

    private static void TestSoundToggleMarkup(string repositoryRoot)
    {
        var (template, appDefinition) = ReadLearningSource(repositoryRoot);
        var html = new LearningPageBuilder().Build(template, appDefinition, "Sound Test", ParentPin.Default);
        const string headerToggle = "onclick=\"{{ toggleMute }}\" class=\"kt-sound-toggle\" title=";
        const string cornerToggle = "onclick=\"{{ toggleMute }}\" class=\"kt-sound-toggle kt-sound-toggle-corner\" title=";

        // The bottom-right button sat on the start button and on question and drill cards, so each
        // child screen carries one toggle at the top right and the corner copy hides while it shows
        // (Issue #111). The profile and parent screens keep the corner button.
        string Screen(string label)
        {
            // Match an HTML attribute, excluding e.g. [data-screen-label="出題"] in CSS.
            var at = html.IndexOf($" data-screen-label=\"{label}\"", StringComparison.Ordinal);
            Assert(at >= 0, $"the {label} screen is missing");
            var next = html.IndexOf(" data-screen-label=\"", at + 1, StringComparison.Ordinal);
            return html[at..(next < 0 ? html.Length : next)];
        }

        int Count(string text, string value) => text.Split(value).Length - 1;

        foreach (var label in new[] { "開始", "初回チェック", "出題", "ステージ", "こたえかた", "とっくん", "きろく", "単元別とっくん", "はじめの じゅぎょう" })
        {
            Assert(Count(Screen(label), headerToggle) == 1, $"the {label} screen does not carry exactly one sound toggle in its header");
        }

        Assert(Count(html, cornerToggle) == 3, "the headerless child screens do not carry exactly three corner sound toggles");
        foreach (var opening in new[]
        {
            "<div class=\"kt-feedback-screen\" data-screen-label=\"フィードバック\"",
            "<div data-screen-label=\"合格・解除\"",
            "<div data-screen-label=\"もういちど\"",
        })
        {
            Assert(
                html.Contains(cornerToggle + "\"おと の オン/オフ\" aria-label=\"音声のオン・オフ\">{{ muteIcon }}</span>\n    " + opening, StringComparison.Ordinal),
                $"a headerless child screen does not open with the corner sound toggle: {opening}");
        }

        foreach (var label in new[] { "プロフィール選択", "プロフィール作成", "保護者ダッシュボード", "緊急解除" })
        {
            Assert(!Screen(label).Contains("kt-sound-toggle", StringComparison.Ordinal), $"the {label} screen carries an in-page sound toggle");
        }

        Assert(
            Screen("開始").Contains("🔑 解除</span>\n          <span role=\"button\" tabindex=\"0\" " + headerToggle, StringComparison.Ordinal) &&
            Screen("ステージ").Contains("<div class=\"kt-drill-mode-head\">", StringComparison.Ordinal) &&
            Screen("こたえかた").Contains("<div class=\"kt-drill-mode-head\">", StringComparison.Ordinal) &&
            Screen("きろく").Contains("<div class=\"kt-drill-mode-head\">", StringComparison.Ordinal) &&
            Screen("とっくん").Contains("<div class=\"kt-drill-count\">{{ drillView.countText }}</div>\n        <span role=\"button\" tabindex=\"0\" " + headerToggle, StringComparison.Ordinal),
            "the start, stage, answer-mode, record or drill toggle left its top-right spot");
        Assert(
            Count(html, "onclick=\"{{ toggleMute }}\" class=\"kt-mute-fab\"") == 1 &&
            html.Contains("body:has(.kt-sound-toggle) .kt-mute-fab{display:none!important;}", StringComparison.Ordinal) &&
            html.Contains(".kt-sound-toggle-corner{position:fixed;top:24px;right:44px;z-index:50;}", StringComparison.Ordinal),
            "the corner sound button is not hidden while an in-page toggle is on screen");

        // On a phone the drill-only page keeps ✕ やめる, the count and the toggle in the drill
        // header's first row; the title chips and the streak chip wrap below a zero-height break,
        // so a long streak never pushes the toggle off the top right. The streak chip is always
        // in the header and only hidden below three in a row: wide screens drop it from the
        // layout as before, a phone keeps its place so the question does not move (Issue #119).
        var phone = KidsTraining.RuntimeExport.MobileDrillOnlyPatch.Apply(html);
        var phoneStyle = phone[phone.IndexOf("<style id=\"kt-mobile-drill-only\">", StringComparison.Ordinal)..];
        var narrow = phoneStyle[phoneStyle.IndexOf("@media (max-width:700px){", StringComparison.Ordinal)..phoneStyle.IndexOf("</style>", StringComparison.Ordinal)];
        Assert(
            Screen("とっくん").Contains("</div>\n        <div class=\"kt-drill-streak\" aria-hidden=\"{{ drillView.streakHidden }}\">🔥 {{ drillView.streakText }}</div>\n        <div class=\"kt-drill-count\">", StringComparison.Ordinal) &&
            html.Contains("streakHidden:d.streak>=3?'false':'true',", StringComparison.Ordinal) &&
            html.Contains(".kt-drill-streak[aria-hidden=\"true\"]{display:none;}", StringComparison.Ordinal) &&
            narrow.Contains(".kt-drill-head{flex-wrap:wrap;column-gap:8px;row-gap:0;}", StringComparison.Ordinal) &&
            narrow.Contains(".kt-drill-head::before{content:'';order:1;flex-basis:100%;height:0;}", StringComparison.Ordinal) &&
            narrow.Contains(".kt-drill-head .kt-drill-titles{display:contents;}", StringComparison.Ordinal) &&
            narrow.Contains(".kt-drill-head .kt-drill-titles>*,\n    .kt-drill-head .kt-drill-streak{order:2;margin-top:8px;}", StringComparison.Ordinal) &&
            narrow.Contains(".kt-drill-head .kt-drill-streak{padding:3px 12px;font-size:15px;min-width:12.2em;}", StringComparison.Ordinal) &&
            narrow.Contains(".kt-drill-head .kt-drill-streak[aria-hidden=\"true\"]{display:block;visibility:hidden;}", StringComparison.Ordinal),
            "on a phone the drill header's first row is not kept to ✕ やめる, the count and the sound toggle");
    }

    private static void TestEducationalProgressionMarkup(string repositoryRoot)
    {
        var (template, appDefinition) = ReadLearningSource(repositoryRoot);
        var html = new LearningPageBuilder().Build(template, appDefinition, "Progression Test", ParentPin.Default);

        Assert(html.Contains("migrateProfiles(profiles)", StringComparison.Ordinal), "legacy profile migration is missing");
        Assert(html.Contains("p.learningSchema=7", StringComparison.Ordinal) && html.Contains("unitStats", StringComparison.Ordinal) && html.Contains("stageAttempts", StringComparison.Ordinal) && html.Contains("multiplicationFacts", StringComparison.Ordinal), "unit-based schema-v7 migration is missing");
        Assert(html.Contains("if(wasV5)", StringComparison.Ordinal) && html.Contains("legacyTopicStats", StringComparison.Ordinal), "schema migration is not idempotent or does not retain legacy evidence");
        Assert(html.Contains("curriculumLaneIds()", StringComparison.Ordinal) && !html.Contains("raw=g===1?g1", StringComparison.Ordinal), "school grade still caps curriculum lanes");
        Assert(html.Contains("topicLearningStage(p,k){return this.topicStat(p,k).retentionStartedAt?6", StringComparison.Ordinal), "the sixth retention stage is missing");
        Assert(html.Contains("retentionStep", StringComparison.Ordinal) && html.Contains("retentionStartedAt", StringComparison.Ordinal), "retention evidence is not persisted");
        Assert(
            html.Contains("terminalUnitStage(k)", StringComparison.Ordinal) &&
            html.Contains("retentionReview=!!s.retentionStartedAt&&wasDue&&role==='review'&&difficulty===terminalStage", StringComparison.Ordinal),
            "only due terminal-stage review questions may confirm retention");
        Assert(html.Contains("s.retentionStep=Math.min(3,s.retentionStep+1)", StringComparison.Ordinal), "three delayed retention confirmations are not required");
        Assert(html.Contains("else{s.retentionStep=0;s.reviewStep=0;s.nextReviewAt=now+retention[0];}", StringComparison.Ordinal), "failed retention does not restart at the first retention interval");
        Assert(html.Contains("masteredAt", StringComparison.Ordinal) && html.Contains("topicReady", StringComparison.Ordinal), "achievement and readiness are not separate");
        Assert(html.Contains("outcome==='revealed'", StringComparison.Ordinal), "revealed answers have no distinct evidence path");
        Assert(html.Contains("intervals=[86400000,259200000,604800000,1814400000]", StringComparison.Ordinal), "spaced-review intervals are missing");
        // Retention keeps its own schedule: the three confirmations are open immediately and spaced
        // by sessions, and only the post-mastery maintenance review is delayed.
        Assert(html.Contains("retention=[0,0,0,1814400000]", StringComparison.Ordinal), "retention confirmations are behind a clock again");
        Assert(html.Contains("for(let round=0;round<3;round++)", StringComparison.Ordinal), "calibration does not repeat core skills three times");
        Assert(html.Contains("score=(!r||!r.attempts)?0.05", StringComparison.Ordinal), "untested skills are not initialized conservatively");
        Assert(html.Contains("q.sessionRole=role", StringComparison.Ordinal) && html.Contains("'review'", StringComparison.Ordinal) && html.Contains("'target'", StringComparison.Ordinal) && html.Contains("'mixed'", StringComparison.Ordinal) && html.Contains("'exit'", StringComparison.Ordinal), "session roles are incomplete");
        Assert(
            html.Contains("stagesByUnit=new Map()", StringComparison.Ordinal) &&
            html.Contains("unitStages(k)", StringComparison.Ordinal) &&
            html.Contains("canonicalUnitStage(k,stage)", StringComparison.Ordinal) &&
            html.Contains("nextUnitStage(k,stage)", StringComparison.Ordinal),
            "units do not expose stable available-stage selection");
        Assert(
            html.Contains("role=typeof q.sessionRole==='string'?q.sessionRole:''", StringComparison.Ordinal) &&
            html.Contains("ordinaryRole=role==='target'||role==='mixed'||role==='exit'||role==='check'", StringComparison.Ordinal) &&
            html.Contains("stageEvidenceEligible=!s.retentionStartedAt&&ordinaryRole&&difficulty===currentStage", StringComparison.Ordinal) &&
            html.Contains("targetQuotaEligible=role==='target'||role==='exit'", StringComparison.Ordinal),
            "ordinary stage evidence, support, and target quota eligibility are not separated");
        Assert(
            html.Contains("const nextStage=this.nextUnitStage(unit||id,currentStage)", StringComparison.Ordinal) &&
            html.Contains("if(nextStage!==null)", StringComparison.Ordinal),
            "stage promotion does not advance through the next available authored stage");
        Assert(
            html.Contains("rolePlan=[]", StringComparison.Ordinal) &&
            html.Contains("session.questions.push(this.generateSessionQuestion(p,session,rolePlan[0]))", StringComparison.Ordinal) &&
            html.Contains("this.generateSessionQuestion(p,s,s.rolePlan[nextIndex])", StringComparison.Ordinal),
            "learning questions are not generated lazily from the latest evidence");
        Assert(
            html.Contains("for(let i=0;i<mixedCount;i++)rolePlan.push('mixed')", StringComparison.Ordinal) &&
            html.Contains("for(let i=0;i<targetCount;i++)rolePlan.push('target')", StringComparison.Ordinal) &&
            !html.Contains("Math.floor((2*i+1)*body.length/(2*targetCount))", StringComparison.Ordinal),
            "target questions are interleaved through the session instead of massed");
        Assert(
            html.Contains("mixedClusterTopic", StringComparison.Ordinal) &&
            html.Contains("mixedClusterLeft", StringComparison.Ordinal) &&
            html.Contains("mixedClusterUsed", StringComparison.Ordinal) &&
            html.Contains("return finished.length?current:this.weightedPick(p,[current])", StringComparison.Ordinal),
            "mixed questions still switch units every item instead of clustering");
        Assert(
            html.Contains("questionIdentity(q)", StringComparison.Ordinal) &&
            html.Contains("questionFingerprint(key)", StringComparison.Ordinal) &&
            html.Contains("for(let attempt=0;attempt<24||!found&&attempt<120;attempt++)", StringComparison.Ordinal) &&
            html.Contains("questionCounts[key]", StringComparison.Ordinal) &&
            html.Contains("recentQuestionFingerprints", StringComparison.Ordinal) &&
            html.Contains("for(const item of bankItems)", StringComparison.Ordinal) &&
            html.Contains("if(!best)throw new Error('Unable to generate a learning question')", StringComparison.Ordinal),
            "session and cross-session question deduplication is missing a bounded terminal fallback");
        Assert(
            html.Contains("Number(s.supportTopics[id])", StringComparison.Ordinal) &&
            html.Contains("const supportTopics=sess.supportTopics||(sess.supportTopics={})", StringComparison.Ordinal) &&
            html.Contains("if(outcome==='independent')delete supportTopics[id]", StringComparison.Ordinal) &&
            html.Contains("else supportTopics[id]=Number(s.supportDepth)", StringComparison.Ordinal),
            "assisted or incorrect outcomes do not adapt the next question difficulty");
        Assert(
            html.Contains("q.difficulty=stage;q.grade=unit.grade;q.unitGrade=unit.grade;q.unitId=unit.id", StringComparison.Ordinal),
            "generated questions do not retain their actual difficulty and grade snapshots");
        Assert(
            html.Contains("data-question-grade=\"{{ questionGradeLabel }}\"", StringComparison.Ordinal) &&
            html.Contains("単元：{{ questionGradeLabel }}", StringComparison.Ordinal) &&
            html.Contains("this.questionGradeName(Number(q.grade)||this.effectiveGrade(p))", StringComparison.Ordinal) &&
            html.Contains("カテゴリ：{{ questionCategoryLabel }}", StringComparison.Ordinal) &&
            html.Contains("難易度：{{ questionDifficultyLabel }}", StringComparison.Ordinal),
            "quiz questions do not display grade, category, and difficulty metadata");
        Assert(
            html.Contains("data-calibration-grade=\"{{ calibGradeLabel }}\"", StringComparison.Ordinal) &&
            html.Contains("単元：{{ calibGradeLabel }}", StringComparison.Ordinal) &&
            html.Contains("カテゴリ：{{ calibTopicLabel }}", StringComparison.Ordinal) &&
            html.Contains("難易度：{{ calibDifficultyLabel }}", StringComparison.Ordinal),
            "calibration questions do not display grade, category, and difficulty metadata");
        Assert(
            html.Contains("登録学年：{{ profileGrade }}", StringComparison.Ordinal) &&
            html.Contains("学習中：{{ currentLearningGrade }}", StringComparison.Ordinal),
            "the parent report does not separate registered and current unit grades");
        Assert(
            html.Contains("parentSchoolGradeText:parentSchoolGradeText", StringComparison.Ordinal) &&
            html.Contains("{{ parentSchoolGradeText }}", StringComparison.Ordinal) &&
            !html.Contains("小学{{ parentSchoolGrade", StringComparison.Ordinal),
            "the protected parent UI does not render the normalized elementary/middle-school grade label exactly once");
        Assert(
            html.Contains("refreshSessionTarget(p,s)", StringComparison.Ordinal) &&
            html.Contains("current&&!this.topicComplete(p,current)", StringComparison.Ordinal) &&
            html.Contains("s.activeTargetTopic=next||current", StringComparison.Ordinal),
            "a mastered target topic does not advance during the active session");
        Assert(html.Contains("nextCurriculumTopic(p)", StringComparison.Ordinal) && html.Contains("frontierTopics(p)", StringComparison.Ordinal), "curriculum frontier selection is missing");
        Assert(html.Contains("prefer=!!(cfg&&cfg.preferSchoolGrade)", StringComparison.Ordinal), "the school-grade preference is not read by curriculum progression");
        Assert(html.Contains(".grade>=minimumGrade", StringComparison.Ordinal), "the school-grade preference does not select units at or above the registered grade");
        Assert(
            html.Contains("unitIdsByGrade=new Map()", StringComparison.Ordinal) &&
            html.Contains("activeCurriculumGrade(p)", StringComparison.Ordinal) &&
            html.Contains("unlockedGradeTopics(p)", StringComparison.Ordinal) &&
            html.Contains("gradeTopics(p){return this.unlockedGradeTopics(p);}", StringComparison.Ordinal),
            "curriculum progression is not gated by the earliest incomplete enabled grade");
        Assert(
            html.Contains("const unlocked=new Set(this.unlockedGradeTopics(p))", StringComparison.Ordinal) &&
            html.Contains("item=>this.curriculumUnit(item).grade===activeGrade", StringComparison.Ordinal),
            "subject frontiers or progress can expose units beyond the active grade");
        Assert(html.Contains("登録学年の単元を優先", StringComparison.Ordinal), "the protected parent UI does not expose the school-grade preference");
        Assert(html.Contains("preferSchoolGradeLabel", StringComparison.Ordinal), "the protected parent UI does not expose the school-grade preference state");
        Assert(html.Contains("prerequisites", StringComparison.Ordinal) && html.Contains("directPrerequisites(p,k)", StringComparison.Ordinal) && html.Contains("(unit.prerequisites||[])", StringComparison.Ordinal), "the curriculum prerequisite graph is missing from generated markup");
        Assert(html.Contains("s.attempts>0&&(Number(s.confidence)<.5||this.topicDue(p,k))", StringComparison.Ordinal), "unattempted upper topics are incorrectly treated as remediation triggers");
        Assert(html.Contains("visiting.has(topic)", StringComparison.Ordinal) && html.Contains("emitted.has(topic)", StringComparison.Ordinal) && html.Contains("filter(req=>!this.topicComplete(p,req))", StringComparison.Ordinal), "prerequisite remediation is not cycle-safe, deduplicated, and retention-completion-aware");
        Assert(html.Contains("for(const id of base)for(const req of this.remediationTopics(p,id))", StringComparison.Ordinal) && html.Contains("return remedial.length?remedial:(out.length?out:allowed)", StringComparison.Ordinal), "allowed topics or curriculum frontier do not prioritize remediation");
        Assert(html.Contains("candidates=remedial.length?remedial:[id]", StringComparison.Ordinal) && html.Contains("return this.weightedPickExact(p,spaced.length?spaced:ids)", StringComparison.Ordinal), "weighted selection does not fall back explicitly after prerequisite remediation");
        Assert(html.Contains("configured[unit.topicId]!==false", StringComparison.Ordinal), "new curriculum topics are disabled for migrated settings");
        Assert(
            html.Contains("reviewCount=due.length?Math.min(due.length", StringComparison.Ordinal) &&
            html.Contains("const due=s.reviewTopics.filter(k=>this.practiceDue(p,k))", StringComparison.Ordinal) &&
            html.Contains("const topic=this.pickDuePractice(p,due)", StringComparison.Ordinal) &&
            html.Contains("return this.weightedPickExact(p,pool)", StringComparison.Ordinal) &&
            html.Contains("s.reviewTopics.splice(index,1)", StringComparison.Ordinal),
            "review slots can select an unscheduled or substituted curriculum unit");
        Assert(
            !html.Contains("else if(difficulty===terminalStage&&outcome!=='independent')", StringComparison.Ordinal),
            "an ordinary or substituted question can still reset retention outside its scheduled review");
        Assert(
            html.Contains("practice=allowed.filter(k=>!this.topicComplete(p,k))", StringComparison.Ordinal) &&
            html.Contains("if(left>0&&pool.includes(current))", StringComparison.Ordinal),
            "a completed topic can crowd out new practice during a mixed block");
        Assert(
            html.Contains("targetTotal=this.plannedTargetQuota()", StringComparison.Ordinal) &&
            html.Contains("mixedCount=n-reviewCount-targetCount-1", StringComparison.Ordinal),
            "adaptive sessions do not reserve diverse mixed work while keeping target evidence");
        Assert(!html.Contains("for(let i=0;i<n;i++)qs.push", StringComparison.Ordinal), "all session questions are still generated before the first answer");
        // Clearing still needs target-skill evidence, but that second goal has to be visible on the
        // mission and retry screens, and a session that only ever fails it must not trap the child.
        Assert(
            html.Contains("const pass=this.sessionPassOutcome(this.curP(),s).pass;", StringComparison.Ordinal) &&
            html.Contains("targetPass=this.targetGoalMet(s)", StringComparison.Ordinal),
            "session completion ignores target-skill evidence");
        Assert(
            html.Contains("grace=globalPass&&!targetPass&&blocked+1>=this.passGraceLimit()", StringComparison.Ordinal) &&
            html.Contains("passGraceLimit(){return 2;}", StringComparison.Ordinal),
            "a session blocked only by the target goal can never be cleared without a parent PIN");
        Assert(
            html.Contains("{{ missionTargetText }}", StringComparison.Ordinal) &&
            html.Contains("{{ retryGoalText }}", StringComparison.Ordinal) &&
            html.Contains("{{ retryAdvice }}", StringComparison.Ordinal) &&
            !html.Contains("ごうかくまで あと <b>{{ retryRemaining }}", StringComparison.Ordinal),
            "the retry screen still shows the score gap only, hiding the real unmet condition");
        Assert(html.Contains("const gradeOpts=Array.from({length:12},(_,i)=>i+1).map", StringComparison.Ordinal), "UI does not expose all supported school grades");
        Assert(!html.Contains("if(done('add'))staged.push", StringComparison.Ordinal), "cross-subject prerequisite chain remains");
        Assert(html.Contains("1000万を 10こ", StringComparison.Ordinal) && html.Contains("chartScale:scale,chartUnit:unit", StringComparison.Ordinal), "key grade 3 number/chart content is missing");
        Assert(html.Contains("pickWeekday(stage)", StringComparison.Ordinal) && html.Contains("subtype:'weekday'", StringComparison.Ordinal) && html.Contains("月曜日", StringComparison.Ordinal) && html.Contains("日曜日", StringComparison.Ordinal), "weekday names, order, or calendar offsets are missing");
        Assert(html.Contains("subtype:'number-sequence'", StringComparison.Ordinal) && html.Contains("subtype:'number-compose'", StringComparison.Ordinal), "number sequence or composition variants are missing");
        Assert(html.Contains("subtype:'missing-add'", StringComparison.Ordinal) && html.Contains("subtype:'missing-sub'", StringComparison.Ordinal), "missing-number addition or subtraction variants are missing");
        Assert(html.Contains("const gradeTwo=[", StringComparison.Ordinal) && html.Contains("const gradeThree=[", StringComparison.Ordinal) && html.Contains("writtenArithmetic=true", StringComparison.Ordinal), "grade-specific written arithmetic progression is missing");
        Assert(html.Contains("pickMoney(p)", StringComparison.Ordinal) && html.Contains("pickGroups(p)", StringComparison.Ordinal), "grade 1 money or equal-group foundations are missing");
        Assert(html.Contains("subtype:'counter'", StringComparison.Ordinal) && html.Contains("subtype:'greeting'", StringComparison.Ordinal) && html.Contains("subtype:'feeling-reason'", StringComparison.Ordinal), "counter, greeting, or feeling-reason language variants are missing");
        const string grade1Kanji = "一右雨円王音下火花貝学気九休玉金空月犬見五口校左三山子四糸字耳七車手十出女小上森人水正生青夕石赤千川先早草足村大男竹中虫町天田土二日入年白八百文木本名目立力林六";
        const string grade2Kanji = "引羽雲園遠何科夏家歌画回会海絵外角楽活間丸岩顔汽記帰弓牛魚京強教近兄形計元言原戸古午後語工公広交光考行高黄合谷国黒今才細作算止市矢姉思紙寺自時室社弱首秋週春書少場色食心新親図数西声星晴切雪船線前組走多太体台地池知茶昼長鳥朝直通弟店点電刀冬当東答頭同道読内南肉馬売買麦半番父風分聞米歩母方北毎妹万明鳴毛門夜野友用曜来里理話";
        const string grade3Kanji = "悪安暗医委意育員院飲運泳駅央横屋温化荷界階寒感漢館岸起期客究急級宮球去橋業曲局銀区苦具君係軽血決研県庫湖向幸港号根祭皿仕死使始指歯詩次事持式実写者主守取酒受州拾終習集住重宿所暑助昭消商章勝乗植申身神真深進世整昔全相送想息速族他打対待代第題炭短談着注柱丁帳調追定庭笛鉄転都度投豆島湯登等動童農波配倍箱畑発反坂板皮悲美鼻筆氷表秒病品負部服福物平返勉放味命面問役薬由油有遊予羊洋葉陽様落流旅両緑礼列練路和開";
        Assert(grade1Kanji.Length == 80 && grade1Kanji.Distinct().Count() == 80, "grade 1 canonical kanji allocation is not exactly 80 unique characters");
        Assert(grade2Kanji.Length == 160 && grade2Kanji.Distinct().Count() == 160, "grade 2 canonical kanji allocation is not exactly 160 unique characters");
        Assert(grade3Kanji.Length == 200 && grade3Kanji.Distinct().Count() == 200, "grade 3 canonical kanji allocation is not exactly 200 unique characters");
        Assert((grade1Kanji + grade2Kanji + grade3Kanji).Distinct().Count() == 440, "kanji allocations overlap across grades");
        Assert(html.Contains("const kanjiGrade1='" + grade1Kanji + "';", StringComparison.Ordinal), "grade 1 canonical kanji allocation differs from the official set");
        Assert(html.Contains("const kanjiGrade2='" + grade2Kanji + "';", StringComparison.Ordinal), "grade 2 canonical kanji allocation differs from the official set");
        Assert(html.Contains("const kanjiGrade3='" + grade3Kanji + "';", StringComparison.Ordinal), "grade 3 canonical kanji allocation differs from the official set");
        Assert(html.Contains("return kanji.map((k,index)=>{const r=readings[index],on=onReadings[index],kun=kunReadings[index]", StringComparison.Ordinal), "canonical kanji are not converted into independently selectable question targets");
        Assert(html.Contains("word:k+tail", StringComparison.Ordinal), "kanji targets are not written with their okurigana");
        Assert(
            html.Contains("const drillOnGrade1='", StringComparison.Ordinal) &&
            html.Contains("const drillKunGrade1='", StringComparison.Ordinal) &&
            html.Contains("drillReadingLabel(q)", StringComparison.Ordinal) &&
            html.Contains("readingType:target.type", StringComparison.Ordinal),
            "kanji on-yomi and kun-yomi data is not connected to the fixed drill");
        Assert(html.Contains("const L=this.kanjiCurriculumEntries().concat([", StringComparison.Ordinal), "canonical kanji are not included in the Japanese question pool");
        Assert(System.Text.RegularExpressions.Regex.Count(html, @"\{g:[123],s:[1-5],t:'") >= 77,
            "the graded reading corpus is missing passages or stage assignments");
        Assert(html.Contains("pickOrder(p)", StringComparison.Ordinal) && html.Contains("（ ）の なかを さきに", StringComparison.Ordinal), "parentheses or inequalities are missing");
        Assert(
            html.Contains("pickKeyboard(p)", StringComparison.Ordinal) &&
            html.Contains("mode:'type'", StringComparison.Ordinal) &&
            html.Contains("keyboard:{label:'キーボード'", StringComparison.Ordinal),
            "the physical keyboard topic or typing question mode is missing");
        Assert(
            html.Contains("this._typeKeyHandler", StringComparison.Ordinal) &&
            html.Contains("e.repeat", StringComparison.Ordinal) &&
            html.Contains("e.isComposing", StringComparison.Ordinal) &&
            html.Contains("e.key==='Process'", StringComparison.Ordinal),
            "typing input does not guard repeat or IME key events");
        Assert(
            html.Contains("fingerColors={little:{background:'#36c8ae'", StringComparison.Ordinal) &&
            html.Contains("fingerFor=key=>'qazp'.includes(key)?'little'", StringComparison.Ordinal) &&
            html.Contains("'wsxol'.includes(key)?'ring'", StringComparison.Ordinal) &&
            html.Contains("'edcik'.includes(key)?'middle':'index'", StringComparison.Ordinal),
            "the typing guide does not map QWERTY keys to the physical keyboard finger colors");
        Assert(
            html.Contains("outline:4px solid #fff", StringComparison.Ordinal) &&
            html.Contains("transform:translateY(-4px)", StringComparison.Ordinal) &&
            html.Contains("role=\"img\" aria-label=", StringComparison.Ordinal),
            "the next typing key lacks a non-color cue or an accessible board description");
        Assert(
            html.Contains("['neko','ねこ']", StringComparison.Ordinal) &&
            html.Contains("['tokei','とけい']", StringComparison.Ordinal),
            "representative four- and five-letter romaji words are missing");
        Assert(html.Contains("isTape:true", StringComparison.Ordinal) && html.Contains("isTable:true", StringComparison.Ordinal), "tape-diagram or table questions are missing");
        Assert(
            html.Contains("isChart:true,rows:rows", StringComparison.Ordinal) && html.Contains("isTable:true,tableRows:tableRows", StringComparison.Ordinal) &&
            html.Contains("グラフを みて、表の □ に はいる 数は？", StringComparison.Ordinal),
            "grade 2 table fill-in chart questions must show the pictograph to count");
        Assert(
            html.Contains("data-viz-kind=\"{{ mrow.vizKind }}\"", StringComparison.Ordinal) &&
            html.Contains(".kt-measure-visual:has(> .kt-measure-row[data-viz-kind=\"chart\"]):has(> .kt-measure-row[data-viz-kind=\"table\"])", StringComparison.Ordinal) &&
            html.Contains("grid-template-rows: repeat(4, max-content)", StringComparison.Ordinal) &&
            html.Contains("grid-auto-flow: column", StringComparison.Ordinal),
            "grade 2 chart and count table are not arranged as aligned horizontal columns");
        Assert(
            html.Contains("subtype:'kanji-picture'", StringComparison.Ordinal) &&
            html.Contains("pictureKind:'svg'", StringComparison.Ordinal) &&
            html.Contains("kanjiPictureSvg(id,label)", StringComparison.Ordinal) &&
            html.Contains("<sc-if value=\"{{ isKanjiPicture }}\"", StringComparison.Ordinal) &&
            html.Contains("pictureId','pictureLabel", StringComparison.Ordinal),
            "SVG picture-to-kanji questions are missing their generator, renderer, or parent-history fields");
        // Both division meanings are still taught, but in the words a third grader uses:
        // 等分除 and 包含除 are teacher-facing jargon and were removed from the questions.
        Assert(
            html.Contains("pickDiv(p)", StringComparison.Ordinal) &&
            html.Contains("1人ぶんの こすう", StringComparison.Ordinal) &&
            html.Contains("わけられる 人数", StringComparison.Ordinal),
            "division concepts are incomplete");
        Assert(html.Contains("writtenArithmetic=true", StringComparison.Ordinal) && html.Contains("コンパス", StringComparison.Ordinal), "staged grade 3 written arithmetic or circle work is missing");
        Assert(html.Contains("q.isMoney", StringComparison.Ordinal) && html.Contains("q.isGroups", StringComparison.Ordinal) && html.Contains("q.isTape", StringComparison.Ordinal), "new visual scaffolding is missing");
        Assert(html.Contains("requestLearningReset('history')", StringComparison.Ordinal) && html.Contains("this.state.resetPin!==this.parentPin()", StringComparison.Ordinal), "learning reset bypasses PIN confirmation");
        Assert(html.Contains("stars:mode==='full'?0:(Number(current.stars)||0)", StringComparison.Ordinal) && html.Contains("xp:mode==='full'?0:(Number(current.xp)||0)", StringComparison.Ordinal), "history-only and full reset reward semantics are not separated");
        Assert(html.Contains("level:1,stageAttempts:0,stageIndependent:0", StringComparison.Ordinal) && html.Contains("unitStats:unitStats", StringComparison.Ordinal) && html.Contains("cleared:{}", StringComparison.Ordinal), "learning reset does not clear all progress evidence");
        Assert(html.Contains("const reset={...current", StringComparison.Ordinal) && html.Contains("progressResetAt:Date.now()", StringComparison.Ordinal), "learning reset does not preserve profile identity and grade");
        Assert(html.Contains("write('kt_profiles_v1',persisted)", StringComparison.Ordinal) && !html.Contains("localStorage.clear()", StringComparison.Ordinal), "learning reset is not scoped to profile progress");
        Assert(html.Contains("aria-modal=", StringComparison.Ordinal) && html.Contains("cancelLearningReset", StringComparison.Ordinal), "learning reset confirmation is inaccessible or cannot be cancelled");
        Assert(html.Contains("kt_session_checkpoint_v1", StringComparison.Ordinal) && html.Contains("restoreLearningCheckpoint()", StringComparison.Ordinal), "in-progress learning cannot be resumed");
        Assert(
            html.Contains("unlockedIds.has(q.unitId)", StringComparison.Ordinal) &&
            html.Contains("grade>=minimumGrade&&grade<=activeGrade", StringComparison.Ordinal),
            "saved learning sessions can bypass the active-grade gate");
        Assert(html.Contains("n===1?0.5:(n===2?0.25:0)", StringComparison.Ordinal) && html.Contains("if(miss>=3)", StringComparison.Ordinal), "three-attempt fractional scoring is missing");
        var trainingFormSource = File.ReadAllText(Path.Combine(
            repositoryRoot,
            "src",
            "KidsTraining.App",
            "Presentation",
            "WinForms",
            "TrainingForm.cs"));
        var showPage = trainingFormSource.IndexOf("webView.Visible = true;", StringComparison.Ordinal);
        var lockStart = trainingFormSource.IndexOf("private void EnforceLock()", StringComparison.Ordinal);
        var focusGuard = trainingFormSource.IndexOf("webView.ContainsFocus) return;", StringComparison.Ordinal);
        Assert(
            showPage >= 0 && lockStart > showPage &&
            trainingFormSource[showPage..lockStart].Contains("webView.Focus()", StringComparison.Ordinal) &&
            focusGuard > lockStart &&
            trainingFormSource.IndexOf("webView.Focus()", lockStart, StringComparison.Ordinal) > focusGuard,
            "focus the learning page when shown, but do not interrupt speech by refocusing it on every lock tick");
        Assert(
            html.Contains("resetToBeginner=!hasMeaningfulProgress(profile)&&!profile.progressResetAt", StringComparison.Ordinal),
            "a reset profile loses its selected grade on the next launch");
        Assert(
            html.Contains("profiles=this.migrateProfiles([normalizeProfile(savedProfile)])", StringComparison.Ordinal) &&
            html.Contains("topics:Object.fromEntries(Object.keys(def.topics).map(key=>[key,storedTopics[key]!==false]))", StringComparison.Ordinal),
            "the runtime migration does not retain one profile or normalize enabled and retired topics");
        Assert(
            html.Contains("numberOrDefault(host.questionCount", StringComparison.Ordinal) &&
            html.Contains("numberOrDefault(host.passLine", StringComparison.Ordinal) &&
            html.Contains("host.preferSchoolGrade", StringComparison.Ordinal) &&
            html.Contains("localStorage.setItem('kt_parent_pin_v1',parentPin)", StringComparison.Ordinal),
            "host-owned parent settings are not authoritative during runtime migration");

        var bootstrapStart = trainingFormSource.IndexOf(
            "private string BuildProfileStorageScript()",
            StringComparison.Ordinal);
        Assert(bootstrapStart >= 0, "the host bootstrap source is missing");
        var bootstrapSource = trainingFormSource[bootstrapStart..];
        Assert(
            bootstrapSource.Contains("window.__kidsTrainingHost = {", StringComparison.Ordinal) &&
            bootstrapSource.Contains("nativeJapaneseSpeech: true", StringComparison.Ordinal) &&
            bootstrapSource.Contains("profileName: __PROFILE_NAME__", StringComparison.Ordinal) &&
            bootstrapSource.Contains("parentPin: __PARENT_PIN__", StringComparison.Ordinal) &&
            bootstrapSource.Contains("questionCount: __QUESTION_COUNT__", StringComparison.Ordinal) &&
            bootstrapSource.Contains("passLine: __PASS_LINE__", StringComparison.Ordinal) &&
            bootstrapSource.Contains("preferSchoolGrade: __PREFER_SCHOOL_GRADE__", StringComparison.Ordinal) &&
            !bootstrapSource.Contains("localStorage.", StringComparison.Ordinal),
            "TrainingForm injects storage migration logic instead of only the host contract");
        Assert(
            trainingFormSource.Contains("SetLearningSessionSettingsAsync", StringComparison.Ordinal) &&
            trainingFormSource.Contains("SetParentPasswordAsync", StringComparison.Ordinal),
            "WebView setting synchronization does not expose an observable completion result");
        var pagePreparationStart = trainingFormSource.IndexOf(
            "Task.Run(PrepareLearningPage)",
            StringComparison.Ordinal);
        var webViewEnvironmentStart = trainingFormSource.IndexOf(
            "CoreWebView2Environment.CreateAsync",
            StringComparison.Ordinal);
        var pagePreparationJoin = trainingFormSource.IndexOf(
            "preparationTask.WaitAsync(cancellationToken)",
            StringComparison.Ordinal);
        Assert(
            pagePreparationStart >= 0 &&
            pagePreparationStart < webViewEnvironmentStart &&
            webViewEnvironmentStart < pagePreparationJoin &&
            trainingFormSource.Contains(
                "private LearningPagePreparationResult PrepareLearningPage()",
                StringComparison.Ordinal),
            "learning-page preparation is not safely overlapped with the independent WebView2 startup span");
        Assert(
            trainingFormSource.Contains("SetVirtualHostNameToFolderMapping", StringComparison.Ordinal) &&
            trainingFormSource.Contains("https://{LearningVirtualHostName}", StringComparison.Ordinal) &&
            !trainingFormSource.Contains("webView.CoreWebView2.Navigate(new Uri", StringComparison.Ordinal),
            "learning content is not hosted in a constrained local virtual host");
        Assert(
            trainingFormSource.Contains("ReadLegacyLearningStorageAsync", StringComparison.Ordinal) &&
            trainingFormSource.Contains("if (localStorage.getItem(key) === null", StringComparison.Ordinal),
            "the secure-origin transition can discard or overwrite legacy learning progress");
        Assert(
            !trainingFormSource.Contains("CoreWebView2PermissionKind.Camera", StringComparison.Ordinal) &&
            trainingFormSource.Contains("args.PermissionKind != CoreWebView2PermissionKind.Microphone", StringComparison.Ordinal) &&
            trainingFormSource.Contains("args.State = CoreWebView2PermissionState.Deny", StringComparison.Ordinal) &&
            trainingFormSource.Contains("args.SavesInProfile = false", StringComparison.Ordinal) &&
            trainingFormSource.Contains("!args.IsUserInitiated", StringComparison.Ordinal) &&
            trainingFormSource.Contains("string.Equals(core.Source, secureRuntimeUri", StringComparison.Ordinal) &&
            trainingFormSource.Contains("consent == DialogResult.Yes", StringComparison.Ordinal) &&
            html.Contains("getUserMedia({audio:true,video:false})", StringComparison.Ordinal) &&
            !html.Contains("FaceDetector", StringComparison.Ordinal) &&
            !html.Contains("attentionEnabled", StringComparison.Ordinal) &&
            !html.Contains("kt-attention-video", StringComparison.Ordinal),
            "media capture must require an explicit microphone grant on the trusted learning page, with no camera access");
        var androidMain = Path.Combine(repositoryRoot, "android", "app", "src", "main");
        var manifest = File.ReadAllText(Path.Combine(androidMain, "AndroidManifest.xml"));
        var activity = File.ReadAllText(Path.Combine(androidMain, "java", "com", "kidstraining", "drill", "MainActivity.java"));
        Assert(
            manifest.Contains("android.permission.RECORD_AUDIO", StringComparison.Ordinal) &&
            !manifest.Contains("android.permission.CAMERA", StringComparison.Ordinal) &&
            activity.Contains("LEARNING_PAGE_URL.equals(webView.getUrl())", StringComparison.Ordinal) &&
            activity.Contains("resources.length == 1 && PermissionRequest.RESOURCE_AUDIO_CAPTURE.equals(resources[0])", StringComparison.Ordinal) &&
            activity.Contains("trustedEnglishRecording(request)", StringComparison.Ordinal) &&
            activity.Contains("finishRecordingRequest(false)", StringComparison.Ordinal) &&
            activity.Contains("request.grant(new String[]{PermissionRequest.RESOURCE_AUDIO_CAPTURE})", StringComparison.Ordinal),
            "Android must accept only the current packaged page's microphone request after confirmation");
        Assert(
            !trainingFormSource.Contains("CompletionBridgeScript", StringComparison.Ordinal) &&
            !trainingFormSource.Contains("document.body.innerText", StringComparison.Ordinal),
            "TrainingForm still derives completion from visible page text");
        Assert(html.Contains("補助活動：音声を聞き、声に出して", StringComparison.Ordinal) && html.Contains("ノートに漢字を書いて", StringComparison.Ordinal), "supplementary output practice is not identified");
        Assert(html.Contains("aria-label=\"答えと説明を見る\"", StringComparison.Ordinal) && html.Contains("outcome==='revealed'", StringComparison.Ordinal), "revealed-answer control is inaccessible or unscored");
        Assert(html.Contains("role=\"button\" tabindex=\"0\"", StringComparison.Ordinal) && html.Contains("document.addEventListener('keydown'", StringComparison.Ordinal) && html.Contains("aria-live=\"polite\"", StringComparison.Ordinal), "keyboard or live-region accessibility is missing");

        var requiredExpressions = new[]
        {
            "3 + 7",
            "7 + 3",
            "10 + 2",
            "10 + 5",
            "9 - 3 - 2",
            "16 - 6 + 7"
        };
        foreach (var expression in requiredExpressions)
        {
            Assert(html.Contains($"prompt:'{expression}'", StringComparison.Ordinal), $"required arithmetic question is missing: {expression}");
        }
        foreach (var expression in new[] { "58,29", "68,22", "35,25", "19,43" })
        {
            Assert(html.Contains($"makeHissan({expression})", StringComparison.Ordinal), $"required two-digit written-arithmetic question is missing: {expression}");
        }
        Assert(
            html.Contains("q.topic='add';q.difficulty=5", StringComparison.Ordinal) &&
            html.Contains("q.topic='sub';q.difficulty=5", StringComparison.Ordinal),
            "two-digit addition or subtraction is not routed through written-arithmetic steps");

        Assert(
            html.Contains("prompt:'大人が 7人、子供が 9人 います。あわせて 何人 いますか？'", StringComparison.Ordinal) &&
            html.Contains("prompt:'切手が 6枚、封筒が 15枚 あります。どちらが 何枚 おおいですか？'", StringComparison.Ordinal) &&
            html.Contains("answer:'封筒が 9枚 おおい'", StringComparison.Ordinal),
            "requested people or stationery story question is missing");
        Assert(
            html.Contains("isPlainEq=modeNumeric&&q.topic!=='story'&&!/[=＝?？□]/.test(q.prompt);", StringComparison.Ordinal) &&
            html.Contains("""<sc-if value="{{ isPlainEq }}" hint-placeholder-val="{{ true }}"> = ?</sc-if>""", StringComparison.Ordinal),
            "numeric stories and equations with blanks must suppress the equation suffix");
        Assert(
            html.Contains("it.t+'\\nもんだい： '+it.q", StringComparison.Ordinal) &&
            !html.Contains("it.t+'　◆　'+it.q", StringComparison.Ordinal),
            "reading-comprehension text and its explicit question label are not separated");
        Assert(
            html.Contains("React.createElement('ruby'", StringComparison.Ordinal) &&
            html.Contains("React.createElement('rt'", StringComparison.Ordinal) &&
            html.Contains("React.createElement('wbr'", StringComparison.Ordinal),
            "question furigana does not render semantic ruby markup");
        Assert(
            html.Contains("kokuPre:this.withFurigana(kokuPre), kokuWord:kokuWord, kokuPost:this.withFurigana(kokuPost)", StringComparison.Ordinal) &&
            html.Contains("calibKokuPre:this.withFurigana(calibKokuPre), calibKokuWord:calibKokuWord, calibKokuPost:this.withFurigana(calibKokuPost)", StringComparison.Ordinal),
            "kanji-reading targets expose their answer through furigana");
        Assert(
            html.Contains("kanjiTargetChoices(q){return !!q&&q.topic==='kokugo'&&(q.subtype==='kanji-choice'||q.subtype==='kanji-picture');}", StringComparison.Ordinal) &&
            html.Contains("const skipFurigana=this.kanjiTargetChoices(q)", StringComparison.Ordinal) &&
            html.Contains("this.questionChoiceRich(q,index,c,skipFurigana)", StringComparison.Ordinal) &&
            html.Contains("const skipFurigana=this.kanjiTargetChoices(cq)", StringComparison.Ordinal) &&
            html.Contains("this.questionChoiceRich(cq,index,c,skipFurigana)", StringComparison.Ordinal) &&
            html.Contains("this.withFurigana(fallback,skipFurigana)", StringComparison.Ordinal),
            "kanji-selection choices expose their readings through furigana");
        Assert(html.Contains("interrogative=before.endsWith('なん')", StringComparison.Ordinal), "interrogative counter readings are missing");
        Assert(
            html.Contains("['外国語','がいこくご'],['外国','がいこく'],['学級','がっきゅう'],['課題','かだい'],['必要','ひつよう']", StringComparison.Ordinal) &&
            html.Contains("['共通','きょうつう'],['目標','もくひょう'],['判断','はんだん'],['基準','きじゅん'],['共有','きょうゆう'],['一人','ひとり'],['担当','たんとう']", StringComparison.Ordinal) &&
            html.Contains("残=のこ:さしすせそ", StringComparison.Ordinal),
            "common compound furigana can fall back to incorrect single-character readings");
        Assert(
            html.Contains("""<html lang="ja"><head>""", StringComparison.Ordinal) &&
            !html.Contains("<html><head>", StringComparison.Ordinal),
            "assembled learning HTML does not declare Japanese");
        Assert(
            html.Contains("""<style id="kt-layout-typography">""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-question-prompt""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-choice-grid""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-feedback-answer""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-feedback-screen""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-feedback-hero kt-feedback-hero-correct""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-feedback-explanation""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-feedback-xp""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-quiz-reveal""", StringComparison.Ordinal) &&
            html.Contains("sc-camel-on-click-capture=\"{{ guardNextTap }}\"", StringComparison.Ordinal) &&
            html.Contains("""class="kt-feedback-next""", StringComparison.Ordinal) &&
            html.Contains("min-height: 100dvh !important", StringComparison.Ordinal) &&
            html.Contains("justify-content: safe center !important", StringComparison.Ordinal) &&
            html.Contains("@media (max-height: 900px)", StringComparison.Ordinal) &&
            html.Contains("@media (max-height: 760px)", StringComparison.Ordinal) &&
            html.Contains("@media (min-width: 1000px) and (max-height: 820px)", StringComparison.Ordinal) &&
            html.Contains("@media (max-width: 900px)", StringComparison.Ordinal) &&
            html.Contains("button:focus-visible", StringComparison.Ordinal) &&
            html.Contains("select:focus-visible", StringComparison.Ordinal) &&
            html.Contains("@media (prefers-reduced-motion: reduce)", StringComparison.Ordinal),
            "responsive typography, focus, or reduced-motion markup is missing");
        Assert(
            html.Contains("grid-template-columns: repeat(2, minmax(0, 1fr)) !important", StringComparison.Ordinal) &&
            html.Contains("--kt-choice-max: 1120px", StringComparison.Ordinal) &&
            html.Contains("width: min(var(--kt-choice-max), 100%) !important", StringComparison.Ordinal) &&
            html.Contains("grid-auto-rows: minmax(80px, auto)", StringComparison.Ordinal) &&
            html.Contains("class=\"kt-choice-stage\"", StringComparison.Ordinal) &&
            html.Contains("class=\"kt-clock-visual\"", StringComparison.Ordinal) &&
            html.Contains("class=\"kt-clock-face\"", StringComparison.Ordinal) &&
            html.Contains("class=\"kt-measure-visual\"", StringComparison.Ordinal) &&
            html.Contains(".kt-choice-button", StringComparison.Ordinal) &&
            html.Contains("font-size: clamp(21px, 1.8vw, 26px) !important", StringComparison.Ordinal) &&
            html.Contains("overflow-wrap: break-word", StringComparison.Ordinal) &&
            html.Contains("word-break: normal", StringComparison.Ordinal) &&
            html.Contains("line-break: strict", StringComparison.Ordinal) &&
            html.Contains("text-wrap: pretty", StringComparison.Ordinal) &&
            html.Contains("overflow: visible", StringComparison.Ordinal),
            "long choice text can overflow or widen the choice grid");
        Assert(
            html.Contains("[data-screen-label]", StringComparison.Ordinal) &&
            html.Contains("user-select: none", StringComparison.Ordinal) &&
            html.Contains("[contenteditable=\"true\"]", StringComparison.Ordinal) &&
            html.Contains("user-select: text", StringComparison.Ordinal),
            "learning-screen text selection is not disabled while editable controls remain selectable");

        // The runtime lowercases every HTML attribute, so viewBox / pathLength only survive
        // through the sc-camel- escape hatch. Losing it silently breaks scaling and the draw animation.
        Assert(
            html.Contains("""class="kt-feedback-mark kt-mark-hanamaru" sc-camel-view-box="0 0 120 120""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-feedback-mark kt-mark-batsu" sc-camel-view-box="0 0 120 120""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-mark-petals" sc-camel-path-length="100""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-mark-swirl" sc-camel-path-length="100""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-mark-stroke kt-mark-stroke-a" sc-camel-path-length="100""", StringComparison.Ordinal) &&
            html.Contains("""class="kt-mark-stroke kt-mark-stroke-b" sc-camel-path-length="100""", StringComparison.Ordinal) &&
            html.Contains("@keyframes kt-draw-mark", StringComparison.Ordinal),
            "feedback hanamaru/batsu SVG marks or their draw animation are missing");
        Assert(
            html.Contains("@media (min-width: 901px) and (max-height: 900px)", StringComparison.Ordinal) &&
            html.Contains("--kt-feedback-measure: min(1180px, 92vw)", StringComparison.Ordinal) &&
            html.Contains(".kt-feedback-screen:has(.kt-feedback-figure, .kt-answer-copy)", StringComparison.Ordinal) &&
            html.Contains(".kt-feedback-screen:has(.kt-feedback-xp + .kt-feedback-score)", StringComparison.Ordinal) &&
            html.Contains(".kt-feedback-screen:has(.kt-data-figure) .kt-feedback-figure", StringComparison.Ordinal),
            "compact desktop feedback must cover 864px at 125% scaling, including answer-copy and chart questions");
        Assert(
            html.Contains(".kt-choice-stage:has(> .kt-question-prompt .kt-reading-passage)", StringComparison.Ordinal) &&
            html.Contains("div:has(> .kt-placement-figure svg[data-diagram])", StringComparison.Ordinal) &&
            html.Contains("grid-template-columns: minmax(0, 57fr) minmax(0, 43fr)", StringComparison.Ordinal) &&
            html.Contains("grid-area: 1 / 1 / 4 / 2", StringComparison.Ordinal),
            "desktop reading and illustrated placement prompts must share the available width with their choices");
        Assert(
            html.Contains("class=\"kt-hissan-work\"", StringComparison.Ordinal) &&
            html.Contains("class=\"kt-attempt-notice\"", StringComparison.Ordinal) &&
            html.Contains(".kt-soroban ~ .kt-numeric-layout", StringComparison.Ordinal) &&
            html.Contains(".kt-soroban:has(+ .kt-attempt-notice)", StringComparison.Ordinal),
            "the remaining-attempt notice must not separate the abacus and number pad into stacked rows");
        Assert(
            html.Contains(".kt-unit-result:has(.kt-unit-review)", StringComparison.Ordinal) &&
            html.Contains(".kt-drill-feedback:has(> .kt-drill-multiplication, > .kt-drill-dots)", StringComparison.Ordinal) &&
            html.Contains(".kt-drill-stage:has(.kt-keyboard)", StringComparison.Ordinal) &&
            html.Contains("className:'kt-exam-review'", StringComparison.Ordinal) &&
            html.Contains("& > .kt-study-panel, & .kt-exam-review{overflow:auto}", StringComparison.Ordinal),
            "desktop reviews and drill corrections must keep controls accessible beside long feedback");

        var markupRoot = Path.Combine(
            repositoryRoot,
            "src",
            "KidsTraining.App",
            "Application",
            "Learning",
            "Markup");
        var arithmeticSource = File.ReadAllText(Path.Combine(markupRoot, "ArithmeticQuestionPatch.cs"));
        var subGeneratorStart = arithmeticSource.IndexOf("genSub(p)", StringComparison.Ordinal);
        var hissanGeneratorStart = arithmeticSource.IndexOf("private static string BuildGenHissanScript()", StringComparison.Ordinal);
        Assert(subGeneratorStart > 0 && hissanGeneratorStart > subGeneratorStart, "arithmetic generator source boundaries are missing");
        var addGeneratorSource = arithmeticSource[..subGeneratorStart];
        var subGeneratorSource = arithmeticSource[subGeneratorStart..hissanGeneratorStart];
        var gradeOneBucketsStart = subGeneratorSource.IndexOf("const gradeOneBuckets=[", StringComparison.Ordinal);
        var upperGradeBucketsStart = subGeneratorSource.IndexOf("const upperGradeBuckets=[", StringComparison.Ordinal);
        Assert(
            gradeOneBucketsStart > 0 && upperGradeBucketsStart > gradeOneBucketsStart,
            "grade-specific subtraction source boundaries are missing");
        var gradeOneSubGeneratorSource = subGeneratorSource[gradeOneBucketsStart..upperGradeBucketsStart];
        Assert(
            gradeOneSubGeneratorSource.Contains("Math.random()<.08?zeroReview():basic()", StringComparison.Ordinal) &&
            gradeOneSubGeneratorSource.Contains("[threeTerm,missingBorrow,mixed]", StringComparison.Ordinal),
            "subtract-zero review is not rare and isolated from grade 1 difficulty 5");
        Assert(
            // x stops at 18 so that rand(x%10+1,9) always has a single-digit range: at
            // x=19 it collapses to rand(10,9) and hands the child a two-digit middle term.
            subGeneratorSource.Contains("const threeTerm=()=>{const x=this.rand(11,18),y=this.rand(x%10+1,9)", StringComparison.Ordinal) &&
            !gradeOneSubGeneratorSource.Contains("this.rand(15,30)", StringComparison.Ordinal) &&
            !gradeOneSubGeneratorSource.Contains("this.rand(30,99)", StringComparison.Ordinal) &&
            !gradeOneSubGeneratorSource.Contains("makeHissan", StringComparison.Ordinal),
            "grade 1 subtraction can exceed 20 or route to general two-digit written subtraction");
        Assert(
            !addGeneratorSource.Contains("16 - 6 + 7", StringComparison.Ordinal) &&
            subGeneratorSource.Contains("prompt:'16 - 6 + 7'", StringComparison.Ordinal) &&
            subGeneratorSource.Contains(",mixed]", StringComparison.Ordinal),
            "mixed subtraction/addition is not assigned to subtraction stage 5");

        var furiganaSource = File.ReadAllText(Path.Combine(markupRoot, "QuestionFuriganaPatch.cs"));
        Assert(
            // Assessment on/kun readings cannot determine the reading in prose.
            !furiganaSource.Contains("entry.stem||entry.r", StringComparison.Ordinal) &&
            furiganaSource.Contains("this.furiganaInflections()", StringComparison.Ordinal),
            "prose furigana must use reviewed words and okurigana, not assessment stems");
        // Actual words, contexts and visible-text coverage are exercised by the
        // generated runtime audit. Merely seeing each character in a source file
        // cannot prove that its reading in a sentence is correct.
    }

    // Marker checks cannot tell whether a generated question teaches the truth, so the
    // question bank is audited by generating from it. The generators only exist as
    // JavaScript inside the produced page, so the audit runs them on Node rather than
    // re-implementing them here, where a copy would drift away from what ships.
    private static void TestGeneratedQuestionAudit(string repositoryRoot)
    {
        var auditScript = Path.Combine(
            repositoryRoot,
            "tests",
            "KidsTraining.ArchitectureTests",
            "GeneratedQuestionAudit.mjs");
        Assert(File.Exists(auditScript), $"the generated-question audit is missing: {auditScript}");

        var (template, appDefinition) = ReadLearningSource(repositoryRoot);
        var html = new LearningPageBuilder().Build(
            template,
            appDefinition,
            "Architecture Test",
            ParentPin.FromOrDefault("4456"));

        var auditedPage = Path.Combine(
            Path.GetTempPath(),
            "kids-training-generated-question-audit.html");
        File.WriteAllText(auditedPage, html, new UTF8Encoding(false));

        var (exitCode, output) = RunNodeAudit(auditScript, auditedPage);
        Assert(
            exitCode == 0,
            $"the generated question bank violates curriculum invariants (node exit {exitCode}):" +
            Environment.NewLine + output);
    }

    private static void TestPerformanceContracts(string repositoryRoot)
    {
        var (template, appDefinition) = ReadLearningSource(repositoryRoot);
        var html = new LearningPageBuilder().Build(
            template,
            appDefinition,
            "Performance Test",
            ParentPin.FromOrDefault("4456"));

        Assert(
            html.Contains("curriculumData(){if(this._curriculumData)return this._curriculumData", StringComparison.Ordinal) &&
            html.Contains("byId=new Map(),byTopic=new Map()", StringComparison.Ordinal) &&
            html.Contains("normalizedProfiles:new WeakSet()", StringComparison.Ordinal) &&
            html.Contains("if(data.normalizedProfiles.has(p))return p", StringComparison.Ordinal) &&
            !html.Contains("curriculumCatalog(){return [", StringComparison.Ordinal),
            "the curriculum hot path rebuilds or linearly searches the full catalog");
        Assert(
            html.Contains("progressionView(p)", StringComparison.Ordinal) &&
            html.Contains("const progression=this.progressionView(p)", StringComparison.Ordinal) &&
            html.Contains("progression.availableTopicIds.has(k)", StringComparison.Ordinal) &&
            html.Contains("progression.introducedTopicIds.has(k)", StringComparison.Ordinal),
            "derived progression data is recomputed inside the per-topic render loop");
        Assert(
            html.Contains("source=Object.create(base)", StringComparison.Ordinal) &&
            html.Contains("source._stageUnitStat=Object.freeze(", StringComparison.Ordinal) &&
            html.Contains("p&&p._stageUnitId===id&&p._stageUnitStat", StringComparison.Ordinal) &&
            html.Contains("seen=new Set()", StringComparison.Ordinal) &&
            html.Contains("let best=front[0],bestProgress=", StringComparison.Ordinal) &&
            !html.Contains("front.slice().sort(", StringComparison.Ordinal) &&
            !html.Contains("mastery:{...((p&&p.mastery)||{})}", StringComparison.Ordinal),
            "question generation still clones full progress maps or uses superlinear ordered-set work");
        Assert(
            html.Contains("const previous=this._progressionScope,scope={profile:p,values:new Map()}", StringComparison.Ordinal) &&
            html.Contains("bankItems=unit.generatorKey==='curriculum-bank'?this.curriculumBankPool(unit,stage):null", StringComparison.Ordinal) &&
            html.Contains("for(const item of bankItems)", StringComparison.Ordinal) &&
            html.Contains("finally{this._progressionScope=previous;}", StringComparison.Ordinal),
            "question generation does not reuse one progression scope or enumerate authored duplicates with bounded work");
        Assert(
            html.Contains("prevState=this._committedLearningState", StringComparison.Ordinal) &&
            html.Contains("this._committedLearningState=this.state", StringComparison.Ordinal) &&
            html.Contains("this.scheduleProfilesSave(prevState)", StringComparison.Ordinal) &&
            html.Contains("this.scheduleLearningCheckpoint(prevState)", StringComparison.Ordinal) &&
            html.Contains("_profilesSaveTimer=setTimeout", StringComparison.Ordinal) &&
            html.Contains("_checkpointSaveTimer=setTimeout", StringComparison.Ordinal) &&
            html.Contains("if(!profilesSaved||!checkpointSaved)", StringComparison.Ordinal) &&
            !html.Contains("if(this.profilesChangedSince(prevState))this.saveProfiles()", StringComparison.Ordinal) &&
            !html.Contains("componentDidUpdate(){try{const s=JSON.stringify(this.state.profiles)", StringComparison.Ordinal),
            "every UI update still serializes profiles or writes a checkpoint synchronously");

        var runtimeSource = File.ReadAllText(
            Path.Combine(repositoryRoot, "kids-training", "scripts", "runtime.js"),
            Encoding.UTF8);
        var staticMode = template.IndexOf("<meta name=\"dc-runtime-mode\" content=\"static\">", StringComparison.Ordinal);
        var react = template.IndexOf("scripts/vendor/react-18.3.1.production.min.js", StringComparison.Ordinal);
        var reactDom = template.IndexOf("scripts/vendor/react-dom-18.3.1.production.min.js", StringComparison.Ordinal);
        var runtime = template.IndexOf("scripts/runtime.js", StringComparison.Ordinal);
        Assert(
            staticMode >= 0 && react >= 0 && react < reactDom && reactDom < runtime &&
            runtimeSource.Contains("content !== \"static\"", StringComparison.Ordinal) &&
            runtimeSource.Contains("fetch(location.href)", StringComparison.Ordinal),
            "the static runtime does not suppress its duplicate self-fetch or preload local React correctly");
        Assert(
            !template.Contains("https://", StringComparison.OrdinalIgnoreCase) &&
            !runtimeSource.Contains("unpkg.com", StringComparison.OrdinalIgnoreCase) &&
            !runtimeSource.Contains("fonts.googleapis.com", StringComparison.OrdinalIgnoreCase),
            "the learning startup path still depends on an external HTTP resource");
    }

    private static void TestAlgorithmPerformanceAudit(string repositoryRoot)
    {
        var auditScript = Path.Combine(
            repositoryRoot,
            "tests",
            "KidsTraining.ArchitectureTests",
            "AlgorithmPerformanceAudit.mjs");
        Assert(File.Exists(auditScript), $"the algorithm performance audit is missing: {auditScript}");

        var (template, appDefinition) = ReadLearningSource(repositoryRoot);
        var html = new LearningPageBuilder().Build(
            template,
            appDefinition,
            "Algorithm Performance Test",
            ParentPin.FromOrDefault("4456"));
        var auditedPage = Path.Combine(
            Path.GetTempPath(),
            "kids-training-algorithm-performance-audit.html");
        File.WriteAllText(auditedPage, html, new UTF8Encoding(false));

        var (exitCode, output) = RunNodeAudit(auditScript, auditedPage, "--verify");
        Assert(
            exitCode == 0,
            $"the generated runtime exceeds its bounded-work contracts (node exit {exitCode}):" +
            Environment.NewLine + output);
    }

    private static (int ExitCode, string Output) RunNodeAudit(
        string scriptPath,
        string pagePath,
        params string[] additionalArguments)
    {
        var startInfo = new ProcessStartInfo("node")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            UseShellExecute = false,
        };
        startInfo.ArgumentList.Add(scriptPath);
        startInfo.ArgumentList.Add(pagePath);
        foreach (var argument in additionalArguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        Process? process;
        try
        {
            process = Process.Start(startInfo);
        }
        catch (Win32Exception exception)
        {
            throw new InvalidOperationException(
                "Node.js is required to audit the generated question bank because the " +
                "generators ship as JavaScript. Install Node and retry. " + exception.Message);
        }

        if (process is null)
        {
            throw new InvalidOperationException("the generated-question audit process did not start");
        }

        using (process)
        {
            var standardOutput = process.StandardOutput.ReadToEndAsync();
            var standardError = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(TimeSpan.FromMinutes(2)))
            {
                process.Kill(entireProcessTree: true);
                process.WaitForExit();
                throw new TimeoutException("the generated-question audit exceeded two minutes");
            }

            Task.WhenAll(standardOutput, standardError).GetAwaiter().GetResult();
            return (process.ExitCode, (standardOutput.Result + standardError.Result).Trim());
        }
    }

    private static void TestMissingPlaceholder(string repositoryRoot)
    {
        var (_, appDefinition) = ReadLearningSource(repositoryRoot);
        ExpectInvalidOperation(
            () => new LearningPageBuilder().Build("<html></html>", appDefinition, "Test", ParentPin.Default),
            "placeholder was not found");
    }

    private static void TestDuplicatePlaceholder(string repositoryRoot)
    {
        var (_, appDefinition) = ReadLearningSource(repositoryRoot);
        const string placeholder = "<!--__KIDS_TRAINING_APP__-->";
        ExpectInvalidOperation(
            () => new LearningPageBuilder().Build(placeholder + placeholder, appDefinition, "Test", ParentPin.Default),
            "must occur exactly once");
    }

    private static void TestMissingRequiredAnchor(string repositoryRoot)
    {
        var (template, appDefinition) = ReadLearningSource(repositoryRoot);
        var brokenDefinition = appDefinition.Replace(
            "screen:'profile', profileIdx:0,",
            "screen:'missing', profileIdx:0,",
            StringComparison.Ordinal);
        ExpectInvalidOperation(
            () => new LearningPageBuilder().Build(template, brokenDefinition, "Test", ParentPin.Default),
            "Required learning markup anchor was not found");
    }

    private static void TestDuplicateRequiredAnchor(string repositoryRoot)
    {
        var (template, appDefinition) = ReadLearningSource(repositoryRoot);
        const string anchor = "screen:'profile', profileIdx:0,";
        var brokenDefinition = appDefinition.Replace(
            anchor,
            anchor + anchor,
            StringComparison.Ordinal);
        ExpectInvalidOperation(
            () => new LearningPageBuilder().Build(
                template,
                brokenDefinition,
                "Test",
                ParentPin.Default),
            "must occur exactly once");
    }

    private static void TestPreparationTerminals()
    {
        var prepared = LearningPagePreparationResult.Prepared("runtime.html");
        var cached = LearningPagePreparationResult.PreparedFromCache("runtime.html");
        var failed = LearningPagePreparationResult.Failed("failure");
        Assert(prepared.IsSuccess && prepared.RuntimePagePath == "runtime.html" && prepared.ErrorMessage is null, "prepared state is incomplete");
        Assert(cached.IsSuccess && cached.Status == LearningPagePreparationStatus.PreparedFromCache, "cache-hit state is incomplete");
        Assert(!failed.IsSuccess && failed.RuntimePagePath is null && failed.ErrorMessage == "failure", "failed state is incomplete");
    }

    private static void TestLearningRuntimeCache(string repositoryRoot)
    {
        var temporaryRoot = Path.Combine(
            Path.GetTempPath(),
            "KidsTrainingArchitectureTests",
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporaryRoot);
        try
        {
            var sourceRoot = Path.Combine(repositoryRoot, "kids-training");
            var templatePath = Path.Combine(temporaryRoot, "index.template.html");
            var definitionPath = Path.Combine(temporaryRoot, "learning-app.dc.html");
            var runtimePath = Path.Combine(temporaryRoot, "runtime.html");
            var manifestPath = Path.Combine(temporaryRoot, "runtime-cache.json");
            File.Copy(Path.Combine(sourceRoot, "index.template.html"), templatePath);
            File.Copy(Path.Combine(sourceRoot, "app", "learning-app.dc.html"), definitionPath);

            var pinStore = new InMemoryParentPinStore(ParentPin.FromOrDefault("4456"));
            var preparer = new FileLearningPagePreparer(
                new LearningPageBuilder(),
                new ParentPasswordService(pinStore),
                new FixedProfileNameProvider("Cache Test"),
                new LearningPagePreparationPaths(templatePath, definitionPath, runtimePath, manifestPath));

            var first = preparer.Prepare();
            var firstWrite = File.GetLastWriteTimeUtc(runtimePath);
            var second = preparer.Prepare();
            Assert(
                first.Status == LearningPagePreparationStatus.PreparedFresh &&
                second.Status == LearningPagePreparationStatus.PreparedFromCache &&
                File.GetLastWriteTimeUtc(runtimePath) == firstWrite,
                "an unchanged runtime was rebuilt or touched");

            File.AppendAllText(runtimePath, "<!--tampered-->", Encoding.UTF8);
            var repaired = preparer.Prepare();
            Assert(
                repaired.Status == LearningPagePreparationStatus.PreparedFresh &&
                !File.ReadAllText(runtimePath).Contains("<!--tampered-->", StringComparison.Ordinal),
                "a tampered runtime was accepted as a cache hit");

            pinStore.Write(ParentPin.FromOrDefault("7788"));
            var changedPin = preparer.Prepare();
            var manifest = File.ReadAllText(manifestPath, Encoding.UTF8);
            Assert(
                changedPin.Status == LearningPagePreparationStatus.PreparedFresh,
                "a PIN change did not invalidate the cached runtime");
            // The manifest stores hex hashes, so scanning the raw text for a PIN would also fire on
            // a hash whose hex digits happen to spell one. Every stored value is still searched;
            // only values that are entirely a hash are exempt, because a leak cannot hide there.
            Assert(
                !ManifestLeaksPin(manifest, "4456") && !ManifestLeaksPin(manifest, "7788"),
                "a raw PIN leaked into the cache manifest");
        }
        finally
        {
            if (Directory.Exists(temporaryRoot))
            {
                Directory.Delete(temporaryRoot, true);
            }
        }
    }

    private static bool ManifestLeaksPin(string manifest, string pin)
    {
        using var document = JsonDocument.Parse(manifest);
        var pending = new Stack<JsonElement>();
        pending.Push(document.RootElement);
        while (pending.Count > 0)
        {
            var element = pending.Pop();
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var property in element.EnumerateObject())
                    {
                        pending.Push(property.Value);
                    }

                    break;
                case JsonValueKind.Array:
                    foreach (var item in element.EnumerateArray())
                    {
                        pending.Push(item);
                    }

                    break;
                case JsonValueKind.String:
                    var value = element.GetString() ?? string.Empty;
                    var isHash = value.Length == 64 && value.All(Uri.IsHexDigit);
                    if (!isHash && value.Contains(pin, StringComparison.Ordinal))
                    {
                        return true;
                    }

                    break;
                case JsonValueKind.Number:
                    if (string.Equals(element.GetRawText(), pin, StringComparison.Ordinal))
                    {
                        return true;
                    }

                    break;
            }
        }

        return false;
    }

    private static void TestLegacyStorageMigrationState()
    {
        var temporaryRoot = Path.Combine(
            Path.GetTempPath(),
            "KidsTrainingArchitectureTests",
            Guid.NewGuid().ToString("N"));
        var statePath = Path.Combine(temporaryRoot, "legacy-migration.json");
        Directory.CreateDirectory(temporaryRoot);
        try
        {
            var store = new JsonLegacyLearningStorageMigrationStateStore(statePath);
            var now = new DateTimeOffset(2026, 7, 26, 0, 0, 0, TimeSpan.Zero);
            var pending = store.Read();
            Assert(!pending.IsCompleted && pending.ShouldAttempt(now), "a new migration state did not start pending");

            Assert(store.TryMarkDeferred(now), "the first deferred migration state was not saved");
            var first = store.Read();
            Assert(
                first.FailedAttempts == 1 && first.RetryAfterUtc == now.AddHours(1) &&
                !first.ShouldAttempt(now) && first.ShouldAttempt(now.AddHours(1)),
                "the first failed migration did not apply a one-hour retry window");

            var secondAttempt = now.AddHours(1);
            Assert(store.TryMarkDeferred(secondAttempt), "the second deferred migration state was not saved");
            var second = store.Read();
            Assert(
                second.FailedAttempts == 2 && second.RetryAfterUtc == secondAttempt.AddHours(6),
                "the second failed migration did not apply a six-hour retry window");

            var thirdAttempt = secondAttempt.AddHours(6);
            Assert(store.TryMarkDeferred(thirdAttempt), "the third deferred migration state was not saved");
            var third = store.Read();
            Assert(
                third.FailedAttempts == 3 && third.RetryAfterUtc == thirdAttempt.AddHours(24),
                "later failed migrations were not capped at a 24-hour retry window");

            Assert(store.TryMarkCompleted(), "a successful migration was not marked complete");
            var completed = store.Read();
            var completedJson = File.ReadAllText(statePath, Encoding.UTF8);
            Assert(
                completed.IsCompleted && completed.CompletedAtUtc is not null &&
                completed.FailedAttempts == 0 && completed.RetryAfterUtc is null &&
                !completed.ShouldAttempt(DateTimeOffset.MaxValue),
                "completion did not clear retry state or permanently skip file navigation");
            Assert(store.TryMarkCompleted(), "marking an already completed migration was not idempotent");
            Assert(
                File.ReadAllText(statePath, Encoding.UTF8) == completedJson,
                "an idempotent completion rewrote the migration marker");
        }
        finally
        {
            if (Directory.Exists(temporaryRoot))
            {
                Directory.Delete(temporaryRoot, true);
            }
        }
    }

    private static void TestPasswordServiceTerminals()
    {
        var store = new InMemoryParentPinStore(ParentPin.FromOrDefault("1234"));
        var service = new ParentPasswordService(store);
        Assert(!service.Change("9999", "4456").Success, "wrong current PIN succeeded");
        Assert(!service.Change("1234", "abcd").Success, "invalid next PIN succeeded");
        Assert(service.Change("1234", "4456").Success && store.Read().Value == "4456", "valid PIN change failed");

        store.ThrowOnWrite = true;
        var failure = service.Change("4456", "6677");
        Assert(!failure.Success && store.Read().Value == "4456", "write failure did not reach a failed terminal state");
    }

    private static void TestLearningSettingsServiceTerminals()
    {
        var store = new InMemoryParentLearningSettingsStore(LearningSessionSettings.Default);
        var service = new ParentLearningSettingsService(store);
        Assert(!LearningSessionSettings.Normalize(20, 15, 4).PreferSchoolGrade, "legacy settings did not default the school-grade preference to OFF");
        Assert(LearningSessionSettings.FormatSchoolGrade(1) == "小学1年", "elementary school grade formatting is incorrect");
        Assert(LearningSessionSettings.FormatSchoolGrade(9) == "中学3年", "middle school grade formatting is incorrect");

        Assert(!service.Update(9, 9, 1, false).Success, "question counts below 10 were accepted");
        Assert(!service.Update(51, 15, 1, false).Success, "question counts above 50 were accepted");
        Assert(!service.Update(30, 31, 1, false).Success, "a pass line above the question count was accepted");
        Assert(!service.Update(20, 15, 0, false).Success && !service.Update(20, 15, 13, false).Success, "an out-of-range school grade was accepted");
        Assert(!service.Update(20, 15, 1, null).Success, "a missing school-grade preference was accepted");
        Assert(service.GetCurrentSettings() == LearningSessionSettings.Default, "invalid input changed saved learning settings");

        var minimum = service.Update(10, 8, 1, false);
        Assert(minimum.Success && minimum.Settings == new LearningSessionSettings(10, 8, 1, false), "minimum learning settings were rejected");

        var saved = service.Update(30, 24, 9, true);
        Assert(saved.Success && saved.Settings == new LearningSessionSettings(30, 24, 9, true), "valid middle-school learning settings were rejected");
        Assert(store.ReadLearningSettings() == saved.Settings, "valid learning settings were not persisted");

        var page = ParentControlPageRenderer.Build([], false, saved.Settings);
        Assert(page.Contains("id=\"exportPassword\"", StringComparison.Ordinal) && page.Contains("fetch('/api/export'", StringComparison.Ordinal) && page.Contains("kids-training-learning-history.json", StringComparison.Ordinal), "parent page does not expose the protected learning-history JSON export");
        Assert(page.Contains("id=\"showAnalysis\"", StringComparison.Ordinal) &&
            page.Contains("parentAnalysis(history)", StringComparison.Ordinal) &&
            page.Contains("append(analysisResults, 'p', weekly.choicePace)", StringComparison.Ordinal) &&
            page.Contains("renderAnalysis(historySummary.parentAnalysis(snapshot.history))", StringComparison.Ordinal),
            "the PIN-protected LAN page must render the shared parent analysis");
        Assert(page.Contains("min=\"10\" max=\"50\"", StringComparison.Ordinal) && page.Contains("10〜50問", StringComparison.Ordinal), "parent page does not expose the 10-to-50 fixed question range");
        Assert(page.Contains("count < 10 || count > 50", StringComparison.Ordinal), "parent page client-side validation does not accept the full 10-to-50 range");
        Assert(!page.Contains("count > 30", StringComparison.Ordinal), "parent page client-side validation still caps the question count at 30");
        Assert(page.Contains("lastQuestionCount", StringComparison.Ordinal), "parent page does not rescale the pass line when the question count changes");
        Assert(page.Contains("id=\"schoolGrade\"", StringComparison.Ordinal) && page.Contains("value=\"9\" selected", StringComparison.Ordinal) && page.Contains("中学3年", StringComparison.Ordinal), "parent page does not expose the persisted school grade");
        Assert(page.Contains("id=\"preferSchoolGrade\"", StringComparison.Ordinal) && page.Contains("type=\"checkbox\" checked", StringComparison.Ordinal), "parent page does not expose the persisted school-grade preference");

        store.ThrowOnWrite = true;
        var failed = service.Update(25, 20, 5, false);
        Assert(!failed.Success && failed.Settings == saved.Settings, "write failure did not preserve the prior learning settings");
    }

    private static void TestLearningResetServiceTerminals()
    {
        var store = new InMemoryParentResetStore(ParentPin.FromOrDefault("1234"));
        var service = new ParentLearningResetService(store, store);

        Assert(!service.Request("9999", LearningResetModeValues.HistoryOnly).Success, "wrong current PIN queued a reset");
        Assert(!service.Request("1234", "unknown").Success, "unknown reset mode was accepted");
        Assert(service.GetPendingReset() == LearningResetMode.None, "invalid reset input changed pending state");

        var history = service.Request("1234", LearningResetModeValues.HistoryOnly);
        Assert(
            history is { Success: true, Pending: true, Mode: LearningResetMode.HistoryOnly } &&
            service.GetPendingReset() == LearningResetMode.HistoryOnly,
            "history-only reset did not reach the queued terminal state");
        Assert(
            !service.CompleteAppliedReset(LearningResetMode.Full) &&
            service.GetPendingReset() == LearningResetMode.HistoryOnly,
            "a mismatched completion cleared the pending reset");
        Assert(
            service.CompleteAppliedReset(LearningResetMode.HistoryOnly) &&
            service.GetPendingReset() == LearningResetMode.None,
            "the applied history-only reset did not clear its pending marker");

        var full = service.Request("1234", LearningResetModeValues.Full);
        Assert(
            full is { Success: true, Pending: true, Mode: LearningResetMode.Full } &&
            service.CompleteAppliedReset(LearningResetMode.Full),
            "full reset did not reach queued and completed terminal states");

        store.ThrowOnWrite = true;
        var failed = service.Request("1234", LearningResetModeValues.HistoryOnly);
        Assert(!failed.Success && service.GetPendingReset() == LearningResetMode.None, "reset-store failure did not remain failed");
    }

    private static void TestUpdateServiceTerminals()
    {
        var releaseClient = new StubReleaseClient();
        var installer = new RecordingUpdateInstaller();
        var service = new UpdateService(new Version(1, 0, 0, 0), releaseClient, installer);

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        releaseClient.ObserveCancellation = true;
        Assert(
            Check(service, cancellation.Token).Status == UpdateCheckStatus.Cancelled,
            "a canceled update check did not reach the canceled terminal state");
        releaseClient.ObserveCancellation = false;

        Assert(Check(service).Status == UpdateCheckStatus.Failed, "missing release did not fail");
        releaseClient.Release = new ReleaseInfo("v2.0.0", true, false, []);
        Assert(Check(service).Status == UpdateCheckStatus.NoUpdate, "draft release was not terminal");
        releaseClient.Release = new ReleaseInfo("invalid", false, false, []);
        Assert(Check(service).Status == UpdateCheckStatus.NoUpdate, "invalid tag was not terminal");
        releaseClient.Release = new ReleaseInfo("v1.0.0", false, false, []);
        Assert(Check(service).Status == UpdateCheckStatus.NoUpdate, "current release was not terminal");
        releaseClient.Release = new ReleaseInfo("v2.0.0", false, false, []);
        Assert(Check(service).Status == UpdateCheckStatus.Failed, "missing MSI did not fail");
        releaseClient.Release = new ReleaseInfo(
            "v2.0.0", false, false,
            [new ReleaseAsset("OtherProduct.msi", "https://example.invalid/OtherProduct.msi")]);
        Assert(Check(service).Status == UpdateCheckStatus.Failed && installer.StartCount == 0,
            "an unrelated MSI was selected when KidsTraining.msi was missing");
        releaseClient.Release = new ReleaseInfo(
            "v2.0.0", false, false,
            [new ReleaseAsset("KidsTraining.msi", " "),
             new ReleaseAsset("OtherProduct.msi", "https://example.invalid/OtherProduct.msi")]);
        Assert(Check(service).Status == UpdateCheckStatus.Failed && installer.StartCount == 0,
            "an unusable official asset did not fail without starting an installer");
        releaseClient.Release = new ReleaseInfo(
            "v2.0.0",
            false,
            false,
            [new ReleaseAsset("OtherProduct.msi", "https://example.invalid/OtherProduct.msi"),
             new ReleaseAsset("KidsTraining.msi", "https://example.invalid/KidsTraining.msi")]);
        Assert(Check(service).Status == UpdateCheckStatus.UpdateStarted && installer.StartCount == 1, "valid update did not start exactly once");
        Assert(installer.LastAsset?.Name == "KidsTraining.msi", "the official installer was not selected");
    }

    private static void TestSingleInstanceCoordinator()
    {
        using var primary = SingleInstanceCoordinator.Acquire();
        Assert(primary.IsPrimary, "the first coordinator did not become primary");

        using var received = new ManualResetEventSlim();
        primary.StartListening(received.Set);
        using (var secondary = SingleInstanceCoordinator.Acquire())
        {
            Assert(!secondary.IsPrimary, "the second coordinator also became primary");
            Assert(secondary.SignalTrainingRequest(), "the secondary coordinator could not signal a request");
            Assert(
                received.Wait(TimeSpan.FromSeconds(2)),
                "the primary coordinator did not observe the secondary request");
        }
    }

    private static void TestParentControlServerLifecycle()
    {
        var startCalls = 0;
        var returnCalls = 0;
        var pauseCalls = 0;
        var settingsCalls = 0;
        bool? capturedPreference = null;
        var resetCalls = 0;
        string? resetPassword = null;
        string? resetMode = null;
        var exportCalls = 0;
        var exportScopes = new List<bool>();
        string? exportPassword = null;
        var server = new ParentControlServer(
            _ =>
            {
                startCalls++;
                return Task.FromResult(false);
            },
            _ =>
            {
                returnCalls++;
                return Task.FromResult(true);
            },
            _ =>
            {
                pauseCalls++;
                return Task.FromResult(true);
            },
            () => false,
            (_, _, _) => Task.FromResult(PasswordChangeResult.Ok("ok")),
            () => LearningSessionSettings.Default,
            (questionCount, passLine, schoolGrade, preferSchoolGrade, _) =>
            {
                settingsCalls++;
                capturedPreference = preferSchoolGrade;
                var valid = schoolGrade is >= LearningSessionSettings.MinimumSchoolGrade and <= LearningSessionSettings.MaximumSchoolGrade;
                return Task.FromResult(
                    new LearningSessionSettingsUpdateResult(
                        valid,
                        valid ? "ok" : "invalid grade",
                        LearningSessionSettings.Normalize(questionCount, passLine, schoolGrade, preferSchoolGrade)));
            },
            (currentPassword, mode, _) =>
            {
                resetCalls++;
                resetPassword = currentPassword;
                resetMode = mode;
                return Task.FromResult(
                    new LearningResetResult(
                        true,
                        "ok",
                        LearningResetMode.HistoryOnly,
                        true));
            },
            (currentPassword, recentOnly, _) =>
            {
                exportCalls++;
                exportPassword = currentPassword;
                exportScopes.Add(recentOnly);
                return Task.FromResult(ParentLearningExportResult.Succeeded(
                    "{\"schemaVersion\":1,\"history\":[{\"outcome\":\"independent\"}]}"));
            });

        Assert(
            server.Port == 0 && server.NetworkUrls.Count == 0 && server.PrimaryUrl.Length == 0,
            "the parent control constructor bound a listener before Start");

        try
        {
            server.Start();
            var port = server.Port;
            server.Start();
            Assert(
                port is >= ParentControlServer.DefaultPort and < ParentControlServer.DefaultPort + 10 &&
                server.Port == port,
                "Start did not bind once within the documented port window");

            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
            using var startResponse = client
                .PostAsync($"http://127.0.0.1:{port}/api/start", content: null)
                .GetAwaiter()
                .GetResult();
            using var returnResponse = client
                .PostAsync($"http://127.0.0.1:{port}/api/return", content: null)
                .GetAwaiter()
                .GetResult();
            using var pauseResponse = client
                .PostAsync($"http://127.0.0.1:{port}/api/pause", content: null)
                .GetAwaiter()
                .GetResult();
            using var resetContent = new StringContent(
                """{"currentPassword":"1234","mode":"history"}""",
                Encoding.UTF8,
                "application/json");
            using var resetResponse = client
                .PostAsync($"http://127.0.0.1:{port}/api/reset", resetContent)
                .GetAwaiter()
                .GetResult();
            using var exportContent = new StringContent(
                "{\"currentPassword\":\"1234\"}",
                Encoding.UTF8,
                "application/json");
            using var exportResponse = client
                .PostAsync($"http://127.0.0.1:{port}/api/export", exportContent)
                .GetAwaiter()
                .GetResult();
            var exportBody = exportResponse.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            using var recentContent = new StringContent(
                """{"currentPassword":"1234","recentOnly":true}""",
                Encoding.UTF8,
                "application/json");
            using var recentResponse = client
                .PostAsync($"http://127.0.0.1:{port}/api/export", recentContent)
                .GetAwaiter()
                .GetResult();
            using var settingsContent = new StringContent(
                """{"questionCount":20,"passLine":15,"schoolGrade":12,"preferSchoolGrade":true}""",
                Encoding.UTF8,
                "application/json");
            using var settingsResponse = client
                .PostAsync($"http://127.0.0.1:{port}/api/settings", settingsContent)
                .GetAwaiter()
                .GetResult();
            using var invalidSettingsContent = new StringContent(
                """{"questionCount":20,"passLine":15,"schoolGrade":4,"preferSchoolGrade":"true"}""",
                Encoding.UTF8,
                "application/json");
            using var invalidSettingsResponse = client
                .PostAsync($"http://127.0.0.1:{port}/api/settings", invalidSettingsContent)
                .GetAwaiter()
                .GetResult();
            using var outOfRangeSettingsContent = new StringContent(
                """{"questionCount":20,"passLine":15,"schoolGrade":13,"preferSchoolGrade":true}""",
                Encoding.UTF8,
                "application/json");
            using var outOfRangeSettingsResponse = client
                .PostAsync($"http://127.0.0.1:{port}/api/settings", outOfRangeSettingsContent)
                .GetAwaiter()
                .GetResult();
            Assert(
                startResponse.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable &&
                returnResponse.StatusCode == System.Net.HttpStatusCode.OK &&
                pauseResponse.StatusCode == System.Net.HttpStatusCode.OK &&
                resetResponse.StatusCode == System.Net.HttpStatusCode.OK &&
                exportResponse.StatusCode == System.Net.HttpStatusCode.OK &&
                settingsResponse.StatusCode == System.Net.HttpStatusCode.OK &&
                invalidSettingsResponse.StatusCode == System.Net.HttpStatusCode.BadRequest &&
                outOfRangeSettingsResponse.StatusCode == System.Net.HttpStatusCode.BadRequest,
                "parent actions returned before their actual success results were known");
            Assert(
                startCalls == 1 && returnCalls == 1 && pauseCalls == 1 && resetCalls == 1 && exportCalls == 2,
                "parent actions were not invoked exactly once");
            Assert(
                exportPassword == "1234" && exportBody.Contains("\"schemaVersion\":1", StringComparison.Ordinal) &&
                exportResponse.Content.Headers.TryGetValues("Content-Disposition", out var disposition) &&
                disposition.Any(value => value.Contains("kids-training-learning-history.json", StringComparison.Ordinal)),
                "parent learning-history export did not preserve the PIN boundary, JSON payload, or download filename");
            Assert(exportScopes.SequenceEqual([false, true]), "the download must include the long-term log and the on-screen report only the recent answers");
            Assert(settingsCalls == 2 && capturedPreference == true, "the parent settings API did not preserve a strict boolean preference or terminal grade validation");
            Assert(
                resetPassword == "1234" && resetMode == LearningResetModeValues.HistoryOnly,
                "parent reset request did not preserve its PIN or reset mode");
        }
        finally
        {
            server.Dispose();
            server.Dispose();
        }

        ExpectObjectDisposed(server.Start, "a disposed parent control server restarted");
    }

    private static UpdateCheckResult Check(
        UpdateService service,
        CancellationToken cancellationToken = default) =>
        service.CheckAndInstallLatestAsync(static () => true, cancellationToken).GetAwaiter().GetResult();

    private static (string Template, string AppDefinition) ReadLearningSource(string repositoryRoot)
    {
        var learningRoot = Path.Combine(repositoryRoot, "kids-training");
        return (
            File.ReadAllText(Path.Combine(learningRoot, "index.template.html")),
            File.ReadAllText(Path.Combine(learningRoot, "app", "learning-app.dc.html")));
    }

    private static void ExpectInvalidOperation(Action action, string expectedMessage)
    {
        try
        {
            action();
            throw new InvalidOperationException("expected InvalidOperationException was not thrown");
        }
        catch (InvalidOperationException exception) when (
            exception.Message.Contains(expectedMessage, StringComparison.OrdinalIgnoreCase))
        {
        }
    }

    private static void ExpectObjectDisposed(Action action, string message)
    {
        try
        {
            action();
            throw new InvalidOperationException(message);
        }
        catch (ObjectDisposedException)
        {
        }
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void Run(string name, Action test)
    {
        TestCount++;
        try
        {
            test();
        }
        catch (Exception exception)
        {
            Failures.Add($"FAIL: {name}: {exception.Message}");
        }
    }

    private sealed class InMemoryParentPinStore(ParentPin initialPin) : IParentPinStore
    {
        private ParentPin pin = initialPin;

        public bool ThrowOnWrite { get; set; }

        public ParentPin Read() => pin;

        public void Write(ParentPin nextPin)
        {
            if (ThrowOnWrite)
            {
                throw new IOException("simulated write failure");
            }

            pin = nextPin;
        }
    }

    private sealed class FixedProfileNameProvider(string profileName) : IUserProfileNameProvider
    {
        public string GetProfileName() => profileName;
    }

    private sealed class InMemoryParentLearningSettingsStore(LearningSessionSettings initialSettings)
        : IParentLearningSettingsStore
    {
        private LearningSessionSettings settings = initialSettings;

        public bool ThrowOnWrite { get; set; }

        public LearningSessionSettings ReadLearningSettings() => settings;

        public void WriteLearningSettings(LearningSessionSettings nextSettings)
        {
            if (ThrowOnWrite)
            {
                throw new IOException("simulated write failure");
            }

            settings = nextSettings;
        }
    }

    private sealed class InMemoryParentResetStore(ParentPin initialPin)
        : IParentPinStore, IParentLearningResetStore
    {
        private LearningResetMode pendingReset;

        public bool ThrowOnWrite { get; set; }

        public ParentPin Read() => initialPin;

        public void Write(ParentPin pin) => throw new NotSupportedException();

        public LearningResetMode ReadPendingLearningReset() => pendingReset;

        public void WritePendingLearningReset(LearningResetMode mode)
        {
            if (ThrowOnWrite)
            {
                throw new IOException("simulated write failure");
            }

            pendingReset = mode;
        }
    }

    private sealed class StubReleaseClient : IReleaseClient
    {
        public ReleaseInfo? Release { get; set; }

        public bool ObserveCancellation { get; set; }

        public Task<ReleaseInfo?> GetLatestAsync(CancellationToken cancellationToken)
        {
            if (ObserveCancellation)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            return Task.FromResult(Release);
        }
    }

    private sealed class RecordingUpdateInstaller : IUpdateInstaller
    {
        public int StartCount { get; private set; }

        public ReleaseAsset? LastAsset { get; private set; }

        public Task<Action> PrepareAsync(
            ReleaseAsset asset,
            Version releaseVersion,
            CancellationToken cancellationToken)
        {
            return Task.FromResult<Action>(() =>
            {
                StartCount++;
                LastAsset = asset;
            });
        }
    }
}
