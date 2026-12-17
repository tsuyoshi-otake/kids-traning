namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchQuestionMetadata(string markup)
    {
        markup = ReplaceRequired(
            markup,
            "let calibIdx=0,calibTotal=0,calibProgStyle='',calibTopicLabel='',calibTopicChipStyle='',calibChoices=[]",
            "let calibIdx=0,calibTotal=0,calibProgStyle='',calibGradeLabel='',calibTopicLabel='',calibDifficultyLabel='',calibTopicChipStyle='',calibChoices=[]",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "calibTopicLabel=T[cq.topic].label;calibTopicChipStyle=",
            "calibGradeLabel=this.questionGradeName(Number(cq.grade)||this.state.setupGrade);calibTopicLabel=this.questionCategory(cq,T[cq.topic].label);calibDifficultyLabel=this.clamp(Number(cq.difficulty)||1,1,5)+' / 5';calibTopicChipStyle=",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "calibProgStyle:calibProgStyle, calibTopicLabel:calibTopicLabel, calibTopicChipStyle:",
            "calibProgStyle:calibProgStyle, calibGradeLabel:calibGradeLabel, calibTopicLabel:calibTopicLabel, calibDifficultyLabel:calibDifficultyLabel, calibTopicChipStyle:",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "topicLabel:topicLabel, hasPracticePrompt:!!practicePrompt, practicePrompt:this.withFurigana(practicePrompt), topicChipStyle:",
            "aiHint:sc==='quiz'&&q?this.aiHintView(q,questionMistakes):null, learningActivity:sc==='quiz'&&q?this.learningActivityView(q):null, questionRoleLabel:this.questionRoleLabel(q,sess), questionGradeLabel:q?this.questionGradeName(Number(q.grade)||this.effectiveGrade(p)):'', questionCategoryLabel:this.questionCategory(q,topicLabel), questionDifficultyLabel:q?(this.clamp(Number(q.difficulty)||1,1,5)+' / 5'):'',\n      topicLabel:topicLabel, hasPracticePrompt:!!practicePrompt, practicePrompt:this.gradeText(q?.grade,practicePrompt), topicChipStyle:",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<span style=\"{{ calibTopicChipStyle }}\">{{ calibTopicLabel }}</span>",
            "<span data-calibration-grade=\"{{ calibGradeLabel }}\" style=\"background:#e8f0ff; color:#264f8f; border:2px solid #9bb7e8; border-radius:24px; padding:6px 16px; font-size:18px; font-weight:800; white-space:nowrap;\" title=\"単元：{{ calibGradeLabel }}\">{{ calibGradeLabel }}</span>\n        <span data-calibration-category=\"{{ calibTopicLabel }}\" style=\"{{ calibTopicChipStyle }}\" title=\"カテゴリ：{{ calibTopicLabel }}\">{{ calibTopicLabel }}</span>\n        <span data-calibration-difficulty=\"{{ calibDifficultyLabel }}\" style=\"background:#fff4d8; color:#795b00; border:2px solid #e2bd4f; border-radius:24px; padding:6px 16px; font-size:18px; font-weight:800; white-space:nowrap;\" title=\"難易度：{{ calibDifficultyLabel }}\">{{ calibDifficultyLabel }}</span>",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<!-- topic chips -->\n      <div style=\"display:flex; gap:10px; margin-top:18px; align-items:center;\">\n        <span style=\"{{ topicChipStyle }}\">{{ topicLabel }}</span>",
            "<!-- question metadata -->\n      <div class=\"kt-question-metadata\" aria-label=\"問題情報\" style=\"display:flex; gap:10px; margin-top:18px; align-items:center; flex-wrap:wrap;\">\n        <span data-question-grade=\"{{ questionGradeLabel }}\" style=\"background:#e8f0ff; color:#264f8f; border:2px solid #9bb7e8; border-radius:24px; padding:7px 18px; font-size:18px; font-weight:800; white-space:nowrap;\" title=\"単元：{{ questionGradeLabel }}\">{{ questionGradeLabel }}</span>\n        <span data-question-category=\"{{ questionCategoryLabel }}\" style=\"{{ topicChipStyle }}\" title=\"カテゴリ：{{ questionCategoryLabel }}\">{{ questionCategoryLabel }}</span>\n        <span data-question-difficulty=\"{{ questionDifficultyLabel }}\" style=\"background:#fff4d8; color:#795b00; border:2px solid #e2bd4f; border-radius:24px; padding:7px 18px; font-size:18px; font-weight:800; white-space:nowrap;\" title=\"難易度：{{ questionDifficultyLabel }}\">{{ questionDifficultyLabel }}</span>\n        <span class=\"kt-question-role\" style=\"background:#e6f7ef; color:#256347; border:2px solid #9bd6b8; border-radius:24px; padding:7px 16px; font-size:18px; font-weight:800; white-space:nowrap;\">{{ questionRoleLabel }}</span>\n        {{ learningActivity }}",
            StringComparison.Ordinal);

        return ReplaceRequired(markup, "skillLevel(p){",
            "questionCategory(q,fallback){if(q?.grade>=10)return q.unitLabel?.replace(/^高校[1-3]年 +/,'')||fallback;if(!q||q.grade<4||q.grade>6)return fallback;const kind=q.diagram?.kind;if(kind==='cases')return '場合の数';if(kind==='percent')return '割合';if(kind==='speed')return '速さ';if(kind==='inverse')return '反比例';if(kind==='ratio')return '比';if(kind==='proportion')return '比例';return ({chart:'変化とデータ',shape:'図形',kazu:'数と計算',frac:'分数と式',kokugo:'漢字',bun:'国語',shakai:'社会',rika:'理科',eigo:'英語',sougou:'総合'})[q.topic]||fallback;}\n  questionGradeName(grade){return grade<=3?grade+'ねんせい':this.schoolGradeName(grade)+'相当';}\n  skillLevel(p){",
            StringComparison.Ordinal);
    }
}
