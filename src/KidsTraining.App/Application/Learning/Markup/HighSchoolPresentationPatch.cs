namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchHighSchoolPresentation(string markup)
    {
        // Bind copy in the DC template. React still owns the text, ruby, buttons and
        // focus, and switching grades does not require a second pass over the DOM.
        var start = FindUniqueAnchor(markup, "<div data-screen-label=\"開始\"", StringComparison.Ordinal, "learning home");
        var end = FindUniqueAnchor(markup, "<div data-screen-label=\"保護者ダッシュボード\"", StringComparison.Ordinal, "parent dashboard");
        var screens = markup[start..end];
        foreach (var name in new[] { "開始", "単元別とっくん", "はじめの じゅぎょう", "出題", "フィードバック", "合格・解除", "もういちど" })
        {
            var label = $"data-screen-label=\"{name}\"";
            screens = ReplaceRequired(screens, label, label + " data-study-tone=\"{{ studyTone }}\"", StringComparison.Ordinal);
        }
        foreach (var (original, senior) in HighSchoolCaptions)
        {
            var caption = "<sc-if value=\"{{ useSchoolCopy }}\">" + senior + "</sc-if>" +
                "<sc-if value=\"{{ useChildCopy }}\">" + original + "</sc-if>";
            var prefix = original == "✕ やめる" ? "onclick=\"{{ quitQuiz }}\">" : ">";
            var suffix = original is "せいかい！" or "おしい！" ? "" : "<";
            screens = ReplaceRequired(screens, prefix + original + suffix, prefix + caption + suffix, StringComparison.Ordinal);
        }

        // A shown answer was not a mistake, so it has neither the cross nor "almost".
        screens = ReplaceRequired(screens, "<sc-if value=\"{{ useChildCopy }}\">おしい！</sc-if>",
            "<sc-if value=\"{{ useChildCopy }}\">{{ missHeading }}</sc-if>", StringComparison.Ordinal);
        screens = ReplaceRequired(screens, "<svg class=\"kt-feedback-mark kt-mark-batsu\"",
            "<sc-if value=\"{{ showMissMark }}\"><svg class=\"kt-feedback-mark kt-mark-batsu\"", StringComparison.Ordinal);
        const string crossEnd = "d=\"M92 28 Q62.8 62.8 28 92\"/>\n          </svg>";
        screens = ReplaceRequired(screens, crossEnd, crossEnd + "</sc-if>", StringComparison.Ordinal);
        markup = markup[..start] + screens + markup[end..];
        markup = ReplaceRequired(markup, "  renderVals(){", HighSchoolView + "\n  learningView(){", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "const quiet=this._drillSpeechActive||",
            "const quiet=this.highSchoolSurface()||this._drillSpeechActive||", StringComparison.Ordinal);
        return ReplaceRequired(markup, "</head>", HighSchoolStyle + "\n</head>", StringComparison.Ordinal);
    }

    private static readonly (string Original, string Senior)[] HighSchoolCaptions =
    [
        ("♪ こうかおん {{ cueLabel }}", "効果音 {{ cueLabel }}"),
        ("おかえり、{{ profileName }}！", "学習ホーム"),
        ("きょうの れんしゅうを はじめよう", "今日の学習と単元別練習"),
        ("きょうの ミッション", "今回の目標"),
        ("ぜんぶで {{ total }}もん", "全{{ total }}問"),
        ("{{ passLine }}てん いじょうで ごうかく", "合格ライン　{{ passLine }}点以上"),
        ("いまの にがて", "復習候補"),
        ("もういちど やってみよう", "単元別練習で確認できます"),
        ("▶ スタート", "今日の学習を開始"),
        ("📚 {{ unitEntry.title }}", "{{ unitEntry.title }}"),
        ("📒 きろくを みる", "基礎練習の記録"),
        ("📖 やりかた", "例題と解き方"),
        ("やってみる ▶", "問題に進む"),
        ("📖 れい", "例題を見る"),
        ("ゆっくり かんがえよう", "復習ポイント"),
        ("こたえを えらんでね", "選択肢から解答してください"),
        ("わからない・こたえを みる", "解答と解説を見る"),
        ("✕ やめる", "練習を終了"),
        ("せいかい！", "正解"),
        ("おしい！", "{{ reviewHeading }}"),
        ("もんだい", "問題"),
        ("こたえ", "解答"),
        ("✓ ステップで かいけつ できたね！", "手順を確認して正解"),
        ("💡 ヒントを つかって せいかい！", "{{ assistedLabel }}"),
        ("この もんだい：<b>{{ fbScore }}てん</b>", "{{ feedbackMeasure }}"),
        ("どうして？", "解説"),
        ("○ できたね！ つぎへ すすむよ", "解答を確認しました"),
        ("つぎへ ▶", "{{ feedbackAction }}"),
        ("ごうかく！", "合格"),
        ("きょうは <b>{{ clearCorrect }} / {{ total }}</b> てん", "得点　<b>{{ clearCorrect }} / {{ total }}</b>点"),
        ("きょうの ★", "獲得ポイント"),
        ("ごうけい ★", "累計ポイント"),
        ("きょうの XP", "獲得経験値"),
        ("れんぞく", "連続日数"),
        ("🔥 {{ streak }}", "{{ streak }}日"),
        ("つぎは <b>{{ weakNextLabel }}</b> を ふくしゅうするよ → レベルアップ！", "復習候補　<b>{{ weakNextLabel }}</b>"),
        ("▶ べんきょうを つづける", "学習を続ける"),
        ("🔓 パソコンを つかう", "パソコンを使用する"),
        ("ちょうせん {{ retryAttempt }}かいめ", "{{ retryAttempt }}回目"),
        ("つぎは すこし やさしくなるよ", "次回は難易度を調整"),
        ("おしかった！", "今回の振り返り"),
        ("{{ clearCorrect }} / {{ total }} てん ・ ", "{{ clearCorrect }} / {{ total }}点 ・ "),
        ("もういちど ▶", "再挑戦"),
        ("🔑 保護者が かいじょ", "保護者による解除"),
    ];

    private const string HighSchoolView = """
  highSchoolSurface(){
    const {screen,session,unitChoice,lastResult}=this.state;
    if(screen==='unit-picker'||screen==='unit-finish')return unitChoice?.grade>=10;
    if(!['start','quiz','feedback','clear','retry'].includes(screen))return false;
    const question=screen==='feedback'?lastResult?.q:session?.questions?.[session.idx];
    // Unit practice follows the selected year in both directions. In a daily
    // session, keep the student's layout for prerequisite review as well.
    if(session?.unitPractice&&screen!=='start')return (question?.grade??unitChoice?.grade)>=10;
    return this.curP()?.grade>=10||(screen!=='start'&&question?.grade>=10);
  }

  highSchoolRole(q,session){
    if(session.unitPractice)return '単元別練習';
    const step=String(q.practiceStep||'');
    const detail={bridge:'基礎確認',similar:'類題',recall:'解き直し',confirm:'定着確認'}[step];
    if(step.startsWith('spaced-')){
      const [,index,reason]=step.split('-');
      const focus={calculation:'計算過程',conditions:'条件整理',input:'入力確認',concept:'考え方',support:'自力で演習'};
      return '復習 '+(Number(index)+1)+'・'+(focus[reason]||'定着確認');
    }
    let role=q.sessionRole==='review'?'復習':'演習';
    if(q.sessionRole==='target'||q.sessionRole==='exit'){
      const goal=this.targetNeeded(session),done=Math.min(goal,Number(session.targetIndependent)||0);
      role=done>=goal?'目標達成':'初回正解 '+done+' / '+goal+'問';
    }
    return detail?role+'・'+detail:role;
  }

  highSchoolHome(view){
    const names={g1:'加法・減法',g2:'乗法（九九）',h2n:'筆算',h2:'筆算',p2:'括弧のある計算',d3:'除法',
      k1:'漢字・語彙',k2:'漢字・語彙',picture:'絵と英単語',listen:'英語リスニング',spell:'英単語のつづり',
      talk:'英会話',kana:'かなとローマ字',sounds:'英語の発音',sentences:'英文',punct:'句読点と助詞',writing:'作文と読解'};
    for(const card of view.drillCards){
      const reset=this.state.drillAsk===card.id;
      card.badge=card.badge.replace(/^とっくん・/,'').replace(/^(\d+)年生/,'小学$1年');
      card.cardTitle=names[card.id]||card.cardTitle;
      if(card.id==='h2n'||card.id==='h2')card.cardTag=card.id==='h2'?'繰り上がりあり':'繰り上がりなし';
      if(card.progressText==='ぜんぶ おぼえた')card.progressText='習得済み';
      card.actionText=card.actionText.startsWith('つづき')?'続きから':'開始';
      card.resetText=reset?'進捗を消去する':'リセット';
      const subject=card.badge+' '+card.cardTitle+' '+card.cardTag;
      card.ariaLabel=subject+' '+card.progressText+' '+card.actionText;
      card.resetAria=subject+' '+card.resetText;
    }
    for(const filter of view.drillFilters){
      filter.label=filter.aria=({'さんすう':'算数','こくご':'国語','えいご':'英語','キー':'入力'})[filter.label]||filter.label;
    }
    view.drillLogEntryText=view.drillLogEntryText.replace(/^とっくん (\d+)かい$/,'$1回').replace('まだ ないよ','記録なし');
  }

  renderVals(){
    const view=this.learningView(),high=this.highSchoolSurface();
    view.studyTone=high?'senior':'standard';
    view.useSchoolCopy=high;
    view.useChildCopy=!high;
    if(view.isQuiz&&view.modeChoices&&!this.state.choiceMiss&&this.choiceReminderDue(this.state.session,this.cur())){
      view.choiceReminder=high?'問題をよく読み、答えの根拠を考えてから選びましょう。':
        'あわてなくて いいよ。もんだいを よんで、かんがえてから えらぼう。';
    }
    if(view.isFeedback){
      const shown=!!this.state.lastResult?.revealed;
      view.showMissMark=!shown;
      view.missHeading=shown?'いっしょに たしかめよう':'おしい！';
    }
    if(!high)return view;
    const {session,lastResult,lessonVoiceStatus,muted}=this.state;
    if(view.isStart)this.highSchoolHome(view);
    if(view.unitPicker?.chooseLevel){
      view.unitPicker.levelHelp='レベル1から5の順に難易度が上がります。';
      view.unitPicker.practiceHelp='1回最大5問。通常学習の成績やポイントには影響しません。';
    }
    if(view.introLesson.open){
      view.introLesson.audioLabel=lessonVoiceStatus==='playing'?'最初から再生':'例題を読み上げる';
      view.introLesson.notice=muted?'音声はオフです。':lessonVoiceStatus==='error'?'読み上げを利用できません。':'';
    }
    if(view.isQuiz){
      const question=this.cur(),level=this.clamp(Number(question.difficulty)||1,1,5);
      view.questionRoleLabel=this.highSchoolRole(question,session);
      view.questionDifficultyLabel=['入門','基礎','標準','応用','発展'][level-1]+'（レベル'+level+'）';
      view.comboHot=false;
    }
    if(view.isFeedback&&lastResult){
      view.regularCheer=null;
      view.reviewHeading=lastResult.revealed?'解答の確認':'解き方を確認';
      view.assistedLabel=session?.unitPractice?.example===lastResult.q?'例題を参考に正解':
        lastResult.points===1?'ヒントを使って正解':'解き直して正解';
      view.feedbackMeasure=session?.unitPractice?view.qIndex+' / '+view.qTotal+'問 完了':'得点　'+view.fbScore+'点';
      view.feedbackAction=view.qIndex===view.qTotal?'結果を見る':'次の問題へ';
      view.answerCopy.ask=view.answerCopy.showChoices?'解説を確認し、正しい選択肢を選んでください。':'解説を確認し、正しい解答を入力してください。';
      view.answerCopy.missText='解答と照らし合わせて、もう一度試してください。';
    }
    if(view.isRetry){
      const gap=this.scoreShortfall(session),topic=this.sessionTargetLabel(session);
      view.retryGoalText=gap>0?'合格まであと'+view.retryRemaining+'点':'得点基準を達成。初回正解があと'+this.targetShortfall(session)+'問必要です。';
      view.retryAdvice=gap>0?'間違えた問題の条件と解き方を確認してから、再挑戦しましょう。':
        '「'+topic+'」は、初回の解答で正解した問題が目標に加算されます。';
    }
    return view;
  }
""";

    private const string HighSchoolStyle = """
<style id="kt-high-school">
  [data-study-tone=senior] {
    --ink:#172f46; --muted:#435b72; --rule:#c2d1df; --work:#16548a; --soft:#edf4fb;
    color:var(--ink)!important; background:#f5f8fc!important; box-sizing:border-box;
    font-family:"Yu Gothic UI","Hiragino Sans","Noto Sans JP",sans-serif;
    font-variant-numeric:tabular-nums; line-height:1.6; overflow-wrap:anywhere;
  }
  body:has([data-study-tone=senior]) {background:#f5f8fc!important;}
  [data-study-tone=senior],[data-study-tone=senior] *,[data-study-tone=senior] *::before,[data-study-tone=senior] *::after {
    animation:none!important; transition:none!important; text-shadow:none!important;
  }
  [data-study-tone=senior] :is([style*='floaty'],.kt-clear-sparkles,.kt-confetti,.kt-feedback-mark,
    .kt-feedback-rewards,.kt-feedback-xp,.kt-unit-garden) {display:none!important;}
  [data-study-tone=senior] :is(button,[role=button]) {box-shadow:none!important; border-radius:9px!important;}
  [data-study-tone=senior] :is(button,[role=button]):focus-visible {outline:3px solid #16548a!important;outline-offset:3px;}
  [data-study-tone=senior] :is(.kt-hero-card,.kt-clear-card,.kt-unit-summary,.kt-lesson-body,.kt-answer-copy,
    .kt-feedback-answer,.kt-feedback-explanation,.kt-unit-review-how,.kt-feedback-note) {
    background:#fff!important; color:var(--ink)!important; box-shadow:none!important;
    border:1px solid var(--rule)!important; border-radius:12px!important;
  }
  [data-study-tone=senior] :is(.kt-hero-card,.kt-clear-card)>div {color:var(--ink)!important;}
  [data-study-tone=senior] :is(.kt-hero-weak,.kt-feedback-explanation,.kt-unit-review-how) {border-inline-start:4px solid var(--work)!important;}
  [data-study-tone=senior] :is(.kt-drill-filters button,.kt-unit-entry,.kt-log-entry,.kt-unit-tabs button,.kt-unit-list button,
    .kt-unit-summary>button,.kt-lesson-open,.kt-lesson button,.kt-unit-heading button,.kt-unit-quit,.kt-cue-toggle) {
    background:#fff!important; border:1px solid #9cb4ca!important; color:var(--work)!important; font-weight:600!important;
  }
  [data-study-tone=senior] :is(.kt-session-start,.kt-feedback-next,.kt-clear-unlock>[role=button],.kt-unit-primary,
    .kt-unit-summary>button.kt-unit-primary,.kt-lesson-actions button.kt-lesson-start,button[aria-pressed=true]) {
    background:var(--work)!important; border:1px solid var(--work)!important; color:white!important;
  }
  [data-study-tone=senior] :is(.kt-session-start,.kt-feedback-next,.kt-clear-unlock>[role=button]) {
    font-size:20px!important; font-weight:700!important; min-height:48px!important; min-width:0!important; padding:12px 26px!important;
  }

  [data-study-tone=senior][data-screen-label='開始']>div:first-child,
  [data-study-tone=senior][data-screen-label='開始']>div:first-child>div {flex-wrap:wrap;gap:8px;}
  [data-study-tone=senior][data-screen-label='開始']>div:first-child>div:first-child div {color:var(--ink)!important;}
  [data-study-tone=senior][data-screen-label='開始']>div:first-child>div>span:not(.kt-sound-toggle) {
    font-size:16px!important; color:var(--muted)!important; border:1px solid var(--rule)!important; background:white!important;
  }
  [data-study-tone=senior] :is(.kt-hero-row,.kt-drill-grid) {min-width:0;}
  [data-study-tone=senior] :is(.kt-unit-entry,.kt-unit-list button,.kt-unit-tabs button,.kt-unit-summary,
    .kt-drill-card-title,.kt-lesson-body,.kt-lesson-actions button,.kt-lesson-head button) {font-size:clamp(16px,2vw,19px)!important;}
  [data-study-tone=senior] :is(.kt-drill-card-go,.kt-drill-card-tag,.kt-lesson-board,.kt-feedback-label,
    .kt-question-metadata>span,.kt-feedback-note) {
    color:#254b6b!important; background:var(--soft)!important; border:1px solid var(--rule)!important;
    border-radius:8px!important; font-size:16px!important; font-weight:600!important;
  }
  [data-study-tone=senior] .kt-question-metadata>span {white-space:normal!important; max-width:100%; padding:6px 10px!important;}
  [data-study-tone=senior] :is(.kt-unit-meter,.kt-drill-bar) {height:8px!important; background:#dce7f0!important; border:0!important;}
  [data-study-tone=senior] :is(.kt-unit-meter,.kt-drill-bar)>span {display:block!important; background:var(--work)!important;}
  [data-study-tone=senior][data-screen-label='出題']>div:first-child>span:not(.kt-sound-toggle) {display:none!important;}
  [data-study-tone=senior][data-screen-label='出題']>div[role=button] {color:var(--work)!important; border:1px solid #7797b4!important;}
  [data-study-tone=senior] :is(.kt-choice-stage,.kt-lesson-flow,.kt-lesson-step>div,.kt-choice-grid>div) {min-width:0;max-width:100%;}
  [data-study-tone=senior] :is(.kt-question-prompt,.kt-lesson-body h2) {
    font-size:clamp(19px,2.3vw,26px)!important; color:var(--ink); font-weight:650!important;
    line-height:1.85!important; text-align:start!important; overflow-wrap:anywhere!important; padding-inline:0!important;
  }
  [data-study-tone=senior] .kt-choice-instruction {color:var(--muted)!important; font-size:16px!important;}
  [data-study-tone=senior] .kt-choice-grid {max-width:min(100%,940px)!important; grid-template-columns:repeat(2,minmax(0,1fr))!important;}
  [data-study-tone=senior] :is(.kt-choice-button,.kt-answer-copy-choice) {
    font-size:clamp(17px,2vw,21px)!important; font-weight:600!important; line-height:1.65!important;
    min-width:0; min-height:58px!important; overflow-wrap:anywhere; border:1px solid #7797b4!important;
    background:#fff!important; color:var(--ink)!important;
  }
  [data-study-tone=senior] :is(.kt-choice-button,.kt-answer-copy-choice,.kt-unit-list button):is(:focus-visible,:hover) {
    background:var(--soft)!important; border-color:var(--work)!important;
  }
  [data-study-tone=senior] :is(.kt-feedback-title,.kt-clear-title,.kt-unit-finish-line strong) {
    font-size:clamp(22px,3vw,31px)!important; font-weight:700!important;
  }
  [data-study-tone=senior] .kt-feedback-hero-correct {color:#146151;}
  [data-study-tone=senior] .kt-feedback-hero-wrong {color:#894a22;}
  [data-study-tone=senior] :is(.kt-feedback-answer,.kt-feedback-explanation,.kt-answer-copy) {
    width:min(100%,860px)!important; min-width:0!important; max-width:100%!important;
    box-sizing:border-box; padding:clamp(12px,2vw,20px)!important; text-align:start!important;
  }
  [data-study-tone=senior] :is(.kt-feedback-prompt,.kt-feedback-answer-text,.kt-feedback-explanation-body,
    .kt-feedback-explanation-label,.kt-answer-copy-ask,.kt-feedback-score,.kt-unit-review-body) {
    font-size:clamp(17px,2vw,20px)!important; line-height:1.8!important; color:var(--ink)!important;
    overflow-wrap:anywhere!important; text-align:start!important;
  }
  [data-study-tone=senior] :is(.kt-feedback-explanation-body,.kt-feedback-prompt,.kt-unit-review-body) {font-weight:500!important;}
  [data-study-tone=senior] :is(.kt-feedback-answer-text,.kt-feedback-explanation-label) {color:var(--work)!important;}
  @media(min-width:901px) {
    .kt-feedback-screen[data-study-tone=senior] {
      & :is(.kt-feedback-answer,.kt-feedback-explanation,.kt-answer-copy) {
        width:var(--kt-feedback-measure)!important; padding:8px 14px!important;
      }
      & :is(.kt-feedback-prompt,.kt-feedback-answer-text,.kt-feedback-explanation-body,
        .kt-feedback-explanation-label,.kt-answer-copy-ask,.kt-feedback-score,.kt-answer-copy-choice) {
        font-size:clamp(17px,2.2vh,20px)!important; line-height:1.5!important;
      }
    }
  }
  [data-study-tone=senior][data-screen-label='もういちど']>div,
  [data-study-tone=senior][data-screen-label='合格・解除']>div {flex-wrap:wrap;justify-content:center;max-width:100%;text-align:center;}
  [data-study-tone=senior][data-screen-label='もういちど']>div>span,
  [data-study-tone=senior][data-screen-label='合格・解除']>div[style*='560px'] {
    color:var(--muted)!important;background:white!important;border:1px solid var(--rule)!important;border-radius:10px!important;
  }
  [data-study-tone=senior][data-screen-label='もういちど'] [role=button] {
    padding:12px 24px!important; font-size:19px!important; color:var(--work)!important; border:1px solid var(--work)!important;
  }
  [data-study-tone=senior][data-screen-label='もういちど'] [role=button]:first-child {color:white!important;background:var(--work)!important;}
  [data-study-tone=senior] [style*='46px'][style*='900'],[data-study-tone=senior][data-screen-label='もういちど']>div[style*='48px'] {
    font-size:clamp(22px,3vw,30px)!important;
  }
  @media(max-width:700px) {
    [data-study-tone=senior] {padding:14px 12px 26px!important;}
    [data-study-tone=senior]:is(.kt-feedback-screen,[data-screen-label='もういちど'],[data-screen-label='合格・解除']) {padding-top:72px!important;}
    [data-study-tone=senior] .kt-choice-grid {grid-template-columns:minmax(0,1fr)!important;gap:9px!important;margin-top:14px!important;}
    [data-study-tone=senior] .kt-question-metadata {gap:6px!important;}
    [data-study-tone=senior] .kt-feedback-row {grid-template-columns:minmax(0,1fr); justify-items:start; gap:6px;}
    [data-study-tone=senior].kt-feedback-screen .kt-feedback-next {padding-inline:8px!important;}
    [data-study-tone=senior][data-screen-label='開始']>div>div {min-width:0;}
    [data-study-tone=senior] .kt-clear-card {width:min(40vw,170px)!important;padding:10px!important;}
    [data-study-tone=senior] .kt-clear-card>div+div {font-size:22px!important;}
  }
  /* Leave space for the reveal action below four stacked choices. */
  @media(max-width:700px) and (max-height:700px) {
    [data-study-tone=senior] .kt-question-metadata>span {font-size:14px!important; padding:4px 6px!important;}
    [data-study-tone=senior] .kt-choice-stage .kt-question-prompt {line-height:1.5!important;}
    [data-study-tone=senior] .kt-choice-grid {grid-auto-rows:minmax(48px,auto); gap:6px!important; margin-top:8px!important;}
    [data-study-tone=senior] .kt-choice-grid .kt-choice-button {min-height:48px!important; padding:4px 6px!important;}
  }
</style>
""";
}
