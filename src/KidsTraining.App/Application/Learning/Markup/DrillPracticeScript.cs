namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // A short set is a transient view of an open stage. Its indices and correction
    // queue belong to the set. The saved stage, including any pending なおし, owns
    // the real cursor, difficulty and log and must never see those indices.
    private static string BuildDrillPracticeScript()
    {
        return """
  selectDrillPractice(practice){
    if(this.state.screen!=='drill-mode')return;
    this.sfx('tap');this.setState({drillPracticeChoice:practice});
  }
  startDrillMode(id,mode){
    if(this.state.screen!=='drill-mode')return;
    if(this.state.drillPracticeChoice)this.startDrillPractice(id,this.state.drillStageChoice,mode);
    else this.startDrill(id,false,mode,this.state.drillStageChoice);
  }
  drillPracticeRows(course,stage,record){
    const range=this.drillStageRange(course,stage),bank=this.drillBank(course.id);
    const log=this.readDrillLog(),open=new Set(log.open[course.id]||[]);
    // Older logs contain question/answer pairs, not positions. Match both so
    // 七 (しち / なな) and 十 (じゅう / とお) keep their own practice priority.
    const previous=log.runs.slice().reverse().find(r=>r.course===course.id&&r.stage===stage);
    const key=(text,answer)=>text+'|'+answer;
    const missed=new Set(previous?previous.missed.map(m=>key(m.q,m.a)):[]);
    const retired=new Set(this.drillRetiredIndexes(record.opts,record.stages[stage].runs,range.from,range.to));
    // Current misses, last run, each option count (2..6), then retired facts.
    const bands=Array.from({length:8},()=>[]);
    for(const q of this.shuffle(bank.slice(range.from,range.to))){
      const priority=retired.has(q.no-1)?7:open.has(q.no-1)?0:missed.has(key(q.text,q.ans))?1:this.drillOptionCount(record,q);
      bands[priority].push(q);
    }
    // Prefer different results within each band. Nine consecutive division
    // facts can have the same quotient, and the bank repeats some hard facts.
    const chosen=[],seen=new Set(),answers=new Set();
    const take=q=>{if(chosen.length<5){chosen.push(q);answers.add(q.ans);}};
    for(const band of bands){
      if(chosen.length===5)break;
      const extra=[];
      for(const q of band){
        const k=key(q.text,q.ans);
        if(seen.has(k))continue;
        seen.add(k);
        if(answers.has(q.ans))extra.push(q);else take(q);
      }
      extra.forEach(take);
    }
    return chosen;
  }
  startDrillPractice(id,stage,mode,retry){
    const course=this.drillCourse(id);
    if(!course||!Number.isInteger(stage)||stage<0||stage>=this.drillStageCount(course))return;
    const record=this.readDrillProgress()[id];
    if(!this.drillStageOpen(record,stage))return;
    if(course.format)mode=this.drillLanguageAnswerMode(course,mode);
    const practice=retry&&retry.length?this.shuffle(retry.slice()):this.drillPracticeRows(course,stage,record);
    if(!practice.length)return;
    const choiceSeed=this.rand(1,2147483646);
    const drill={
      id:id,stage:stage,from:0,to:practice.length,reflect:this.drillReviewPace(true),practice:practice,review:[],answerMode:mode,scene:this.nextDrillScene(),
      choiceSeed:choiceSeed,choiceOrder:this.drillChoiceOrder(practice.length,choiceSeed),
      idx:0,miss:0,copyMiss:0,mark:'',hint:'',revealed:false,streak:0,perfect:0,mistakes:0,
      again:[],counted:false,done:false,echo:null,opts:record.opts,skip:[]
    };
    drill.count=this.drillOptionCount(drill,practice[0]);
    this.clearDrillEcho();
    this.sfx('select');
    this.setState({screen:'drill',drillCourseChoice:'',drillPracticeChoice:false,input:'',drill:drill,drillSound:''},()=>this.drillAutoVoice());
  }
  drillPracticeHint(){
    const d=this.state.drill;
    if(!d||!d.practice||d.done||d.echo||d.miss||d.hint)return;
    this.sfx('tap');
    const q=this.drillPresentedQuestion(d,this.drillQuestion());
    const hint=this.drillLetterQuestion(q)?this.drillLetterRetry(d,q,this.state.input):q.hint;
    this.setState({drill:Object.assign({},d,{hint,helped:true})});
  }
""";
    }
}
