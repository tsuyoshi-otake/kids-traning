namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillVoiceScript() => """
  // Prompt playback has no scoring authority. The echo after a submitted
  // answer is the only speech that may advance a question.
  drillAutoVoice(){
    const d=this.state.drill;
    if(!d||d.done||d.echo)return;
    if(this.state.muted){this.drillSawText();return;}
    const q=this.drillQuestion();
    if(q&&q.speech)this.drillPlayPrompt(false);
  }
  drillPlayPrompt(slow,extra){
    const d=this.state.drill;
    if(!d||d.done||d.echo||this.state.muted)return;
    const q=this.drillQuestion();
    if(!q||!q.speech)return;
    this.drillPlayClip(q,extra||q.speech,q.kind!=='typing'||!!q.spokenAnswer,slow);
  }
  drillPromptAction(d,q){
    if(!q||d.done||d.echo||d.revealed||this.state.muted)return null;
    // Read only the question. The answer echo owns its own playback and
    // cursor. A tap from a previous card must never stop or replace it.
    const playing=this.state.drillSound==='playing';
    return {role:'button',tabIndex:0,title:playing?'とめる':'もんだいを きく',onClick:()=>{
      if(this.state.screen!=='drill'||this.state.drill!==d||d.echo||d.revealed||
        this.drillQuestion()!==q||this.state.muted)return;
      if(this.state.drillSound==='playing'){
        this.stopDrillSpeech();
        this.setState({drillSound:''});
        return;
      }
      if(q.speech){this.drillPlayPrompt(false);return;}
      let text;
      if(q.kind==='num')text=q.kuku?.cue||this.primarySpokenText(q,q.text);
      if(q.kind==='japanese')text=this.primarySpokenText(q,q.text+'。'+q.ask);
      if(q.kind==='pick')text=d.answerMode==='writing'?'あう かんじを えらぼう。':
        (q.kanjiWord?'ことばの よみかた':this.drillReadingLabel(q))+'を えらぼう。';
      if(text)this.drillPlayClip(q,text,false,false);
    }};
  }
  // Reading a completed answer has no effect on the listening evidence.
  drillPlayClip(q,text,english,slow,echo){
    if(!q||this.state.muted||this.state.screen!=='drill'||this.drillQuestion()!==q||
       (this.state.drill?.echo||null)!==(echo||null))return;
    this.stopDrillSpeech();
    const finish=success=>{
      if(this._drillPromptTimer){clearTimeout(this._drillPromptTimer);this._drillPromptTimer=null;}
      if(success===null||this.state.screen!=='drill'||(this.state.drill?.echo||null)!==(echo||null)||this.drillQuestion()!==q)return;
      if(!success&&!echo)this.drillSawText();
      this.setState({drillSound:success?'':'unavailable'});
    };
    const started=this.drillSpeak(text,finish,english,slow,!!q.kuku||(!q.speech&&!echo));
    if(!started){finish(false);return;}
    if(!this._drillSpeechActive)return;
    this.setState({drillSound:'playing'});
    const token=this._drillSpeechToken;
    this._drillPromptTimer=setTimeout(()=>{
      if(token!==this._drillSpeechToken||!this._drillSpeechActive)return;
      this.stopDrillSpeech();finish(false);
    },slow?14000:10000);
  }
  drillVoiceView(d,q){
    const muted=!!this.state.muted,failed=this.state.drillSound==='unavailable';
    const fallback=muted||failed,listen=!!q.audioOnly;
    return {playing:this.state.drillSound==='playing'?'true':'false',active:!!q.speech&&!d.echo,notice:muted?'おとは オフだよ。みぎうえの スピーカーで オンに できるよ。':
      failed?'おとが でないよ。もじで やってみよう。':'',
      showNotice:fallback,showButtons:!muted,showSample:!!q.sample&&(d.revealed||!!d.hint),
      onPlay:()=>this.drillPlayPrompt(false),onSlow:()=>this.drillPlayPrompt(true),
      onSample:()=>this.drillPlayPrompt(false,q.sample),
      prompt:listen&&!fallback&&!d.revealed&&!d.echo?'🎧':q.text,
      ask:listen&&fallback?(q.fallbackAsk||'もじに あう えは どれ？'):q.ask};
  }
""";
}
