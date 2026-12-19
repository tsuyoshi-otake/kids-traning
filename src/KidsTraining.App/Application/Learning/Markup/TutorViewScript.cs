namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string TutorViewScript = """
  tutorView(t){
    const e=React.createElement,turn=t.turn;
    const live=()=>this.tutorCurrent(t)&&turn===t.turn;
    const guide=t.phase==='guide',check=t.phase==='check',done=t.phase==='done';
    const answering=guide||check,step=answering?this.tutorStep(t):null;
    const host=window.__kidsTrainingHost,canTalk=host.voiceQuestions===true;
    const busy=!!t.request,listening=t.request?.listening;
    const button=(title,name,click,props={})=>e('button',{type:'button',className:name,onClick:event=>{
      if(live())click(event);
    },...props},title);
    const close=event=>{
      const node=event.currentTarget.closest('dialog');
      if(node?.open)node.close();
      this.stopTutor();
      this.setState({});
    };
    const send=()=>this.tutorReply(t,t.draft,turn);
    const write=text=>{
      if(!live()||t.request)return;
      t.draft=text;
      t.notice='';
      this.setState({});
    };
    const mic=(numbersOnly=false)=>{
      if(t.request){
        t.request.disconnect(true);
        t.request=null;
        t.notice='とめたよ。もういちど はなせるよ。';
        this.setState({});
      }else this.tutorListen(t,numbersOnly);
    };
    const peek=()=>{
      if(!live()||t.request)return;
      this.tutorReply(t,'わからない',turn);
    };
    const controls=!answering?button('もんだいに もどる','kt-tutor-primary',close):
      e('div',{className:'kt-tutor-response'},
        step.choices?.length?e('div',{className:'kt-tutor-choices'},...step.choices.map((value,i)=>
          button(this.gradeText(t.q.grade,String(value)),'kt-tutor-option',
            ()=>this.tutorReply(t,value,turn,true),{key:i,disabled:busy}))):null,
        canTalk?e('div',{className:'kt-tutor-mics'},
          busy?button(listening?'■ とめる':'やめる','kt-tutor-mic',()=>mic(),{'aria-pressed':!!listening}):
          t.math?e(React.Fragment,null,
            button('🎤 かずを いう','kt-tutor-mic',()=>mic(true)),
            button('🎤 しつもん','kt-tutor-ask',()=>mic())):
            button('🎤 はなす','kt-tutor-mic',()=>mic())):null,
        e('div',{className:'kt-tutor-entry'},
          e('input',{type:'text',maxLength:400,autoComplete:'off',spellCheck:false,
            'aria-label':'こたえや しつもん',value:t.draft,disabled:busy,
            placeholder:listening?'きいているよ…':canTalk?'こたえや しつもん':'こたえを かこう',
            onChange:ev=>write(ev.target.value),
            onKeyDown:ev=>{
              if(ev.key==='Enter'&&!ev.nativeEvent?.isComposing&&!ev.isComposing&&!ev.repeat&&!busy){
                ev.preventDefault();if(live())send();
              }
            }}),
          button('つたえる','kt-tutor-primary',send,{disabled:busy||!t.draft.trim()})),
        t.math&&!busy?e('div',{className:'kt-tutor-keys'},
          ...'1234567890'.split('').map(n=>button(n,'',()=>write(t.draft.length<400?t.draft+n:t.draft),{key:n})),
          button('⌫','',()=>write([...t.draft].slice(0,-1).join('')),{'aria-label':'ひとつ けす'})):null,
        e('small',{role:'status',className:t.notice||busy?'kt-tutor-status':''},
          listening?(t.request.numbersOnly?'きいているよ。かずを いってね。':'きいているよ。じぶんの ことばで はなしてね。'):
          busy?'せんせいが かんがえているよ…':t.notice||(canTalk?
          'しつもんは「つたえる」で AIに おくるよ。なまえは いれないでね。':'もじや ボタンで こたえよう。')),
        button(check?'いっしょに ときなおす':'まだ わからない','kt-tutor-help',peek,{disabled:busy}));
    const title=guide?'いっしょに とこう':check?'ひとりで ちょうせん':done?'ひとりで できたね！':
      t.phase==='review'?'いっしょに できたね':'せんせいと とく';
    const visual=guide?step.visual:check?t.plan.questionVisual:null;
    const task=t.plan?.prompt||t.q.prompt;
    let problem=t.math?task+(done?' ＝ '+t.plan.answer:''):this.gradeText(t.q.grade,task);
    if(guide&&t.math&&t.plan.segments.length===2){
      const [first,second]=t.plan.segments;
      const current=part=>e('span',{className:'kt-tutor-focus'},part);
      problem=e(React.Fragment,null,t.index===0?current(first):first,' ',t.index===1?current(second):second);
    }
    const heading=guide?(t.index+1)+' / '+t.plan.steps.length+' ステップ':
      check?'たしかめ もんだい':done?'たしかめ クリア！':'ふりかえり';
    return e('dialog',{className:'kt-tutor','data-tutor-phase':t.phase,'aria-labelledby':'kt-tutor-title',
      ref:node=>{if(node&&!node.open)node.showModal();},onCancel:ev=>{ev.preventDefault();if(live())close(ev);},
      onKeyDown:ev=>ev.stopPropagation()},
      e('div',{className:'kt-tutor-head'},
        e('div',null,e('small',null,'かていきょうし モード'),e('h2',{id:'kt-tutor-title'},title)),
        e('div',{className:'kt-tutor-progress'},...['いっしょに','ひとりで','できた'].map((word,i)=>
          e('span',{key:i,'aria-current':i===(check?1:done?2:0)?'step':undefined},(i+1)+'　'+word))),
        button('×','kt-tutor-close',close,{'aria-label':'せんせいを とじる'})),
      e('div',{className:'kt-tutor-grid'},
        e('div',{className:'kt-tutor-paper'},
          e('strong',null,heading),
          e('div',{className:'kt-tutor-problem','data-math':t.math?'yes':'no'},problem),
          visual?e('div',{className:'kt-tutor-picture'},visual):null,
          guide&&t.line!==t.guideCue&&!t.line.includes(step.say)?e('div',{className:'kt-tutor-task'},this.gradeText(t.q.grade,step.say)):null,
          done?e('div',{className:'kt-tutor-medal','aria-hidden':true},'★'):null,
          guide?e('div',{className:'kt-tutor-dots','aria-hidden':true},...t.plan.steps.map((_,i)=>
            e('i',{key:i,'data-on':i<=t.index?'yes':'no'}))):null),
        e('div',{className:'kt-tutor-talk'},
          e('div',{className:'kt-tutor-voice'},
            e('b',null,'せんせい'),
            !this.state.muted?button(t.voice?'■ とめる':'🔊 もういちど','',()=>this.tutorRead(t),{disabled:busy}):null,
            !this.state.muted?button(t.sound?'じどう オン':'じどう オフ','',()=>{
              t.sound=!t.sound;
              if(!t.sound)this.stopTutorVoice(t);
              this.setState({});
            },{'aria-pressed':t.sound}):null),
          e('div',{className:'kt-tutor-line',role:'status','aria-atomic':true},this.gradeText(t.q.grade,t.line),this.hintSource(t.source)),
          controls)),
      e('small',{className:'kt-tutor-note'},
        (host.aiSpeech&&!this.state.muted?'AIの こえで よむよ。':'')+'AIも まちがうことが あるよ。もんだいと くらべてね。'));
  }
""";

    private const string TutorStyles = """
<style id="kt-tutor-style">
  .kt-ai-launch.kt-tutor-open{background:#265b97;border-color:#1d4678;color:white;box-shadow:0 3px #163d6b}
  .kt-tutor-open:hover{background:#15477e}
  .kt-tutor{
    width:min(1190px,96vw);max-width:96vw;max-height:96dvh;margin:auto;box-sizing:border-box;
    color:#193956;border:0;border-radius:26px;padding:22px 26px 14px;background:#f3f8fa;
    font:inherit;font-size:19px;font-weight:800;overflow:auto;overscroll-behavior:contain;
    box-shadow:0 18px 65px #122d4766;line-break:strict;overflow-wrap:anywhere;
  }
  .kt-tutor::backdrop{background:#122944a8}
  .kt-tutor-head,.kt-tutor-voice,.kt-tutor-entry,.kt-tutor-mics,.kt-tutor-progress,.kt-tutor-dots,.kt-tutor-keys{
    display:flex;align-items:center;gap:10px;
  }
  .kt-tutor-head{justify-content:space-between;margin-bottom:15px}
  .kt-tutor small{display:block;color:#486178;line-height:1.5;font-size:16px}
  .kt-tutor-head small{color:#246566;font-size:15px}
  .kt-tutor h2{font-size:clamp(22px,2vw,30px);line-height:1.35;margin:0}
  .kt-tutor-progress{background:#e3ecf2;padding:5px;border-radius:24px;gap:0;font-size:16px}
  .kt-tutor-progress span{padding:8px 16px;color:#435e74;border-radius:20px}
  .kt-tutor-progress [aria-current]{color:white;background:#126c68}
  .kt-tutor button,.kt-tutor input{font:inherit;line-height:1.4;box-sizing:border-box;min-width:0;
    min-height:44px;border:2px solid #abc6d9;border-radius:14px;background:white;color:#1c4666;padding:8px 12px}
  .kt-tutor button{cursor:pointer;touch-action:manipulation;font-size:18px}
  .kt-tutor button:hover:not(:disabled){border-color:#156b7d;filter:brightness(.96)}
  .kt-tutor button:disabled{opacity:.55;cursor:default}
  .kt-tutor :focus-visible{outline:4px solid #dc8511!important;outline-offset:2px}
  .kt-tutor button.kt-tutor-close{width:46px;height:46px;padding:0;font-size:28px}
  .kt-tutor-grid{display:grid;grid-template-columns:1fr 1.05fr;gap:18px}
  .kt-tutor-paper,.kt-tutor-talk{min-width:0;background:white;border-radius:20px;border:2px solid #dce8ef;padding:20px}
  .kt-tutor-paper{display:flex;flex-direction:column;justify-content:center;align-items:center;gap:18px;text-align:center;
    background:linear-gradient(#d9eef370 1px,transparent 1px),linear-gradient(90deg,#d9eef370 1px,transparent 1px),#fff;
    background-size:28px 28px}
  .kt-tutor-paper>strong{background:#e2f6ef;color:#135e54;padding:6px 16px;border-radius:20px;font-size:17px}
  .kt-tutor-task{font-size:20px;line-height:1.6;color:#19456c}
  .kt-tutor-problem{font-size:23px;line-height:1.7;white-space:pre-line;max-height:30dvh;overflow:auto}
  .kt-tutor-problem[data-math=yes]{font-size:clamp(31px,3.7vw,58px);line-height:1.4;letter-spacing:.015em;overflow:visible;max-height:none}
  .kt-tutor-focus{color:#075851;background:linear-gradient(transparent 70%,#ffe18a 70%);border-radius:6px}
  .kt-tutor-picture{width:100%;max-height:30dvh;overflow:auto;background:#ffffffdc;border-radius:18px}
  .kt-tutor-clock svg{display:block;width:min(100%,30dvh,264px);margin:auto}
  .kt-tutor-dots i{width:48px;height:9px;border-radius:8px;background:#d4e2ee}
  .kt-tutor-dots i[data-on=yes]{background:#16907c}
  .kt-tutor-medal{font-size:70px;border:7px solid #f7b334;background:#fff2bb;color:#c3690e;border-radius:100%;line-height:1.35;width:100px}
  .kt-tutor-voice b{margin-right:auto;font-size:20px;color:#145e62}
  .kt-tutor-voice button{font-size:16px;padding:6px 11px}
  .kt-tutor-line{margin-block:14px;padding:15px 18px;background:#e4f5f1;border-radius:3px 18px 18px;line-height:1.65;
    font-size:clamp(21px,1.6vw,25px);color:#164546;max-height:23dvh;overflow:auto}
  .kt-tutor-response{display:grid;gap:12px}
  .kt-tutor-entry input{flex:1;width:0;font-size:21px;user-select:text}
  .kt-tutor-entry button{flex:none}
  .kt-tutor button.kt-tutor-primary{color:white;background:#0b736b;border-color:#0b675f}
  .kt-tutor button.kt-tutor-mic{background:#225d9c;color:white;border-color:#1d538f}
  .kt-tutor-mics button{flex:1}
  .kt-tutor button.kt-tutor-ask{background:#e5f2ff;color:#184e88;border-color:#6595c9}
  .kt-tutor button.kt-tutor-mic[aria-pressed=true]{background:#a53b2a;border-color:#933121}
  .kt-tutor-keys{gap:4px}
  .kt-tutor-keys button{padding:2px;flex:1;font-size:21px;border-radius:10px}
  .kt-tutor button.kt-tutor-help{justify-self:start;border-color:#eac06c;background:#fff5cf;color:#704109;font-size:17px}
  .kt-tutor .kt-tutor-status{color:#763e0c}
  .kt-tutor-note{text-align:center;margin-top:12px}
  .kt-tutor-choices{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:8px;max-height:22dvh;overflow:auto;padding:5px}
  .kt-tutor button.kt-tutor-option{line-height:1.65;min-height:50px}
  @media(max-height:800px){
    .kt-tutor{padding:14px 18px 10px}
    .kt-tutor-paper,.kt-tutor-talk{padding:14px}
    .kt-tutor-line{padding:10px 14px;margin-block:10px;max-height:19dvh}
    .kt-tutor-head{margin-bottom:10px}
    .kt-tutor-response{gap:8px}
    .kt-tutor-choices{max-height:19dvh}
  }
  @media(max-width:960px){
    .kt-tutor-grid{grid-template-columns:1fr}
    .kt-tutor-progress{display:none}
    .kt-tutor-voice,.kt-tutor-entry{flex-wrap:wrap}
    .kt-tutor-entry input{min-width:120px}
    .kt-tutor-keys{display:grid;grid-template-columns:repeat(6,minmax(0,1fr))}
  }
</style>
""";
}
