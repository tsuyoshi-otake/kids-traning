namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Unit stats own immediate recovery and longer spaced reviews. Only the
    // existing progression policy can change level, retention and star gates.
    private const string PracticeReviewScript = """
  practiceSkill(q){
    if(q.skill)return q.skill;
    const text=String(q.prompt||''),topic=q.topic;
    if(q.punctuation)return 'sign-'+q.punctuation.kind;
    if(q.subtype==='particle-blank')return 'particle-'+q.answer;
    if(q.multiplicationFactKey&&q.memoryAssessment)return 'table-'+q.multiplicationFactKey;
    if(q.writtenArithmetic)return 'column-'+(q.subtype||(text.match(/[+＋−×÷-]/)||[''])[0]);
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
    if(q.isChart)return q.isTable?'read-table':/いちばん/.test(text)?'chart-extreme':/あわせ|ちがい| より /.test(text)?'chart-compare':'chart-read';
    if(q.isFracViz)return /[+＋−-]/.test(text)?'fraction-'+text.match(/[+＋−-]/)[0]:'fraction-parts';
    if(q.grade<=3&&topic==='frac'&&/\d\.\d/.test(text))return 'decimal-'+(text.match(/[+＋−-]/)||['tenths'])[0];
    if(topic==='keyboard'){
      if(q.kana)return 'key-'+String(q.kana).slice(0,1);
      const row=['qwertyuiop','asdfghjkl','zxcvbnm'].find(keys=>keys.includes(text.toLowerCase()));
      if(row&&text.length===1)return 'key-row-'+row[0];
    }
    if(topic==='add'||topic==='sub'){
      if(/^\d+ [+-] \d+ [+-] \d+$/.test(text))return 'two-steps';
      const add=topic==='add',a=add?q.n1:q.a,b=add?q.n2:q.b;
      if(Number.isInteger(a)&&Number.isInteger(b))return (add?a%10+b%10>=10:a%10<b%10)?'regroup':'plain';
    }
    if(topic==='clock'){
      if(q.interval)return 'elapsed';
      if(!q.isClock)return /分後/.test(text)?'minutes-after':'time-units';
      return q.m===0?'hour':q.m%5?'minute':'five-minutes';
    }
    if(topic==='div')return q.byGroup?'group':Number(q.n)%q.d?'remainder':'share';
    if(topic==='dokkai'){
      const task=text.split('もんだい：').pop();
      const skill=this.readingTaskSkill(task);
      if(q.grade<=3||skill!=='read-details')return skill;
    }
    if(topic==='order'&&/\(.+\)/.test(text))return 'parentheses';
    if(q.grade<=3){
      if(topic==='chart'&&/グラフにする前/.test(text))return 'chart-plan';
      if(topic==='frac'&&/小数で/.test(text))return 'decimal-tenths';
      if(topic==='money')return /おつり|のこり/.test(text)?'change':/円玉/.test(text)?'exchange':'price';
      if(topic==='order'&&/しるし/.test(text))return 'compare';
      if(topic==='measure')return /kg|グラム/.test(text)?'mass':/mL|dL|L/.test(text)?'capacity':'length';
      if(topic==='kazu'){
        if(q.isOrder)return 'ordinal';
        if(/いちばん|大きい|小さい/.test(text))return 'compare';
        if(/まえ|つぎ|あと/.test(text))return 'sequence';
        if(/を 10で わると/.test(text))return 'divide-ten';
        if(/ばい/.test(text))return 'times-ten';
        if(/万|千|100が|10が|10を .*あつめ/.test(text))return 'place-value';
        if(/いくつ/.test(text))return 'parts';
      }
      if(topic==='story'){
        if(/あう しき/.test(text))return /ずつ/.test(text)?'multiply-expression':/あげた/.test(text)?'subtract-expression':'add-expression';
        if(/^□\s*[+×]/.test(text))return text.includes('×')?'missing-factor':'missing-addend';
        if(/どちら|ちがい/.test(text))return 'difference';
        if(/のこり/.test(text))return 'remaining';
        if(/あわせて|ぜんぶで/.test(text))return 'total';
      }
      if(topic==='bun'||topic==='goi'){
        if(/しゅご|主語/.test(text))return '主語';
        if(/じゅつご|述語/.test(text))return '述語';
        if(/くわしく して/.test(text))return 'かざる';
        const cue=text.match(/カタカナ|書きかた|はんたい|なかま|じてん|いみ|かざる/);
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
  practiceCandidates(p,eligible,question){
    // High-cardinality banks can easily miss a particular key, word or
    // multiplication fact in 24 random draws. Narrow only the stage's own
    // eligible pool. The generator remains responsible for distractors.
    if(!p?._practiceFocus)return [];
    return eligible.filter(item=>this.practiceCode(question(item))===p._practiceFocus);
  }
  siblingUnit(q){
    const unit=this.curriculumUnit(q.unitId);
    return unit&&unit.grade===q.grade&&unit.topicId===q.topic?unit:null;
  }
  siblingQuestion(q,accept,focus=this.practiceCode(q),tries=24){
    // Another question of the same unit and level with a different answer. It is
    // generated without allocating a session question, recording a fingerprint
    // or normalizing the learner's live progress in place.
    const unit=this.siblingUnit(q);
    if(!unit)return null;
    const key=text=>String(text).normalize('NFKC').replace(/\s+/g,'');
    const profile=this.ensureLearningProfile({grade:q.grade,mastery:{}});
    const learner=this.state.profiles?.[this.state.profileIdx];
    for(const [id,stat] of Object.entries(learner?.unitStats||{})){
      if(profile.unitStats[id]&&(stat.masteredAt||stat.retentionStartedAt)){
        profile.unitStats[id].masteredAt=stat.masteredAt||stat.retentionStartedAt;
      }
    }
    const bank=unit.generatorKey==='curriculum-bank'?this.shuffle(this.curriculumBankPool(unit,q.difficulty)):null;
    for(let i=0;i<(bank?bank.length:tries);i++){
      const other=this.genFor(q.unitId,profile,q.difficulty,bank?.[i],focus);
      if(other.grade===q.grade&&other.unitId===q.unitId&&other.difficulty===q.difficulty&&
        key(other.answer)!==key(q.answer)&&accept(other))return other;
    }
    return null;
  }
  practiceVariant(p,builders){
    // During one targeted search, sample each available problem type
    // before reusing one. Keep the same overall 24-candidate limit.
    const scope=this._progressionScope;
    if(!scope||(!p._practiceFocus&&!scope.practiceOrder))return builders[this.rand(0,builders.length-1)]();
    if(scope.practiceSize!==builders.length||!scope.practiceOrder.length){
      scope.practiceSize=builders.length;
      scope.practiceOrder=this.shuffle([...builders.keys()]);
    }
    return builders[scope.practiceOrder.pop()]();
  }
  validFirstReason(code){
    return ['conditions','calculation','input','concept','support'].includes(code)?code:'';
  }
  firstMissReason(q,answer){
    // Store a coarse category only. The final answer and points still describe
    // the terminal attempt. A later correction must not erase the earlier cue.
    return this.validFirstReason(this.state.firstReason)||
      this.practiceDiagnosis(q,'incorrect',{userAnswer:answer});
  }
  practiceDiagnosis(q,outcome,meta){
    // Codes describe what to practise. A wrong choice alone cannot establish
    // why a child chose it, and assisted events often contain the final answer.
    if(!q||!['assisted','incorrect','revealed'].includes(outcome))return '';
    const s=this.state,first=this.validFirstReason(s.firstReason);
    if(first&&((s.screen==='quiz'&&s.session?.questions?.[s.session.idx]===q)||
      (s.screen==='feedback'&&s.lastResult?.q===q)))return first;
    if(q.topic==='keyboard'||q.mode==='type')return 'input';
    if(outcome==='revealed')return 'concept';
    const text=String(q.prompt||''),response=String(meta?.userAnswer??'').trim();
    // Choices carry units. Confusing the rate with the requested count
    // (e.g. 25人 for 25% of 80人) calls for identifying the whole first.
    if(q.skill==='percent-part'&&outcome==='incorrect'){
      const amount=response.match(/^(\d+(?:\.\d+)?)(?:人|円|ページ|個|本|枚|冊|点|m|g)?$/)?.[1];
      if(amount&&response!==String(q.answer)&&text.match(/\d+(?:\.\d+)?/g)?.includes(amount))return 'conditions';
      return 'calculation';
    }
    if(outcome==='incorrect'&&response&&q.choices?.includes(response)&&response!==String(q.answer)){
      const reason=this.adaptiveChoiceReason(q,response);
      if(this.validFirstReason(reason))return reason;
    }
    const copiedNumber=outcome==='incorrect'&&response!==String(q.answer)&&
      (text.match(/\d+(?:\.\d+)?/g)||[]).includes(response);
    if(q.topic==='dokkai'||q.isChart||q.isTable||
       copiedNumber&&/どちら|いくつ|何|あわせ|のこり|合計|ちがい|求め/.test(text))return 'conditions';
    if(q.topic==='story'){
      if(/あう しき|どちら/.test(text)||copiedNumber)return 'conditions';
      if(outcome==='incorrect'&&/^-?\d+$/.test(response)&&/^-?\d+$/.test(String(q.answer))&&
        [1,10,100].includes(Math.abs(Number(response)-Number(q.answer))))return 'calculation';
      return 'conditions';
    }
    if(meta?.viaSteps||q.writtenArithmetic||['add','sub','mul','div','hissan','order'].includes(q.topic)||
       String(q.unitId||'').startsWith('math.')&&/\d[a-z)]?\s*[＋+−×÷*/-]\s*\d/.test(text))return 'calculation';
    if(q.diagram||q.figureKind||q.punctuation||outcome==='incorrect')return 'concept';
    return 'support';
  }
  validPracticeRef(r){
    const token=v=>typeof v==='string'&&/^[a-z0-9]{2,16}$/.test(v);
    return r&&token(r.item)&&(r.skill===''||token(r.skill))&&Number.isInteger(r.stage)&&
      r.stage>=1&&r.stage<=5&&Number.isFinite(r.at)&&r.at>=0;
  }
  practiceQueue(stat){
    if(!Array.isArray(stat?.practiceReviews))return [];
    // Read old profiles and imported progress defensively, including when their
    // catalog revision is current and full profile migration was skipped.
    return stat.practiceReviews.slice(0,6).filter(r=>this.validPracticeRef(r)&&[0,1].includes(r.hits)&&
      Number.isSafeInteger(r.after)&&r.after>=0&&r.after<=(Number(stat.attempts)||0)+2&&
      Number.isInteger(r.misses)&&r.misses>0&&r.misses<=3)
      .map(({skill,item,stage,hits,after,misses,at})=>({skill,item,stage,hits,after,misses,at}));
  }
  spacedQueue(stat){
    if(!Array.isArray(stat?.spacedReviews))return [];
    const seen=new Set(),rows=[];
    for(const r of stat.spacedReviews.slice(0,6)){
      if(!this.validPracticeRef(r)||![0,1,2].includes(r.step)||!Number.isFinite(r.last)||
        r.last<r.at||!['','calculation','conditions','input','concept','support'].includes(r.reason))continue;
      const {skill,item,stage,step,reason,at,last}=r,key=skill||item;
      if(!seen.has(key))rows.push({skill,item,stage,step,reason,at,last});
      seen.add(key);
    }
    return rows;
  }
  spacedDueAt(r){
    // Deadlines are relative to the original attempt. If overdue, never
    // turn several missed dates into consecutive checks in the same sitting.
    return Math.max(r.at+[1,3,7][r.step]*86400000,r.last+86400000);
  }
  practiceDue(p,k,now=Date.now()){
    if(this.topicDue(p,k,now))return true;
    const stat=this.topicStat(p,k);
    return !!stat.spacedReviews?.length&&this.spacedQueue(stat).some(r=>this.spacedDueAt(r)<=now);
  }
  recordSpacedPractice(stat,ref,reason,now){
    const rows=this.spacedQueue(stat),key=r=>r.skill||r.item;
    const index=rows.findIndex(r=>key(r)===key(ref)),prev=rows[index];
    if(prev)rows.splice(index,1);
    if(reason||!prev){
      // A new block starts on first success or a fresh miss. A simpler
      // bridge can never replace the difficulty that needs confirmation.
      rows.push({...ref,stage:Math.max(ref.stage,prev?.stage||0),reason,step:0,at:now,last:now});
    }else if(ref.stage>=prev.stage&&now>=this.spacedDueAt(prev)){
      if(prev.step<2)rows.push({...prev,step:prev.step+1,last:now,item:ref.item});
    }else return;
    // The immediate queue and the calendar share a six-skill budget.
    // Keep unfinished corrections first, then former misses, then the
    // earliest checks. Neither list stores answers or question text.
    const pending=new Set(this.practiceQueue(stat).map(key));
    rows.sort((a,b)=>Number(!!b.reason)-Number(!!a.reason)||this.spacedDueAt(a)-this.spacedDueAt(b));
    const kept=rows.filter(r=>{
      if(pending.has(key(r)))return true;
      if(pending.size>=6)return false;
      pending.add(key(r));return true;
    });
    if(kept.length)stat.spacedReviews=kept;
    else delete stat.spacedReviews;
  }
  recordPracticeReview(stat,q,outcome,stage,now,meta){
    if(!q.prompt||!['target','mixed','exit','review'].includes(q.sessionRole))return;
    const solved=outcome==='independent';
    const queue=this.practiceQueue(stat),skill=this.practiceCode(q),item=this.questionFingerprint(this.questionIdentity(q));
    const index=queue.findIndex(r=>r.item===item||skill&&r.skill===skill);
    const previous=queue[index],attempt=stat.attempts;
    if(!solved){
      if(index>=0)queue.splice(index,1);
      // A miss on a scaffold must not lower the level required for recovery. An
      // independent answer starts the count again. A third miss in a row rests
      // the kind for two questions.
      const misses=Math.min(3,(previous&&!previous.hits?previous.misses:0)+1);
      queue.unshift({skill,item,stage:Math.max(stage,previous?.stage||0),hits:0,
        after:misses===3?attempt+2:attempt,misses,at:now});
    }else if(previous&&stage>=previous.stage&&this.practiceReady(previous,attempt-1,now)){
      queue.splice(index,1);
      // One independent answer earns a later check, not instant mastery.
      if(!previous.hits)queue.push({...previous,hits:1,after:attempt+2,at:now});
    }
    if(queue.length)stat.practiceReviews=queue.slice(0,6);
    else delete stat.practiceReviews;
    if(!solved||stage>=(previous?.stage||0)){
      const required=solved?stage:Math.max(stage,previous?.stage||0);
      this.recordSpacedPractice(stat,{skill,item,stage:required},this.practiceDiagnosis(q,outcome,meta),now);
    }
  }
  practiceReady(review,attempts,now){
    return review.after<=attempts||now-review.at>=86400000;
  }
  // Even the easiest question stays too hard. Every kind on the way down rests
  // for two questions, so that others come first.
  restHardKinds(stat){
    delete stat.support;
    stat.practiceReviews=this.practiceQueue(stat).map(r=>r.misses===3&&!r.hits?{...r,after:stat.attempts+2}:r);
  }
  restingSkills(stat){
    return this.practiceQueue(stat).filter(r=>r.skill&&!r.hits&&r.misses===3&&
      !this.practiceReady(r,stat.attempts,Date.now())).map(r=>r.skill);
  }
  practicePlan(stat){
    if(!stat?.practiceReviews?.length&&!stat?.spacedReviews?.length)return [];
    const now=Date.now();
    const recovery=this.practiceQueue(stat).filter(r=>this.practiceReady(r,stat.attempts,now))
      .sort((a,b)=>a.hits-b.hits||b.misses-a.misses||a.at-b.at);
    const ready=this.spacedQueue(stat).filter(r=>this.spacedDueAt(r)<=now)
      .sort((a,b)=>this.spacedDueAt(a)-this.spacedDueAt(b)||Number(!!b.reason)-Number(!!a.reason));
    const active=new Set(recovery.map(r=>r.skill||r.item));
    return recovery.concat(ready.filter(r=>!active.has(r.skill||r.item)));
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
    const step=stage<review.stage?'bridge':review.step!=null?'spaced-'+review.step+'-'+(review.reason||'recall'):
      review.hits?'confirm':same?'recall':'similar';
    return {score:(same?27:ordinary)+rank*2,step};
  }
  pickDuePractice(p,due){
    const now=Date.now();
    let best=-1,pool=[];
    for(const id of due){
      const stat=this.topicStat(p,id),focus=this.practicePlan(stat)[0];
      // Age eventually outranks a recent gap. Only already-due, enabled units
      // participate, and sessionTopic removes each selected unit from this run.
      const deadline=this.spacedQueue(stat).reduce((due,r)=>Math.min(due,this.spacedDueAt(r)),stat.nextReviewAt||Infinity);
      const days=Math.floor(Math.max(0,now-deadline)/86400000);
      const weight=days+(focus?(focus.hits?1:1+(focus.misses||Number(!!focus.reason))):0);
      if(weight>best){best=weight;pool=[id];}
      else if(weight===best)pool.push(id);
    }
    return this.weightedPickExact(p,pool);
  }
  practiceStepLabel(q){
    if(String(q?.practiceStep||'').startsWith('spaced-')){
      const [,step,reason]=q.practiceStep.split('-');
      const focus={calculation:'しきを かくにん',conditions:'といを よもう',input:'もじを かくにん',concept:'ときかたを おさらい',support:'ひとりで トライ'};
      return 'おさらい'+(Number(step)+1)+'・'+(focus[reason]||'おぼえたかな？');
    }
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
