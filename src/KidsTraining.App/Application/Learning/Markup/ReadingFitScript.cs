namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // A preference within the current stage, never a new grade or mastery score.
    // Keep ordinary learning and optional practice evidence in their own stores.
    private const string ReadingFitScript = """
  readingUnitId(grade){
    if(!Number.isInteger(grade)||grade<1||grade>12)return '';
    const suffix=grade<=3?'dokkai':grade<=6?'language-information':grade<=9?'communication-reading-writing':
      ['modern-information-expression','logical-argument-dialogue','expression-criticism-proposal'][grade-10];
    return 'japanese.g'+grade+'.'+suffix;
  }
  readingPreference(record){
    if(!record)return 0;
    const recent=record.evidenceWindow;
    let {attempts,independent}=record;
    if(Array.isArray(recent)&&recent.length>=4){
      if(recent.some(n=>n!==0&&n!==1))return 0;
      attempts=recent.length;
      independent=recent.reduce((a,b)=>a+b,0);
    }
    if(!Number.isSafeInteger(attempts)||attempts<4||!Number.isSafeInteger(independent)||independent<0||independent>attempts)return 0;
    return independent*2<=attempts?-1:independent*5>=attempts*4?1:0;
  }
  readingDemand(item){
    // Relating speakers, finding evidence or tracing a change can require
    // more reading even in a short passage. Score only what is in the prompt.
    const text=item.prompt||'';
    const lines=(text.match(/[。！？]/g)||[]).length;
    const quotes=(text.match(/「/g)||[]).length;
    const inference=/なぜ|どうして|わけ|理由|りゆう|根拠|こんきょ|気もち|きもち|気持ち|どのように|どう かわ|読み取|考えられ/.test(text);
    const compare=/くらべ|比べ|一方|それぞれ|共通|ちがい|違い|両方|二人|ふたり|条件|対照|関係/.test(text);
    return text.replace(/\s/g,'').length+lines*6+Math.min(3,quotes)*8+(inference?36:0)+(compare?28:0);
  }
  readingTraits(q,grade){
    const text=q.prompt||'',task=text.split('もんだい：').pop().split('\n').pop();
    // The prompt's question, not a stray word in the story, names the task.
    const kind=q.skill||'';
    const focus=q.reading?.focus||(
      /気持|気もち|きもち|心情|心の|人物の思い/.test(task)||/feeling|emotion|motivation/.test(kind)?'feeling':
      /「そ[のれこ]|「これ|指す|指し示|指示語/.test(task)||/reference|pronoun/.test(kind)?'reference':
      /まとめ|題名|あう だい|要旨|要点|要約|主張|全体|中心/.test(task)||/summary|main-idea|summarize|synthesis|common-point|combine-sources/.test(kind)?'summary':
      /さきに|さいしょ|はじめに|すぐ (まえ|あと)|順|じゅん|次に|つぎに|前に|あとに/.test(task)||/sequence|order-|trace-events/.test(kind)?'order':
      /なぜ|どうして|わけ|りゆう|理由|目的|ため|根拠|こんきょ|論拠|反論|前提/.test(task)||/reason|evidence|cause|assumption|claim|rebuttal|inference|argument/.test(kind)?'reason':'detail');
    const depth=q.reading?.depth||(/考えられ|といえる|分かること|推測|読み取|どう かわ|言えること/.test(task)?3:focus==='detail'?1:2);
    const size=text.replace(/\s/g,'').length;
    // Character thresholds are per-grade teaching heuristics, not test scores.
    const long=size>=[0,51,72,93,135,145,155,160,170,180,185,195,205][grade];
    return {focus,depth,long,size};
  }
  readingSample(q,correct){
    if(!q?.unitId||q.unitId!==this.readingUnitId(q.grade)||typeof q.prompt!=='string')return null;
    const {focus,depth,long}=this.readingTraits(q,q.grade);
    return {focus,depth,long,correct,item:this.questionFingerprint(q.prompt.replace(/\s/g,''))};
  }
  readingHistory(rows){
    if(!Array.isArray(rows))return [];
    return rows.slice(-24).filter(r=>r&&['detail','order','reason','reference','feeling','summary'].includes(r.focus)&&
      [1,2,3].includes(r.depth)&&typeof r.long==='boolean'&&typeof r.correct==='boolean'&&
      typeof r.item==='string'&&/^[a-z0-9]{1,14}$/.test(r.item))
      .map(({focus,depth,long,correct,item})=>({focus,depth,long,correct,item}));
  }
  rememberReading(record,sample){
    if(sample)record.readingHistory=this.readingHistory(record.readingHistory).slice(-23).concat(sample);
  }
  readingPlan(record){
    if(!record||!Number.isSafeInteger(record.attempts)||record.attempts<4)return null;
    const history=this.readingHistory(record.readingHistory);
    const preference=this.readingPreference(record);
    // Profiles from earlier versions have counts only. Preserve their selection
    // rule until there are enough observations of the individual skills.
    if(history.length<4)return preference||null;
    // A short inference and a long literal question train different dimensions.
    // Wait for repeated observations before favoring either one.
    const direction=rows=>{
      if(rows.length<2)return preference;
      const rate=rows.filter(r=>r.correct).length/rows.length;
      return rate<=.5?-1:rate>=.8?1:0;
    };
    const weak=[];
    for(const focus of new Set(history.map(r=>r.focus).reverse())){
      const attempts=history.filter(r=>r.focus===focus).slice(-4);
      if(attempts.length>=2&&direction(attempts)<0)weak.push(focus);
    }
    return {length:direction(history.filter(r=>r.long).slice(-6)),
      depth:direction(history.filter(r=>r.depth>=2).slice(-6)),
      weak,recent:history.slice(-5).map(r=>r.item)};
  }
  readingFit(q,grade,plan){
    if(typeof plan==='number')return plan*this.readingDemand(q);
    const {focus,depth,long,size}=this.readingTraits(q,grade);
    const recent=plan.recent.includes(this.questionFingerprint(q.prompt.replace(/\s/g,'')));
    return (plan.weak.includes(focus)?200:0)-(recent?250:0)+
      plan.length*((long?30:0)+Math.min(size,360)/12)+plan.depth*depth*25;
  }
  readingGoal(record,grade){
    if(record.id!==this.readingUnitId(grade))return '';
    const weak=this.readingPlan(record)?.weak;
    if(!weak?.length)return '';
    const skills=grade<=3?
      {detail:'かいてある こと',order:'おきた じゅんばん',reason:'どうして？',reference:'「それ」は なに？',feeling:'きもち',summary:'おはなしの まとめ'}:
      {detail:'事実を探す',order:'順序をたどる',reason:'理由や根拠を読む',reference:'指し示す言葉を探す',feeling:'気持ちを考える',summary:'要点をまとめる'};
    return (grade<=3?'　れんしゅうの めあて　':'　読解の目標　')+skills[weak[0]];
  }
  readingOrder(candidates,plan,grade){
    if(!plan)return candidates;
    return candidates.map(item=>({item,score:this.readingFit(item,grade,plan)}))
      .sort((a,b)=>b.score-a.score).map(row=>row.item);
  }
  readingPrompt(q){
    if(!q||!['story','rika','shakai'].includes(q.topic)||q.grade>6||q.display||q.readingTarget)return null;
    const session=this.state.session;
    if(!session||this.state.screen==='calib'||session.questions?.[session.idx]!==q)return null;
    if(session.readingPreference!==-1)return null;
    return this.supportedPrompt(q);
  }
""";
}
