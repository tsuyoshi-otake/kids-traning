namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Unit stats own this short list of missed skills. The catalog and stage gates
    // still decide which unit and difficulty are eligible for the next question.
    private const string PracticeReviewScript = """
  practiceSkill(q){
    if(q.skill)return q.skill;
    const text=String(q.prompt||''),topic=q.topic;
    if(q.punctuation)return 'sign-'+q.punctuation.kind;
    if(q.subtype==='particle-blank')return 'particle-'+q.answer;
    if(q.multiplicationFactKey&&q.memoryAssessment)return 'table-'+q.multiplicationFactKey;
    if(q.writtenArithmetic)return 'column-'+(text.match(/[+＋−×÷-]/)||[''])[0];
    if(q.diagram){
      const {kind,values}=q.diagram;
      if(kind==='polygonArea')return values[2]===0?'triangle-area':values[2]===values[0]?'parallelogram-area':'trapezoid-area';
      return 'diagram-'+kind;
    }
    if(q.figure?.kind)return 'figure-'+q.figure.kind+'-'+q.difficulty;
    if(topic==='kokugo'&&q.word)return 'kanji-'+(q.subtype==='reading'?q.word:q.answer);
    if(topic==='moji'&&q.subtype!=='kotoba')return q.subtype+'-'+q.prompt;
    if(q.subtype)return 'type-'+q.subtype;
    if(q.figureKind)return 'shape-'+q.figureKind;
    if(q.isMoney)return 'coin-total';
    if(q.isCount)return 'count';
    if(q.isGroups)return 'group-total';
    if(q.isTape)return 'tape';
    if(q.isChart)return q.isTable?'read-table':/いちばん/.test(text)?'chart-extreme':/あわせ|ちがい/.test(text)?'chart-compare':'chart-read';
    if(q.isFracViz)return /[+＋−-]/.test(text)?'fraction-'+text.match(/[+＋−-]/)[0]:'fraction-parts';
    if(q.grade<=3&&topic==='frac'&&/\d\.\d/.test(text))return 'decimal-'+(text.match(/[+＋−-]/)||['tenths'])[0];
    if(topic==='keyboard'&&q.kana)return 'key-'+String(q.kana).slice(0,1);
    if(topic==='add'||topic==='sub'){
      const add=topic==='add',a=add?q.n1:q.a,b=add?q.n2:q.b;
      if(Number.isInteger(a)&&Number.isInteger(b))return (add?a%10+b%10>=10:a%10<b%10)?'regroup':'plain';
    }
    if(topic==='clock')return q.interval?'elapsed':q.m===0?'hour':q.m%5?'minute':'five-minutes';
    if(topic==='div')return q.byGroup?'group':Number(q.n)%q.d?'remainder':'share';
    if(topic==='dokkai'){
      const task=text.split('もんだい：').pop();
      if(/なぜ|わけ|どうして/.test(task))return 'reason';
      if(/気もち|きもち/.test(task))return 'feeling';
      if(/さき|あと|さいご|はじめ|じゅん/.test(task))return 'sequence';
      if(/「そ|「こ[れの]/.test(task))return 'reference';
    }
    if(topic==='order'&&/\(.+\)/.test(text))return 'parentheses';
    if(q.grade<=3){
      if(topic==='money')return /おつり|のこり/.test(text)?'change':/円玉/.test(text)?'exchange':'price';
      if(topic==='order'&&/しるし/.test(text))return 'compare';
      if(topic==='measure')return /kg|グラム/.test(text)?'mass':/mL|dL|L/.test(text)?'capacity':'length';
      if(topic==='kazu'){
        if(/いちばん|大きい|小さい/.test(text))return 'compare';
        if(/まえ|つぎ|あと/.test(text))return 'sequence';
        if(/を 10で わると/.test(text))return 'divide-ten';
        if(/ばい/.test(text))return 'times-ten';
        if(/万|千|100が|10が/.test(text))return 'place-value';
        if(/いくつ/.test(text))return 'parts';
      }
      if(topic==='story'){
        if(/どちら|ちがい/.test(text))return 'difference';
        if(/のこり/.test(text))return 'remaining';
        if(/あわせて|ぜんぶで/.test(text))return 'total';
      }
      if(topic==='sub'&&/\d+\s*[-−]\s*\d+\s*[+−-]/.test(text))return 'two-steps';
      if(topic==='dokkai')return 'read-details';
      if(topic==='bun'||topic==='goi'){
        const cue=text.match(/カタカナ|書きかた|主語|述語|はんたい|なかま|じてん|いみ|かざる/);
        if(cue)return cue[0];
      }
    }
    // Do not equate untagged questions merely because their prompts share a word.
    if(q.op)return 'operation-'+q.op;
    return '';
  }
  practiceCode(q){
    const skill=this.practiceSkill(q);
    return skill?this.questionFingerprint(q.topic+'|'+skill):'';
  }
  practiceQueue(stat){
    if(!Array.isArray(stat?.practiceReviews))return [];
    // Read old profiles and imported progress defensively, including when their
    // catalog revision is current and full profile migration was skipped.
    const valid=token=>typeof token==='string'&&/^[a-z0-9]{2,16}$/.test(token);
    return stat.practiceReviews.slice(0,6).filter(r=>r&&valid(r.item)&&(r.skill===''||valid(r.skill))&&
      Number.isInteger(r.stage)&&r.stage>=1&&r.stage<=5&&[0,1].includes(r.hits)&&
      Number.isSafeInteger(r.after)&&r.after>=0&&r.after<=(Number(stat.attempts)||0)+2&&
      Number.isInteger(r.misses)&&r.misses>0&&r.misses<=3&&Number.isFinite(r.at)&&r.at>=0)
      .map(({skill,item,stage,hits,after,misses,at})=>({skill,item,stage,hits,after,misses,at}));
  }
  recordPracticeReview(stat,q,outcome,stage,now){
    if(!q.prompt||!['target','mixed','exit','review'].includes(q.sessionRole))return;
    const solved=outcome==='independent';
    if(solved&&!stat.practiceReviews?.length)return;
    const queue=this.practiceQueue(stat),skill=this.practiceCode(q),item=this.questionFingerprint(this.questionIdentity(q));
    const index=queue.findIndex(r=>r.item===item||skill&&r.skill===skill);
    const previous=queue[index],attempt=stat.attempts;
    if(!solved){
      if(index>=0)queue.splice(index,1);
      // A miss on a scaffold must not lower the level required for recovery.
      queue.unshift({skill,item,stage:Math.max(stage,previous?.stage||0),hits:0,
        after:attempt,misses:Math.min(3,(previous?.misses||0)+1),at:now});
    }else if(previous&&stage>=previous.stage&&this.practiceReady(previous,attempt-1,now)){
      queue.splice(index,1);
      // One independent answer earns a later check, not instant mastery.
      if(!previous.hits)queue.push({...previous,hits:1,after:attempt+2,at:now});
    }else return;
    if(queue.length)stat.practiceReviews=queue.slice(0,6);
    else delete stat.practiceReviews;
  }
  practiceReady(review,attempts,now){
    return review.after<=attempts||now-review.at>=86400000;
  }
  practicePlan(stat){
    if(!stat?.practiceReviews?.length)return [];
    const now=Date.now();
    return this.practiceQueue(stat).filter(r=>this.practiceReady(r,stat.attempts,now))
      .sort((a,b)=>a.hits-b.hits||b.misses-a.misses||a.at-b.at);
  }
  practiceMatch(plan,s,recent,key,skill,stage){
    const ordinary=this.questionCandidateScore(s,recent,key);
    if(!plan.length)return {score:ordinary,step:''};
    const item=this.questionFingerprint(key);
    const rank=plan.findIndex(r=>r.item===item||skill&&skill===r.skill);
    if(rank<0||s.lastQuestionKey===key)return {score:ordinary+40,step:''};
    const review=plan[rank],same=review.item===item;
    // Try a different example first. Only revisit an identical prompt after
    // intervening practice or a day away, never twice in a row.
    const age=recent.length-1-recent.lastIndexOf(item);
    if(same&&!review.hits&&age<2&&Date.now()-review.at<86400000)
      return {score:ordinary+40,step:''};
    const step=stage<review.stage?'bridge':review.hits?'confirm':same?'recall':'similar';
    return {score:(same?27:ordinary)+rank*2,step};
  }
  pickDuePractice(p,due){
    const now=Date.now();
    let best=-1,pool=[];
    for(const id of due){
      const stat=this.topicStat(p,id),focus=this.practicePlan(stat)[0];
      // Age eventually outranks a recent gap. Only already-due, enabled units
      // participate, and sessionTopic removes each selected unit from this run.
      const days=Math.floor(Math.max(0,now-stat.nextReviewAt)/86400000);
      const weight=days+(focus?(focus.hits?1:1+focus.misses):0);
      if(weight>best){best=weight;pool=[id];}
      else if(weight===best)pool.push(id);
    }
    return this.weightedPickExact(p,pool);
  }
  practiceStepLabel(q){
    switch(q?.practiceStep){
      case 'bridge':return 'きほんに もどろう';
      case 'similar':return 'にた もんだい';
      case 'recall':return 'もういちど';
      case 'confirm':return 'おぼえたかな？';
      default:return '';
    }
  }
""";
}
