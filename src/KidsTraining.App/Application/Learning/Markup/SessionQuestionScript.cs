namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildSessionScript()
    {
        return """
questionIdentity(q){const omit=new Set(['choices','explanation','display','sessionRole','difficulty','half','practiceStep','skill']),normalize=v=>{if(Array.isArray(v))return v.map(normalize);if(v&&typeof v==='object'){const out={};for(const k of Object.keys(v).sort())if(!omit.has(k))out[k]=normalize(v[k]);return out;}return v;};return JSON.stringify(normalize(q));}
  questionFingerprint(key){let a=2166136261,b=2246822507;for(let i=0;i<key.length;i++){const c=key.charCodeAt(i);a=Math.imul(a^c,16777619);b=Math.imul(b^c,3266489917);}return(a>>>0).toString(36)+(b>>>0).toString(36);}
  questionCandidateScore(s,recent,key){const count=Number(s.questionCounts[key])||0,index=recent.indexOf(this.questionFingerprint(key));return count*100+(key===s.lastQuestionKey?50:0)+(index<0?0:index+1);}
  rememberQuestion(p,q,key){const id=q.unitId||this.resolveUnitId(p,q.topic),stat=this.topicStat(p,id),fingerprint=this.questionFingerprint(key),recent=(Array.isArray(stat.recentQuestionFingerprints)?stat.recentQuestionFingerprints:[]).filter(item=>item!==fingerprint);recent.push(fingerprint);stat.recentQuestionFingerprints=recent.slice(-24);}
  refreshSessionTarget(p,s){const current=s.activeTargetTopic;if(current&&!this.topicComplete(p,current))return current;const next=this.nextCurriculumTopic(p);if(next&&next!==current)s.targetTopics.push(next);s.activeTargetTopic=next||current;return s.activeTargetTopic;}
  sessionTopic(p,s,role){const target=this.refreshSessionTarget(p,s);if(role==='review'){const due=s.reviewTopics.filter(k=>this.practiceDue(p,k));if(due.length){const topic=this.pickDuePractice(p,due),index=s.reviewTopics.indexOf(topic);if(index>=0)s.reviewTopics.splice(index,1);return topic;}}if(role==='target'||role==='exit'||role==='review')return target;return this.mixedTopic(p,s,target);}
  // Open units share the mixed part in groups of up to five. When the target is
  // the only one left, finished units return instead, one group each.
  mixedTopic(p,s,target){
    const allowed=this.allowedTopics(p),again=this.takeFollowUp(s,allowed);
    if(again)return again;
    const current=s.mixedClusterTopic,left=Number(s.mixedClusterLeft)||0;
    const used=Array.isArray(s.mixedClusterUsed)?s.mixedClusterUsed:[];
    const practice=allowed.filter(k=>!this.topicComplete(p,k)),mixed=practice.filter(k=>k!==target);
    const finished=mixed.length?[]:allowed.filter(k=>k!==target&&this.topicComplete(p,k)&&
      (!used.includes(k)||k===current&&left>0));
    const pool=mixed.length?mixed:finished.length?finished:practice.length?practice:allowed;
    if(left>0&&pool.includes(current)){
      s.mixedClusterLeft=left-1;
      return finished.length?current:this.weightedPick(p,[current]);
    }
    const fresh=pool.filter(k=>!used.includes(k)),others=current?pool.filter(k=>k!==current):pool;
    const choices=fresh.length?fresh:others.length?others:pool;
    // A finished unit must not lead back to the prerequisite that is still open.
    const topic=finished.length?this.weightedPickExact(p,choices):this.weightedPick(p,choices);
    const remaining=s.rolePlan.slice(s.questions.length).filter(r=>r==='mixed').length;
    let size=Math.min(5,Math.max(1,remaining));
    if(remaining-size===1&&size>3)size--;
    s.mixedClusterTopic=topic;
    s.mixedClusterLeft=size-1;
    s.mixedClusterUsed=fresh.length?used.concat([topic]):used;
    return topic;
  }
  sessionStage(p,topic,role){
    const id=this.resolveUnitId(p,topic),level=this.topicStage(p,id),stat=this.topicStat(p,id);
    const step=this.supportStep(stat,this.curriculumUnit(id));
    if(step)return step.stage;
    if(role!=='review')return level;
    // A due retention review always stays at the terminal stage. Other
    // spaced checks can revisit earlier skills without touching the star.
    if(!(stat.retentionStartedAt&&this.topicDue(p,id))){
      const focus=this.practicePlan(stat)[0];
      if(focus&&focus.stage<=level)return this.canonicalUnitStage(id,focus.stage);
    }
    return this.reviewStage(p,id);
  }
  registerSessionQuestion(p,s,q,key,role){q.sessionRole=role;s.questionCounts[key]=(s.questionCounts[key]||0)+1;s.lastQuestionKey=key;this.rememberQuestion(p,q,key);return q;}
  dailyReadingPreference(p,grade){
    return this.readingPreference(p.unitStats?.[this.readingUnitId(grade)]);
  }
  generateSessionQuestion(p,s,role){
    const previous=this._progressionScope;
    this._progressionScope={profile:p,values:new Map()};
    try{return this.topicQuestion(p,s,this.sessionTopic(p,s,role),role);}
    finally{this._progressionScope=previous;}
  }
  topicQuestion(p,s,topic,role){
    const unit=this.curriculumUnit(this.resolveUnitId(p,topic));
    const stat=this.topicStat(p,unit.id),stage=this.sessionStage(p,topic,role),support=this.supportStep(stat,unit);
    const recent=Array.isArray(stat.recentQuestionFingerprints)?stat.recentQuestionFingerprints:[];
    // A step back asks only the kind it was chosen for.
    const plan=support?[]:this.practicePlan(stat),resting=support?[]:this.restingSkills(stat);
    const bankItems=unit.generatorKey==='curriculum-bank'?this.curriculumBankPool(unit,stage):null;
    const preference=this.dailyReadingPreference(p,unit.grade);
    const adapt=unit.id===this.readingUnitId(unit.grade)?this.readingPlan(stat):null;
    // The reading unit adapts to length and depth instead.
    const lateSkills=unit.lateSkills?.[stage],halves=unit.id!==this.readingUnitId(unit.grade)&&
      (bankItems?bankItems.some(item=>item.late):!!lateSkills);
    const wanted=halves&&!support?this.wantedHalf(stat,unit,stage,role):null;
    let best=null,bestKey='',bestScore=Infinity,bestFit=-Infinity,step='',half,found=false;
    const consider=(candidate,key,skill,late)=>{
      if(support&&skill!==support.skill)return false;
      const match=this.practiceMatch(plan,s,recent,key,skill,stage);
      // A required review comes first, then a question that is still new.
      // Among equals, and once everything was seen, stay at the learner's step.
      // Right after a miss, a review that needs the harder half waits. The
      // question that completes a level outranks both; its review stays queued.
      if(wanted&&Number(late)!==wanted.half)
        match.score+=wanted.firm?100:match.step?late&&stat.consecutiveBlocks?41:.5:
          recent.includes(this.questionFingerprint(key))?12:.5;
      // One that this session already asked scores 100 or more.
      else if(!wanted||match.score<100)found=true;
      // A resting kind comes after everything but a repeat in this session.
      if(resting.includes(skill))match.score+=60;
      // Recency and required review always take precedence over reading demand.
      const fit=adapt?this.readingFit(candidate,unit.grade,adapt):0;
      if(match.score<bestScore||match.score===bestScore&&fit>bestFit){
        best=candidate;bestKey=key;bestScore=match.score;bestFit=fit;step=match.step;half=Number(late);
      }
      return match.score===0&&!adapt;
    };
    if(bankItems){
      // Authored prompts have stable identities. Cache only their metadata,
      // never a rendered choice order, profile, attempt or recommendation.
      const cache=this._practiceBankKeys||(this._practiceBankKeys=new WeakMap());
      for(const item of bankItems){
        let entry=cache.get(item);
        if(!entry){
          const q=this.genFor(topic,p,stage,item);
          entry={key:this.questionIdentity(q),skill:this.practiceCode(q)};
          cache.set(item,entry);
        }
        if(consider(item,entry.key,entry.skill,item.late))break;
      }
      if(best)best=this.genFor(topic,p,stage,best);
    }else{
      // Some levels make one half in fewer than one of ten questions.
      for(let attempt=0;attempt<24||!found&&attempt<120;attempt++){
        const q=this.genFor(topic,p,stage,null,support?support.skill:attempt<8?plan[0]?.skill:null);
        if(consider(q,this.questionIdentity(q),support||plan.length||resting.length?this.practiceCode(q):'',
          halves&&lateSkills.includes(this.practiceSkill(q))))break;
        if(adapt&&attempt>=5&&bestScore===0)break;
      }
    }
    if(!best&&support){
      // The kind is no longer part of this unit. Go on at the earned level.
      delete stat.support;
      return this.topicQuestion(p,s,topic,role);
    }
    if(!best)throw new Error('Unable to generate a learning question');
    s.readingPreference=preference;
    if(support)best.practiceStep='bridge';
    else if(step)best.practiceStep=step;
    if(halves&&!support)best.half=half;
    return this.registerSessionQuestion(p,s,best,bestKey,role);
  }
  buildSession(p,attempt){this.ensureLearningProfile(p);const n=this.total(),due=this.dueTopics(p),target=this.nextCurriculumTopic(p),reviewCount=due.length?Math.min(due.length,Math.max(1,Math.floor(n*.2))):0,targetTotal=this.plannedTargetQuota(),targetCount=targetTotal-1,mixedCount=n-reviewCount-targetCount-1,rolePlan=[];for(let i=0;i<reviewCount;i++)rolePlan.push('review');for(let i=0;i<mixedCount;i++)rolePlan.push('mixed');for(let i=0;i<targetCount;i++)rolePlan.push('target');rolePlan.push('exit');const session={questions:[],rolePlan:rolePlan,passLine:this.passLine(),idx:0,correct:0,activeTargetTopic:target,targetTopics:[target],targetAsked:0,targetIndependent:0,reviewTopics:due.slice(),questionCounts:{},lastQuestionKey:'',mixedClusterTopic:'',mixedClusterLeft:0,mixedClusterUsed:[],attempt:attempt,startStars:p.stars,startXp:Number(p.xp)||0};
    this.prepareChoiceReminder(session);
    session.questions.push(this.generateSessionQuestion(p,session,rolePlan[0]));return session;}
""";
    }
}
