namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // One small learning question per kind: a step on the way to that kind, never
    // the same question with other numbers. In grades 1 to 3 a key is the topic,
    // with the grade where the kinds differ. From grade 4 it is the unit, or the
    // school for kinds that its units share. A row is title, question, answer,
    // distractor and reason, then a pattern when it only suits some prompts.
    private const string SkillCheckScript = """
  skillCheck(q,grade,skill){
    const tables=this._skillChecks||(this._skillChecks={early:{...this.earlyNumberChecks(),...this.earlyMeasureChecks(),...this.earlyWordChecks()},
      upper:{...this.primaryUpperChecks(),...this.secondaryChecks()}});
    const rows=grade<=3?tables.early[q.topic+grade+'|'+skill]||tables.early[q.topic+'|'+skill]:
      tables.upper[q.unitId+'|'+skill]||tables.upper[(grade<=6?'primary|':'secondary|')+skill];
    if(!rows)return null;
    // Another example must not share its answer with the question, and should
    // not mention that answer either.
    const fold=value=>String(value??'').normalize('NFKC').replace(/\s/g,'');
    const number=value=>fold(value).match(/^[-−]?\d+(?:[.\/]\d+)?/)?.[0];
    const own=fold(q.answer),prompt=fold(q.prompt);
    const usable=rows.filter(([,ask,answer,,,when])=>(!when||when.test(q.prompt))&&fold(ask)!==prompt&&fold(answer)!==own&&
      !(number(answer)&&number(answer)===number(own)));
    const row=usable.find(([,ask,answer,,why])=>/^[-−]?\d/.test(own)||!fold(ask+answer+why).includes(own))||usable[0];
    return row?row.slice(0,5):null;
  }
""";
}
