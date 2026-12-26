namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchPrimaryReader(string markup)
    {
        // The prompt can contain ruby, diagrams or a passage. Bind the original
        // container so the full hit area uses the same action as the speaker.
        const string action = """data-read-prompt role="{{ primaryReader.role }}" tabindex="{{ primaryReader.tabIndex }}" title="{{ primaryReader.title }}" onclick="{{ primaryReader.onClick }}" """;
        const string question = """class="kt-question-prompt""";
        markup = ReplaceRequiredOccurrences(markup, question, action + question, StringComparison.Ordinal, 5);
        foreach (var text in new[] { "hsStepPrompt", "writtenStepPrompt" })
        {
            var content = ">{{ " + text + " }}</div>";
            markup = ReplaceRequired(markup, content, " " + action + content, StringComparison.Ordinal);
        }
        markup = ReplaceRequired(markup, "      isProfile:sc===",
            "      primaryReader:this.primaryReaderView(sc==='feedback'?fb:figure,sc),\n      isProfile:sc===",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "{{ learningActivity }}", "{{ primaryReader.control }}\n        {{ learningActivity }}", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "{{ calibDifficultyLabel }}</span>",
            "{{ calibDifficultyLabel }}</span>\n        {{ primaryReader.control }}", StringComparison.Ordinal);
        // Muted and upper-grade screens have no reader, including feedback.
        markup = ReplaceRequiredOccurrences(markup, "{{ primaryReader.control }}",
            """<sc-if value="{{ primaryReader }}">{{ primaryReader.control }}</sc-if>""", StringComparison.Ordinal, 3);
        markup = ReplaceRequired(markup, "componentDidMount(){",
            "componentDidMount(){this.mountPrimaryVoice();", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "componentDidUpdate(prevProps,prevState){",
            "componentDidUpdate(prevProps,prevState){this.syncPrimaryVoice();", StringComparison.Ordinal);
        return ReplaceRequired(markup, "componentWillUnmount(){",
            "componentWillUnmount(){this._disposePrimaryVoice?.();this.stopPrimaryVoice();", StringComparison.Ordinal);
    }

    private const string PrimaryPromptScript = """
  releaseReaderFocus(e){
    // Once the learner types an answer, Enter submits it instead of replaying
    // the last clicked prompt. Tab + Enter still activates the reader.
    if(e.target?.closest?.('[data-read-prompt],.kt-primary-reader,.kt-ai-launch'))e.target.blur();
  }
  primaryPromptText(q){
    if(![1,2,3].includes(q?.grade))return '';
    const {topic,subtype}=q;
    // Speak the task alone when hearing the printed target would give away
    // its reading. Never derive speech from choices, answers or diagram data.
    if(topic==='kokugo'){
      if(subtype==='kanji-picture')return 'えに あう かんじを えらぼう。';
      if(subtype==='kanji-choice')return 'ひらがなに あう かんじを えらぼう。';
      return 'かんじを みて、よみかたを えらぼう。';
    }
    if(subtype==='counter')return 'かずと、その あとの じを あわせて、よみかたを えらぼう。';
    if(q.readingTarget||subtype==='reading')return 'じを みて、よみかたを えらぼう。';
    if(topic==='keyboard')return q.kana?'かなを みて、ろーまじで うとう。':'みほんと おなじ きーを おそう。';
    if(topic==='moji'&&subtype!=='kotoba'){
      if(subtype==='alphabet')return 'この もじの よみかたを えらぼう。';
      if(subtype==='romaji')return 'ろーまじを よんで、あう ひらがなを えらぼう。';
      return subtype==='katakana'?'おなじ おとの かたかなを えらぼう。':'おなじ おとの ひらがなを えらぼう。';
    }
    let text=String(this.measurePrompt(q)||this.readingPrompt(q)||q.prompt||'');
    if(topic==='bun'&&text.includes('カタカナに かえると'))return 'かっこの なかの ことばを、かたかなに かえてみよう。';
    if(q.punctuation||subtype==='punctuation'){
      text=text.split('\n')[1]||'ぶんを みて、しるしに あう こたえを えらぼう。';
    }
    if(topic==='dokkai')text=text.replace(/。?\nもんだい：/,'。もんだい。');
    return this.primarySpokenText(q,text);
  }
  primarySpokenText(q,text){
    if(q.topic==='frac')text=text.replace(/(\d+)\/(\d+)/g,'$2ぶんの$1');
    const units=this.measurementUnits();
    return text.replace(/(\d|何)\s*(mm|cm|km|mL|dL|L|m|kg|mg|g)(?![a-zA-Z])/g,
        (_,n,unit)=>(n==='何'?'なん':n)+units[unit])
      .replace(/（\s*）/g,' かっこ ').replace(/□/g,' しかく ')
      .replace(/\(/g,' かっこ ').replace(/\)/g,' かっことじ ')
      .replace(/[＋+]/g,' たす ').replace(/[−－-]/g,' ひく ').replace(/×/g,' かける ')
      .replace(/÷/g,' わる ').replace(/[＝=]/g,' は ').replace(/\s+/g,' ').trim();
  }
  questionVoiceParts(q,text){
    return (q.topic==='eigo'?text.split(/([A-Za-z]+(?:[’' -][A-Za-z]+)*[.!?]?)/):[text])
      .map(value=>value.trim()).filter(value=>/[A-Za-z0-9一-龯ぁ-んァ-ン]/.test(value));
  }
  primaryReading(q,screen){
    if(![1,2,3].includes(q?.grade))return '';
    if(screen==='feedback'){
      // Only after scoring can the assessed reading be spoken. A character
      // in isolation may otherwise be pronounced differently by the device.
      const assessed=this.assessmentFurigana(q);
      let explanation=String(q.explanation||'');
      if(assessed)explanation=explanation.replaceAll('「'+assessed.surface+'」','この じ');
      return this.primarySpokenText(q,explanation);
    }
    if(screen==='calib')return this.primaryPromptText(q);
    if(screen!=='quiz')return '';
    const step=q.mode==='hissan-steps'?q.steps[this.state.hsStep]:
      q.writtenArithmetic?this.writtenArithmeticPlan(q)?.steps[this.state.waStep]:null;
    if(step?.prompt)return this.primarySpokenText(q,step.prompt);
    const prompt=this.primaryPromptText(q);
    const hint=this.state.stallHelp?.text||this.state.retryHint||this.state.hsHint||this.state.waHint;
    if(!hint||q.readingTarget||q.topic==='kokugo'||q.topic==='moji'||q.punctuation)return prompt;
    return prompt+'。ヒント。'+this.primarySpokenText(q,hint);
  }
  primaryReaderCurrent(q,screen){
    const s=this.state;
    if(s.screen!==screen||s.muted)return false;
    if(screen==='calib')return s.calib?.items[s.calib.idx]?.q===q;
    if(screen==='feedback')return s.lastResult?.q===q;
    return screen==='quiz'&&s.session&&this.cur()===q&&!this.introLessonOpen()&&!s.learningTool&&
      !this._aiHint?.open&&!this._tutor;
  }
  mountPrimaryVoice(){
    const sync=()=>this.syncPrimaryVoice(),suspend=()=>this.syncPrimaryVoice(false);
    // Listen on the window without capture. Moving between answer buttons
    // also fires blur on each button, but the question is still visible.
    const events=[[document,'visibilitychange',sync],[window,'focus',sync],[window,'pageshow',sync],
      [window,'blur',suspend],[window,'pagehide',suspend]];
    for(const [target,event,handler] of events)target.addEventListener?.(event,handler);
    this._disposePrimaryVoice=()=>{
      for(const [target,event,handler] of events)target.removeEventListener?.(event,handler);
    };
  }
  primaryAnswerProgress(){
    const s=this.state;
    if(s.screen!=='quiz')return '';
    // Replays are allowed after a miss or partial input. Stop them on the
    // next change to the answer, even when the retry hint stays the same.
    const fields=[s.input,s.typed,s.choiceMiss,s.numMiss,s.typeMiss,s.hsStep,s.hsMistakes,
      s.waStep,s.waMistakes,s.sbStep,s.sbMiss,s.sbMoved,s.usedAiHint];
    return fields.some(Boolean)?fields.join('|'):'';
  }
  syncPrimaryVoice(visible=true){
    const s=this.state,{screen}=s,quiz=screen==='quiz';
    const slot=quiz?s.session:screen==='calib'?s.calib:null;
    const q=quiz?slot&&this.cur():slot?.items[slot.idx]?.q;
    const v=this._primaryVoice,seen=this._primaryShown;
    const eligible=[1,2,3].includes(q?.grade);
    const same=eligible&&seen?.q===q&&seen.screen===screen&&seen.index===slot.idx;
    if(!eligible)this._primaryShown=null;
    if(!v&&(!eligible||same))return;
    const foreground=visible&&(typeof document==='undefined'||(!document.hidden&&document.hasFocus?.()!==false));
    if(v){
      const current=this.primaryReaderCurrent(v.q,v.screen);
      const advanced=eligible&&seen?.q===q&&!same;
      if(!current||advanced||(!foreground&&!v.failed)||v.progress!==this.primaryAnswerProgress()||
        v.text!==this.primaryReading(v.q,v.screen)){
        this.stopPrimaryVoice();
        if(current)this.setState({});
      }
    }
    if(!eligible||same||!foreground||!this.primaryReaderCurrent(q,screen))return;
    // Claim the display before playback can synchronously fail or re-render.
    // A retry, a hint or a manual stop must never trigger a second request.
    this._primaryShown={q,screen,index:slot.idx};
    if(!this._primaryVoice&&!this.primaryAnswerProgress())this.playPrimaryVoice(q,screen);
  }
  stopPrimaryVoice(){
    const request=this._primaryVoice;
    if(!request)return;
    this._primaryVoice=null;
    clearTimeout(request.timer);
    if(!request.failed)this.stopDrillSpeech();
  }
  playPrimaryVoice(q,screen){
    if(!this.primaryReaderCurrent(q,screen))return;
    const text=this.primaryReading(q,screen);
    if(!text)return;
    const active=this._primaryVoice;
    this.stopPrimaryVoice();
    if(active&&!active.failed&&active.q===q&&active.screen===screen){this.setState({});return;}
    const request=this._primaryVoice={q,screen,text,progress:this.primaryAnswerProgress()};
    const finish=ok=>{
      if(this._primaryVoice!==request)return;
      clearTimeout(request.timer);
      if(ok===false)request.failed=true;
      else this._primaryVoice=null;
      this.setState({});
    };
    request.timer=setTimeout(()=>{
      if(this._primaryVoice!==request)return;
      finish(false);
      this.stopDrillSpeech();
    },45000);
    const parts=this.questionVoiceParts(q,text);
    let i=0;
    const next=ok=>{
      if(this._primaryVoice!==request||request.failed)return;
      if(!ok||i===parts.length){finish(ok);return;}
      const part=parts[i++];
      if(!this.drillSpeak(part,next,q.topic==='eigo'&&/^[A-Za-z]/.test(part),false,'lesson'))finish(false);
    };
    next(true);
    this.setState({});
  }
  primaryReaderView(q,screen){
    if(![1,2,3].includes(q?.grade)||!this.primaryReaderCurrent(q,screen))return null;
    const e=React.createElement,voice=this._primaryVoice;
    const current=voice?.q===q&&voice.screen===screen&&voice.text===this.primaryReading(q,screen);
    const playing=current&&!voice.failed;
    const label=(typeof window!=='undefined'&&window.__kidsTrainingHost?.aiSpeech?'AIの こえで ':'')+
      (screen==='feedback'?'せつめいを きく':'きく');
    const onClick=()=>this.playPrimaryVoice(q,screen);
    const control=e('span',{className:'kt-primary-reader'},
      e('button',{className:'kt-speech-button',type:'button',onClick},playing?'■ とめる':'🔊 '+label),
      current&&voice.failed?e('small',{role:'status'},'おとが でないよ。もじで みてね。'):null);
    return {role:'button',tabIndex:0,title:playing?'とめる':'もんだいを きく',onClick,control};
  }
""";
}
