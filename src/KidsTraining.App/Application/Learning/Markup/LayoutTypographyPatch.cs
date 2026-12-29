namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string PatchLayoutAndTypography(string markup)
    {
        markup = ReplaceRequired(
            markup,
            "<html><head>",
            "<html lang=\"ja\"><head>",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "</head>",
            BuildLayoutTypographyStyles() + "\n</head>",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "isPlainEq=modeNumeric;",
            "isPlainEq=modeNumeric&&q.topic!=='story'&&!/[=＝?？□]/.test(q.prompt);",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<div style=\"font-size:72px; font-weight:900;\">{{ prompt }} = ?</div>",
            "<div class=\"kt-question-prompt kt-numeric-prompt\" style=\"{{ promptStyle }}\">{{ prompt }}<sc-if value=\"{{ isPlainEq }}\" hint-placeholder-val=\"{{ true }}\"> = ?</sc-if></div>",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<div style=\"flex:1; display:flex; gap:30px; margin-top:18px; align-items:stretch;\">",
            "<div class=\"kt-numeric-layout\" style=\"flex:1; display:flex; gap:30px; margin-top:18px; align-items:stretch;\">",
            StringComparison.Ordinal);

        markup = ReplaceRequiredOccurrences(
            markup,
            "<div style=\"width:300px; flex:none; display:grid; grid-template-columns:repeat(3,1fr); gap:12px; align-content:start;\">",
            "<div class=\"kt-keypad\" style=\"width:300px; flex:none; display:grid; grid-template-columns:repeat(3,1fr); gap:12px; align-content:start;\">",
            StringComparison.Ordinal,
            expectedOccurrences: 2);

        markup = ReplaceRequired(
            markup,
            "<div style=\"{{ promptStyle }}\">{{ prompt }}</div>",
            "<div class=\"kt-question-prompt\" style=\"{{ promptStyle }}\">{{ prompt }}</div>",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<div style=\"font-size:60px; font-weight:900; text-align:center; white-space:nowrap;\">{{ calibPrompt }}{{ calibEq }}</div>",
            "<div class=\"kt-question-prompt kt-calibration-prompt\">{{ calibPrompt }}{{ calibEq }}</div>",
            StringComparison.Ordinal);

        markup = markup.Replace(
            "<div style=\"font-size:46px; font-weight:900; text-align:center; margin-bottom:10px;\">{{ calibKokuPre }}",
            "<div class=\"kt-question-prompt kt-kokugo-prompt\">{{ calibKokuPre }}",
            StringComparison.Ordinal);
        markup = markup.Replace(
            "<div style=\"font-size:46px; font-weight:900; text-align:center; margin-bottom:10px;\">{{ kokuPre }}",
            "<div class=\"kt-question-prompt kt-kokugo-prompt\">{{ kokuPre }}",
            StringComparison.Ordinal);

        markup = markup.Replace(
            "<div onclick=\"{{ c.onClick }}\" style=\"{{ c.style }}\">{{ c.text }}</div>",
            "<div class=\"kt-choice\" onclick=\"{{ c.onClick }}\" style=\"{{ c.style }}\">{{ c.text }}</div>",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<div style=\"flex:1; display:flex; flex-direction:column; align-items:center; justify-content:center; margin-top:10px;\">",
            "<div class=\"kt-choice-stage\" style=\"flex:1; display:flex; flex-direction:column; align-items:center; justify-content:center; margin-top:10px;\">",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<div style=\"font-size:20px; color:#9a8662;\">こたえを えらんでね</div>",
            "<div class=\"kt-choice-instruction\" style=\"font-size:20px; color:#9a8662;\">こたえを えらんでね</div>",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<div style=\"display:flex; flex-direction:column; gap:10px; align-items:flex-start; margin:8px auto 10px; width:100%; max-width:720px; min-width:0; box-sizing:border-box; overflow-x:auto; overscroll-behavior-inline:contain; padding:0 2px;\">",
            "<div class=\"kt-measure-visual\" style=\"display:flex; flex-direction:column; gap:10px; align-items:flex-start; margin:8px auto 10px; width:100%; max-width:720px; min-width:0; box-sizing:border-box; overflow-x:auto; overscroll-behavior-inline:contain; padding:0 2px;\">",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<div role=\"img\" aria-label=\"{{ mrow.ariaLabel }}\" style=\"display:flex; align-items:center; gap:10px; width:max-content; max-width:none;\">",
            "<div class=\"kt-measure-row\" data-viz-kind=\"{{ mrow.vizKind }}\" role=\"img\" aria-label=\"{{ mrow.ariaLabel }}\" style=\"display:flex; align-items:center; gap:10px; width:max-content; max-width:none;\">",
            StringComparison.Ordinal);

        markup = markup.Replace(
            "style=\"display:grid; grid-template-columns:1fr 1fr; gap:18px; margin-top:22px; width:660px; max-width:90%;\"",
            "class=\"kt-choice-grid\" style=\"display:grid; grid-template-columns:1fr 1fr; gap:16px; margin-top:24px; width:1120px; max-width:100%;\"",
            StringComparison.Ordinal);
        markup = markup.Replace(
            "style=\"display:grid; grid-template-columns:1fr 1fr; gap:18px; margin-top:18px; width:660px; max-width:90%;\"",
            "class=\"kt-choice-grid\" style=\"display:grid; grid-template-columns:1fr 1fr; gap:16px; margin-top:24px; width:1120px; max-width:100%;\"",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "<div style=\"font-size:26px; color:#5b5040; margin-top:10px;\">{{ fbPrompt }} = <b>{{ fbAnswer }}</b></div>",
            "<div class=\"kt-feedback-answer\"><div class=\"kt-feedback-row\"><span class=\"kt-feedback-label\">もんだい</span><span class=\"kt-feedback-prompt\">{{ fbPrompt }}</span></div><div class=\"kt-feedback-row\"><span class=\"kt-feedback-label kt-answer-label\">こたえ</span><b class=\"kt-feedback-answer-text\">{{ fbAnswer }}</b></div></div>",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "const plen=String(q.prompt||'').length;promptStyle='font-size:'+(plen>16?30:(plen>11?40:54))+'px; font-weight:900; text-align:center; margin-bottom:6px; white-space:'+(plen>16?'normal':'nowrap')+'; max-width:880px; line-height:1.35;';",
            "const plen=String(q.prompt||'').length,promptSize=plen>48?28:(plen>32?32:(plen>20?36:(plen>12?44:56)));promptStyle='font-size:calc('+promptSize+'px * var(--kt-prompt-scale, 1)); font-weight:900; text-align:center; margin-bottom:8px; white-space:pre-line; max-width:min(880px,92vw); line-height:1.65; padding:.5em 16px .15em; overflow-wrap:break-word; word-break:normal;';",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "let calibIdx=0,calibTotal=0,calibProgStyle='',calibTopicLabel='',calibTopicChipStyle='',calibChoices=[],calibIsKokugo=false,calibIsPlain=true,calibPrompt='',calibKokuPre='',calibKokuWord='',calibKokuPost='';",
            "let calibIdx=0,calibTotal=0,calibProgStyle='',calibTopicLabel='',calibTopicChipStyle='',calibChoices=[],calibIsKokugo=false,calibIsPlain=true,calibPrompt='',calibEq='',calibKokuPre='',calibKokuWord='',calibKokuPost='';",
            StringComparison.Ordinal);

        markup = ReplaceRequired(
            markup,
            "else{calibPrompt=this.questionRich(cq,'prompt',cq.prompt);}}",
            "else{calibPrompt=this.questionRich(cq,'prompt',cq.prompt);}calibEq=cq.mode==='num'&&!/[=?]/.test(String(cq.prompt||''))?' = ?':'';}",
            StringComparison.Ordinal);
        markup = ReplaceBlock(
            markup,
            "calibEq:",
            ", calibKokuPre:",
            "calibEq:calibEq");

        markup = ReplaceRequired(
            markup,
            "it.t+'　もんだい： '+it.q",
            "it.t+'\\nもんだい： '+it.q",
            StringComparison.Ordinal);

        return markup;
    }

    private static string BuildLayoutTypographyStyles()
    {
        return """
<style id="kt-layout-typography">
  :root {
    --kt-space-1: 4px;
    --kt-space-2: 8px;
    --kt-space-3: 12px;
    --kt-space-4: 16px;
    --kt-space-6: 24px;
    --kt-space-8: 32px;
    --kt-focus: #2563eb;
    --kt-ink: #3a3326;
    --kt-muted: #765f3d;
    --kt-paper: #fffdf8;
    --kt-border: #e7d6b6;
    --kt-feedback-measure: min(760px, 92vw);
    --kt-choice-max: 1120px;
  }

  body {
    text-rendering: optimizeLegibility;
    -webkit-font-smoothing: antialiased;
  }

  [data-screen-label] {
    -webkit-user-select: none;
    user-select: none;
  }

  input,
  textarea,
  [contenteditable="true"] {
    -webkit-user-select: text;
    user-select: text;
  }

  ruby {
    ruby-position: over;
    ruby-align: center;
  }

  rt {
    font-size: .46em;
    font-weight: 700;
    line-height: 1;
    letter-spacing: 0;
  }

  .kt-question-prompt {
    max-width: min(880px, 92vw) !important;
    padding: .5em var(--kt-space-4) .15em !important;
    margin: 0 auto var(--kt-space-2) !important;
    color: var(--kt-ink);
    font-weight: 900 !important;
    line-height: 1.65 !important;
    letter-spacing: .01em;
    text-align: center !important;
    white-space: pre-line !important;
    overflow-wrap: break-word;
    word-break: normal;
    line-break: strict;
    text-wrap: pretty;
  }

  .kt-numeric-prompt {
    max-width: min(1120px, 96%) !important;
    font-variant-numeric: tabular-nums;
  }

  .kt-calibration-prompt,
  .kt-kokugo-prompt {
    font-size: clamp(30px, 3.5vw, 48px) !important;
  }

  .kt-choice-instruction:has(+ .kt-choice-reminder) { display:none; }
  .kt-choice-reminder {
    max-width:100%; box-sizing:border-box; padding:6px 14px; border-radius:14px;
    background:#e7f5ee; color:#15543e; font-size:clamp(16px,2vw,21px);
    font-weight:800; line-height:1.45; text-align:center; text-wrap:balance;
  }
  .kt-choice-grid {
    width: min(var(--kt-choice-max), 100%) !important;
    max-width: none !important;
    grid-template-columns: repeat(2, minmax(0, 1fr)) !important;
    grid-auto-rows: minmax(80px, auto);
    gap: var(--kt-space-4) !important;
    margin-top: var(--kt-space-6) !important;
  }

  .kt-choice-stage {
    box-sizing: border-box;
    width: 100%;
    min-width: 0;
  }

  /* Grade-2 table fill-ins show the source graph and its counts as aligned
     columns. Keeping each category on one shared row prevents eight visual
     rows from pushing the answer choices below a 768px-high viewport. */
  .kt-measure-visual:has(> .kt-measure-row[data-viz-kind="chart"]):has(> .kt-measure-row[data-viz-kind="table"]) {
    display: grid !important;
    grid-template-columns: repeat(2, max-content) !important;
    grid-template-rows: repeat(4, max-content);
    grid-auto-flow: column;
    justify-content: center;
    align-items: center;
    gap: var(--kt-space-2) var(--kt-space-6) !important;
    max-width: 1000px !important;
    margin: var(--kt-space-1) auto var(--kt-space-2) !important;
  }

  .kt-choice,
  .kt-choice-button {
    box-sizing: border-box;
    width: 100%;
    min-width: 0;
    max-width: 100%;
    min-height: 80px !important;
    padding: var(--kt-space-3) var(--kt-space-4) !important;
    font-size: clamp(21px, 1.8vw, 26px) !important;
    line-height: 1.5 !important;
    text-align: center;
    white-space: normal !important;
    overflow-wrap: break-word;
    word-break: normal;
    line-break: strict;
    text-wrap: pretty;
    overflow: visible;
  }

  .kt-choice ruby,
  .kt-choice-button ruby {
    white-space: normal;
  }

  /* Ruby and its adjacent text must share inline line-breaking. The template's
     flex button otherwise puts each annotation in a separate, unwrapped item. */
  .kt-choice-button:has(ruby) {
    display: block !important;
    align-content: center;
  }

  .kt-feedback-answer {
    display: grid;
    gap: var(--kt-space-3);
    width: fit-content;
    min-width: min(460px, 92vw);
    max-width: var(--kt-feedback-measure);
    margin-top: var(--kt-space-4);
    padding: var(--kt-space-4) var(--kt-space-6);
    border: 3px solid var(--kt-border);
    border-radius: 20px;
    background: var(--kt-paper);
    color: #5b5040;
    font-size: clamp(20px, 2vw, 28px);
    line-height: 1.65;
  }

  .kt-feedback-screen {
    width: 100%;
    min-height: 100dvh !important;
    padding: clamp(20px, 3vh, 32px) clamp(20px, 4vw, 48px) !important;
    justify-content: safe center !important;
  }

  .kt-feedback-hero {
    display: flex;
    align-items: center;
    justify-content: center;
    gap: var(--kt-space-6);
    animation: rise .4s ease-out both;
  }

  .kt-feedback-mark {
    display: block;
    flex: none;
    width: 152px;
    height: 152px;
    fill: none;
    stroke: currentColor;
    stroke-linecap: round;
    stroke-linejoin: round;
  }

  .kt-mark-hanamaru {
    stroke-width: 6;
  }

  .kt-mark-batsu {
    stroke-width: 10;
  }

  /* Every mark path declares pathLength="100", so one dash length draws them all. */
  .kt-mark-petals,
  .kt-mark-swirl,
  .kt-mark-stroke {
    stroke-dasharray: 100;
    stroke-dashoffset: 100;
    animation: kt-draw-mark .42s ease-out both;
  }

  .kt-mark-swirl {
    animation-duration: .62s;
    animation-delay: .3s;
  }

  .kt-mark-stroke-b {
    animation-delay: .16s;
  }

  @keyframes kt-draw-mark {
    to {
      stroke-dashoffset: 0;
    }
  }

  .kt-feedback-title {
    font-size: clamp(44px, 4vw, 58px);
    font-weight: 900;
    line-height: 1.15;
  }

  .kt-feedback-hero-correct {
    color: #2f7d44;
  }

  .kt-feedback-hero-wrong {
    color: #c0453d;
  }

  .kt-feedback-row {
    display: grid;
    grid-template-columns: 6em minmax(0, 1fr);
    gap: var(--kt-space-4);
    align-items: start;
  }

  .kt-feedback-label {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    min-height: 36px;
    padding: var(--kt-space-1) var(--kt-space-3);
    border-radius: 999px;
    background: #f3e8d4;
    color: var(--kt-muted);
    font-size: .72em;
    font-weight: 900;
    white-space: nowrap;
  }

  .kt-answer-label {
    background: #eafaef;
    color: #2f7d44;
  }

  .kt-feedback-prompt,
  .kt-feedback-answer-text,
  .kt-feedback-explanation-body {
    overflow-wrap: break-word;
    word-break: normal;
    line-break: strict;
    text-wrap: pretty;
  }

  .kt-feedback-note {
    margin-top: var(--kt-space-3);
    padding: var(--kt-space-2) var(--kt-space-4);
    border: 2px solid;
    border-radius: 18px;
    background: #fff;
    font-size: 18px;
    font-weight: 700;
  }

  .kt-feedback-note-success {
    border-color: #cfe9d4;
    color: #2f7d44;
  }

  .kt-feedback-note-helped {
    border-color: #ffe0a8;
    color: #8a5b0b;
  }

  .kt-feedback-xp {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    justify-content: center;
    gap: var(--kt-space-2);
    margin-top: var(--kt-space-3);
    padding: var(--kt-space-2) var(--kt-space-4);
    border: 3px solid #d5def5;
    border-radius: 18px;
    background: #fff;
    color: #4f7edb;
  }

  .kt-feedback-xp-label {
    font-size: 15px;
    font-weight: 900;
  }

  .kt-feedback-xp-amount {
    font-size: 26px;
    line-height: 1.2;
  }

  .kt-feedback-level-up {
    color: #a96808;
    font-size: 18px;
    font-weight: 900;
    animation: popIn .45s ease-out;
  }

  .kt-feedback-score {
    margin-top: var(--kt-space-3);
    padding: var(--kt-space-2) var(--kt-space-4);
    border: 3px solid #e8d8b9;
    border-radius: 18px;
    background: #fff;
    color: #5b5040;
    font-size: 20px;
    font-weight: 900;
  }

  .kt-feedback-rewards {
    display: flex;
    flex-wrap: wrap;
    justify-content: center;
    gap: var(--kt-space-3);
    margin-top: var(--kt-space-4);
    animation: pop .4s ease-out .2s both;
  }

  .kt-feedback-reward {
    padding: var(--kt-space-2) var(--kt-space-6);
    border: 3px solid var(--kt-ink);
    border-radius: 24px;
    font-size: 24px;
    font-weight: 900;
    line-height: 1.4;
  }

  .kt-feedback-points {
    background: #ffcb45;
  }

  .kt-feedback-combo {
    background: #ff6b3d;
    color: #fff;
  }

  .kt-placement-figure, .kt-clock-visual, .kt-shape-visual {
    display: flex;
    flex-direction: column;
    align-items: center;
    max-width: 100%;
  }
  .kt-clock-face {
    width: min(240px,72vw);
    aspect-ratio: 1;
  }
  .kt-clock-face svg, .kt-feedback-figure svg, .kt-shape-visual svg {
    display: block;
    width: 100%;
    height: auto;
  }
  .kt-clock-label {
    color: #214e70;
    white-space: pre-line;
    font-size: 18px;
    font-weight: 700;
    margin: 6px 0;
    text-align: center;
  }
  .kt-shape-visual {
    margin: 4px auto 10px;
  }
  /* An ordinal question names one end of the row, so both ends carry their name. */
  .kt-measure-row[data-viz-kind="order"], .kt-row-ends { position: relative; padding-top: 28px; }
  .kt-measure-row[data-viz-kind="order"]::before, .kt-measure-row[data-viz-kind="order"]::after,
  .kt-row-ends::before, .kt-row-ends::after {
    position: absolute;
    top: 0;
    color: #203e5b;
    font-size: 17px;
    font-weight: 900;
    line-height: 24px;
  }
  .kt-measure-row[data-viz-kind="order"]::before, .kt-row-ends::before { content: 'ひだり'; left: 0; }
  .kt-measure-row[data-viz-kind="order"]::after, .kt-row-ends::after { content: 'みぎ'; right: 0; }
  .kt-shape-visual:has(svg) > div {
    width: min(310px, 78vw, 38vh);
  }
  .kt-numeric-figure { width: min(100%, 400px); }
  .kt-numeric-figure svg { display: block; width: 100%; height: auto; }
  .kt-drill-multiplication { width: min(340px, 100%); margin: 0 auto; }
  .kt-drill-multiplication svg { display: block; width: 100%; max-height: min(29vh, 235px); }
  .kt-feedback-figure {
    width: min(256px, 65vw);
    margin: 0 auto;
  }
  .kt-feedback-figure:has([data-hand]) {
    width: min(176px, 48vw);
  }
  @media (min-width: 660px) {
    .kt-feedback-explanation:has(.kt-feedback-figure) {
      display: grid;
      grid-template-columns: auto minmax(0, 1fr);
      grid-template-rows: auto auto;
      column-gap: 18px;
      align-content: center;
      text-align: left;
    }
    .kt-feedback-figure {
      grid-row: 1 / 3;
      align-self: center;
      width: min(240px, 29vw);
    }
    .kt-feedback-figure + .kt-feedback-explanation-label {
      align-self: end;
    }
  }

  .kt-feedback-explanation {
    box-sizing: border-box;
    width: fit-content;
    min-width: min(460px, 92vw);
    max-width: var(--kt-feedback-measure);
    margin-top: var(--kt-space-4);
    padding: var(--kt-space-4) var(--kt-space-6);
    border: 3px solid #f0d8c0;
    border-radius: 20px;
    background: #fff;
    color: var(--kt-ink);
    animation: rise .4s ease-out .2s both;
  }

  .kt-feedback-explanation-label {
    margin-bottom: var(--kt-space-2);
    color: var(--kt-muted);
    font-size: 16px;
    font-weight: 700;
  }

  .kt-feedback-explanation-body {
    font-size: clamp(20px, 2vw, 24px);
    line-height: 1.5;
  }

  /* Keep the two actions on opposite sides across the feedback → quiz transition. */
  .kt-quiz-reveal, .kt-feedback-next {
    box-sizing: border-box;
    max-width: calc(50% - 8px);
    text-wrap: balance;
  }

  .kt-quiz-reveal {
    align-self: flex-start;
    justify-self: start;
    display: grid;
    place-items: center;
    margin-inline-start: max(0px, 50% - 420px);
    margin-top: 12px;
    min-height: 44px;
    padding: 10px 24px;
    border: 3px solid #d8c4a0;
    border-radius: 18px;
    background: #fff;
    color: #765f3d;
    font-size: 17px;
    font-weight: 700;
    text-align: center;
    cursor: pointer;
  }

  .kt-feedback-next {
    align-self: flex-end;
    justify-self: end;
    margin-inline-end: max(0px, 50% - 420px);
    min-width: min(220px, 50% - 8px);
    min-height: 64px;
    margin-top: var(--kt-space-6);
    padding: var(--kt-space-3) var(--kt-space-8);
    border: 4px solid #e07d2a;
    border-radius: 24px;
    background: #ff8a3d;
    box-shadow: 0 7px 0 #d96a26;
    color: #fff;
    cursor: pointer;
    font-size: 30px;
    font-weight: 900;
    line-height: 1.2;
    text-align: center;
  }

  [role="button"],
  button {
    transition: transform .18s ease, filter .18s ease;
  }

  [role="button"]:hover {
    filter: brightness(.98) saturate(1.04);
    transform: translateY(-1px);
  }

  [role="button"]:active {
    transform: translateY(1px) scale(.985);
  }

  [role="button"]:focus-visible,
  button:focus-visible,
  input:focus-visible,
  select:focus-visible,
  textarea:focus-visible {
    outline: 4px solid var(--kt-focus) !important;
    outline-offset: 4px !important;
  }

  @media (max-width: 1100px), (max-height: 760px) {
    .kt-question-prompt {
      line-height: 1.55 !important;
    }

    .kt-choice-grid {
      gap: var(--kt-space-3) !important;
      margin-top: var(--kt-space-3) !important;
    }

    .kt-choice,
    .kt-choice-button {
      min-height: 72px !important;
      font-size: clamp(18px, 2vw, 24px) !important;
    }

    .kt-feedback-answer {
      gap: var(--kt-space-2);
      padding: var(--kt-space-3) var(--kt-space-4);
    }
  }

  @media (min-width: 1000px) and (max-height: 820px) {
    [data-screen-label]:has(.kt-choice-stage) {
      padding: var(--kt-space-4) var(--kt-space-8) var(--kt-space-6) !important;
    }

    .kt-choice-stage {
      justify-content: flex-start !important;
      margin-top: var(--kt-space-1) !important;
    }

    .kt-measure-visual:has(.kt-measure-row:nth-child(3)) {
      display: grid !important;
      grid-template-columns: repeat(2, max-content) !important;
      justify-content: center;
      gap: var(--kt-space-2) var(--kt-space-4) !important;
      max-width: 1000px !important;
      margin: var(--kt-space-1) auto var(--kt-space-2) !important;
      overflow-x: visible !important;
    }

    .kt-measure-visual:has(.kt-measure-row:nth-child(3)) > .kt-measure-row {
      max-width: 100% !important;
    }

    .kt-choice-grid {
      margin-top: var(--kt-space-3) !important;
    }
  }

  @media (max-height: 900px) {
    .kt-feedback-screen {
      padding: var(--kt-space-4) var(--kt-space-6) !important;
    }

    .kt-feedback-hero {
      gap: var(--kt-space-4);
    }

    .kt-feedback-mark {
      width: 120px;
      height: 120px;
    }

    .kt-feedback-title {
      font-size: 44px;
    }

    .kt-feedback-answer {
      gap: var(--kt-space-2);
      margin-top: var(--kt-space-3);
      padding: var(--kt-space-3) var(--kt-space-4);
      font-size: 21px;
      line-height: 1.45;
    }

    .kt-feedback-label {
      min-height: 30px;
      padding: var(--kt-space-1) var(--kt-space-2);
    }

    .kt-feedback-note {
      margin-top: var(--kt-space-2);
      padding: var(--kt-space-1) var(--kt-space-3);
      font-size: 16px;
    }

    .kt-feedback-xp {
      margin-top: var(--kt-space-2);
      padding: var(--kt-space-1) var(--kt-space-3);
    }

    .kt-feedback-xp-label {
      font-size: 14px;
    }

    .kt-feedback-xp-amount {
      font-size: 22px;
    }

    .kt-feedback-level-up {
      font-size: 16px;
    }

    .kt-feedback-score {
      margin-top: var(--kt-space-2);
      padding: var(--kt-space-1) var(--kt-space-3);
      font-size: 17px;
    }

    .kt-feedback-rewards {
      gap: var(--kt-space-2);
      margin-top: var(--kt-space-3);
    }

    .kt-feedback-reward {
      padding: var(--kt-space-1) var(--kt-space-4);
      font-size: 20px;
    }

    .kt-feedback-explanation {
      margin-top: var(--kt-space-3);
      padding: var(--kt-space-3) var(--kt-space-4);
    }

    .kt-feedback-explanation-label {
      margin-bottom: var(--kt-space-1);
      font-size: 14px;
    }

    .kt-feedback-explanation-body {
      font-size: 21px;
      line-height: 1.45;
    }

    .kt-feedback-next {
      min-height: 56px;
      margin-top: var(--kt-space-4);
      padding: var(--kt-space-2) var(--kt-space-8);
      font-size: 26px;
    }
  }

  @media (max-height: 760px) {
    .kt-feedback-mark {
      width: 104px;
      height: 104px;
    }

    .kt-feedback-title {
      font-size: 40px;
    }

    .kt-feedback-answer,
    .kt-feedback-explanation-body {
      font-size: 19px;
      line-height: 1.4;
    }

    .kt-feedback-answer {
      padding: var(--kt-space-2) var(--kt-space-4);
    }
  }

  @media (max-width: 800px) {
    .kt-numeric-layout {
      flex-direction: column;
      gap: 12px !important;
    }

    .kt-numeric-layout .kt-numeric-prompt {
      font-size: clamp(26px, 9vw, 46px) !important;
      padding: .25em 0 !important;
      line-height: 1.5 !important;
    }

    .kt-numeric-layout > .kt-keypad {
      width: 100% !important;
      grid-template-columns: repeat(6, minmax(0, 1fr)) !important;
      gap: 8px !important;
      align-self: center;
    }
  }

  @media (max-width: 900px) {
    .kt-choice-grid {
      grid-template-columns: 1fr !important;
    }

    .kt-feedback-row {
      grid-template-columns: 1fr;
    }

    .kt-feedback-label {
      justify-self: start;
    }
  }

  @media (max-height: 820px) {
    [data-screen-label]:has(.kt-placement-figure) {
      padding: 12px 24px 18px !important;
    }
    .kt-placement-figure .kt-clock-face {
      width: min(208px, 30vh);
    }
    .kt-shape-visual:has(svg) > div {
      width: min(264px, 76vw, 32vh);
    }
  }

  @media (max-width: 900px) {
    [data-screen-label]:has(> .kt-choice-stage, > .kt-numeric-layout),
    [data-screen-label]:has(.kt-placement-figure) {
      padding: 12px 14px 18px !important;
    }
    [data-screen-label]:has(> .kt-choice-stage, > .kt-numeric-layout) > div:first-child {
      gap: 6px !important;
      flex-wrap: wrap;
    }
    .kt-question-metadata, div:has(> [data-calibration-grade]) {
      gap: 5px !important;
      margin-top: 8px !important;
    }
    .kt-question-metadata > span, div:has(> [data-calibration-grade]) > span {
      padding: 4px 9px !important;
      font-size: 15px !important;
      max-width: 100%;
      white-space: normal !important;
    }
    .kt-choice-stage .kt-question-prompt, .kt-calibration-prompt {
      font-size: clamp(22px, 5.8vw, 32px) !important;
      padding: .35em 0 0 !important;
      line-height: 1.65 !important;
      max-width: 100% !important;
    }
    .kt-clock-face { width: min(222px, 56vw, 30vh); }
    .kt-clock-label { font-size: 16px; margin: 2px 0; }
    .kt-shape-visual:has(svg) > div { width: min(264px, 72vw, 31vh); }
    .kt-choice-stage:has(.kt-clock-face, .kt-shape-visual, .kt-measure-visual) .kt-choice-grid,
    [data-screen-label]:has(.kt-placement-figure) .kt-choice-grid {
      grid-template-columns: repeat(2, minmax(0, 1fr)) !important;
    }
    .kt-choice-grid {
      gap: 10px !important;
      grid-auto-rows: minmax(56px, auto);
      margin-top: 10px !important;
    }
    .kt-choice-grid .kt-choice-button, .kt-choice-grid .kt-choice {
      padding: 9px 5px !important;
      min-height: 56px !important;
      font-size: clamp(18px, 4.6vw, 22px) !important;
    }
    .kt-feedback-screen {
      box-sizing: border-box;
      padding: 12px !important;
    }
    .kt-feedback-hero { gap: 8px; }
    .kt-feedback-mark { width: 64px; height: 64px; }
    .kt-feedback-title { font-size: 32px; }
    .kt-feedback-row { grid-template-columns: 4.3em minmax(0,1fr); gap: 6px; }
    .kt-feedback-answer, .kt-feedback-explanation {
      box-sizing: border-box;
      padding: 8px 10px;
      margin-top: 8px;
      font-size: 18px;
    }
    .kt-feedback-explanation-body { font-size: 18px; line-height: 1.6; }
    .kt-feedback-figure { width: min(208px, 58vw); }
    .kt-feedback-figure:has([data-hand]) { width: 152px; }
    .kt-feedback-screen .kt-answer-copy { width: 100%; padding: 6px 8px; }
    .kt-feedback-screen .kt-answer-copy-ask { font-size: 16px; }
    .kt-feedback-screen .kt-answer-copy-choice { padding: 8px 4px; font-size: 19px; }
  }

  @media (max-width: 600px) {
    .kt-quiz-reveal {
      padding: 4px 6px;
      font-size: 15px;
      line-height: 1.2;
    }
    .kt-feedback-next {
      padding-inline: 8px;
      font-size: clamp(19px, 6vw, 26px);
    }
  }

  /* Keep the clock beside the question in both practice and placement.
     A stacked face plus the two-line minute guide leaves no space for
     a retry hint and the reveal button at 125% desktop scaling. */
  .kt-choice-stage:has(> .kt-clock-visual),
  div:has(> .kt-placement-figure .kt-clock-visual) {
    display: grid !important;
    grid-template-columns: min(32vw, 280px) minmax(0, 840px);
    grid-template-rows: auto auto auto;
    column-gap: var(--kt-space-6);
    justify-content: center !important;
    align-content: center;
    text-align: center;
  }
  .kt-choice-stage > .kt-clock-visual,
  .kt-placement-figure:has(.kt-clock-visual) {
    grid-column: 1;
    grid-row: 1 / -1;
  }
  [data-screen-label]:has(.kt-clock-face) .kt-question-prompt {
    font-size: clamp(22px, 3.5vw, 48px) !important;
    padding: 0 !important;
    word-break: keep-all !important;
  }
  @media (max-width: 659px) {
    [data-screen-label]:has(.kt-clock-face) {
      padding: 8px 10px 12px !important;
    }
    [data-screen-label]:has(.kt-clock-face) .kt-question-metadata > span:not(.kt-primary-reader) {
      padding: 3px 4px !important;
      font-size: 14px !important;
    }
    .kt-choice-stage:has(> .kt-clock-visual),
    div:has(> .kt-placement-figure .kt-clock-visual) {
      grid-template-columns: min(46%, 220px) minmax(0, 1fr);
      column-gap: 8px;
    }
    .kt-placement-figure:has(.kt-clock-visual), .kt-clock-visual { display: contents; }
    .kt-clock-visual .kt-clock-face {
      grid-area: 1 / 1 / 4 / 2;
      width: 100%;
    }
    .kt-clock-label { grid-area: 2 / 2; font-size: clamp(14px, 4vw, 16px); }
    [data-screen-label]:has(.kt-clock-face) .kt-choice-grid { grid-column: 1 / -1; }
    [data-screen-label]:has(.kt-clock-face) .kt-question-prompt {
      margin-bottom: 0 !important;
      line-height: 1.35 !important;
    }
    [data-screen-label]:has(.kt-clock-face) :is(.kt-choice-instruction, .kt-placement-figure + div) {
      font-size: clamp(14px, 4vw, 16px) !important;
    }
    [data-screen-label]:has(.kt-clock-face) > [role="status"] {
      margin-top: 4px !important;
      padding: 4px 8px !important;
      font-size: 16px !important;
      line-height: 1.4 !important;
    }
  }
  @media (max-width: 420px) {
    /* Keep all three help actions together below the progress meter on retries. */
    [data-screen-label]:has(.kt-clock-face) .kt-ai-launch {
      order: 1;
      flex: 1 1 28%;
      white-space: normal;
      word-break: keep-all;
      padding-inline: 2px;
      font-size: clamp(14px, 4.3vw, 17px);
    }
    [data-screen-label]:has(.kt-clock-face) .kt-tutor-open { flex-basis: 37%; }
    [data-screen-label]:has(.kt-clock-face) .kt-question-metadata > span:not(.kt-primary-reader) {
      padding-inline: 2px !important;
      font-size: 13px !important;
    }
    [data-screen-label]:has(.kt-clock-face) .kt-question-metadata :is(.kt-speech-button, .kt-lesson-open) {
      padding-inline: 3px;
      font-size: 14px;
    }
  }

  /* Keep a worked chart large enough to read both axes and the data table. */
  .kt-feedback-explanation .kt-feedback-figure:has(.kt-data-figure) {
    width: min(420px, 40vw);
    max-width: 100%;
  }
  .kt-feedback-figure .kt-data-figure {
    width: 100%;
    margin: 0;
    padding: 4px;
    font-size: 16px;
    border-width: 1px;
  }
  .kt-feedback-figure .kt-data-figure svg { min-height: 0; }
  .kt-feedback-figure .kt-data-figure svg text { font-size: 20px; }
  .kt-feedback-figure .kt-data-figure :is(td,th) { font-size: 15px; padding: 4px; }

  body:has(.kt-shape-visual svg[data-diagram], .kt-feedback-figure svg[data-diagram], .kt-numeric-figure) { margin: 0; }
  [data-screen-label]:has(> .kt-choice-stage .kt-shape-visual svg[data-diagram]),
  [data-screen-label]:has(> .kt-numeric-layout .kt-numeric-figure),
  .kt-feedback-screen:has(.kt-feedback-figure svg[data-diagram]) { box-sizing: border-box; }
  .kt-numeric-layout:has(.kt-numeric-figure) .kt-numeric-prompt {
    font-size: clamp(19px, 5vw, 28px) !important;
    padding: .25em 0 0 !important;
    line-height: 1.55 !important;
  }
  @media (max-width: 800px) {
    .kt-numeric-layout:has(.kt-numeric-figure) { margin-top: 8px !important; gap: 8px !important; }
    .kt-numeric-layout div:has(> .kt-numeric-figure) { padding: 8px !important; gap: 4px !important; }
    .kt-numeric-layout div:has(> .kt-numeric-figure) + div {
      margin-top: 6px !important; height: 44px !important; font-size: 32px !important;
    }
    .kt-numeric-layout:has(.kt-numeric-figure) .kt-keypad { gap: 6px !important; }
    .kt-numeric-layout:has(.kt-numeric-figure) .kt-keypad > div {
      height: 48px !important; font-size: clamp(17px, 5vw, 23px) !important; box-sizing: border-box;
    }
  }
  @media (max-width: 480px) and (max-height: 720px) {
    [data-screen-label]:has(.kt-numeric-figure) { padding: 6px 8px 8px !important; }
    [data-screen-label]:has(.kt-numeric-figure) .kt-question-metadata > span {
      font-size: 13px !important; padding: 2px 5px !important;
    }
    .kt-numeric-layout:has(.kt-numeric-figure) .kt-numeric-prompt {
      font-size: 17px !important; line-height: 1.45 !important; margin-bottom: 0 !important;
    }
    .kt-numeric-layout:has(.kt-numeric-figure) + .kt-quiz-reveal { margin-top: 6px; }
  }
  .kt-lesson-art:has(svg[data-diagram]) { width: min(336px, 100%); }
  .kt-lesson-art svg[data-diagram] { width: 100%; }
  @media (min-width: 901px) {
    .kt-question-prompt { --kt-prompt-scale: .875; }
    .kt-attempt-notice { font-size: 16px !important; padding: 4px 12px !important; margin-top: 6px !important; }
    /* The second miss adds both a hint and four answer keys. Keep the
       column work beside the current step and its input, not above them. */
    .kt-hissan-layout, .kt-numeric-layout { margin-top: 8px !important; gap: 16px !important; }
    .kt-hissan-work {
      display: grid !important;
      grid-template-columns: minmax(240px, 38%) minmax(0, 1fr);
      align-content: center;
      gap: 10px 16px !important;
      & > :first-child { grid-row: 1 / span 4; align-items: center; }
    }
    .kt-number-entry { height: 56px !important; font-size: 36px !important; }
    .kt-number-hint { font-size: 16px !important; padding: 5px 12px !important; }
    .kt-numeric-layout {
      & > :first-child { min-width: 0; }
      & > :first-child > div { margin-top: 6px !important; }
      & > :first-child > :first-child { margin-top: 0 !important; gap: 6px !important; padding: 8px !important; }
      & .kt-numeric-prompt { padding: 0 !important; margin: 0 !important; line-height: 1.4 !important; }
      & .kt-numeric-figure svg { max-height: min(22vh, 216px); }
      & :has(> .kt-numeric-figure):has(> .kt-numeric-prompt) {
        flex-direction: row !important;
        & .kt-numeric-figure { flex: 0 1 46%; }
        & .kt-numeric-prompt { min-width: 0; flex: 1; font-size: clamp(20px, min(2.5vw, 3.5vh), 28px) !important; }
      }
    }
    :is(.kt-numeric-layout,.kt-hissan-layout) .kt-keypad { align-content: center !important; }
    .kt-calibration-prompt { font-size: clamp(21px, 3.2vh, 32px) !important; }
    .kt-kokugo-prompt { font-size: clamp(26px, 3vw, 42px) !important; }
    .kt-choice-stage .kt-choice-button { font-size: clamp(18px, 1.5vw, 22px) !important; }
    .kt-choice-stage .kt-choice-instruction { font-size: 17px !important; }
    .kt-question-metadata :is(.kt-tool-launch, .kt-speech-button, .kt-lesson-open) {
      font-size: 16px; padding-inline: 10px;
    }
    .kt-choice-stage:has(.kt-measure-row[data-viz-kind="chart"]) .kt-choice-grid {
      grid-template-columns: repeat(4, minmax(0, 1fr)) !important;
    }
    .kt-feedback-screen .kt-feedback-next { font-size: clamp(21px, 2.8vh, 26px); }
    .kt-feedback-screen .kt-feedback-title { font-size: clamp(36px, 4.8vh, 50px); }
    .kt-clear-title { font-size: clamp(40px, 6vh, 54px) !important; }
    .kt-feedback-explanation .kt-feedback-figure:has(svg[data-diagram]) { width: min(320px, 30vw); }
    [data-screen-label]:has(> .kt-choice-stage):has(> .kt-data-figure) {
      display: grid !important;
      grid-template-columns: minmax(0, 46fr) minmax(0, 54fr);
      column-gap: 20px;
      align-content: center;
      /* A retry hint is inserted between the figure and the choices. Place
         full-width hints first so the figure and choices still share a row. */
      & > :not(.kt-choice-stage, .kt-data-figure) { grid-column: 1 / -1; }
      & > .kt-data-figure, & > .kt-choice-stage { order: 1; align-self: center; min-width: 0; }
      & > .kt-quiz-reveal { order: 2; }
    }
    [data-screen-label]:has(> .kt-data-figure) .kt-question-prompt { font-size: clamp(24px, 2.2vw, 33px) !important; }
    .kt-choice-stage:has(.kt-shape-visual svg[data-diagram]):where(:not(:has(.kt-reading-passage))) {
      display: grid !important;
      grid-template-columns: minmax(300px, 35%) minmax(0, 1fr);
      column-gap: 22px;
      grid-template-rows: auto auto auto;
      align-content: center;
    }
    .kt-choice-stage:has(svg[data-diagram]) .kt-shape-visual {
      grid-column: 1;
      grid-row: 1 / 4;
      width: 100%;
    }
    .kt-choice-stage .kt-shape-visual:has(svg[data-diagram]) > div { width: min(100%, 386px); margin: auto; }
    .kt-choice-stage:has(svg[data-diagram]) .kt-question-prompt {
      font-size: clamp(23px, 3.4vh, 32px) !important;
      padding-top: .15em !important;
    }
    .kt-choice-stage:has(svg[data-diagram]) .kt-choice-grid { justify-self: center; }
    .kt-choice-stage:has(svg[data-diagram]) .kt-choice-instruction { text-align: center; }
  }

  /* Use the available width even above 900px. A 760px feedback column
     wraps a long prompt into more lines at 100% than at 125% scaling. */
  @media (min-width: 901px) {
    .kt-feedback-screen {
      --kt-feedback-measure: min(1180px, 92vw);
      & .kt-feedback-answer, & .kt-feedback-explanation-body { font-size: clamp(17px, 2.2vh, 22px); line-height: 1.5; }
      & .kt-answer-copy-choice { font-size: clamp(17px, 2.2vh, 22px); overflow-wrap: anywhere; }
    }
    .kt-feedback-screen:has(.kt-feedback-xp + .kt-feedback-score):not([data-unit-practice="true"]) {
      display: grid !important;
      grid-template-columns: repeat(2, minmax(0, 1fr));
      align-content: safe center;
      justify-items: center;
      column-gap: 12px;
      & > div:not(.kt-feedback-xp, .kt-feedback-score) { grid-column: 1 / -1; }
      & .kt-feedback-xp { justify-self: end; }
      & .kt-feedback-score { justify-self: start; }
    }
    .kt-feedback-screen:has(.kt-feedback-figure, .kt-answer-copy) {
      padding: 10px 20px 18px !important;
      & .kt-feedback-mark { width: clamp(54px, 7.5vh, 100px); height: auto; }
      & .kt-feedback-title { font-size: clamp(32px, 4vh, 44px); }
      & > div { margin-top: 6px !important; }
    }
  }
  @media (min-width: 901px) and (max-height: 900px) {
    [data-screen-label="出題"]:has(> .kt-question-metadata) {
      padding: 12px 24px 16px !important;
      & .kt-question-metadata { margin-top: 8px !important; gap: 6px !important; }
      & .kt-question-metadata > span:not(.kt-primary-reader) { font-size: 16px !important; padding: 4px 10px !important; }
      & .kt-choice-grid { grid-auto-rows: minmax(62px, auto); gap: 10px !important; margin-top: 10px !important; }
      & .kt-choice-button { min-height: 62px !important; padding: 6px 10px !important; font-size: clamp(17px, 2.4vh, 21px) !important; }
      & .kt-choice-stage > .kt-question-prompt:not(:has(.kt-reading-passage, .kt-rich-math)) {
        max-width: min(1060px, 100%) !important;
        padding-block: .15em !important;
        line-height: 1.55 !important;
      }
      & .kt-quiz-reveal { margin-top: 8px; padding-block: 6px; }
      @media (max-width: 1100px) {
        & .kt-question-metadata > span:not(.kt-primary-reader) { font-size: 15px !important; padding-inline: 6px !important; }
        & .kt-question-metadata :is(.kt-tool-launch, .kt-speech-button, .kt-lesson-open) {
          font-size: 15px !important; padding-inline: 7px !important;
        }
      }
    }
    [data-screen-label="プロフィール作成"] { padding-block: 12px !important; }
    .kt-feedback-screen {
      & .kt-feedback-answer, & .kt-feedback-explanation, & .kt-answer-copy { padding: 6px 12px; margin-top: 6px; }
      & .kt-answer-copy-choice { min-height: 44px; padding: 4px 8px; }
      & .kt-feedback-next { margin-top: 10px; }
    }
    .kt-feedback-screen:has(.kt-feedback-figure) .kt-feedback-figure { max-width: min(30vw, 36vh); }
    .kt-feedback-screen:has(.kt-data-figure) .kt-feedback-figure { width: min(36vw, 350px); }
    .kt-feedback-screen:has(.kt-data-figure) .kt-feedback-mark { width: 52px; height: 52px; }
  }
  @media (max-width: 900px) {
    .kt-shape-visual:has(svg[data-diagram]) { width: min(100%, 368px); }
    .kt-shape-visual:has(svg[data-diagram]) > div { width: 100%; }
    .kt-feedback-explanation:has(.kt-data-figure) { display: block; }
    .kt-feedback-explanation .kt-feedback-figure:has(.kt-data-figure) { width: min(100%, 480px); }
    .kt-feedback-figure:has(svg[data-diagram]) { width: min(275px, 77vw); }
    .kt-data-figure:has(+ .kt-choice-stage) { margin: 4px auto; }
    .kt-data-figure + .kt-choice-stage .kt-choice-grid { grid-template-columns: repeat(2, minmax(0, 1fr)) !important; }
    .kt-data-figure:has(+ .kt-choice-stage) + .kt-choice-stage .kt-question-prompt { font-size: 19px !important; padding: 6px !important; }
    .kt-data-figure:has(+ .kt-choice-stage) + .kt-choice-stage .kt-choice-button { padding: 8px 5px !important; }
  }

  .kt-choice-stage .kt-question-prompt:has(.kt-reading-passage) {
    box-sizing: border-box;
    width: min(880px, 100%);
    padding: 0 !important;
    font-size: clamp(20px, 2.5vw, 28px) !important;
    text-align: left !important;
    line-height: 1.85 !important;
  }
  .kt-reading-passage {
    display: block;
    padding: 12px 18px;
    background: #fffefa;
    border: 2px solid var(--kt-border);
    border-radius: 18px;
    font-weight: 700;
  }
  .kt-reading-question {
    display: block;
    border-top: 2px solid #bcd7ed;
    margin-top: 8px;
    padding-top: 8px;
    color: #214e70;
    font-weight: 900;
  }

  /* Keep the illustrated passage beside its answer controls. The illustration
     must not reserve an entire column while text and choices stack in the other. */
  @media (min-width: 901px) {
    .kt-choice-stage:has(> .kt-question-prompt .kt-reading-passage),
    div:has(> .kt-placement-figure svg[data-diagram]) {
      display: grid !important;
      grid-template-columns: minmax(0, 57fr) minmax(0, 43fr);
      grid-template-rows: auto auto auto;
      column-gap: clamp(12px, 1.5vw, 28px);
      align-content: center;
      & > .kt-question-prompt {
        grid-area: 1 / 1 / 4 / 2;
        width: 100%;
        max-width: 100% !important;
        margin: 0 !important;
        font-size: clamp(17px, min(1.55vw, 2.45vh), 23px) !important;
        line-height: 1.7 !important;
      }
      & > .kt-calibration-prompt { text-align: start !important; }
      & > :is(.kt-shape-visual, .kt-placement-figure) { grid-area: 1 / 2; align-self: end; justify-self: center; }
      & > .kt-shape-visual > div { width: min(100%, 42vh, 386px); }
      & > :is(.kt-choice-instruction, .kt-choice-reminder, .kt-placement-figure + div) { grid-area: 2 / 2; text-align: center; }
      & > .kt-choice-grid { grid-area: 3 / 2; align-self: start; }
      & .kt-choice-button { font-size: clamp(16px, 2.3vh, 21px) !important; padding: 6px 10px !important; }
    }
  }

  /* Keep fixed bead offsets and PIN keys proportional on short laptop displays. */
  @media (min-width: 961px) and (max-height: 719px) {
    [data-screen-label="プロフィール作成"] > div { zoom: .85; }
    [data-screen-label="緊急解除"] { padding-block: 12px !important; }
    [data-screen-label="緊急解除"] > div { zoom: .94; }
    [data-screen-label="出題"]:has(> .kt-question-metadata) {
      padding-block: 6px 10px !important;
      & .kt-question-metadata { margin-top: 4px !important; }
      & .kt-quiz-reveal { margin-top: 4px; }
      & .kt-soroban { zoom: .82; }
      & .kt-choice-stage:has(.kt-kokugo-prompt, .kt-shape-visual, .kt-measure-visual, > div > svg):not(:has(.kt-reading-passage)) { zoom: .9; }
      & .kt-number-entry { height: 48px !important; }
    }
    .kt-feedback-screen > div, .kt-lesson-body { zoom: .9; }
    .kt-feedback-screen:has(.kt-data-figure) .kt-answer-copy-choices {
      grid-template-columns: repeat(4, minmax(0, 1fr));
    }
    .kt-tool .kt-reading-activity { zoom: .9; }
  }

  @media (prefers-reduced-motion: reduce) {
    *, *::before, *::after {
      scroll-behavior: auto !important;
      animation-duration: .01ms !important;
      animation-iteration-count: 1 !important;
      transition-duration: .01ms !important;
    }
  }
</style>
""";
    }
}
