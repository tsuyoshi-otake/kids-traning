namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Chooses the next question at the edge of what the learner can solve. The
    // earned level has an easier and a harder half. Below it only a question that
    // helps with the missed kind is a step back: see SkillBasisScript.
    // Promotion, retention and stars stay with the progression policy.
    private const string LearningStepScript = """
  // One miss returns to the easier half. A second miss of the same kind, or one
  // during a step back, looks for an easier question that helps with it. Without
  // one the level stays, and after a third miss the kind rests: the result is true.
  moveLearningStep(p,stat,q,solved,unit,stage,level){
    stat.consecutiveBlocks=solved?0:Math.min(3,(Number(stat.consecutiveBlocks)||0)+1);
    if(solved){
      delete stat.support;
      // Accurate but slow learners reach the harder half after two in a row.
      stat.half=stage===level&&(q.half===1||q.half===0&&(stat.half===1||this.quickAnswer(q)||
        (stat.evidenceWindow||[]).slice(-2).join()==='1,1'))?1:0;
      return false;
    }
    stat.half=0;
    const code=this.practiceCode(q),misses=code&&this.practiceQueue(stat).find(r=>r.skill===code)?.misses||0;
    if(stage<level||misses>=2){
      const easier=this.easierKind(p,q,unit,stage);
      if(easier)stat.support=easier;
      else if(misses>=3&&stat.support)this.restHardKinds(stat);
    }
    return misses>=3&&!stat.support;
  }
  // Null means that either half is suitable, as in a review or a finished unit.
  // A firm wish outranks a new question.
  wantedHalf(stat,unit,stage,role){
    if(role==='review'||stat.retentionStartedAt)return null;
    // The easier half alone should not complete a level.
    const completes=stage===this.canonicalUnitStage(unit,this.statStage(stat))&&
      this.stageEvidenceReady({evidenceWindow:(stat.evidenceWindow||[]).concat(1).slice(-this.stageEvidenceRequired(stage).attempts)},stage);
    return {half:completes||stat.half===1?1:0,firm:completes};
  }
  // A miss in a review, or at the end of a mixed cluster, would otherwise be
  // followed by another unit. Offer one similar question, then move on. A kind
  // that stays too hard ends the cluster instead.
  planFollowUp(s,q,id,solved,stuck){
    if(stuck&&q.sessionRole==='mixed'){
      delete s.followUpTopic;
      s.mixedClusterLeft=0;
      return;
    }
    if(solved||s.unitPractice||s.followedUp===id||!['review','mixed'].includes(q.sessionRole))return;
    s.followUpTopic=id;
  }
  takeFollowUp(s,allowed){
    const id=s.followUpTopic;
    if(!id)return '';
    delete s.followUpTopic;
    if(!allowed.includes(id))return '';
    s.followedUp=id;
    return id;
  }
  // Teaching heuristics for the time to read and think, not test scores.
  // The learner's own recent answers correct them.
  expectedAnswerMs(q){
    const grade=this.clamp(Math.trunc(Number(q.grade??q.unitGrade))||1,1,12);
    const text=String(q.prompt||'')+(Array.isArray(q.choices)?q.choices.join(''):'');
    const think=grade<=3?8000:grade<=6?12000:grade<=9?18000:25000;
    const perCharacter=[400,300,240,180,170,160,130,130,130,120,120,120][grade-1];
    return think+text.replace(/\s/g,'').length*perCharacter;
  }
  usualAnswerMs(q){
    if(this._usualAnswer?.question===q)return this._usualAnswer.ms;
    const same=[],all=[];
    for(const row of this.readLearningHistory().reverse()){
      const old=row?.question,ms=row?.answerMs;
      if(typeof old?.prompt!=='string'||row.mistakes!==0||!['independent','assisted'].includes(row.outcome)||
        !Number.isSafeInteger(ms)||ms<=0||ms>600000)continue;
      const pace=ms/this.expectedAnswerMs(old);
      if(old.unitId===q.unitId)same.push(pace);
      if(all.length<9)all.push(pace);
      if(same.length===9)break;
    }
    const rows=(same.length>=3?same:all).sort((a,b)=>a-b);
    const pace=rows.length>=3?this.clamp(rows[Math.floor(rows.length/2)],.3,4):1;
    const ms=Math.round(this.expectedAnswerMs(q)*pace);
    this._usualAnswer={question:q,ms};
    return ms;
  }
  quickAnswer(q){
    const ms=this.answerElapsedMs(q);
    // A choice made in under two seconds is as likely to be a guess.
    return ms!==undefined&&ms<=this.usualAnswerMs(q)*.7&&!(this.paceChoice(q)&&ms<2000);
  }
""";
}
