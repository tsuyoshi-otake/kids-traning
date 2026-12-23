namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchAiHints(string markup)
    {
        markup = ReplaceRequired(markup, "componentWillUnmount(){",
            "componentWillUnmount(){this.retireAiHint();this.stopTutor();", StringComparison.Ordinal);
        return ReplaceRequired(markup, "<style id=\"kt-data-figures\">",
            AiHintStyles + "\n" + TutorStyles + "\n" + StallHelpStyles + "\n<style id=\"kt-data-figures\">", StringComparison.Ordinal);
    }

    private const string AiHintScript = """
  aiHintCurrent(q){
    return this.state.screen==='quiz'&&this.state.session&&this.cur()===q&&!this.introLessonOpen();
  }
  aiHintBridge(){
    return typeof window!=='undefined'&&window.__kidsTrainingHost?.aiHints===true&&window.chrome?.webview;
  }
  // Only the optional microphone waits for a mistake or a minute in the foreground.
  syncAiHint(q,visible,now){
    if(this._tutor)this.syncTutor(q,visible);
    if(this._aiHint&&this._aiHint.q!==q)this.retireAiHint();
    if(!visible&&this._aiHint?.listening){
      const h=this._aiHint;
      h.listening=false;
      h.status='unheard';
      h.disconnect(true);
      this.setState({});
    }
    if(this._aiCache?.q!==q)this._aiCache=null;
    if(this._voiceQuestionDue!==q)this._voiceQuestionDue=null;
    if(this._aiAlarm&&(!visible||this._aiAlarm.q!==q)){
      clearTimeout(this._aiAlarm.timer);
      this._aiAlarm=null;
    }
    if(!q||!visible||this._aiAlarm||this._voiceQuestionDue===q||this._tutor||
        !this.aiHintBridge()||window.__kidsTrainingHost.voiceQuestions!==true)return;
    const remaining=60000-this.answerElapsedMs(q,now);
    if(remaining<=0){
      this._voiceQuestionDue=q;
      this.setState({});
      return;
    }
    const alarm=this._aiAlarm={q};
    alarm.timer=setTimeout(()=>{
      if(this._aiAlarm!==alarm)return;
      this._aiAlarm=null;
      this.syncAnswerTiming();
    },remaining);
  }
  retireAiHint(){
    if(this._aiAlarm)clearTimeout(this._aiAlarm.timer);
    this._aiAlarm=null;
    const h=this._aiHint;
    if(!h)return;
    this._aiHint=null;
    if(h.reading)this.stopDrillSpeech();
    if(h.status==='waiting')h.disconnect(true);
  }
  // The answer stays in the lesson. Reject hints that quote it, including
  // alternate spacing or full-width digits, before displaying or speaking them.
  usableAiHint(q,data){
    const fold=value=>q.isClock?this.clockReadingText(value):String(value??'').normalize('NFKC').toLowerCase().replace(/\s/g,'');
    const answer=fold(q.answer);
    return [data.notice,data.step].every(text=>{
      if(typeof text!=='string'||!text.trim()||text.length>90)return false;
      const value=fold(text);
      if(/答えは|こたえは|正解は|せいかいは|https?:|[<>=@]/.test(value))return false;
      if(/^\d+$/.test(answer)){
        const numbers=value.match(/\d+/g)||[];
        if(!numbers.includes(answer))return true;
        // 12 − 4 − 4 has 4 in the problem itself. It is valid to say
        // "4こずつ", but not to give the result as a standalone number.
        return (fold(q.prompt).match(/\d+/g)||[]).includes(answer)&&
          value!==answer&&!value.includes('は'+answer)&&!value.endsWith(answer+'だよ。');
      }
      return !answer||!value.includes(answer);
    });
  }
  // Hints and tutor turns share a single id sequence and cancellation protocol.
  // Unsubscribe before delivering a reply, even if the bridge answers inline.
  hintRequest(bridge,payload,finish){
    const prefix='kidsTraining.hint:',id=this._aiHintId=(this._aiHintId||0)+1;
    let active=true;
    const disconnect=cancel=>{
      if(!active)return;
      active=false;
      clearTimeout(timer);
      bridge.removeEventListener('message',receive);
      if(cancel)try{bridge.postMessage(prefix+'cancel');}catch(e){/* host detached */}
    };
    const receive=event=>{
      if(!active||typeof event.data!=='string'||!event.data.startsWith(prefix))return;
      let data;
      try{data=JSON.parse(event.data.slice(prefix.length));}catch(e){return;}
      if(data?.id!==id)return;
      disconnect(false);
      finish(data);
    };
    const timer=setTimeout(()=>{
      disconnect(true);
      finish({status:payload.Listen?'unheard':'offline'});
    },payload.Listen?15000:30000);
    bridge.addEventListener('message',receive);
    try{bridge.postMessage(prefix+JSON.stringify({Id:id,...payload}));}
    catch(e){if(active){disconnect(false);finish({status:'offline'});}}
    return {id,disconnect};
  }
  openAiHint(q,bridge,mode='hint',question){
    if(!this.aiHintCurrent(q)||this.state.learningTool||this._tutor)return;
    this.stopPrimaryVoice();
    this.stopEnglishSpeech();
    const old=this._aiHint;
    if(old?.q===q&&(old.status==='waiting'||(mode==='hint'&&old.status==='ok'))){
      old.open=true;
      this.setState(old.status==='ok'?{usedAiHint:true}:{});
      return;
    }
    this.retireAiHint();
    const listening=mode==='listen';
    if(this._aiCache?.q!==q)this._aiCache={q,hints:new Map()};
    const cached=!listening&&this._aiCache.hints.get(question);
    if(cached){
      this._aiHint={q,open:true,status:'ok',...cached};
      this.setState({usedAiHint:true});
      return;
    }
    const h=this._aiHint={q,status:'waiting',open:true,listening};
    const finish=data=>{
      if(this._aiHint!==h||h.status!=='waiting')return;
      if(!this.aiHintCurrent(q)){this._aiHint=null;return;}
      h.listening=false;
      if(listening&&data.status==='confirm'&&data.notice){
        h.status='confirm';
        h.question=data.notice;
      }else if(!listening&&data.status==='ok'&&this.usableAiHint(q,data)){
        h.notice=data.notice;
        h.step=data.step;
        h.status='ok';
        h.source=data.source;
        this._aiCache.hints.set(question,{notice:h.notice,step:h.step,source:h.source});
        if(this._aiCache.hints.size>4)this._aiCache.hints.delete(this._aiCache.hints.keys().next().value);
      }else{
        h.status=['settings','busy','limited','offline','unheard','private','long'].includes(data.status)?data.status:'unavailable';
        if(h.open&&question)h.question=question;
      }
      this.setState(h.status==='ok'&&h.open?{usedAiHint:true}:{});
    };
    const payload=listening?{Listen:true}:{Grade:q.grade,Prompt:q.prompt,Question:question};
    Object.assign(h,this.hintRequest(bridge,payload,finish));
    this.setState({});
  }
  hintSource(source){
    if(typeof source!=='string'||!source.startsWith('https://'))return null;
    let url;
    try{url=new URL(source);}catch{return null;}
    if(url.username||url.password||url.port)return null;
    return React.createElement('a',{href:url.href,target:'_blank',rel:'noopener noreferrer',className:'kt-hint-source'},
      '出典　'+url.hostname);
  }
  aiHintView(q,mistakes){
    const bridge=this.aiHintBridge();
    if(!bridge||typeof q.prompt!=='string'||!q.prompt.trim()||q.prompt.length>1200||
        !Number.isInteger(q.grade)||!this.aiHintCurrent(q))return null;
    const offerTutor=this.tutorAvailable(q);
    const e=React.createElement,h=this._aiHint?.q===q?this._aiHint:null;
    const button=(label,props)=>e('button',{type:'button',...props},label);
    const keyboard=ev=>{if(ev.key==='Enter'||ev.key===' ')ev.stopPropagation();};
    const speak=()=>this.openAiHint(q,bridge,'listen');
    const hints=button(h?.status==='waiting'?'まってね…':'💡 AI ヒント',{
      className:'kt-ai-launch','aria-haspopup':'dialog',onKeyDown:keyboard,
      onClick:()=>this.openAiHint(q,bridge)});
    const mic=window.__kidsTrainingHost.voiceQuestions===true&&(mistakes>0||this._voiceQuestionDue===q);
    const tutorButton=()=>offerTutor&&button('せんせいと とく',{
      className:'kt-ai-launch kt-tutor-open','aria-haspopup':'dialog',onKeyDown:keyboard,
      disabled:h?.status==='waiting',onClick:()=>this.startTutor(q)});
    const launch=e(React.Fragment,null,tutorButton(),hints,mic?button('🎤 しつもん',{
      className:'kt-ai-launch kt-ai-mic','aria-haspopup':'dialog',onKeyDown:keyboard,
      disabled:h?.status==='waiting',onClick:speak}):null);
    if(this._tutor?.q===q)return e(React.Fragment,null,launch,this.tutorView(this._tutor));
    if(!h?.open)return launch;
    const close=ev=>{
      if(this._aiHint!==h)return;
      h.open=false;
      if(h.listening||h.question!==undefined)this.retireAiHint();
      if(h.reading){this.stopDrillSpeech();h.reading=false;}
      const dialog=ev.currentTarget.closest('dialog');
      if(dialog?.open)dialog.close();
      this.setState({});
    };
    const read=()=>{
      if(this._aiHint!==h||!h.open)return;
      if(h.reading){this.stopDrillSpeech();h.reading=false;}
      else{
        h.readFailed=false;
        const done=ok=>{
          if(this._aiHint!==h||!h.open)return;
          h.reading=false;h.readFailed=!ok;this.setState({});
        };
        h.reading=true;
        if(!this.drillSpeak(this.primarySpokenText(q,h.more?h.step:h.notice),done,false,false,'lesson'))done(false);
      }
      this.setState({});
    };
    const more=()=>{
      if(this._aiHint!==h||!h.open)return;
      if(h.reading)this.stopDrillSpeech();
      h.more=true;h.reading=false;h.readFailed=false;this.setState({});
    };
    const status={
      waiting:h.listening?'いま きいているよ。どこで こまったか、じぶんの ことばで はなしてね。':'ヒントを かんがえているよ。もんだいに もどっても いいよ。',
      confirm:'この しつもんで いいかな？',
      unheard:'よく きこえなかったよ。いいなおすか、ここに かいてね。',
      private:'まだ おくっていないよ。なまえや でんわばんごうを けしてね。',
      long:'もう すこし みじかく きいてね。',
      settings:'おうちの ひとに「OpenAI の せってい」を みてもらおう。',
      limited:'いまは おやすみ中だよ。じかんを おいて ためしてね。',
      busy:'いまは ほかの ヒントを つくっているよ。',
      offline:'いまは つながらないよ。あとで また ためしてね。',
      unavailable:'この もんだいの ヒントは うまく つくれなかったよ。'
    };
    const ready=h.status==='ok';
    const editing=mic&&(['confirm','unheard','long','private'].includes(h.status)||h.question!==undefined);
    const draft=(h.question||'').trim();
    const ask=()=>{
      const text=h.question?.trim();
      if(h.open&&this._aiHint===h&&text&&text.length<=400)this.openAiHint(q,bridge,'ask',text);
    };
    const editor=editing?e('div',{className:'kt-ai-card'},
      e('label',{htmlFor:'kt-ai-question',role:'status'},status[h.status]),
      e('textarea',{id:'kt-ai-question',value:h.question||'',rows:3,maxLength:400,
        autoComplete:'off',spellCheck:false,placeholder:'ききたい ことを かいても いいよ',
        'aria-describedby':'kt-ai-privacy',onChange:event=>{
          if(this._aiHint!==h||!h.open)return;
          h.question=event.target.value;
          if(h.status!=='confirm')h.status='confirm';
          this.setState({});
        }}),
      e('small',{id:'kt-ai-privacy'},'ここに かいた ぶんを AIに おくるよ。なまえや じゅうしょは かかないでね。')):null;
    const dialog=e('dialog',{className:'kt-tool kt-ai-dialog','aria-labelledby':'kt-ai-title',
      ref:node=>{if(node&&!node.open)node.showModal();},onCancel:close,onKeyDown:ev=>ev.stopPropagation()},
      e('div',{className:'kt-tool-heading'},e('h2',{id:'kt-ai-title'},'💡 AI ヒント'),
        button('×',{'aria-label':'とじる',onClick:close})),
      editor||e('div',{className:'kt-ai-card',role:'status','aria-atomic':true},
        ready?e('strong',null,h.more?'② つぎに やってみよう':'① ここに ちゅうもく'):null,
        e('div',null,ready?this.gradeText(q.grade,h.more?h.step:h.notice):status[h.status]),
        ready?this.hintSource(h.source):null,
        h.readFailed?e('small',null,'おとが でないよ。もじで みてね。'):null),
      e('div',{className:'kt-tool-actions'},
        ready&&!this.state.muted?button(h.reading?'■ とめる':window.__kidsTrainingHost.aiSpeech?'🔊 AIの こえで きく':'🔊 きく',{onClick:read}):null,
        editing?button('AIに きく',{className:'kt-ai-send',disabled:!draft||draft.length>400||h.status==='private',onClick:ask}):null,
        mic&&h.status!=='waiting'?button(ready?'🎤 しつもん':'🎤 いいなおす',{onClick:speak}):null,
        h.status==='unheard'?button('ヒントを みる',{onClick:()=>this.openAiHint(q,bridge)}):null,
        ready&&!h.more?button('もうひとつ みる',{onClick:more}):null,
        ready?tutorButton():null,
        button('もんだいに もどる',{className:'kt-tool-back',onClick:close})),
      e('small',null,'AIも まちがうことが あるよ。もんだいと くらべてね。'));
    return e(React.Fragment,null,launch,dialog);
  }
""";

    private const string AiHintStyles = """
<style id="kt-ai-hints">
  .kt-hint-source{display:block;padding:6px 0;color:#114d83;text-decoration:underline;font-size:17px;font-weight:700;overflow-wrap:anywhere}
  .kt-ai-launch{
    flex:none;min-height:42px;padding:5px 15px;border:2px solid #ca7a16;border-radius:16px;
    box-shadow:0 3px #be6b13;background:#fff3c4;color:#653509;cursor:pointer;
    font:inherit;font-size:18px;font-weight:900;white-space:nowrap;line-height:1.3;
  }
  .kt-ai-launch:hover{background:#ffe896}
  .kt-ai-mic{color:#155053;background:#dcfcf3;border-color:#20827b;box-shadow:0 3px #176b66}
  .kt-ai-mic:hover{background:#b7f4e5}
  .kt-ai-launch:focus-visible{outline:4px solid #185b92;outline-offset:3px}
  .kt-ai-dialog .kt-ai-card{
    display:grid;gap:10px;text-align:left;padding:18px 22px;border:2px solid #efcb84;
    background:#fff4d5;border-radius:18px;font-size:clamp(21px,2vw,26px);line-height:1.8;
  }
  .kt-ai-card strong{color:#81450a;font-size:19px}
  .kt-ai-card label{font-size:21px;line-height:1.5;color:#643604}
  .kt-ai-dialog textarea{
    width:100%;box-sizing:border-box;resize:vertical;max-height:26dvh;min-height:92px;
    background:#fff;color:#213c4d;border:2px solid #b9873d;border-radius:14px;
    font:inherit;font-size:22px;line-height:1.55;padding:10px 13px;user-select:text;
  }
  .kt-ai-dialog button.kt-ai-send{background:#09736c;color:white;border-color:#005b55}
  .kt-ai-dialog button.kt-ai-send:disabled{background:#e4e9e8;color:#50605d;border-color:#a7b5b2}
  .kt-ai-dialog .kt-tool-actions{flex-wrap:wrap;margin-block:18px 12px}
  .kt-ai-dialog small{color:#576575;font-size:16px}
</style>
""";
}
