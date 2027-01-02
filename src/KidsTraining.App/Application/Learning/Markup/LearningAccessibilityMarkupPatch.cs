namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchLearningAccessibility(string markup)
    {
        markup = ReplaceRequired(markup, "\n  renderVals(){", "\n" + """
  // Next and More help both replace the control under the learner's finger.
  // Ignore repeated taps in its old area without disabling the other answers.
  rememberQuizTap(event,idx){
    this._nextTap={idx,until:performance.now()+600,box:event?.currentTarget?.getBoundingClientRect()};
  }
  activeQuizTap(){
    const tap=this._nextTap;
    return tap&&tap.idx===this.state.session?.idx&&performance.now()<tap.until?tap:null;
  }
  activateLearningControl(e){
    if(e.defaultPrevented||e.isComposing||e.keyCode===229||(e.key!=='Enter'&&e.key!==' '))return;
    const target=e.target;
    if(target?.getAttribute?.('role')==='button'){
      e.preventDefault();
      if(!e.repeat)target.click();
      return;
    }
    // Run before the answer handlers so the Enter that submits a number
    // cannot also advance. A focused control keeps its own keyboard action.
    if(globalThis.KtAndroid||e.key!=='Enter'||e.repeat||e.ctrlKey||e.altKey||e.metaKey||e.shiftKey||
       !this.canAdvanceCorrectFeedback()||target?.isContentEditable||
       (target&&target!==document.body&&target!==document.documentElement))return;
    const next=document.querySelector?.('.kt-feedback-next');
    if(next){e.preventDefault();next.click();}
  }
""" + "\n  renderVals(){", StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<div data-screen-label=\"出題\"",
            "<div data-screen-label=\"出題\" sc-camel-on-click-capture=\"{{ guardNextTap }}\"",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "      </sc-if>\n    </div>\n  </sc-if>\n\n  <!-- ============ FEEDBACK ============ -->",
            "      </sc-if>\n      <div class=\"kt-quiz-reveal\" onclick=\"{{ reveal }}\" aria-label=\"答えと説明を見る\">わからない・こたえを みる</div>\n    </div>\n  </sc-if>\n\n  <!-- ============ FEEDBACK ============ -->",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "      next:()=>this.next(),",
            """
      next:event=>{
        if(this.state.screen!=='feedback'||this.state.lastResult!==lr||this._advanceBusy||this.answerCopyPending()||this.foundationRequired()||lr.checked&&this.justTapped())return;
        this.rememberQuizTap(event,this.state.session.idx+1);
        this.next();
      },
      guardNextTap:event=>{
        const box=this.activeQuizTap()?.box;
        if(!box)return;
        const {clientX:x,clientY:y}=event;
        if(x<box.left||x>box.right||y<box.top||y>box.bottom)return;
        event.preventDefault();
        event.stopPropagation();
      },
      reveal:()=>{
        if(!q||this.state.screen!=='quiz'||this.cur()!==q)return;
        if(this.activeQuizTap())return;
        this.revealAnswer();
      },
""",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "let q=null,choices=[],modeNumeric=",
            "let q=null,choices=[],practicePrompt='',modeNumeric=",
            StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "q=this.cur();const t=T[q.topic];topicLabel=t.label;",
            "q=this.cur();const t=T[q.topic];practicePrompt=q.activityPrompt?((q.grade<=3?'やってみよう　':'活動カード＋振り返り：')+q.activityPrompt.replace(/^活動[：:] */,'')):(q.topic==='eigo'?this.englishActivityCue(q):(q.topic==='kokugo'&&q.subtype==='kanji-choice'?'ノートに漢字を書いてから答えよう。':''));topicLabel=t.label;",
            StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "topicLabel:topicLabel, topicChipStyle:",
            "englishRead:sc==='quiz'&&q?this.englishQuestionReader(q):null, topicLabel:topicLabel, hasPracticePrompt:!!practicePrompt, practicePrompt:practicePrompt, topicChipStyle:",
            StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "      </div>\n\n      <!-- NUMERIC -->",
            "      </div>\n      {{ englishRead }}\n      <sc-if value=\"{{ hasPracticePrompt }}\" hint-placeholder-val=\"{{ false }}\"><div style=\"margin-top:10px; background:#eef5ff; border:2px solid #9bb7ef; border-radius:14px; padding:8px 14px; color:#274b8b; font-size:17px; font-weight:700;\">{{ practicePrompt }}</div></sc-if>\n\n      <!-- NUMERIC -->",
            StringComparison.Ordinal);

        markup = markup.Replace(" onclick=", " role=\"button\" tabindex=\"0\" onclick=", StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "role=\"button\" tabindex=\"0\" onclick=\"{{ toggleMute }}\" title=\"おと の オン/オフ\"",
            "role=\"button\" tabindex=\"0\" onclick=\"{{ toggleMute }}\" title=\"おと の オン/オフ\" aria-label=\"音声のオン・オフ\"",
            StringComparison.Ordinal);
        markup = markup.Replace(
            "data-screen-label=\"フィードバック\"",
            "data-screen-label=\"フィードバック\" role=\"status\" aria-live=\"polite\"",
            StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "componentDidMount(){\n    let profiles=this.state.profiles;",
            "componentDidMount(){this._keyActivate=e=>this.activateLearningControl(e);document.addEventListener('keydown',this._keyActivate);\n    let profiles=this.state.profiles;",
            StringComparison.Ordinal);
        markup = ReplaceRequired(
            markup,
            "\n  setSettings(patch){",
            "\n  componentWillUnmount(){if(this._keyActivate)document.removeEventListener('keydown',this._keyActivate);this.stopEnglishSpeech();}\n  setSettings(patch){",
            StringComparison.Ordinal);

        return markup;
    }
}
