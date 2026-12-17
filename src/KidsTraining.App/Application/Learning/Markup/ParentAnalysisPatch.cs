using KidsTraining.App.Application.ParentControl;

namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchParentAnalysis(string markup)
    {
        const string history = "  learningHistoryKey(){return 'kt_learning_history_v1';}";
        markup = ReplaceRequired(markup, history, ParentLearningAnalysis.Method + "\n" + history, StringComparison.Ordinal);
        markup = ReplaceRequired(markup,
            "masteryRows:masteryRows,",
            "masteryRows:masteryRows, parentAnalysis:sc==='parent'?this.parentAnalysis(this.readLearningHistory()):null,",
            StringComparison.Ordinal);

        const string panels = "      <div style=\"display:flex; gap:24px; margin-top:24px; align-items:flex-start;\">";
        const string section = """
      <section aria-label="自力正解と復習の手がかり" style="margin-top:22px; background:#fff; border:4px solid #f0e2c8; border-radius:24px; padding:18px 24px; line-height:1.6; overflow-wrap:anywhere;">
        <div style="font-weight:900; font-size:21px; color:#225f50;">{{ parentAnalysis.headline }}</div>
        <div style="font-size:16px; color:#614e38;">{{ parentAnalysis.detail }}</div>
        <div style="display:grid; gap:12px; grid-template-columns:repeat(auto-fit,minmax(min(100%,360px),1fr));">
          <sc-for list="{{ parentAnalysis.rows }}" as="g" hint-placeholder-count="1">
            <div style="margin-top:12px; background:#eff8f3; border-radius:16px; padding:12px 16px;">
              <div style="font-weight:900; font-size:18px; color:#225f50;">{{ g.title }}</div>
              <div style="font-weight:700; font-size:16px;">{{ g.reason }}</div>
              <div style="font-size:16px;">{{ g.action }}</div>
            </div>
          </sc-for>
        </div>
      </section>
""";
        return ReplaceRequired(markup, panels, section + "\n" + panels, StringComparison.Ordinal);
    }
}
