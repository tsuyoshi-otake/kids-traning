namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Practice goals are voluntary. They never modify the host's pass line,
    // curriculum prerequisites, grade preference, or regular mastery evidence.
    private const string StudyPlanningScript = """
  studyDay(date=new Date(Date.now())){
    return [date.getFullYear(),String(date.getMonth()+1).padStart(2,'0'),String(date.getDate()).padStart(2,'0')].join('-');
  }
  studyDateNumber(day){
    if(typeof day!=='string'||!/^\d{4}-\d\d-\d\d$/.test(day))return null;
    const time=Date.parse(day+'T00:00:00Z');
    return Number.isFinite(time)&&new Date(time).toISOString().slice(0,10)===day?time/86400000:null;
  }
  studyPlanKey(){
    return 'kt_study_plan_v1_'+this.unitReviewOwner(this.curP());
  }
  cleanStudyTarget(unit,value){
    if(!unit||!value||!this.unitStages(unit).includes(value.stage))return null;
    const date=value.date||'',goal=Number(value.goal);
    if((date&&this.studyDateNumber(date)===null)||!Number.isInteger(goal)||goal<1||goal>100)return null;
    const skill=value.skill||'';
    if(skill&&!unit.questions.some(item=>item.stage===value.stage&&item.skill===skill))return null;
    const mock=unit.grade>=10&&value.mock!==''&&value.mock!=null?Number(value.mock):null;
    if(mock!==null&&(!Number.isInteger(mock)||mock<0||mock>100))return null;
    return {stage:value.stage,skill,date,goal,mock};
  }
  studyPlan(){
    const key=this.studyPlanKey(),resetAt=Number(this.curP()?.progressResetAt)||0;
    if(this._studyPlan?.key===key&&this._studyPlan.resetAt===resetAt)return this._studyPlan;
    let raw=null;
    this._studyStorageError=false;
    try{raw=JSON.parse(localStorage.getItem(key)||'null');}catch(e){this._studyStorageError=true;}
    const plan={key,resetAt,targets:{},results:{}};
    if(raw&&typeof raw==='object'&&resetAt===(raw.resetAt??0)){
      for(const unit of this.curriculumCatalog()){
        const target=this.cleanStudyTarget(unit,raw.targets?.[unit.id]);
        if(target)plan.targets[unit.id]=target;
        const rows=raw.results?.[unit.id];
        if(!Array.isArray(rows))continue;
        const valid=rows.slice(-12).filter(x=>x&&typeof x.ok==='boolean'&&Number.isSafeInteger(x.at)&&x.at>0&&
          this.unitStages(unit).includes(x.stage)).map(x=>({ok:x.ok,stage:x.stage,at:x.at}));
        if(valid.length)plan.results[unit.id]=valid;
      }
    }
    this._studyPlan=plan;
    return plan;
  }
  saveStudyPlan(plan){
    if(plan.key!==this.studyPlanKey())return false;
    try{
      localStorage.setItem(plan.key,JSON.stringify({resetAt:plan.resetAt,targets:plan.targets,results:plan.results}));
      this._studyStorageError=false;return true;
    }catch(e){this._studyStorageError=true;return false;}
  }
  studyPlanAfterReset(raw,full,resetAt){
    // Always read the persisted goals. A cached empty plan can be the
    // result of a previous storage error and must never replace them.
    const old=raw&&!full?JSON.parse(raw):null;
    const current=Number(this.curP()?.progressResetAt)||0;
    const targets=old&&(old.resetAt??0)===current?old.targets:{};
    return JSON.stringify({resetAt,targets:targets||{},results:{}});
  }
  changeStudyTarget(id,value){
    const unit=this.curriculumUnit(id),plan=this.studyPlan();
    if(!this.unitPracticeAvailable(unit))return false;
    if(value===null){delete plan.targets[id];}
    else{
      const fresh=this.cleanStudyTarget(unit,value);
      if(!fresh)return false;
      const old=plan.targets[id];
      if(old?.stage!==fresh.stage||old?.skill!==fresh.skill)delete plan.results[id];
      plan.targets[id]=fresh;
    }
    return this.saveStudyPlan(plan);
  }
  recordStudyResult(grade,id,stage,correct,skill=''){
    const unit=this.curriculumUnit(id);
    if(!this.unitPracticeAvailable(unit)||typeof correct!=='boolean'||unit.grade!==grade)return false;
    const plan=this.studyPlan(),history=plan.results[id]||[],t=plan.targets[id];
    if(t&&(t.stage!==stage||t.skill&&t.skill!==skill))return false;
    plan.results[id]=[...history.slice(-11),{ok:correct,at:Date.now(),stage:this.canonicalUnitStage(unit,stage)}];
    return this.saveStudyPlan(plan);
  }
  recordPlannedPractice(q,first){
    const id=q.unitId,plan=this.studyPlan();
    if(plan.targets[id]||plan.results[id])this.recordStudyResult(q.unitGrade||q.grade,id,q.difficulty,first,q.skill);
  }
  studyRecommendations(grade,{sameGradeOnly=false}={}){
    const now=Date.now(),day=this.studyDay(),today=this.studyDateNumber(day),p=this.curP();
    const plan=this.studyPlan(),reviews=this.unitReviewStats(p),rows=[];
    for(const unit of this.curriculumCatalog()){
      if(sameGradeOnly&&unit.grade!==grade||!this.unitPracticeAvailable(unit))continue;
      const id=unit.id,t=plan.targets[id],practice=reviews[id],stat=p.unitStats?.[id];
      const results=plan.results[id]||[],last=results.at(-1);
      const overdue=!!practice?.dueAt&&practice.dueAt<=now;
      const missed=last&&!last.ok;
      if(unit.grade!==grade&&(!missed&&!overdue||t))continue;
      const normalDue=!!stat&&this.practiceDue(p,id,now);
      const days=t?.date?this.studyDateNumber(t.date)-today:null;
      const exam=days!==null&&days>=0;
      const count=results.length,alone=results.filter(r=>r.ok).length;
      const rate=count?Math.round(100*alone/count):null;
      const recent=count?alone/count:practice?.attempts?practice.independent/practice.attempts:stat?.attempts?stat.confidence:.5;
      const done=!!last&&this.studyDay(new Date(last.at))===day;
      const mockGap=t?.mock!=null&&count<3?Math.max(0,t.goal-t.mock):0;
      const need=!!t&&(rate===null||rate<t.goal);
      const due=overdue||normalDue;
      const availableStage=this.canonicalUnitStage(unit,stat?.level||1);
      const stage=t?.stage||(missed?last.stage:overdue?practice.stage:availableStage);
      // Due work outranks untouched electives. A completed task yields to
      // the next subject. The exam bonus rises as the chosen date approaches.
      const priority=(missed?95:0)+(due?78:0)+(t?45:0)+(need?22:0)+
        (exam?Math.max(8,70-days*3):0)+Math.round(30*(1-recent)+mockGap/3)-
        (done&&!missed?85:0)-(days!==null&&days<0?42:0);
      const reason=missed?'前の演習でつまずいたところ':overdue?'単元別練習で復習する日':normalDue?'復習の予定日':
        exam&&days<=3?'試験直前の確認':mockGap?'外部模試から確認したい範囲':need?'目標に向けた練習':done?'今日は練習済み':
        t?'学校で学んでいる範囲':practice?.attempts||stat?.attempts?'前に学んだ内容を確認':'初めての単元に挑戦';
      rows.push({id,unit,stage,days,exam,priority,rate,count,alone,reason,missed,due,done,target:t,
        reviewLater:practice?.dueAt>now,
        review:overdue&&!t&&!missed,phase:exam?(days<=2?'直前確認':days<=7?'自力で演習':'要点と例題'):''});
    }
    rows.sort((a,b)=>b.priority-a.priority||a.unit.order-b.unit.order);
    const subjects=new Set(),todayRows=[],rest=[];
    for(const row of rows){
      const subject=row.unit.subjectId;
      if(todayRows.length<3&&!subjects.has(subject)&&(!row.done||row.missed||row.due)){
        todayRows.push(row);subjects.add(subject);
      }else rest.push(row);
    }
    return todayRows.concat(rest);
  }
  studyAgenda(rows){
    // Allocate one set per subject each day. Alternate units within a subject,
    // moving a missed or lower-scoring unit earlier when the plan is reopened.
    const today=this.studyDateNumber(this.studyDay()),visits=new Map(),week=[];
    for(let offset=0;offset<7;offset++){
      const subjects=new Set(),sets=[];
      const score=r=>r.priority+(offset&&r.done&&!r.missed?85:0)-200*(visits.get(r.id)||0);
      for(const r of rows.filter(r=>r.exam&&r.days>=offset&&(offset||!r.done||r.missed))
        .sort((a,b)=>score(b)-score(a)||a.days-b.days)){
        if(subjects.has(r.unit.subjectId))continue;
        subjects.add(r.unit.subjectId);
        visits.set(r.id,(visits.get(r.id)||0)+1);
        const left=r.days-offset;
        sets.push({row:r,step:left<=2?'解き直し':left<=7?'自力演習':'要点と例題'});
      }
      if(sets.length)week.push({day:new Date((today+offset)*86400000).toISOString().slice(0,10),sets});
    }
    return week;
  }
  studyQuestions(unit,stage,skill,limit=5){
    if(!skill)return this.unitPracticeSet(unit,stage,limit);
    const items=unit.questions.filter(item=>item.stage===stage&&item.skill===skill);
    return this.shuffle(items).slice(0,Math.min(limit,Math.max(1,items.length-1))).map(item=>({
      ...this.genFor(unit.id,this.curP(),stage,item),sessionRole:'mixed'}));
  }
  get primaryPracticeLimit(){return 3;}
  startPrimaryPractice(row,p,grade){
    const {unit,stage,target}=row;
    if(this.state.screen!=='start'||this.curP()!==p||this.effectiveGrade(p)!==grade||unit.grade!==grade||
      !this.unitPracticeAvailable(unit)||!this.unitStages(unit).includes(stage))return;
    const record=row.due&&!target?this.unitReviewPage(p).profile.units.find(u=>u.id===unit.id):null;
    const check=record?.checks[0];
    const questions=check?.stage===stage&&check.dueAt<=Date.now()?this.unitReviewSet(unit,record,this.primaryPracticeLimit):
      this.studyQuestions(unit,stage,target?.skill,this.primaryPracticeLimit);
    if(!questions.length)return this.openUnitPicker(unit.grade,unit.subjectId,unit.id);
    this.beginUnitSet(unit,stage,questions,null,{fromHome:true});
  }
  openStudyUnit(id,stage,review=false,skill='',example=false){
    const unit=this.curriculumUnit(id);
    if(this.state.screen!=='studio'||!this.unitPracticeAvailable(unit))return false;
    stage=this.canonicalUnitStage(unit,stage);
    if(review){
      if(skill&&!unit.questions.some(item=>item.stage===stage&&item.skill===skill))return false;
      this.setState({screen:'start',studioData:null,studioMode:null,studioGrade:null},()=>{
        if(!this.openUnitReview(id))this.openUnitPicker(unit.grade,unit.subjectId,id);
      });
    }else{
      const questions=this.studyQuestions(unit,stage,skill);
      if(!questions.length)return false;
      this.beginUnitSet(unit,stage,questions,null,{example});
    }
    return true;
  }
""";
}
