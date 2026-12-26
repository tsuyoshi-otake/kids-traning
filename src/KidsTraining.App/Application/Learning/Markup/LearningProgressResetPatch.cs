namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchLearningProgressReset(string markup)
    {
        markup = ReplaceRequired(
            markup,
            "muted:false, setupName:'', setupGrade:1, calib:null, settings:null,",
            "muted:false, setupName:'', setupGrade:1, calib:null, settings:null, resetConfirming:false, resetMode:'history', resetPin:'', resetError:'',",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "backStart(){this.sfx('select');this.setState({screen:'start'});}",
            "backStart(){this.sfx('select');this.setState({screen:'start',resetConfirming:false,resetPin:'',resetError:''});}\n" + BuildLearningResetMethods(),
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "masteryRows:masteryRows,",
            "masteryRows:masteryRows, resetConfirming:!!S.resetConfirming, resetDialogTitle:S.resetMode==='full'?'すべての学習データをリセットしますか？':'学習履歴をリセットしますか？', resetDialogDescription:S.resetMode==='full'?'単元別練習の進度、学習計画、レベル・XP・星を含む学習データを最初に戻します。学年、保護者PIN、問題数、合格ライン、教科設定は変更しません。':'習熟度・復習予定・クリア履歴・連続記録・単元別練習の進度を最初に戻します。レベル・XP・星はそのまま残します。', resetHasError:!!S.resetError, resetError:S.resetError, requestHistoryReset:()=>this.requestLearningReset('history'), requestFullReset:()=>this.requestLearningReset('full'), cancelLearningReset:event=>this.cancelLearningReset(event), handleResetDialogKey:event=>this.handleResetDialogKey(event), resetPinDots:[0,1,2,3].map(i=>({char:i<S.resetPin.length?'●':''})), resetPinKeys:['1','2','3','4','5','6','7','8','9'].map(n=>({label:n,onClick:()=>this.resetPinPress(n),style:keyTile})).concat([{label:'けす',onClick:()=>this.resetPinDel(),style:keyClear},{label:'0',onClick:()=>this.resetPinPress('0'),style:keyTile},{label:'OK',onClick:()=>this.confirmLearningReset(),style:keyOk}]),",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<!-- kt-parent-data -->",
            BuildLearningResetCards(),
            StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "<!-- kt-parent-reset-dialog -->",
            BuildLearningResetDialog(),
            StringComparison.Ordinal);
        return ReplaceRequired(markup, "</head>", LearningResetStyles + "\n</head>", StringComparison.Ordinal);
    }

    private static string BuildLearningResetMethods()
    {
        return """
  requestLearningReset(mode){
    if(this.state.screen!=='parent'||this.state.parentSection!=='data'||this.state.resetConfirming)return;
    const next=mode==='full'?'full':'history';
    this._learningResetTrigger=next;
    this.sfx('select');
    this.setState({resetConfirming:true,resetMode:next,resetPin:'',resetError:''},()=>{
      const dialog=document.querySelector('.kt-learning-reset-dialog');
      if(!dialog||dialog.open)return;
      dialog.showModal();
      dialog.querySelector('#learning-reset-title').focus();
    });
  }
  cancelLearningReset(event){
    event?.preventDefault();
    if(!this.state.resetConfirming)return;
    const mode=this.state.resetMode;
    this.sfx('select');
    this.setState({resetConfirming:false,resetPin:'',resetError:''},()=>this.restoreLearningResetFocus(mode));
  }
  restoreLearningResetFocus(mode){
    const trigger=this._learningResetTrigger;
    this._learningResetTrigger=null;
    if(this.state.screen==='parent'&&mode===trigger){
      document.querySelector('[data-learning-reset-trigger="'+mode+'"]')?.focus();
    }
  }
  handleResetDialogKey(event){
    if(event.key==='Escape'){
      this.cancelLearningReset(event);
      return;
    }
    if(event.key!=='Tab')return;
    const buttons=event.currentTarget.querySelectorAll('button');
    const first=buttons[0],last=buttons[buttons.length-1];
    const active=document.activeElement;
    if(event.shiftKey&&(active===first||active?.id==='learning-reset-title')){
      event.preventDefault();
      last.focus();
    }else if(!event.shiftKey&&active===last){
      event.preventDefault();
      first.focus();
    }
  }
  resetPinPress(d){if(!this.state.resetConfirming||this.state.resetPin.length>=4)return;this.sfx('tap');this.setState({resetPin:this.state.resetPin+String(d),resetError:''});}
  resetPinDel(){this.sfx('tap');this.setState({resetPin:this.state.resetPin.slice(0,-1),resetError:''});}
  confirmLearningReset(){if(!this.state.resetConfirming)return;if(this.state.resetPin.length!==4){this.sfx('wrong');this.setState({resetError:'保護者PINを4桁で入力してください。'});return;}if(this.state.resetPin!==this.parentPin()){this.sfx('wrong');this.setState({resetPin:'',resetError:'保護者PINが違います。'});return;}this.applyLearningReset(this.state.resetMode,{screen:'parent'});}
  persistLearningReset(current,reset,mode,persisted){
    // localStorage has no multi-key transaction. Publish the profile last
    // and undo only completed writes if any operation throws.
    const undo=[];
    const put=(key,value)=>value===null?localStorage.removeItem(key):localStorage.setItem(key,value);
    const write=(key,value)=>{
      const old=localStorage.getItem(key);
      const next=typeof value==='function'?value(old):value;
      if(next===old)return;
      put(key,next);
      undo.push([key,old]);
    };
    try{
      write(this.studyPlanKey(),raw=>this.studyPlanAfterReset(raw,mode==='full',reset.progressResetAt));
      write(this.unitReviewKey(),raw=>this.unitReviewsAfterReset(raw,current));
      write(this.learningCheckpointKey(),null);
      write(this.learningHistoryKey(),null);
      write('kt_profiles_v1',persisted);
      return true;
    }catch(error){
      let restored=true;
      for(const [key,old] of undo.reverse()){
        try{put(key,old);}catch(restoreError){restored=false;}
      }
      this.setState({resetPin:'',resetError:restored?
        '学習データを保存できませんでした。もう一度お試しください。':
        '一部の記録を元に戻せませんでした。保存先を確認してから再度お試しください。'});
      return false;
    }
  }
  applyLearningReset(mode,options){
    if(mode!=='history'&&mode!=='full')return false;
    const opts=options||{},current=this.curP();
    if(!current)return false;
    this.ensureLearningProfile(current);
    const mastery={},skillStats={},unitStats={},blank={attempts:0,independent:0,assisted:0,revealed:0,errors:0,confidence:.05,reviewStep:0,retentionStep:0,lastAttemptAt:null,nextReviewAt:null,retentionStartedAt:null,masteredAt:null,level:1,stageAttempts:0,stageIndependent:0,evidenceWindow:[],supportDepth:0,half:0,consecutiveBlocks:0,recentQuestionFingerprints:[],multiplicationFacts:{}};
    for(const k of Object.keys(this.topics)){mastery[k]=.05;skillStats[k]={...blank,multiplicationFacts:{}};}
    for(const unit of this.curriculumCatalog())unitStats[unit.id]={...blank,multiplicationFacts:{}};
    const reset={...current,streak:0,passBlockedStreak:0,stars:mode==='full'?0:(Number(current.stars)||0),xp:mode==='full'?0:(Number(current.xp)||0),
      mastery:mastery,skillStats:skillStats,unitStats:unitStats,cleared:{},learningSchema:7,progressResetAt:Date.now()};
    const profiles=this.state.profiles.slice();
    profiles[this.state.profileIdx]=reset;
    const persisted=JSON.stringify(profiles);
    if(!this.persistLearningReset(current,reset,mode,persisted))return false;
    this._lastSaved=persisted;
    this._unitReviewDraft=null;
    this._studyPlan=null;
    this.cancelCheckpointSave();
    this.notifyHistoryCleared();
    this.clearAutoAdvance();
    this._terminalQuestionToken='';
    this.sfx('select');
    this.setState({profiles,unitChoice:null,unitSummary:null,session:null,lastResult:null,input:'',combo:0,
      numMiss:0,numChoices:null,choiceMiss:0,firstReason:'',hsStep:0,hsMistakes:0,hsStepMiss:0,hsStepChoices:null,
      waStep:0,waMistakes:0,waStepMiss:0,waStepChoices:null,waHint:'',waError:'',typed:'',typeMiss:0,
      resetConfirming:false,resetPin:'',resetError:'',screen:opts.screen||'parent'},()=>{
        this.restoreLearningResetFocus(mode);
        if(opts.notifyHost&&window.chrome?.webview?.postMessage)window.chrome.webview.postMessage('kidsTraining.resetApplied:'+mode);
      });
    return true;
  }
""";
    }

    private static string BuildLearningResetCards()
    {
        return """
        <div style="background:#fffaf0; border:4px solid #dfb878; border-radius:24px; padding:18px 22px; display:flex; flex-direction:column; gap:12px;">
          <div style="font-size:20px; font-weight:900; color:#80551f;">学習履歴のみリセット</div>
          <div style="font-size:15px; color:#765f55; line-height:1.6;">習熟度・復習予定・クリア履歴・単元別練習の進度を最初に戻します。レベル・XP・星は残ります。</div>
          <button type="button" data-learning-reset-trigger="history" sc-camel-on-click="{{ requestHistoryReset }}" aria-label="レベルと経験値を残して学習履歴をリセット" style="margin-top:auto; background:#fff; color:#80551f; border:3px solid #c9974c; border-radius:18px; padding:11px 20px; font-size:17px; font-weight:900; cursor:pointer;">履歴のみリセット</button>
        </div>
        <div style="background:#fff8f4; border:4px solid #efb3a2; border-radius:24px; padding:18px 22px; display:flex; flex-direction:column; gap:12px;">
          <div style="font-size:20px; font-weight:900; color:#9b3f2f;">すべてリセット</div>
          <div style="font-size:15px; color:#765f55; line-height:1.6;">履歴に加えて学習計画・レベル・XP・星も最初に戻します。学年・PIN・出題設定は残ります。</div>
          <button type="button" data-learning-reset-trigger="full" sc-camel-on-click="{{ requestFullReset }}" aria-label="学習データをすべてリセット" style="margin-top:auto; background:#fff; color:#b64232; border:3px solid #d96857; border-radius:18px; padding:11px 20px; font-size:17px; font-weight:900; cursor:pointer;">すべてリセット</button>
        </div>
""";
    }

    private static string BuildLearningResetDialog()
    {
        return """
      <sc-if value="{{ resetConfirming }}" hint-placeholder-val="{{ false }}">
        <dialog class="kt-learning-reset-dialog" aria-modal="true" aria-labelledby="learning-reset-title" sc-camel-on-cancel="{{ cancelLearningReset }}" onkeydown="{{ handleResetDialogKey }}">
          <h2 id="learning-reset-title" sc-camel-tab-index="-1">{{ resetDialogTitle }}</h2>
          <p class="kt-learning-reset-description">{{ resetDialogDescription }}</p>
          <div class="kt-learning-reset-pin">保護者PINを入力してください</div>
          <div style="display:flex; justify-content:center; margin:6px 0; height:28px;"><sc-for list="{{ resetPinDots }}" as="d" hint-placeholder-count="4"><span style="width:38px; text-align:center; font-size:22px;">{{ d.char }}</span></sc-for></div>
          <div class="kt-learning-reset-keypad"><sc-for list="{{ resetPinKeys }}" as="k" hint-placeholder-count="12"><button type="button" sc-camel-on-click="{{ k.onClick }}" style="{{ k.style }}">{{ k.label }}</button></sc-for></div>
          <sc-if value="{{ resetHasError }}" hint-placeholder-val="{{ false }}"><div role="alert" style="color:#b42318; font-weight:900; text-align:center; margin-top:12px;">{{ resetError }}</div></sc-if>
          <div class="kt-learning-reset-actions"><button type="button" sc-camel-on-click="{{ cancelLearningReset }}" aria-label="学習データのリセットをやめる">やめる</button></div>
        </dialog>
      </sc-if>
""";
    }

    private const string LearningResetStyles = """
<style id="kt-learning-reset">
  .kt-learning-reset-dialog {
    box-sizing:border-box;
    width:calc(100% - 24px);
    max-width:620px;
    max-height:calc(100vh - 24px);
    max-height:calc(100dvh - 24px);
    margin:auto;
    padding:24px;
    overflow:auto;
    overscroll-behavior:contain;
    background:#fff;
    color:#5f5146;
    border:5px solid #d96857;
    border-radius:24px;
    box-shadow:0 18px 50px rgba(0,0,0,.28);
  }
  .kt-learning-reset-dialog::backdrop { background:rgba(35,28,22,.62); }
  .kt-learning-reset-dialog h2 { margin:0; font-size:25px; line-height:1.35; color:#9b3f2f; }
  .kt-learning-reset-description { margin:10px 0; font-size:16px; line-height:1.6; }
  .kt-learning-reset-pin { font-size:16px; font-weight:900; text-align:center; }
  .kt-learning-reset-keypad { display:grid; grid-template-columns:repeat(3,minmax(0,1fr)); grid-gap:8px; }
  .kt-learning-reset-keypad button { font-family:inherit; height:56px!important; }
  .kt-learning-reset-actions { display:flex; justify-content:flex-end; margin-top:14px; }
  .kt-learning-reset-actions button {
    min-height:44px;
    padding:8px 18px;
    background:#fff;
    color:#5f5146;
    border:3px solid #cfc0ad;
    border-radius:18px;
    font-family:inherit;
    font-size:17px;
    font-weight:900;
    cursor:pointer;
  }
  @media(max-width:480px),(max-height:700px) {
    .kt-learning-reset-dialog { padding:14px; }
    .kt-learning-reset-dialog h2 { font-size:21px; }
    .kt-learning-reset-description { margin:8px 0; font-size:15px; }
    .kt-learning-reset-keypad button { height:44px!important; font-size:22px!important; }
  }
</style>
""";
}
