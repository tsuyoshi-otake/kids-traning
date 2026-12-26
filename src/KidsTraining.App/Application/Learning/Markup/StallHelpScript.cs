namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Keeps a question moving when no answer comes: a hint, then a smaller step,
    // then the answer with its explanation. Works without the optional AI bridge.
    // This clock is separate from answerMs, which reports read as answering time.
    private const string StallHelpScript = """
  stallQuestion(){
    const {screen,session}=this.state;
    return screen==='quiz'&&this._terminalQuestionToken!==this.currentQuestionToken()?session?.questions?.[session.idx]:null;
  }
  clearStall(){
    clearTimeout(this._stall?.timer);
    this._stall=null;
  }
  // Only the first hint may appear without any activity. Later help counts at
  // most fifteen seconds after each movement, so being away reveals nothing.
  stallElapsed(c,now){
    const open=c.since===null?0:Math.max(0,now-c.since);
    return c.elapsed+(c.step?Math.min(open,15000):open);
  }
  stallWait(c){
    const reading=2*Math.max(this.usualAnswerMs(c.question),this.expectedAnswerMs(c.question));
    // The text has been read once help was shown or an answer was tried.
    return this.clamp(reading,30000,c.step||c.tried?60000:300000);
  }
  syncStall(foreground=this.pageInFront(),activity=false,now=performance.now()){
    const q=this.stallQuestion(),S=this.state;
    if(!q){this.clearStall();return;}
    const moved=[S.hsStep,S.waStep,S.sbStep,S.typed].join('|');
    const missed=[S.numMiss,S.choiceMiss,S.typeMiss,S.hsMistakes,S.waMistakes,S.sbMiss].join('|');
    const input=[S.input,S.sbBoard].join('|');
    let c=this._stall;
    if(c?.question!==q){
      this.clearStall();
      c=this._stall={question:q,step:S.stallHelp?.step||0,tried:false,elapsed:0,since:null,timer:null,moved,missed,input};
    }else if(c.moved!==moved||c.missed!==missed||c.input!==input){
      // Help for a finished step is out of date. After a miss, the retry hint
      // about that answer replaces the general one.
      const next=c.moved!==moved,retry=c.missed!==missed;
      Object.assign(c,{moved,missed,input,tried:true,elapsed:0,since:null});
      if(next)c.step=0;
      activity=true;
      if(S.stallHelp&&(next||retry&&S.stallHelp.text))
        this.setState({stallHelp:next?null:{...S.stallHelp,text:''}});
    }
    if(!foreground||this.introLessonOpen()||S.learningTool||S.speakingEnglish||this._tutor||this._aiHint?.open||
      this._primaryVoice&&!this._primaryVoice.failed){
      c.elapsed=this.stallElapsed(c,now);
      c.since=null;
      clearTimeout(c.timer);
      c.timer=null;
      return;
    }
    if(activity||c.since===null&&!c.step){
      c.elapsed=this.stallElapsed(c,now);
      c.since=now;
    }
    if(c.since===null)return;
    const left=this.stallWait(c)-this.stallElapsed(c,now);
    if(left<=0){this.advanceStall();return;}
    // Without new activity this deadline cannot be reached. Do not poll for it.
    if(c.timer||c.step&&left>15000-(now-c.since))return;
    c.timer=setTimeout(()=>{
      c.timer=null;
      if(this._stall===c)this.syncStall();
    },left);
  }
  noteStallActivity(now=performance.now()){
    const c=this._stall;
    if(c?.step&&(c.since===null||now-c.since>=250))this.syncStall(undefined,true,now);
  }
  advanceStall(){
    const c=this._stall,q=c?.question;
    if(!q||q!==this.stallQuestion())return;
    clearTimeout(c.timer);
    if(c.step>=2){this.clearStall();this.revealAnswer();return;}
    Object.assign(c,{step:c.step+1,elapsed:0,since:null,timer:null});
    // The shared flag means "solved with help", whichever help was shown.
    this.setState({usedAiHint:true,...this.stallSupport(q,c.step)});
  }
  stallSupport(q,step){
    const S=this.state,stallHelp={step,text:this.stallHint(q,step)};
    if(step===1)return {stallHelp};
    const two=(list,answer)=>{
      // Keep the order already on screen. Taking the first distractor would
      // put the answer second in three out of four shuffled questions.
      const others=list.filter(value=>String(value)!==String(answer));
      const other=others[this.rand(0,others.length-1)];
      return list.filter(value=>String(value)===String(answer)||value===other);
    };
    const written=this.writtenArithmeticPlan(q)?.steps[Number(S.waStep)||0];
    if(written)return {stallHelp,waStepChoices:two(S.waStepChoices||this.writtenStepChoices(written),written.expect)};
    if(q.mode==='hissan-steps'){
      const {expect}=q.steps[S.hsStep];
      return {stallHelp,hsStepChoices:two(S.hsStepChoices||this.numChoicesFor(expect),expect)};
    }
    if(q.mode==='num')return {stallHelp,numChoices:two(S.numChoices||this.numChoicesFor(q.answer),q.answer)};
    if(q.mode==='choices'&&q.choices.length>2)stallHelp.keep=two(q.choices,q.answer);
    return {stallHelp};
  }
  restoreStallHelp(saved,next){
    if(next.screen!=='quiz'||!next.usedAiHint||![1,2].includes(saved?.step))return null;
    const q=next.session.questions[next.session.idx],step=saved.step;
    // Recreate the guidance from the active step. Only retain a reduced pair
    // if it still belongs to the question and includes the correct answer.
    const help={step,text:this.stallHint(q,step,next)};
    if(step===2&&q.mode==='choices'&&q.choices?.length>2&&!this.writtenArithmeticPlan(q)){
      if(!Array.isArray(saved.keep)||saved.keep.length!==2)return null;
      const keep=q.choices.filter(value=>saved.keep.includes(value));
      if(keep.length!==2||!keep.some(value=>String(value)===String(q.answer)))return null;
      help.keep=keep;
    }
    return help;
  }
  stallNotice(q,notice){
    const base=notice?this.gradeText(q?.grade,notice):null,help=this.state.stallHelp;
    if(!q||!help)return base;
    const e=React.createElement,senior=q.grade>=7;
    const label=help.step===1?(senior?'次のヒント':'もう 1つ ヒント'):senior?'解答と解説を見る':'こたえと わけを みる';
    const onClick=event=>{
      if(this.stallQuestion()!==q||this.state.stallHelp!==help||this.activeQuizTap())return;
      if(help.step===1)this.rememberQuizTap(event,this.state.session.idx);
      this.advanceStall();
    };
    return e('span',{className:'kt-stall-help'},
      help.text?e('span',null,'💡 ',this.gradeText(q.grade,help.text)):null,
      base?e('span',null,base):null,
      e('button',{type:'button',onClick},label));
  }
""";

    private const string StallHelpStyles = """
<style id="kt-stall-help">
.kt-stall-help{display:flex;flex-wrap:wrap;align-items:center;justify-content:center;gap:6px 14px;}
.kt-stall-help button{min-height:44px;padding:4px 16px;border:2px solid #9a7400;border-radius:14px;background:#fff;color:#6b5000;font:inherit;cursor:pointer;}
.kt-stall-help button:focus-visible{outline:3px solid #265ed7;outline-offset:2px;}
</style>
""";
}
