namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchLearningActivities(string markup)
    {
        var scripts = string.Join("\n", LearningActivityScript, NumberActivityScript, ClockMotionScript, TimeUnitGameScript, ShapeActivityScript, CookieGameScript,
            WaterActivityScript, WaterPourScript, LengthActivityScript, MassActivityScript, WalkActivityScript, UnitMatchActivityScript,
            QuestionGameScript, PrimaryLanguageQuestionGameScript, EvidenceQuestionGameScript, MarketQuestionGameScript,
            EnglishQuestionGameScript, SecondaryStemQuestionGameScript, SecondaryScienceQuestionGameScript,
            PrimaryInquiryQuestionGameScript, PrimarySocialQuestionGameScript,
            EverydayGameScript, DeliveryGameScript, ShopGameScript, InvitationGameScript, LightGameScript, CarGameScript, PlaygroundGameScript,
            TownWalkGameScript, BakeryGameScript, ProduceGameScript, ReuseGameScript, TownBudgetGameScript,
            PicnicGameScript, BalloonGameScript, ClubGameScript, PostcardGameScript,
            SecondaryGameScript, TicketGameScript, GardenGameScript, AuditoriumGameScript, KayakGameScript,
            MirrorGameScript, EventPowerGameScript, CoasterGameScript, TeaGameScript,
            CommuteGameScript, FestivalMarketGameScript, SurveyGameScript, QueueGameScript, ExchangeGameScript, SportsDeskGameScript,
            PolygonActivityScript, GeometryOverlayScript,
            SolidActivityScript, FractionActivityScript, AreaActivityScript, DataActivityScript, ScienceActivityScript,
            ReadingActivityScript, PrimaryExtendedReadingScript, ReadingFitScript, ReadingSupportScript, PrimaryPromptScript, AiHintScript, StallHelpScript, StallHintScript, PunctuationScript, RetryGuidanceScript,
            TutorSessionScript, TutorViewScript, TutorArithmeticScript,
            MathCoachScript, ElementaryMathCoachScript, LanguageCoachScript, InquiryCoachScript,
            EarlyMathCoachScript, EarlyEnglishCoachScript, ScienceCoachScript, ActivityCoachScript, SocialCoachScript);
        markup = ReplaceRequired(markup, "\n  renderVals(){", "\n" + scripts + "\n  renderVals(){", StringComparison.Ordinal);
        markup = PatchPrimaryReader(markup);
        markup = PatchAiHints(markup);
        return ReplaceRequired(markup, "<style id=\"kt-data-figures\">", LearningActivityStyles + PlaygroundGameStyles + CoasterGameStyles + "\n<style id=\"kt-data-figures\">", StringComparison.Ordinal);
    }

    // Every model is a pure function of the question and a bounded step number.
    // Only this view changes the step. Neither the dialog nor its cursor is learner evidence.
    private const string LearningActivityScript = """
  learningActivity(q,step){
    if(!q||q.grade<1||q.grade>12||!Number.isInteger(step)||step<0)return null;
    if(q.reading?.scene)return this.readingActivity(q,step);
    if(q.grade>9)return null;
    if(q.topic==='shape')return this.shapeActivity(q,step)||this.geometryOverlay(q,step)||
      (q.grade<=6?this.solidActivity(q,step)||this.areaActivity(q,step):null);
    if(q.grade>6)return null;
    if(q.topic==='bun'&&(q.punctuation||q.subtype==='particle-blank'))return this.punctuationActivity(q,step);
    if(q.topic==='clock')return this.clockMotionActivity(q,step)||this.timeUnitGame(q,step);
    if(q.topic==='measure'&&(q.grade===2||q.grade===3))
      return this.waterActivity(q,step)||this.lengthActivity(q,step)||this.massActivity(q,step)||
        this.walkActivity(q,step)||this.unitMatchActivity(q,step);
    if(q.topic==='story')return this.storyActivity(q,step);
    if(q.topic==='rika')return this.scienceObservationActivity(q,step)||this.scienceActivity(q,step);
    if(q.topic==='shakai')return this.socialSourceActivity(q,step)||this.industryFlowActivity(q,step);
    if(q.topic==='eigo')return this.englishSceneActivity(q,step);
    if(['dokkai','bun','goi'].includes(q.topic))return this.dialogueSceneActivity(q,step)||this.readingActivity(q,step);
    if(q.topic==='money'||q.isMoney||q.topic==='add'||q.topic==='sub'){
      const model=this.regroupActivity(q,step);
      if(model)return model;
    }
    if(q.topic==='chart')return this.dataActivity(q,step);
    if(q.isCount||q.isOrder||q.isMoney)return this.numberActivity(q,step);
    if(q.topic==='frac'||q.topic==='kazu')return this.fractionActivity(q,step);
    if(['add','sub','mul','div'].includes(q.topic))return this.numberActivity(q,step);
    return null;
  }
  learningActivityView(q,picker){
    const e=React.createElement,active=this.state.learningTool;
    const opened=active?.question===q,step=opened?active.step:0;
    // Typing an answer re-renders the quiz. Reuse the preview until the question changes.
    if(this._learningIntro?.question!==q||this._learningIntro.picker!==picker){
      const sample=picker&&q.sampleGame;
      const initial=sample?null:this.learningActivity(q,0);
      const game=q.topic==='shape'&&initial?.targets?
        {name:'クッキーゲーム',play:n=>this.cookieGame(q,initial.targets,n)}:
        picker?this.everydayGames(q.unitId).find(item=>item.name===sample):this.questionGame(q);
      this._learningIntro={question:q,picker,initial,game};
    }
    const {initial,game}=this._learningIntro;
    const playing=opened&&!!active.game;
    const model=playing?game.play(step):step||opened&&q.topic==='dokkai'?this.learningActivity(q,step):initial;
    if(!model&&(opened||!game))return null;
    const current=()=>this.state.learningTool===active&&(picker?
      this.state.screen==='unit-picker'&&this.state.unitChoice===picker:
      this.state.screen==='quiz'&&this.state.session&&this.cur()===q);
    const go=(next,asGame=playing)=>{
      if(!current()||!Number.isSafeInteger(next)||next<0||model?.slider&&next>model.slider.max||next===step&&opened)return;
      if(playing&&model.speech)this.stopEnglishSpeech();
      this.setState({learningTool:{question:q,step:next,...(picker?{picker}:{}),...(asGame?{game:true}:{})}});
    };
    const reading=['dokkai','bun','goi'].includes(q.topic);
    const label=initial?.launcher||(q.reading?.scene&&!q.reading.early?'段落を読む':reading?'よんでみる':q.isCount||q.isOrder||q.isMoney?'かぞえる':'うごかしてみる');
    const icon=e('svg',{viewBox:'0 0 24 24',width:22,height:22,'aria-hidden':true,fill:'none',stroke:'currentColor',strokeWidth:2,strokeLinecap:'round',strokeLinejoin:'round'},
      e('path',{d:reading?'M12 6Q7 2 2 5V19Q7 16 12 20Q17 16 22 19V5Q17 2 12 6V20':'M4 3H20Q22 3 22 5V19Q22 21 20 21H4Q2 21 2 19V5Q2 3 4 3M8 3V21M8 12H22'}),
      reading?null:e('circle',{cx:15,cy:8,r:2,fill:'currentColor'}));
    const open=asGame=>{if(current()&&!opened){this.stopEnglishSpeech();go(0,asGame);}};
    const launcher=initial&&e('button',{type:'button',className:'kt-tool-launch','aria-haspopup':'dialog',title:initial.launcher?initial.title:undefined,
      onClick:()=>open(false)},icon,label);
    const play=game?e('button',{type:'button',className:'kt-tool-launch kt-game-launch',
      'aria-haspopup':'dialog',onClick:()=>open(true)},game.name):null;
    if(!opened)return e(React.Fragment,null,launcher,play);
    const close=event=>{
      if(!current())return;
      if(playing&&model.speech)this.stopEnglishSpeech();
      const dialog=event.currentTarget.closest('dialog');
      if(dialog?.open)dialog.close();
      this.setState({learningTool:null});
    };
    const caption=text=>q.grade<=3&&/[一-龯]/.test(text)?e('span',null,this.withFurigana(text)):this.withUnitReadings(text);
    const button=(name,props)=>e('button',{type:'button',...props},caption(name));
    const choices=model.actions.map((action,index)=>button(action.label,{key:index,
      disabled:!!action.disabled,'aria-pressed':action.selected,lang:model.speech&&this.isEnglishChoice(action.label)?'en':undefined,
      onClick:()=>{if(!action.disabled)go(action.step);}}));
    const slider=model.slider?e('input',{type:'range',min:0,max:model.slider.max,step:1,value:step,
      'aria-label':model.slider.label,onChange:event=>go(Number(event.currentTarget.value))}):null;
    const secondary=playing&&q.grade>=7;
    const showPrompt=playing?!picker:!reading;
    const prompt=showPrompt?e('div',{className:'kt-tool-prompt'},this.promptRich(q)):null;
    const dialog=e('dialog',{className:'kt-tool','aria-labelledby':'kt-tool-title',
      ref:node=>{if(node&&!node.open)node.showModal();},
      onCancel:close,onKeyDown:event=>event.stopPropagation()},
      e('div',{className:'kt-tool-heading'},e('h2',{id:'kt-tool-title'},caption(model.title)),
        button('×',{'aria-label':'とじる',onClick:close})),
      prompt,
      e('div',{className:'kt-tool-board'},model.water?
        e(this.WaterBoard,{app:this,model,step,go}):model.targets?this.polygonBoard(model,go):model.visual),
      model.comparison||null,
      playing&&model.speech?this.englishGameReader(model.speech,current,secondary):null,
      e('div',{className:'kt-tool-guide',role:'status','aria-atomic':true},secondary?this.withUnitReadings(model.guide):this.withFurigana(model.guide)),
      slider,choices.length?e('div',{className:'kt-tool-actions'},...choices):null,
      e('div',{className:'kt-tool-footer'},
        button(secondary?'最初から':'はじめから',{disabled:step===0,onClick:()=>go(0)}),
        button(secondary?(picker?'閉じる':'問題に戻る'):(picker?'とじる':'もんだいに もどる'),{className:'kt-tool-back',onClick:close})));
    return picker?dialog:e(React.Fragment,null,launcher,play,dialog);
  }
""";

    private const string LearningActivityStyles = """
<style id="kt-learning-activities">
  [data-read-prompt][role=button]{cursor:pointer;touch-action:manipulation;border-radius:10px;}
  [data-read-prompt][role=button]:hover{background-color:#e5f4ff;}
  [data-read-prompt][role=button]:focus-visible{outline:3px solid #23679f;outline-offset:2px;}
  .kt-primary-reader{display:inline-flex;align-items:center;flex-wrap:wrap;gap:6px;vertical-align:middle;}
  .kt-question-metadata>.kt-primary-reader{padding:0!important;}
  .kt-primary-reader .kt-speech-button{font:inherit;font-size:17px;font-weight:800;cursor:pointer;
    border:2px solid #80afd9;background:#edf6ff;color:#16497c;border-radius:15px;padding:6px 12px;min-height:44px;}
  .kt-primary-reader small{font-size:15px;color:#7c4000;white-space:normal;}
  .kt-tool-launch, .kt-tool button {
    display: inline-flex;
    justify-content: center;
    align-items: center;
    gap: 7px;
    min-height: 46px;
    padding: 7px 14px;
    border: 2px solid #458586;
    border-radius: 16px;
    color: #105554;
    background: #f3fffc;
    font: inherit;
    font-size: 18px;
    font-weight: 800;
    line-height: 1.4;
    cursor: pointer;
    touch-action: manipulation;
  }
  .kt-tool-launch, .kt-tool button.kt-tool-back {
    margin-left: auto;
    background: #08736c;
    border-color: #095f5b;
    box-shadow: 0 3px #075754;
    color: #fff;
    white-space: nowrap;
  }
  .kt-tool-launch:active, .kt-tool button:active:not(:disabled) { transform: translateY(2px); box-shadow: none; }
  .kt-tool-launch.kt-game-launch{margin-left:0;background:#8a4821;border-color:#6d361d;box-shadow:0 3px #6d361d;}
  @media(prefers-reduced-motion:no-preference){
    .kt-train-go{animation:kt-depart .9s ease-in-out;}
    @keyframes kt-depart{from{transform:translateX(10px);}to{transform:translateX(245px);}}
    .kt-car-run{animation:kt-car-run .95s ease-out;}
    @keyframes kt-car-run{from{transform:translateX(0);}}
  }
  .kt-tool-launch:focus-visible, .kt-tool :focus-visible { outline: 4px solid #d67011 !important; outline-offset: 3px; }
  .kt-tool {
    box-sizing: border-box;
    width: min(690px, 96vw);
    max-width: 96vw;
    max-height: 96dvh;
    padding: 12px clamp(12px, 2.6vw, 28px) 20px;
    border: 3px solid #f2d5a8;
    border-radius: 24px;
    color: #283e51;
    background: #fffdf7;
    box-shadow: 0 12px 46px #172f4938;
    margin: auto;
    overscroll-behavior: contain;
    text-align: center;
    font-size: 20px;
    font-weight: 800;
    line-break: strict;
    overflow-wrap: anywhere;
  }
  .kt-language-example { display: grid; gap: .35em; text-wrap: balance; line-height: 1.65; }
  .kt-language-task { color: #1d536a; font-size: .85em; }
  .kt-language-task > span { display: inline-block; }
  .kt-language-board .kt-speech-target { font-size: .9em; color: #1d536a; }
  .kt-choice-button .kt-sign-text .kt-sign { font-size: 1.15em; }
  .kt-tool:has([data-language-mode="insert"]) .kt-tool-actions { display: grid; grid-template-columns: repeat(2, minmax(0, 160px)); }
  .kt-tool:has([data-language-mode="insert"]) .kt-tool-actions button { font-size: 20px; }
  .kt-sign { color: #803b00; font-weight: 900; background: #ffdf9e; border-radius: .22em; padding-inline: .08em; white-space: nowrap; }
  .kt-sign.kt-gap { background: #d5f3f5; color: #164a61; outline: 2px dashed #287582; }
  .kt-language-board { display: grid; gap: .75em; padding: .65em; line-height: 1.85; font-size: clamp(21px, 3.2vw, 28px); text-wrap: balance; }
  .kt-language-board mark { background: #c2f3dc; color: #104b40; border-bottom: 3px solid #15815c; }
  .kt-tool::backdrop { background: rgb(23 42 61 / 55%); }
  .kt-tool-heading, .kt-tool-actions, .kt-tool-footer { display: flex; gap: 10px; align-items: center; justify-content: center; }
  .kt-tool-heading { justify-content: space-between; text-align: left; }
  .kt-tool-heading button { flex: 0 0 46px; width: 46px; padding: 0; background: #fff; font-size: 26px; }
  .kt-tool h2 { margin: 0; color: #085b58; font-size: clamp(20px, 3.4vw, 27px); line-height: 1.35; }
  .kt-tool-prompt { line-height: 1.7; text-wrap: balance; margin-top: 6px; white-space: pre-line; overflow-wrap: anywhere; }
  .kt-game-cards { padding: 8px; display: grid; gap: 8px; line-height: 1.65; overflow-wrap: anywhere; }
  .kt-game-cards > strong { color: #155b63; }
  .kt-game-card { background: white; color: #193b5b; border-radius: 12px; padding: 6px 10px; white-space: pre-line; }
  .kt-game-card mark { color: #573609; background: #ffe499; padding: 2px; border-radius: 4px; }
  .kt-tool-actions button { max-width: 100%; overflow-wrap: anywhere; white-space: normal; }
  .kt-tool-board { margin: 10px 0; background: #edf7f8; border-radius: 18px; padding: 5px; }
  .kt-tool-board:has(.kt-pour){position:relative;overflow:hidden;background:#ddf5ff;}
  .kt-tool button.kt-pour{position:absolute;left:2%;bottom:5%;width:26%;padding:4px 0;background:#13638f;
    box-shadow:0 3px #123d5f;color:white;border-color:#154d71;font-size:clamp(15px,3.4vw,21px);}
  .kt-tool button.kt-pour[aria-pressed=true]{background:#a64025;border-color:#842e1e;box-shadow:0 3px #712418;}
  .kt-tool:has(.kt-pour) .kt-tool-actions button{padding-inline:9px;}
  .kt-tool button{user-select:none;}
  @media(max-width:360px){
    .kt-tool-board:has(.kt-pour){padding-bottom:12px;}
    .kt-tool button.kt-pour{bottom:6px;}
  }
  .kt-tool-board > svg, .kt-shape-board > svg { display: block; width: 100%; height: auto; max-height: min(38dvh, 300px); margin: auto; }
  .kt-shape-board { display: grid; grid-template-columns: minmax(0, 1fr); }
  .kt-shape-board > svg { grid-area: 1 / 1; }
  .kt-shape-target { cursor: pointer; touch-action: manipulation; }
  .kt-shape-target:is(:hover,:focus-visible) { stroke: #286cce; stroke-opacity: .28; }
  .kt-shape-compare { display: block; width: 100%; max-height: 54px; margin: 4px auto; }
  .kt-tool-guide { min-height: 3.3em; align-content: center; line-height: 1.65; font-size: clamp(17px, 2.6vw, 21px); color: #214666; text-wrap: balance; }
  .kt-tool-actions button span { line-height: 1.65; }
  .kt-tool-actions { flex-wrap: wrap; margin: 12px 0 16px; }
  .kt-tool-actions button { background: #ffefc5; border-color: #d49434; color: #663d09; box-shadow: 0 3px #c68e2f; }
  .kt-tool-actions [aria-pressed=true] { color: #fff; background: #235c87; border-color: #164877; box-shadow: 0 3px #143e62; }
  .kt-tool button:disabled { cursor: default; color: #637681; background: #f0f3f4; border-color: #ced7da; box-shadow: none; }
  .kt-tool input[type=range] { display: block; margin: 4px auto 0; width: min(95%, 440px); min-height: 42px; accent-color: #067870; }
  .kt-tool-footer { padding-top: 12px; border-top: 2px solid #efe0c6; }
  @media (min-width:901px) {
    .kt-tool:has(.kt-reading-activity) { width:min(94vw,1100px); }
    .kt-tool .kt-reading-activity {
      font-size:clamp(17px,2.3vh,21px)!important;line-height:1.65!important;gap:5px!important;
    }
    .kt-tool .kt-reading-activity > div { padding-block:3px!important; }
    .kt-tool .kt-reading-activity button { min-height:36px;padding-block:3px!important; }
    @media (max-height:820px) {
      .kt-tool { padding:8px 18px 12px;font-size:17px; }
      .kt-tool-board { margin:6px 0; }
      .kt-tool-guide { min-height:0;font-size:17px; }
      .kt-tool-actions { gap:6px;margin:8px 0; }
      .kt-tool-footer { padding-top:6px; }
    }
  }
  @media (max-width: 640px) {
    .kt-question-metadata:has(.kt-primary-reader) :is(.kt-lesson-open,.kt-speech-button,.kt-tool-launch){
      min-height:44px;padding:6px 8px;font-size:16px;gap:4px;}
    .kt-question-metadata:has(.kt-primary-reader) .kt-tool-launch svg{display:none;}
    .kt-tool { padding: 10px 10px 16px; font-size: 17px; }
    .kt-tool-launch, .kt-tool button:not([aria-label]) { font-size: 16px; padding: 7px 10px; min-height: 44px; }
    .kt-tool-actions, .kt-tool-footer { gap: 8px; }
    .kt-tool-launch { margin-left: 0; }
  }
  @media (max-height: 530px) and (min-width: 640px) {
    .kt-tool { width: 96vw; }
    .kt-tool-board { width: 48%; float: left; margin-right: 14px; }
    .kt-tool-board > svg, .kt-shape-board > svg { max-height: 58dvh; }
    .kt-tool-footer { clear: both; }
  }
</style>
""";
}
