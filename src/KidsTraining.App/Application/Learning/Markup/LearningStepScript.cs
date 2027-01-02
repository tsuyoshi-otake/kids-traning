namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Chooses the next question at the edge of what the learner can solve. Five
    // earned levels, each with an easier and a harder half, give ten steps.
    // Promotion, retention and stars stay with the progression policy.
    private const string LearningStepScript = """
  // A required review or a small bank may supply another half than the one that
  // was wanted. Every success still climbs, and repeated misses still descend.
  moveLearningStep(stat,q,solved,unit,stage,level){
    const missedBefore=Number(stat.consecutiveBlocks)>0;
    stat.consecutiveBlocks=solved?0:Math.min(3,(Number(stat.consecutiveBlocks)||0)+1);
    const steps=this.unitStages(unit),top=steps.indexOf(level);
    const depth=Math.min(top,Number(stat.supportDepth)||0);
    if(q.half!==0&&q.half!==1){
      // A level without halves moves as a whole, down to the first level. Where
      // levels are ranges to remember, a missed item waits at its own level, so
      // the way down is short and the way back is immediate.
      const ranges=this.memoryTopic(q);
      stat.supportDepth=solved?ranges?0:Math.max(0,depth-1):Math.min(top,ranges?2:top,depth+1);
      stat.half=solved?0:1;
      return;
    }
    const wanted=(top-depth)*2+(stat.half===1?1:0);
    const answered=Math.min(top,steps.indexOf(stage))*2+q.half;
    // One miss moves half a level. A second in a row moves far enough to succeed.
    let step=Math.min(answered,wanted+1)-(missedBefore?3:1);
    if(solved){
      step=Math.max(answered,wanted)+1;
      // Accurate but slow learners reach the harder half after two in a row.
      if(answered===top*2&&wanted<=answered&&!this.quickAnswer(q)&&
        (stat.evidenceWindow||[]).slice(-2).join()!=='1,1')step=answered;
    }
    step=Math.max(0,Math.min(top*2+1,step));
    stat.supportDepth=top-Math.floor(step/2);
    stat.half=step%2;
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
  // followed by another unit. Offer one similar question, then move on.
  planFollowUp(s,q,id,solved){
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
