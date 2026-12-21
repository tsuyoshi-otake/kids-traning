namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Separate from both the daily learning profile and the fixed-course cursor.
    // Keep only counts, opaque references and bounded reading traits. A review regenerates the exercise
    // from the current curriculum, including after the Android WebView restarts.
    private const string UnitReviewProgressScript = """
  unitReviewKey(){return 'kt_unit_review_v1';}
  unitReviewOwner(p){
    if(!p||typeof p!=='object')return '';
    const slot=this.state.profiles?.indexOf(p)??-1;
    const identity=String(p.id??p.name??'').trim();
    if(!identity&&slot<0)return '';
    // The bundled anonymous profile has a stable slot. Grade is not identity.
    return this.questionFingerprint('practice|'+Math.max(0,slot)+'|'+identity);
  }
  unitReviewProfiles(data){
    const valid=n=>Number.isSafeInteger(n)&&n>=0;
    const token=value=>typeof value==='string'&&/^[0-9a-z]{1,14}$/.test(value);
    const profiles=[],owners=new Set();
    if(!Array.isArray(data?.profiles))return profiles;
    for(const p of data.profiles.slice(0,8)){
      if(!token(p?.owner)||owners.has(p.owner)||!valid(p.resetAt)||!Array.isArray(p.units))continue;
      owners.add(p.owner);
      const units=[],seen=new Set();
      for(const u of p.units.slice(0,256)){
        if(typeof u?.id!=='string'||seen.has(u.id)||!valid(u.attempts)||!u.attempts||
           !valid(u.independent)||u.independent>u.attempts||!this.curriculumUnit(u.id))continue;
        const stages=this.unitStages(u.id);
        if(!stages.includes(u.stage))continue;
        const checks=[],keys=new Set();
        for(const c of Array.isArray(u.checks)?u.checks.slice(0,12):[]){
          if(!(c?.skill===''||token(c?.skill))||!token(c.item)||!stages.includes(c.stage)||
             ![0,1,2,3].includes(c.step)||!valid(c.dueAt)||c.dueAt>8640000000000000)continue;
          const key=c.stage+'|'+c.skill;
          if(keys.has(key))continue;
          keys.add(key);
          checks.push({stage:c.stage,skill:c.skill,item:c.item,step:c.step,dueAt:c.dueAt});
        }
        seen.add(u.id);
        const history=this.readingHistory(u.readingHistory);
        units.push({id:u.id,stage:u.stage,attempts:u.attempts,independent:u.independent,checks,
          ...(history.length?{readingHistory:history}:{})});
      }
      profiles.push({owner:p.owner,resetAt:p.resetAt,units});
    }
    return profiles;
  }
  unitReviewPage(p){
    const owner=this.unitReviewOwner(p),resetAt=Number(p?.progressResetAt)||0;
    let raw,profiles=[],blocked=false;
    try{raw=localStorage.getItem(this.unitReviewKey());}catch(e){blocked=true;}
    if(raw){
      let data;
      try{data=JSON.parse(raw);}catch(e){data=null;}
      profiles=this.unitReviewProfiles(data);
    }
    const profile=profiles.find(row=>row.owner===owner&&row.resetAt===resetAt)||{owner,resetAt,units:[]};
    const draft=this._unitReviewDraft;
    const pending=draft?.owner===owner&&draft.resetAt===resetAt?draft.pending.slice():[];
    for(const item of pending)this.updateUnitReview(profile,item);
    return {profile,profiles,blocked,pending};
  }
  updateUnitReview(profile,event){
    const {id,stage,skill,item,first,at}=event;
    const index=profile.units.findIndex(row=>row.id===id);
    const u=index<0?{id,attempts:0,independent:0,checks:[]}:profile.units.splice(index,1)[0];
    u.stage=stage;
    this.rememberReading(u,event.reading);
    u.attempts=Math.min(Number.MAX_SAFE_INTEGER,u.attempts+1);
    if(first)u.independent=Math.min(u.attempts,u.independent+1);
    const pos=u.checks.findIndex(c=>c.stage===stage&&c.skill===skill);
    const old=pos<0?null:u.checks.splice(pos,1)[0];
    // A correction schedules a next-day check. Repeating it immediately
    // cannot count as retention. Later successes are checked on days 3 and 7.
    if(!first)u.checks.push({stage,skill,item,step:0,dueAt:at});
    else if(old?.step&&at<old.dueAt)u.checks.push(old);
    else{
      const step=(old?.step||0)+1;
      if(step<=3)u.checks.push({stage,skill,item,step,dueAt:at+[1,2,4][step-1]*86400000});
    }
    u.checks.sort((a,b)=>Number(!!a.step)-Number(!!b.step)||a.dueAt-b.dueAt);
    u.checks=u.checks.slice(0,12);
    profile.units.unshift(u);
    profile.units.length=Math.min(profile.units.length,256);
  }
  saveUnitReviews(page){
    const {profile,profiles,pending,blocked}=page;
    if(!profile.owner||!pending.length)return;
    if(!blocked){
      const next=[profile,...profiles.filter(row=>row.owner!==profile.owner)].slice(0,8);
      try{
        localStorage.setItem(this.unitReviewKey(),JSON.stringify({profiles:next}));
        this._unitReviewDraft=null;
        return;
      }catch(e){ /* Keep the uncommitted attempts available for retry. */ }
    }
    this._unitReviewDraft={owner:profile.owner,resetAt:profile.resetAt,pending:pending.slice(-50)};
  }
  resetUnitReviews(p){
    const page=this.unitReviewPage(p);
    this._unitReviewDraft=null;
    if(page.blocked)return;
    const profiles=page.profiles.filter(row=>row.owner!==page.profile.owner);
    try{
      if(profiles.length)localStorage.setItem(this.unitReviewKey(),JSON.stringify({profiles}));
      else localStorage.removeItem(this.unitReviewKey());
    }catch(e){ /* progressResetAt also invalidates the old revision on load. */ }
  }
  recordUnitAttempt(run,q,first){
    const page=this.unitReviewPage(this.curP()),stage=run.stage,skill=this.practiceCode(q);
    const item=this.questionFingerprint(String(q.prompt).replace(/\s/g,''));
    const old=page.profile.units.find(row=>row.id===run.id)?.checks
      .find(c=>!c.step&&c.stage===stage&&c.skill===skill);
    const previous=run.prior.get(skill)||old?.item;
    run.repeatedGap=!first&&skill&&previous&&previous!==item?q:null;
    if(first)run.prior.delete(skill);
    else if(skill)run.prior.set(skill,item);
    const event={id:run.id,stage,skill,item,first,at:Date.now(),reading:this.readingSample(q,first)};
    page.pending.push(event);
    this.updateUnitReview(page.profile,event);
    this.saveUnitReviews(page);
  }
  unitReviewStats(p){
    const stats={};
    if(!p)return stats;
    for(const u of this.unitReviewPage(p).profile.units){
      if(!this.unitPracticeAvailable(this.curriculumUnit(u.id)))continue;
      const next=u.checks[0];
      stats[u.id]={attempts:u.attempts,independent:u.independent,dueAt:next?.dueAt??null,stage:next?.stage??u.stage};
    }
    return stats;
  }

  unitReviewSet(unit,record,limit=5){
    const stage=record.checks[0]?.stage??record.stage;
    const focus=record.checks.filter(c=>c.stage===stage&&c.dueAt<=Date.now()).slice(0,limit);
    if(!focus.length&&record.checks.length)focus.push(record.checks[0]);
    if(!focus.length)return this.unitPracticeSet(unit,stage,limit);
    const p=this.curP(),selected=[],seen=new Set();
    const candidates=new Map(focus.map(c=>[c.skill,[]]));
    const collect=q=>{
      const skill=this.practiceCode(q),rows=candidates.get(skill);
      if(rows)rows.push(q);
    };
    if(unit.generatorKey==='curriculum-bank'){
      for(const item of this.shuffle(this.curriculumBankPool(unit,stage)))collect(this.genFor(unit.id,p,stage,item));
    }else{
      for(const c of focus){
        for(let i=0;i<12&&candidates.get(c.skill).length<3;i++)collect(this.genFor(unit.id,p,stage,null,c.skill));
      }
    }
    // A long text may be the only item for a skill at this stage. Keep its
    // review reachable without adding long texts to the ordinary short drills.
    if(unit.id===this.readingUnitId(unit.grade)&&focus.some(c=>!candidates.get(c.skill).length)){
      for(const q of this.longReadingQuestions(unit,stage))collect(q);
    }
    for(const c of focus){
      const rows=candidates.get(c.skill);
      const q=rows.find(row=>this.questionFingerprint(String(row.prompt).replace(/\s/g,''))!==c.item)||rows[0];
      if(!q||seen.has(this.unitPracticeKey(q)))continue;
      seen.add(this.unitPracticeKey(q));
      q.sessionRole='mixed';
      selected.push(q);
    }
    return selected.length?selected:this.unitPracticeSet(unit,stage,limit);
  }
  unitReviewPresentation(unit,grade,onPage){
    const page=this.unitReviewPage(this.curP()),now=Date.now(),secondary=grade>=7;
    const status=row=>{
      const next=row.checks[0];
      if(!next)return secondary?'定着確認済み':'ふくしゅう できたね';
      if(!next.step)return secondary?'もう一度練習':'もういちど';
      if(next.dueAt<=now)return secondary?'定着確認の時間':'おぼえているかな？';
      const date=new Date(next.dueAt);
      const time=(date.getMonth()+1)+'/'+date.getDate()+' '+date.getHours()+':'+String(date.getMinutes()).padStart(2,'0');
      return (secondary?'次の復習　':'つぎの ふくしゅう　')+time;
    };
    const counts=row=>row.independent+' / '+row.attempts+(secondary?'問':'もん');
    const rows=page.profile.units.filter(row=>this.unitPracticeAvailable(this.curriculumUnit(row.id)));
    const labels=Object.fromEntries(rows.map(row=>[row.id,counts(row)+' ・ '+status(row)]));
    // The picker opens at the profile year after restart. Surface a due
    // exercise from another year as well, including on a drill-only phone.
    const current=unit?rows.find(row=>row.id===unit.id):
      rows.filter(row=>row.checks[0]?.dueAt<=now).sort((a,b)=>a.checks[0].dueAt-b.checks[0].dueAt)[0]||rows[0];
    const topic=current&&this.curriculumUnit(current.id);
    const plan=current?{
      title:this.gradeText(topic.grade,topic.label),
      description:(secondary?'これまでの初回自力正解　':'これまでに ひとりで 1かいめに できた　')+counts(current)+this.readingGoal(current,topic.grade),
      next:status(current),
      action:'レベル '+(current.checks[0]?.stage??current.stage)+(secondary?' を復習':' を ふくしゅう'),
      onReview:onPage(()=>this.openUnitReview(current.id))
    }:null;
    return {labels,plan,
      saveError:page.pending.length?(secondary?'この端末に練習記録を保存できませんでした。':'きろくを ほぞん できなかったよ。'):'',
      retryLabel:secondary?'保存を再試行':'もういちど ほぞん',
      onRetrySave:onPage(()=>{this.saveUnitReviews(this.unitReviewPage(this.curP()));this.setState({});}),
      logLabel:secondary?'コース別の記録と復習':'コースの きろくと ふくしゅう',
      onLog:onPage(()=>this.openDrillLog())};
  }
  openUnitReview(id){
    if(!['start','unit-picker','unit-finish'].includes(this.state.screen))return false;
    const unit=this.curriculumUnit(id);
    if(!this.unitPracticeAvailable(unit))return false;
    const record=this.unitReviewPage(this.curP()).profile.units.find(u=>u.id===id);
    if(!record)return false;
    const stage=record.checks[0]?.stage??record.stage;
    const questions=this.unitReviewSet(unit,record);
    if(!questions.length)return false;
    this.beginUnitSet(unit,stage,questions);
    return true;
  }
""";
}
