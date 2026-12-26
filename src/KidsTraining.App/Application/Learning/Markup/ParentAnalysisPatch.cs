using KidsTraining.App.Application.ParentControl;

namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchParentAnalysis(string markup)
    {
        markup = PatchParentUnitMastery(markup);
        const string history = "  learningHistoryKey(){return 'kt_learning_history_v1';}";
        markup = ReplaceRequired(markup, history, ParentLearningAnalysis.Method + "\n" + history, StringComparison.Ordinal);
        markup = ReplaceRequired(markup,
            "masteryRows:masteryRows,",
            "masteryRows:masteryRows, parentAnalysis:parentSection==='results'?this.parentAnalysis(this.readLearningHistory()):null,",
            StringComparison.Ordinal);

        const string analysisSlot = "<!-- kt-parent-analysis -->";
        const string section = """
      <section aria-label="自力正解と復習の手がかり" style="background:#fff; border:4px solid #f0e2c8; border-radius:24px; padding:18px 24px; line-height:1.6; overflow-wrap:anywhere;">
        <div style="font-weight:900; font-size:21px; color:#2d578c;">週ごとの学習レポート</div>
        <div style="display:grid; gap:12px; grid-template-columns:repeat(auto-fit,minmax(min(100%,370px),1fr)); margin:10px 0;">
          <sc-for list="{{ parentAnalysis.weekly.weeks }}" as="week" hint-placeholder-count="2">
            <div style="background:#eff6ff; border-radius:16px; padding:12px 16px;">
              <div style="font-size:18px; font-weight:900; color:#2d578c;">{{ week.period }}</div>
              <div style="font-size:16px; font-weight:700;">{{ week.score }}</div>
              <div style="font-size:16px;">{{ week.time }}</div>
            </div>
          </sc-for>
        </div>
        <div style="font-size:16px; font-weight:700;">{{ parentAnalysis.weekly.comparison }}</div>
        <div style="font-size:15px; color:#614e38;">{{ parentAnalysis.weekly.note }}</div>
        <sc-if value="{{ parentAnalysis.weekly.choicePace }}" hint-placeholder-val="{{ false }}">
          <div style="background:#eff6ff; border-radius:16px; padding:12px 16px; margin-top:12px; font-size:16px;">
            <b>答えを選ぶペース</b>
            <div>{{ parentAnalysis.weekly.choicePace }}</div>
          </div>
        </sc-if>
        <div style="background:#fff5dd; border-radius:16px; padding:12px 16px; margin:12px 0 18px; font-size:16px;">
          <b>来週のおすすめ</b>
          <div>{{ parentAnalysis.weekly.activity }}</div>
        </div>
        <div style="font-size:18px; font-weight:900; color:#225f50;">学年別の振り返り</div>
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
        return ReplaceRequired(markup, analysisSlot, section, StringComparison.Ordinal);
    }

    // A topic (e.g. English) can span several years and even several units in
    // the same year. The topic-level compatibility score only reflects the most
    // recent answer. Use one unit ID for the score, status and label together.
    private static string PatchParentUnitMastery(string markup)
    {
        markup = ReplaceRequired(markup,
            "const masteryRows=Object.keys(T).map(k=>{const m=Number(p.mastery[k])||0.05;const pct=Math.round(m*100);const masteryLevel=this.topicLearningStage(p,k);const weak=masteryLevel<=2;",
            """
const introducedUnits=parentSection==='results'?new Set(progression.allowedTopics):null;
    const parentReviewTime=Date.now();
    const masteryRows=(parentSection==='results'?this.curriculumCatalog().filter(u=>u.grade===progression.activeGrade):[]).map(unit=>{
      const id=unit.id,k=unit.topicId,stat=this.topicStat(p,id);
      const measured=stat.attempts>0||!!stat.retentionStartedAt||!!stat.masteredAt;
      const pct=measured?Math.round(this.clamp(Number(stat.confidence)||0,0,1)*100):0;
      const masteryLevel=this.topicLearningStage(p,id);
""",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup,
            "introduced=progression.introducedTopicIds.has(k);const achieved=this.topicMastered(p,k),complete=this.topicComplete(p,k),ready=this.topicReady(p,k),due=this.topicDue(p,k),retaining=complete&&!achieved,retentionStep=this.topicStat(p,k).retentionStep||0;",
            """
introduced=progression.introducedTopicIds.has(k)&&introducedUnits.has(id);
      const due=introduced&&this.practiceDue(p,id,parentReviewTime);
      const achieved=this.topicMastered(p,id),complete=this.topicComplete(p,id),ready=!due&&this.topicReady(p,id,parentReviewTime);
      const retaining=complete&&!achieved,retentionStep=stat.retentionStep||0;
""",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup,
            "return{label:T[k].label,pct:pct,pctStr:pct+'%',status:status,",
            "return{unitId:id,label:unit.label,pct:pct,pctStr:measured?pct+'%':'—',status:status,",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup,
            "領域べつ 習熟度（自動判定 ・ 出題に反映）",
            "学習中の学年の単元別習熟度（— は未測定）",
            StringComparison.Ordinal);
        return ReplaceRequired(markup,
            "習熟度＝<b>正答率 × 回答時間 × 直近傾向</b>でスコア化。<br>にがてな領域の出題確率を上げ、得意な領域は間引きます（得意も少し混ぜて離脱防止）。",
            "習熟度は<b>自力正解や見直しなどの結果</b>から単元ごとに更新します。<br>「復習」は単元または個別の技能の確認時期です。★は以前に定着を確認した印です。",
            StringComparison.Ordinal);
    }
}
