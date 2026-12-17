namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // A foundation check is optional feedback. It neither records another
    // attempt nor replaces the independent retry of the original skill.
    private const string FoundationScript = """
  foundationCard(q,reason){
    const grade=Number(q.unitGrade||q.grade),skill=this.practiceSkill(q);
    if(!skill||!(grade>=1&&grade<=12))return null;
    const specific=grade<=6?this.primaryFoundation(q,skill,reason):this.secondaryFoundation(q,skill,reason);
    if(specific)return specific;
    const prerequisite=this.adaptiveFoundation(q,grade,skill,reason);
    if(prerequisite)return prerequisite;
    if(q.topic==='keyboard'){
      const key=String(q.answer||'').toLowerCase().match(/^[a-z]/)?.[0];
      if(!key)return null;
      const left='qwertasdfgzxcvb'.includes(key);
      return ['ゆびの いち',key.toUpperCase()+' を おすのは どちらの て？',left?'ひだり':'みぎ',left?'みぎ':'ひだり',
        left?'F に ひだりの ひとさしゆびを おいて、キーの ばしょを みよう。':'J に みぎの ひとさしゆびを おいて、キーの ばしょを みよう。'];
    }
    if(grade<=3&&q.topic==='story'){
      if(reason==='calculation'&&/[＋+]/.test(q.explanation))
        return ['10の まとまり','8 に いくつ たすと 10？','2','3','8から 9、10と 2つ すすむよ。さきに 10を つくろう。'];
      if(/あまり|のこり/.test(q.prompt)&&/÷/.test(q.explanation))
        return ['あまり','7こを 3こずつ ふくろに いれると、のこりは？','1こ','2こ','3こずつ 2ふくろで 6こ。7こから 6こを ひくよ。'];
      if(/[×÷]/.test(q.explanation))
        return ['ひとつぶん','3こずつ 4はこ。ひとつの はこには？','3こ','4こ','「ずつ」の まえの かずが ひとつぶん。4は はこの かずだよ。'];
      if(/[＋+]/.test(q.explanation)&&!/[−-]/.test(q.explanation))
        return ['あわせる','あかい たまが 4こ、しろい たまが 3こ。あわせた かずを もとめる しきは？','4 ＋ 3','4 − 3','あかと しろを ひとつに まとめるから、2つの かずを たすよ。'];
      if(/[−-]/.test(q.explanation))
        return ['きかれた こと','りんごが 5こ。2こ たべたよ。のこりを もとめる しきは？','5 − 2','5 ＋ 2','たべた ぶんだけ へるね。「のこり」は はじめの かずから ひくよ。'];
    }
    if(q.isChart||q.isTable)
      return ['ひょうの よみかた','あか 3こ、あお 5こ。あかの かずは？','3こ','5こ','さきに「あか」を さがして、おなじ ところの かずを よもう。'];
    return null;
  }
  foundationForResult(lr){
    const q=lr?.q,s=this.state.session;
    if(!s||!q?.unitId||lr.copied||lr.correct&&!lr.helped)return null;
    const skill=this.practiceCode(q);
    if(!skill)return null;
    if(s.unitPractice){
      const other=s.unitPractice.missed?.some(row=>row.q?.unitId===q.unitId&&
        row.q.prompt!==q.prompt&&this.practiceCode(row.q)===skill);
      if(!other&&s.unitPractice.repeatedGap!==q)return null;
    }else{
      if(!['target','mixed','exit','review'].includes(q.sessionRole))return null;
      const stat=this.curP()?.unitStats?.[q.unitId];
      const item=this.questionFingerprint(this.questionIdentity(q));
      if(!this.practiceQueue(stat).some(r=>r.skill===skill&&r.item===item&&r.varied))return null;
    }
    const outcome=lr.revealed?'revealed':lr.correct?'assisted':'incorrect';
    return this.foundationCard(q,this.practiceDiagnosis(q,outcome,{userAnswer:lr.userAns,viaSteps:lr.viaSteps}));
  }
  foundationView(lr){
    const card=this.foundationForResult(lr);
    if(!card)return null;
    const [title,prompt,answer,distractor,why]=card,q=lr.q,grade=q.unitGrade||q.grade;
    const rich=text=>this.gradeText(grade,text),el=React.createElement;
    // Ignore stale taps after advancing, copying or restoring another result.
    const choose=value=>{
      if(this.state.screen!=='feedback'||this.state.lastResult!==lr||this._advanceBusy)return;
      this.setState({lastResult:{...lr,foundation:value}});
    };
    const label=(grade<=3?'きほんを 1もん　':grade<=6?'きほんの 1問　':'基礎を1問で確認　')+title;
    if(!['open','right','wrong'].includes(lr.foundation))
      return el('button',{type:'button',onClick:()=>choose('open')},rich(label));
    const first=this.questionFingerprint(q.prompt).charCodeAt(0)%2===0;
    const button=value=>el('button',{type:'button',onClick:()=>choose(value===answer?'right':'wrong')},rich(value));
    const result=lr.foundation==='right'?(grade<=3?'○ せいかい！ ':'○ 正解　'):(grade<=3?'こたえは ':'正答は ');
    return el('div',{'aria-live':'polite'},
      el('strong',null,rich(title)),el('div',null,rich(prompt)),
      lr.foundation==='open'?el('div',{className:'kt-foundation-options'},button(first?answer:distractor),button(first?distractor:answer)):
        el('div',{role:'status'},el('strong',null,rich(result+answer)),el('div',null,rich(why))));
  }
""";
}
