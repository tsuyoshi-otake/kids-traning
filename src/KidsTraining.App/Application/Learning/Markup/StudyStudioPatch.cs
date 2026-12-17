namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchStudyStudio(string markup)
    {
        var methods = string.Join("\n", StudyStudioScript, StudyPlanningScript, StudyPlanViewScript,
            EnglishStudioScript, WritingStudioScript, DiscoveryStudioScript, ExamStudioScript,
            ResponseStudioScript, PracticalStudioScript, AdaptiveCoachScript);
        markup = ReplaceRequired(markup, "\n  learningView(){", "\n" + methods + "\n  learningView(){", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "      isProfile:sc===",
            "      primaryPractice:sc==='start'?this.primaryPracticeEntry():null,\n" +
            "      studyEntry:sc==='start'?this.studyEntryView():null,studio:sc==='studio'?this.studioView():null,\n      isProfile:sc===",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "            <!-- とっくんモード -->",
            """
            {{ primaryPractice }}
            <div class="kt-study-launch">{{ studyEntry }}</div>
            <!-- とっくんモード -->
""", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "  <!-- ============ QUIZ ============ -->",
            """
  <sc-if value="{{ studio }}" hint-placeholder-val="{{ false }}">
    <section class="kt-study-shell">{{ studio }}</section>
  </sc-if>
  <!-- ============ QUIZ ============ -->
""", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "componentDidUpdate(prevProps,prevState){",
            "componentDidUpdate(prevProps,prevState){this.syncStudyStudio(prevState);", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "componentWillUnmount(){",
            "componentWillUnmount(){this.stopStudyMedia();", StringComparison.Ordinal);
        return ReplaceRequired(markup, "</head>", StudyStudioStyle + "\n</head>", StringComparison.Ordinal);
    }

    private const string StudyStudioScript = """
  studyModes(grade){
    const young=grade<=3,secondary=grade>=7;
    const modes={
      plan:[young?'きょうの よてい':'今日の学習計画',young?'がっこうの つづき・にがて':'学校の進み具合・復習・試験日'],
      response:[young?'じぶんで こたえる':'自分で答える',young?'かず・ことば・ならべかえ':'数値入力・穴埋め・並べ替え'],
      writing:[young?'よむ・かく':'読解と作文',young?'よんで じぶんの ことばに':'文章を読み、根拠を示して書き直す'],
      english:[young?'えいごを はなす':'英語を話す',young?'きく・まねする・くらべる':'会話・シャドーイング・録音の比較']
    };
    if(secondary)modes.exam=['時間を計って演習',grade===12?'共通テスト形式・資料の読み取り':grade===9?'高校入試形式・弱点の確認':'教科をまたいだ資料問題'];
    else modes.discovery=[young?'うごかして まなぶ':'動かして学ぶ',young?'よそうして ためそう':'予想して、図や資料で確かめる'];
    if(grade>=7&&grade<=9)modes.practical=['実技教科の試験対策','音楽・美術・保健体育・技術・家庭'];
    return modes;
  }
  openStudio(mode='home',grade=this.effectiveGrade(this.curP())){
    if(!['start','studio'].includes(this.state.screen))return;
    if(!Number.isInteger(grade)||grade<1||grade>12)return;
    if(mode!=='home'&&!Object.hasOwn(this.studyModes(grade),mode))return;
    this.setState({screen:'studio',studioGrade:grade,studioMode:mode,studioData:{}});
  }
  setStudioData(data){
    if(this.state.screen==='studio')this.setState({studioData:data});
  }
  closeStudio(){
    if(this.state.screen!=='studio')return;
    this.setState({screen:'start',studioData:null,studioMode:null,studioGrade:null});
  }
  syncStudyStudio(prev){
    const s=this.state;
    if(this._readingVoice&&!this.readingVoiceOpen())this.stopReadingVoice();
    if(s.screen==='studio'&&(prev?.screen!=='studio'||prev.studioMode!==s.studioMode||prev.studioGrade!==s.studioGrade))
      globalThis.window?.scrollTo?.(0,0);
    if(prev?.screen!=='studio')return;
    const leave=s.screen!=='studio'||prev.studioMode!==s.studioMode||prev.studioGrade!==s.studioGrade;
    if(prev.studioMode==='english'&&(leave||s.muted&&!prev.muted))this.stopEnglishStudio();
    if(prev.studioMode==='exam'&&leave)this.stopExamStudio();
  }
  stopStudyMedia(){
    if(this._readingVoice)this.stopReadingVoice();
    if(this.state.studioMode==='english')this.stopEnglishStudio();
    if(this.state.studioMode==='exam')this.stopExamStudio();
  }
  studyEntryView(){
    const e=React.createElement,g=this.effectiveGrade(this.curP()),young=g<=3;
    const start=this.activeCurriculumGrade(this.curP());
    return e('button',{className:'kt-study-entry',type:'button',onClick:()=>this.openStudio()},
      e('strong',null,young?'きょうの よてい と まなびの へや':'学習計画と実践練習'),
      e('span',null,young?'うごかす・かく・はなす  ›':g<=6?'図・作文・英会話  ›':'試験対策・記述・英会話  ›'),
      start&&start!==g?e('small',{className:'kt-study-start'},this.gradeText(g,
        '通常学習は'+this.schoolGradeName(start)+'から。ここでは'+this.schoolGradeName(g)+'を選べます。')):null);
  }
  studioView(){
    const e=React.createElement,{studioMode:mode,studioGrade:g}=this.state;
    const home=mode==='home',young=g<=3,labels=this.studyModes(g);
    const button=(label,fn,props={})=>e('button',{type:'button',onClick:fn,...props},label);
    let panel;
    switch(mode){
      case 'plan':panel=this.studyPlanView(g);break;
      case 'writing':panel=this.writingStudioView(g);break;
      case 'discovery':panel=this.discoveryStudioView(g);break;
      case 'english':panel=this.englishStudioView(g);break;
      case 'exam':panel=this.examStudioView(g);break;
      case 'practical':panel=this.practicalStudioView(g);break;
      case 'response':panel=this.responseStudioView(g);break;
      default:panel=e(React.Fragment,null,
        e('label',{className:'kt-study-field'},young?'がくねんを えらぶ':'練習する学年',
          e('select',{value:String(g),onChange:event=>this.openStudio('home',Number(event.target.value))},
            ...Array.from({length:12},(_,i)=>e('option',{key:i,value:String(i+1)},this.schoolGradeName(i+1))))),
        this.studyDayView(g,true),
        e('div',{className:'kt-study-tools'},...Object.entries(labels).map(([key,[label,description]])=>
          button(e(React.Fragment,null,e('strong',null,label),e('span',null,description)),()=>this.openStudio(key,g),{key}))));
    }
    const heading=home?(young?'まなびの へや':'学習計画と実践練習'):labels[mode][0];
    return e('div',{className:'kt-study-wrap',key:g+mode},
      e('header',null,button(home?(young?'もどる':'ホーム'):(young?'もくじ':'一覧に戻る'),
        ()=>home?this.closeStudio():this.openStudio('home',g),{className:'kt-mobile-back'}),
        e('h1',null,heading),e('span',null,this.schoolGradeName(g))),
      this._studyStorageError?e('p',{role:'alert'},'保存できませんでした。空き容量を確認してください。'):null,panel);
  }
""";

    private const string StudyStudioStyle = """
<style id="kt-study-studio">
.kt-primary-practice{flex:1 0 100%;min-width:0;box-sizing:border-box;display:flex;align-items:center;gap:8px 18px;
  justify-content:space-between;flex-wrap:wrap;padding:12px 18px;border:3px solid #65ac93;border-radius:20px;background:#e7faf0;
  color:#164d42;box-shadow:0 4px #b3dccb;font:inherit;font-weight:800;text-align:left;line-height:1.45;cursor:pointer}
.kt-primary-practice strong{display:block;font-size:clamp(20px,3vw,25px)}
.kt-primary-practice small{font-size:16px}
.kt-primary-practice b{border-radius:14px;padding:9px 15px;color:white;background:#096b58;font-size:19px;text-align:center}
.kt-primary-practice:focus-visible{outline:4px solid #185b92;outline-offset:3px}
.kt-primary-practice:active{box-shadow:none;transform:translateY(2px)}
@media(max-width:520px){.kt-primary-practice b{flex:1 0 100%;box-sizing:border-box;font-size:17px;padding-inline:5px}}
/* The drill-only layout has its own header. */
@media(min-width:900px){
  .kt-home-body:not(:has(.kt-mobile-panel)){
    position:relative;width:min(100%,1000px);margin:12px auto 0;align-items:flex-start!important;
    & > :first-child{position:absolute!important;left:0;top:3px;width:78px!important;height:78px!important}
    & > :nth-child(2){width:100%;min-width:0}
    & > :nth-child(2)>:first-child{padding-left:100px;font-size:36px!important;overflow-wrap:anywhere}
    & > :nth-child(2)>:nth-child(2){padding-left:100px;font-size:21px!important}
    & .kt-hero-row{margin-top:14px;gap:12px}
    & :is(.kt-study-launch,.kt-unit-entry){flex:1 1 0;min-width:0}
    & .kt-study-entry{height:100%}
  }
}
/* Windows at 125% on a 1920 × 1080 monitor has 1536 × 864 CSS pixels.
   Keep the reading order, and let each column use its own natural height. */
@media (min-width:1360px) {
  [data-screen-label="開始"]:not(:has(.kt-mobile-panel)){
    padding:12px clamp(24px,2vw,44px)!important;
    & > .kt-home-body{width:min(100%,1680px);margin-top:14px}
    & .kt-home-body > :first-child{width:62px!important;height:62px!important}
    & .kt-home-body > :nth-child(2){
      display:grid;grid-template-columns:32% minmax(0,1fr);grid-template-rows:auto auto 1fr;
      column-gap:clamp(20px,2vw,36px);max-width:none!important;
      & > :first-child{padding-left:78px;font-size:30px!important;line-height:1.25}
      & > :nth-child(2){padding-left:78px;font-size:18px!important}
    }
    & .kt-hero-row{display:contents}
    & .kt-home-actions,& .kt-home-courses{
      display:flex;flex-direction:column;gap:clamp(9px,1.5vh,18px);min-width:0;
    }
    & .kt-home-actions{grid-column:1;margin-top:12px;gap:clamp(8px,calc(5vh - 32px),14px)}
    & .kt-home-courses{grid-column:2;grid-row:1/-1}
    & :is(.kt-home-actions,.kt-home-courses)>*{flex:none!important}
    & .kt-home-actions .kt-hero-card{display:flex;align-items:center;flex-wrap:wrap;gap:2px 10px;padding:7px 14px}
    & .kt-home-actions .kt-hero-card:not(.kt-hero-weak){
      & > :nth-child(2){font-size:24px!important;margin-left:auto}
      & > :nth-child(n+3){flex-basis:100%;line-height:1.3!important}
    }
    & .kt-hero-weak>div:nth-child(2){font-size:19px!important}
    & .kt-hero-weak>div:last-child{font-size:15px!important}
    & .kt-session-start{font-size:28px!important;padding:7px!important}
    & .kt-primary-practice{
      display:grid;grid-template-columns:1fr auto;gap:10px;padding:9px 12px;
      & strong{font-size:21px}
      & b{font-size:16px;padding:10px}
    }
    & :is(.kt-study-entry,.kt-unit-entry){padding:9px 16px;gap:2px 10px;line-height:1.35}
    & .kt-drill-grid{grid-template-columns:repeat(4,minmax(0,1fr));gap:clamp(7px,1.1vh,13px)}
    & .kt-drill-card{padding:clamp(5px,calc(4vh - 27px),12px) 10px}
  }
  [data-screen-label="開始"][data-study-tone=senior] .kt-home-body > :nth-child(2)>:is(:first-child,:nth-child(2)){padding-left:0}
}
.kt-study-launch{flex:1 0 100%;min-width:0;max-width:100%}
.kt-study-entry{display:flex;justify-content:space-between;align-items:center;flex-wrap:wrap;gap:6px 16px;
  width:100%;box-sizing:border-box;cursor:pointer;text-align:left;background:#155954;color:white;
  padding:14px 20px;border:0;border-radius:15px;font:inherit;font-size:19px;line-height:1.5}
.kt-study-entry span{font-size:16px;font-weight:600}
.kt-study-entry .kt-study-start{flex-basis:100%;font-size:15px}
.kt-study-shell{min-height:100dvh;box-sizing:border-box;padding:clamp(10px,3vw,32px);padding-bottom:82px;background:#f2f7fb;color:#193b54;
  line-height:1.65;font-size:clamp(16px,1.6vw,19px);overflow-wrap:anywhere;text-align:left;user-select:text}
.kt-study-wrap{margin:auto;width:min(100%,960px);display:grid;grid-template-columns:minmax(0,1fr);gap:14px}
.kt-study-wrap *{box-sizing:border-box;min-width:0}
.kt-study-wrap>header{display:flex;align-items:center;flex-wrap:wrap;gap:8px 15px}
.kt-study-wrap>header h1{font-size:clamp(20px,3vw,30px);margin:0;flex:1 1 200px}
.kt-study-wrap :is(button,select,input,textarea){max-width:100%;font:inherit;color:inherit;min-height:44px;padding:8px 12px;border:2px solid #b8cddd;border-radius:12px;background:#fff}
.kt-study-wrap :is(input,textarea){user-select:text}
.kt-study-wrap button{cursor:pointer;font-weight:700;line-height:1.55}
.kt-study-wrap button:disabled{cursor:default;opacity:.6}
.kt-study-wrap button:not(:disabled):hover{border-color:#06857e}
.kt-study-wrap :focus-visible,.kt-study-entry:focus-visible{outline:3px solid #2271c1;outline-offset:2px}
.kt-study-tools{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(270px,100%),1fr));gap:12px}
.kt-study-tools button{text-align:left;display:grid;gap:5px;padding:18px;color:#135954;align-content:start}
.kt-study-tools strong{font-size:1.12em}
.kt-study-tools span{font-size:.92em;font-weight:500;color:#3e566b}
.kt-study-field,.kt-study-actions{display:flex;align-items:center;gap:10px;flex-wrap:wrap}
.kt-study-panel{background:white;border:1px solid #ccdeea;border-radius:16px;padding:clamp(12px,2vw,23px);display:grid;gap:12px}
.kt-study-panel :is(h2,h3,p){margin:0}
.kt-study-panel h2{font-size:1.15em}
.kt-study-panel .kt-study-main{color:white;background:#155954;border-color:#155954}
.kt-study-task{display:flex;gap:8px 14px;flex-wrap:wrap;align-items:center;border-top:1px solid #deebef;padding:12px 0 0}
.kt-study-task>div{flex:1 1 225px}
.kt-study-task small{display:block;font-size:.9em;color:#37586c}
.kt-study-config{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(216px,100%),1fr));gap:10px}
.kt-study-config label{display:grid;gap:4px;font-weight:600}
.kt-study-config select{width:100%}
</style>
""";
}
