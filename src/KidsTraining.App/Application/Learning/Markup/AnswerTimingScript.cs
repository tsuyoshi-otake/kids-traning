namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Use elapsed foreground time, never the gap between two history entries.
    // Only elapsed milliseconds are persisted. No input or focus history leaves the page.
    private const string AnswerTimingScript = """
  mountAnswerTiming(){
    const sync=()=>this.syncAnswerTiming();
    const suspend=()=>this.syncAnswerTiming(false);
    const activity=()=>{if(this.state.screen==='quiz')this.syncAnswerTiming(true,true);};
    // Moving the pointer shows that someone is there, not that they answered.
    const present=()=>this.noteStallActivity();
    const bindings=[
      [document,'visibilitychange',sync],[window,'focus',sync],[window,'blur',suspend],
      [window,'pagehide',suspend],[window,'pageshow',sync],
      [document,'pointerdown',activity],[document,'keydown',activity],[document,'pointermove',present]
    ];
    // Capture activity inside dialogs, but only suspend on window blur.
    // Disabling the send button also blurs it while a tutor reply is pending.
    for(const [target,event,listener] of bindings)target.addEventListener?.(event,listener,target===document);
    this._disposeAnswerTiming=()=>{
      for(const [target,event,listener] of bindings)target.removeEventListener?.(event,listener,target===document);
      this._answerClock=null;
      this.clearStall();
    };
  }
  pageInFront(){
    return typeof document==='undefined'||(!document.hidden&&document.hasFocus?.()!==false);
  }
  syncAnswerTiming(foreground=this.pageInFront(),activity=false,now=performance.now()){
    this.syncStall(foreground,activity,now);
    const s=this.state.session;
    // Unit practice still writes no timing history. Its on-screen clock is
    // needed only when the parent has enabled the optional hint button.
    const q=this.state.screen==='quiz'&&(!s?.unitPractice||this.aiHintBridge())?s?.questions?.[s.idx]:null;
    if(!q){this._answerClock=null;this.syncAiHint(null,false,now);return;}
    if(this._answerClock?.question!==q)this.restoreAnswerTiming(q,0);
    const clock=this._answerClock;
    if(clock.finished)return;
    const visible=foreground&&!this.introLessonOpen();
    if(clock.since!==null&&(!visible||activity)){
      clock.elapsed=this.answerElapsedMs(q,now);
      clock.since=null;
    }
    if(visible&&clock.since===null)clock.since=now;
    this.syncAiHint(q,visible,now);
  }
  restoreAnswerTiming(question,elapsed,firstChoiceMs){
    const valid=Number.isSafeInteger(elapsed)&&elapsed>=0&&elapsed<=86400000;
    this._answerClock=question?{question,elapsed:valid?elapsed:0,since:null,finished:false}:null;
    if(question&&valid&&Number.isSafeInteger(firstChoiceMs)&&firstChoiceMs>0&&firstChoiceMs<=elapsed){
      this._answerClock.firstChoiceMs=firstChoiceMs;
    }
  }
  timeFirstChoice(q){
    if(this.state.choiceMiss||this.state.session?.unitPractice||this.state.usedAiHint)return;
    const elapsed=this.answerElapsedMs(q);
    if(elapsed>0)this._answerClock.firstChoiceMs=elapsed;
  }
  firstChoiceTime(q){
    return this._answerClock?.question===q?this._answerClock?.firstChoiceMs:undefined;
  }
  answerElapsedMs(question,now=performance.now()){
    const clock=this._answerClock;
    if(!clock||clock.question!==question||clock.finished)return undefined;
    const segment=clock.since===null?0:this.clamp(now-clock.since,0,120000);
    return Math.min(86400000,Math.round(clock.elapsed+segment));
  }
  finishAnswerTiming(question,now=performance.now()){
    const elapsed=this.answerElapsedMs(question,now);
    if(elapsed!==undefined)this._answerClock.finished=true;
    return elapsed;
  }
""";
}
