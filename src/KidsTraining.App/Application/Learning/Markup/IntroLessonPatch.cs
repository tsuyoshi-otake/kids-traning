namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // A lesson covers the already prepared question, without creating another
    // assessment, moving the session cursor or writing lesson UI into a checkpoint.
    private static string PatchIntroLesson(string markup)
    {
        markup = ReplaceRequired(markup, "q.sessionRole=role;",
            "q.sessionRole=role;this.offerIntroLesson(p,s,q);", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "  curriculumCatalog(){",
            IntroLessonScript + IntroLessonExamples + IntroLessonPrimaryExamples + "\n  curriculumCatalog(){", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "isQuiz:sc==='quiz',",
            "isQuiz:sc==='quiz'&&!this.introLessonOpen(),introLesson:this.introLessonView(),", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "  <sc-if value=\"{{ isQuiz }}\" hint-placeholder-val=\"{{ false }}\">",
            IntroLessonTemplate + "\n  <sc-if value=\"{{ isQuiz }}\" hint-placeholder-val=\"{{ false }}\">", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "{{ learningActivity }}",
            "{{ learningActivity }}\n        <sc-if value=\"{{ introLesson.available }}\" hint-placeholder-val=\"{{ false }}\"><button type=\"button\" class=\"kt-lesson-open\" onclick=\"{{ introLesson.onReview }}\">📖 れい</button></sc-if>",
            StringComparison.Ordinal);
        // Quiz controls are absent while the preview is visible. Its physical
        // keyboard handlers are document listeners, so guard those separately.
        foreach (var handler in new[] { "_typeKeyHandler", "_mathKeyHandler" })
        {
            var start = "this." + handler + "=e=>{";
            markup = ReplaceRequired(markup, start, start + "if(this.introLessonOpen())return;", StringComparison.Ordinal);
        }
        markup = ReplaceRequired(markup, "componentWillUnmount(){",
            "componentWillUnmount(){this.stopLessonVoice();", StringComparison.Ordinal);
        return ReplaceRequired(markup, "</helmet>", IntroLessonStyle + "\n</helmet>", StringComparison.Ordinal);
    }

    private const string IntroLessonScript = """

  offerIntroLesson(p,s,q){
    // The way to solve comes before the first question of a unit, before a kind of
    // question that is new, and again after that kind was missed twice in a row.
    const stat=p.unitStats?.[q.unitId],unit=this.curriculumUnit(q.unitId);
    if(s.unitPractice||!unit||!stat||stat.retentionStartedAt||stat.masteredAt||!['mixed','target','review'].includes(q.sessionRole))return;
    const review=q.sessionRole==='review',opening=!stat.attempts&&!review,state=this.lessonRecord(stat)[this.lessonCode(q)];
    const wanted=state===2||state===undefined&&!review;
    // Leave room to practise: two questions in a row never both start with an example.
    if(!opening&&(!wanted||this._introOffered?.has(s.questions.at(-1))))return;
    // Later in a unit, an example of another kind would only be a detour.
    const fits=!!this.introLessonExample(unit,q).kind;
    if(!opening&&!fits)return;
    if(fits)this.recordLesson(stat,q,true);
    if(!this._introOffered)this._introOffered=new WeakSet();
    this._introOffered.add(q);
    this.markIntroLesson(q);
  }
  lessonRecord(stat){
    // Per kind of question: 0 after a success or an example, 1 after one miss, and 2
    // when an example is due. A kind that is absent was not met yet. No unit has more
    // than 25 kinds. Imported progress is read defensively.
    if(!stat?.lessons||typeof stat.lessons!=='object')return {};
    return Object.fromEntries(Object.entries(stat.lessons)
      .filter(([code,miss])=>/^[a-z0-9]{2,16}$/.test(code)&&[0,1,2].includes(miss)).slice(-32));
  }
  recordLesson(stat,q,clear){
    const lessons=this.lessonRecord(stat),code=this.lessonCode(q);
    lessons[code]=clear?0:lessons[code]===0?1:2;
    stat.lessons=lessons;
  }
  lessonKind(q){
    // One way to solve covers every letter, word, key or fact of a set.
    const skill=this.practiceSkill(q);
    if(q.skill)return skill;
    if(q.topic==='moji'&&q.subtype!=='kotoba')return q.subtype;
    if(q.topic==='kokugo')return 'kanji-'+q.subtype;
    if(q.subtype==='particle-blank')return 'particle';
    if(q.topic==='keyboard')return 'key';
    if(q.multiplicationFactKey&&q.memoryAssessment)return 'table';
    if(q.isOrder)return 'ordinal';
    if(q.grade===1&&q.figureKind&&!q.subtype&&q.figureKind!=='join')
      return ['sphere','cylinder','box'].includes(q.figureKind)?'solid':'plane';
    return skill;
  }
  lessonCode(q){return this.questionFingerprint(q.topic+'|'+this.lessonKind(q));}
  markIntroLesson(q,practice){
    // A worked example counts as help in unit practice. Audio alone does not.
    if(practice)practice.example=q;
    // Object identity deliberately does not survive checkpoint serialization.
    // A restored question resumes directly with the same partial answer.
    if(!this._introQuestions)this._introQuestions=new WeakSet();
    this._introQuestions.add(q);
  }
  introLessonQuestion(){
    const s=this.state.session;
    if(this.state.screen!=='quiz'||!s)return null;
    const q=this.cur();
    // A review has no example button. It only shows the one offered before the question.
    return q?.unitId&&(s.unitPractice||q.sessionRole==='target'||q.sessionRole==='mixed'||
      q.sessionRole==='review'&&this._introQuestions?.has(q))?q:null;
  }
  introLessonOpen(){
    const q=this.introLessonQuestion();
    return !!q&&!!this._introQuestions?.has(q);
  }
  setIntroLesson(q,show){
    if(!q||q!==this.introLessonQuestion())return;
    this.stopEnglishSpeech();
    this.stopLessonVoice();
    if(show)this.markIntroLesson(q,this.state.session?.unitPractice);else this._introQuestions?.delete(q);
    this.setState({lessonVoiceStatus:''});
    globalThis.window?.scrollTo?.(0,0);
  }
  stopLessonVoice(){
    const playback=this._lessonVoice;
    if(!playback)return;
    this._lessonVoice=null;
    clearTimeout(playback.timer);
    this.stopDrillSpeech();
  }
  playLessonVoice(q,example){
    if(q!==this.introLessonQuestion()||!this.introLessonOpen()||this.state.muted)return;
    this.stopLessonVoice();
    const text=(example.voice||[example.prompt,example.why,example.result].join('。')).replace(/[。？！?!]+。/g,'。')
      .replace(/[＋+]/g,' たす ').replace(/[−－]/g,' ひく ').replace(/×/g,' かける ').replace(/÷/g,' わる ').replace(/＝/g,' は ');
    const parts=this.questionVoiceParts(q,text);
    const playback={timer:null};
    this._lessonVoice=playback;
    const finish=status=>{
      if(this._lessonVoice!==playback)return;
      this.stopLessonVoice();
      if(q===this.introLessonQuestion()&&this.introLessonOpen())this.setState({lessonVoiceStatus:status});
    };
    const next=()=>{
      if(this._lessonVoice!==playback)return;
      const value=parts.shift();
      if(!value){finish('');return;}
      const read=this.drillSpeak(value,ok=>{
        if(ok)next();else finish(ok===null?'':'error');
      },q.topic==='eigo'&&/^[A-Za-z]/.test(value),false,q.grade<=3?'lesson':false);
      if(!read)finish('error');
    };
    this.setState({lessonVoiceStatus:'playing'});
    playback.timer=setTimeout(()=>finish('error'),45000);
    next();
  }
  introLessonView(){
    const q=this.introLessonQuestion(),unit=q&&this.curriculumUnit(q.unitId);
    if(!unit)return {open:false,available:false};
    if(!this.introLessonOpen())return {open:false,available:true,onReview:()=>this.setIntroLesson(q,true)};
    const sample=this.introLessonExample(unit,q),status=this.state.lessonVoiceStatus;
    const render=text=>this.gradeText(unit.grade,text);
    const flow=sample.flow?sample.flow.split('|').map((part,i)=>({text:render(part),arrow:i>0})):[];
    const reader=unit.grade<=3&&!this.state.muted?{role:'button',tabIndex:0,
      title:status==='playing'?'とめる':'れいを きく',onClick:()=>{
        if(q!==this.introLessonQuestion()||!this.introLessonOpen())return;
        if(this._lessonVoice){this.stopLessonVoice();this.setState({lessonVoiceStatus:''});}
        else this.playLessonVoice(q,sample);
      }}:null;
    return {
      open:true,available:false,title:render(unit.label),
      prompt:render(sample.prompt),reader,why:render(sample.why),
      result:render(sample.result),flow:flow,diagram:sample.diagram||null,
      hasDiagram:!!sample.diagram,hasFlow:flow.length>0,hasBoard:!!sample.diagram||flow.length>0,onStart:()=>this.setIntroLesson(q,false),
      canListen:!this.state.muted,
      audioLabel:status==='playing'?'🔊 はじめから きく':
        unit.grade<=3&&typeof window!=='undefined'&&window.__kidsTrainingHost?.aiSpeech?'🔊 AIの こえで きく':'🔊 きいてみる',
      notice:this.state.muted?'おとは オフだよ。':status==='error'?'おとが でないよ。もじで みてね。':'',
      onListen:()=>this.playLessonVoice(q,sample)
    };
  }
""";

    private const string IntroLessonTemplate = """
  <sc-if value="{{ introLesson.open }}" hint-placeholder-val="{{ false }}">
    <div data-screen-label="はじめの じゅぎょう" class="kt-lesson">
      <div class="kt-lesson-head">
        <strong>📖 やりかた</strong>
        <button type="button" class="kt-drill-mode-back" onclick="{{ introLesson.onStart }}">スキップ</button>
        <button type="button" onclick="{{ toggleMute }}" class="kt-sound-toggle" title="おと の オン/オフ" aria-label="音声のオン・オフ">{{ muteIcon }}</button>
      </div>
      <div class="kt-lesson-body">
        <div class="kt-lesson-topic">{{ introLesson.title }}</div>
        <h2><span data-read-prompt role="{{ introLesson.reader.role }}" tabindex="{{ introLesson.reader.tabIndex }}" title="{{ introLesson.reader.title }}" onclick="{{ introLesson.reader.onClick }}">{{ introLesson.prompt }}</span></h2>
        <sc-if value="{{ introLesson.hasBoard }}" hint-placeholder-val="{{ true }}"><div class="kt-lesson-board">
          <sc-if value="{{ introLesson.hasDiagram }}" hint-placeholder-val="{{ false }}"><div class="kt-lesson-art">{{ introLesson.diagram }}</div></sc-if>
          <sc-if value="{{ introLesson.hasFlow }}" hint-placeholder-val="{{ true }}"><div class="kt-lesson-flow">
            <sc-for list="{{ introLesson.flow }}" as="step" hint-placeholder-count="2">
              <sc-if value="{{ step.arrow }}" hint-placeholder-val="{{ false }}"><span aria-hidden="true">→</span></sc-if>
              <strong>{{ step.text }}</strong>
            </sc-for>
          </div></sc-if>
        </div></sc-if>
        <div class="kt-lesson-step"><span>1</span><div>{{ introLesson.why }}</div></div>
        <div class="kt-lesson-step kt-lesson-result"><span>2</span><div>{{ introLesson.result }}</div></div>
      </div>
      <div class="kt-lesson-actions">
        <span role="status">{{ introLesson.notice }}</span>
        <sc-if value="{{ introLesson.canListen }}" hint-placeholder-val="{{ false }}"><button type="button" onclick="{{ introLesson.onListen }}">{{ introLesson.audioLabel }}</button></sc-if>
        <button type="button" class="kt-lesson-start" onclick="{{ introLesson.onStart }}">やってみる ▶</button>
      </div>
    </div>
  </sc-if>
""";

    private const string IntroLessonStyle = """
<style id="kt-intro-lesson">
  .kt-lesson {width:min(100%,980px);margin:auto;display:flex;flex-direction:column;gap:14px;min-height:100vh;padding:20px 24px 26px;color:#233e5a;font-size:clamp(19px,2.2vw,27px);font-weight:700;}
  .kt-lesson-head,.kt-lesson-actions,.kt-lesson-board,.kt-lesson-flow {display:flex;align-items:center;justify-content:center;flex-wrap:wrap;gap:12px;}
  .kt-lesson-head strong {margin-right:auto;}
  .kt-lesson button,.kt-lesson-open {font:inherit;font-size:18px;font-weight:800;cursor:pointer;background:white;border:2px solid #b3cce2;color:#225276;border-radius:18px;min-height:46px;padding:6px 16px;}
  .kt-lesson-open {font-size:16px;min-height:36px;padding:3px 10px;}
  .kt-lesson button:focus-visible,.kt-lesson-open:focus-visible {outline:4px solid #265fbc;outline-offset:3px;}
  .kt-lesson-body {margin:auto 0;background:white;padding:16px clamp(14px,3vw,40px);border:3px solid #f0dfc6;border-radius:26px;line-height:1.6;overflow-wrap:anywhere;}
  .kt-lesson-topic {font-size:.75em;color:#58687a;}
  .kt-lesson h2 {font-size:1.18em;line-height:1.5;margin:8px 0 16px;}
  .kt-lesson-board {background:#edf6ff;border-radius:20px;padding:18px;gap:18px;}
  .kt-lesson-art {width:min(208px,100%);}
  .kt-lesson-art:has(.kt-data-figure) {width:100%;}
  /* A row of eight cells has to fit, or its label for the right end sits on the seventh. */
  .kt-lesson-art:has(.kt-row-ends) {width:min(250px,100%);}
  .kt-lesson-art .kt-data-figure {margin:0 auto;}
  .kt-lesson-art .kt-data-figure svg {max-height:260px;width:100%;}
  .kt-lesson-art svg {display:block;width:auto;height:auto;max-width:100%;max-height:160px;margin:auto;}
  /* The abacus is drawn for a whole question. Here it is a picture beside
     the steps, so it is scaled down and its beads keep their own look. */
  .kt-lesson-art:has(.kt-soroban) {width:min(620px,100%);}
  .kt-lesson-art .kt-soroban {zoom:.6;display:flex;flex-direction:column;width:auto;margin:0;padding:14px;gap:10px;font-size:26px;text-align:center;}
  .kt-lesson-art .kt-soroban-help {margin:0;}
  .kt-lesson-art .kt-soroban-board {margin:0 auto;}
  .kt-lesson-art .kt-soroban-place {font-size:23px;}
  .kt-lesson .kt-soroban-bead {min-height:0;height:44px;padding:3px 0;border:0;border-radius:0;background:transparent;font-size:18px;}
  .kt-lesson-flow {font-size:1.08em;line-height:1.5;color:#235886;}
  .kt-lesson-flow strong {max-width:100%;background:#fff;padding:6px 14px;border-radius:14px;border-bottom:3px solid #add5ff;white-space:pre-line;}
  .kt-lesson-step {display:flex;gap:14px;align-items:baseline;margin:16px 0 0;}
  .kt-lesson-step>span {color:white;background:#30659b;min-width:1.7em;border-radius:50%;text-align:center;}
  .kt-lesson-result {color:#126851;}
  .kt-lesson-result>span {background:#128067;}
  .kt-lesson-actions {font-size:17px;}
  .kt-lesson-actions .kt-lesson-start {background:#126b54;color:white;border-color:#11614d;font-size:22px;padding:10px 24px;}
  @media(min-width:901px){
    .kt-lesson {width:min(100%,1280px);padding:12px 22px;gap:8px;font-size:clamp(17px,2.4vh,23px);}
    .kt-lesson .kt-lesson-body {padding:12px 18px;font-size:inherit!important;}
    .kt-lesson .kt-lesson-body h2 {font-size:1.1em!important;line-height:1.6!important;margin:4px 0 8px;}
    .kt-lesson-board {padding:10px;gap:10px;}
    .kt-lesson-step {margin-top:8px;gap:10px;}
    .kt-lesson-board:has(.kt-lesson-art) {
      display:grid;grid-template-columns:minmax(0,2fr) minmax(0,3fr);justify-items:center;
    }
    .kt-lesson-board:has(.kt-lesson-art):not(:has(.kt-lesson-flow)) {grid-template-columns:minmax(0,1fr);}
    .kt-lesson-art .kt-soroban {flex-direction:row;align-items:center;gap:28px;text-align:left;}
    .kt-lesson-art .kt-soroban-board {flex:0 0 360px;}
    .kt-lesson-art .kt-data-figure svg {max-height:24vh;}
  }
  @media(max-width:620px),(max-height:670px){
    .kt-lesson {font-size:18px;padding:10px;gap:8px;}
    .kt-lesson-body {padding:12px;}
    .kt-lesson-board,.kt-lesson-flow,.kt-lesson-actions,.kt-lesson-head {gap:6px;}
    .kt-lesson-board {padding:12px;}
    .kt-lesson-step {margin-top:10px;gap:8px;}
    .kt-lesson-art svg {max-height:114px;}
    .kt-lesson button {padding:6px 9px;font-size:16px;}
  }
</style>
""";
}
