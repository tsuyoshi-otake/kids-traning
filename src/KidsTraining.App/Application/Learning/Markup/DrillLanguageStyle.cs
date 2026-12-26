namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillLanguageStyle() => """
<style id="kt-drill-languages">
  .kt-drill-filters{flex:1 0 100%;display:flex;gap:6px;align-items:stretch;flex-wrap:wrap;}
  .kt-drill-filters button{flex:1;white-space:nowrap;cursor:pointer;border-radius:14px;border:2px solid #e3ccaa;color:#694f30;background:white;min-height:44px;font:inherit;font-weight:800;font-size:17px;padding:4px 8px;}
  .kt-drill-filters button[aria-pressed="true"]{border-color:#245f94;background:#286fae;color:white;}
  .kt-drill-filters button:focus-visible{outline:3px solid #276696;outline-offset:2px;}
  .kt-drill-heading{flex:1 0 100%;margin:0;font:inherit;font-weight:900;font-size:22px;line-height:1.4;text-align:left}
  .kt-home-recent{flex:1 0 100%;display:flex;flex-wrap:wrap;gap:8px;min-width:0}
  .kt-home-recent button{flex:1 1 270px;min-width:0;display:flex;align-items:center;gap:9px;cursor:pointer;font:inherit;
    text-align:left;min-height:52px;padding:7px 12px;border:2px solid #6b9ec9;border-radius:16px;color:#1c4e78;background:#edf7ff}
  .kt-home-recent button>span:first-child{font-size:14px;font-weight:800;white-space:nowrap}
  .kt-home-recent button strong{min-width:0;font-size:16px;line-height:1.4;word-break:keep-all;overflow-wrap:anywhere;text-wrap:balance}
  .kt-home-recent button>span:last-child{font-size:24px;margin-left:auto}
  .kt-home-recent button:is(:focus-visible,:hover){background:#d6edff;outline:3px solid #276696}
  .kt-drill-heading[data-featured=yes] ~ .kt-drill-grid .kt-drill-card{border-width:3px}
  .kt-drill-heading[data-featured=yes] ~ .kt-drill-grid .kt-drill-card-body{min-height:56px;gap:6px}
  .kt-drill-card-body:focus-visible{outline:3px solid #235994;outline-offset:3px;border-radius:8px}
  .kt-drill-card-body:hover .kt-drill-card-title{text-decoration:underline;text-underline-offset:3px}
  .kt-drill-card :is(.kt-drill-card-body,.kt-drill-card-kicker){color:color-mix(in srgb,currentColor 70%,#241b10)}
  @media(max-width:630px){
    .kt-home-courses .kt-drill-filters{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:5px}
    .kt-drill-heading{font-size:19px}
  }
  .kt-drill-option{display:flex;align-items:stretch;gap:6px;min-width:0;}
  .kt-drill-option .kt-drill-pick-btn{flex:1;min-width:0;}
  .kt-voice{display:flex;gap:10px;justify-content:center;flex-wrap:wrap;max-width:100%;}
  .kt-voice[aria-busy="true"] button{border-color:#357cba;background:#dceeff;}
  .kt-voice-notice,.kt-finger-tip{flex:1 0 100%;text-align:center;color:#634d28;font-size:16px;font-weight:700;}
  .kt-voice button,.kt-option-audio,.kt-key-delete{border:2px solid #9ac4ea;min-height:44px;min-width:44px;border-radius:15px;color:#234f76;background:#eef7ff;box-shadow:0 3px 0 #bfd9f1;padding:6px 15px;cursor:pointer;font:inherit;font-weight:800;font-size:18px;}
  .kt-drill-stage button:focus-visible{outline:4px solid #2073bb;outline-offset:2px;}
  .kt-drill-stage[data-language="true"]{gap:10px;justify-content:flex-start;padding-top:clamp(12px,4vh,48px);}
  .kt-drill-stage[data-language="true"] .kt-drill-feedback{min-height:0;gap:6px;}
  .kt-drill-stage[data-language="true"] .kt-drill-prompt{max-width:100%;letter-spacing:0;line-height:1.25;overflow-wrap:anywhere;}
  .kt-drill-stage[data-language="true"] .kt-drill-pick{max-width:830px;grid-template-columns:repeat(auto-fit,minmax(min(100%,235px),1fr));}
  .kt-drill-stage[data-language="true"] .kt-drill-pick-btn{font-size:30px;line-height:1.25;min-height:76px;padding:8px 10px 8px 42px;}
  .kt-drill-stage[data-language="true"] .kt-drill-pair-main{overflow-wrap:anywhere;max-width:100%;}
  .kt-drill-stage:is([data-course="talk"],[data-course="sentences"],[data-course="punct"],[data-course="writing"]) .kt-drill-prompt{font-size:clamp(28px,3.5vw,48px);}
  .kt-drill-stage:is([data-course="talk"],[data-course="sentences"],[data-course="punct"],[data-course="writing"]) .kt-drill-pick{grid-template-columns:1fr;gap:9px;}
  .kt-drill-stage:is([data-course="talk"],[data-course="sentences"],[data-course="punct"],[data-course="writing"]) .kt-drill-pick-btn{font-size:24px;min-height:56px;}
  .kt-drill-stage:is([data-course="talk"],[data-course="sentences"],[data-course="punct"],[data-course="writing"]) .kt-drill-pair-main{font-size:28px;}
  .kt-drill-stage:is([data-course="talk"],[data-course="sentences"],[data-course="punct"],[data-course="writing"]) .kt-drill-pair-sub{font-size:21px;}
  .kt-drill-stage[data-course="spell"] .kt-drill-prompt,.kt-drill-stage:is([data-course="typing"],[data-course="kana"]) .kt-drill-prompt{font-size:44px;}
  .kt-letters{display:flex;flex-direction:column;gap:10px;align-items:center;width:100%;max-width:820px;}
  .kt-letter-line,.kt-key-row{display:flex;gap:6px;justify-content:center;max-width:100%;}
  @media(min-width:961px) and (max-height:900px){
    .kt-drill-screen .kt-drill-stage:has(.kt-keyboard){gap:4px;padding-block:6px}
    .kt-drill-screen .kt-letters{gap:4px}
    .kt-drill-stage[data-language="true"] .kt-drill-feedback:has(.is-copy):not(:has(.kt-drill-multiplication,.kt-drill-dots)){
      display:grid;grid-template-columns:repeat(2,minmax(0,1fr));align-content:center;justify-items:center;
      & .kt-drill-pair{grid-area:1/1/3/2;min-width:0}
      & .kt-drill-explain{font-size:17px}
      & .kt-drill-note{grid-column:2}
    }
  }
  .kt-letter-line span{border:2px solid #d1c4ad;border-radius:10px;min-width:0;width:48px;text-align:center;font-size:30px;font-weight:900;background:#f8f5ec;color:#695941;}
  .kt-letter-line [data-slot="done"]{background:#dbf5de;color:#21683e;border-color:#6eb482;}
  .kt-letter-line [data-slot="now"]{background:#ffefd4;color:#8c4112;border-color:#ee8c3c;}
  .kt-keyboard{width:100%;display:flex;flex-direction:column;align-items:center;gap:8px;margin:4px 0;}
  .kt-key-row{width:100%;gap:6px;}
  .kt-key-row:nth-child(2){padding-left:2%;}
  .kt-key-row:nth-child(3){padding-left:5%;}
  .kt-key-row button{position:relative;flex:1;max-width:68px;min-width:0;min-height:52px;padding:0;border:2px solid #bdd0e5;background:#f4f9ff;box-shadow:0 3px 0 #b0c7de;color:#173b5f;font:inherit;font-weight:900;font-size:26px;border-radius:11px;cursor:pointer;}
  .kt-key-row [data-key="next"]{background:#ffdb80;box-shadow:0 3px 0 #d78320;border-color:#c76d12;color:#643104;}
  .kt-key-row [data-home="true"]::after{content:'';position:absolute;bottom:4px;left:30%;right:30%;height:3px;background:currentColor;border-radius:4px;}
  .kt-key-row [data-key="used"]{opacity:.32;box-shadow:none;cursor:default;}
  .kt-letters[data-input="spell"] .kt-key-row button{max-width:72px;}
  .kt-key-row button:active,.kt-voice button:active,.kt-option-audio:active{transform:translateY(2px);box-shadow:none;}
  @media(max-width:800px),(max-height:740px){
    .kt-drill-stage[data-language="true"]{padding:10px 7px;gap:8px;}
    .kt-drill-stage[data-language="true"] .kt-drill-prompt{font-size:clamp(26px,6vw,40px);}
    .kt-drill-stage[data-language="true"] .kt-drill-pair{padding:4px 8px;}
    .kt-drill-stage[data-language="true"] .kt-drill-pair-main{font-size:23px;}
    .kt-drill-stage[data-language="true"] .kt-drill-pair-sub{font-size:17px;}
    .kt-drill-stage[data-language="true"] .kt-drill-pick{gap:8px;}
    .kt-drill-stage[data-language="true"] .kt-drill-pick-btn{font-size:20px;min-height:48px;border-radius:14px;}
    .kt-voice button,.kt-key-delete,.kt-option-audio{font-size:16px;padding:4px 9px;min-height:44px;}
    .kt-voice,.kt-letters{gap:6px;}
    .kt-keyboard{gap:7px;}
    .kt-key-row{gap:3px;}
    .kt-key-row button{min-height:44px;font-size:clamp(16px,4.7vw,23px);border-radius:7px;}
    .kt-letter-line{gap:3px;}
    .kt-letter-line span{font-size:22px;width:32px;}
    .kt-finger-tip,.kt-voice-notice{font-size:14px;}
  }
  @media(max-width:520px){
    .kt-drill-filters{gap:3px;}
    .kt-drill-filters button{font-size:clamp(13px,4vw,16px);padding:3px;border-radius:11px;}
    .kt-letter-line span{font-size:clamp(17px,5.4vw,22px);line-height:1.6;}
    .kt-drill-stage[data-language="true"] .kt-drill-pick{grid-template-columns:1fr;}
    .kt-drill-stage[data-course="alpha"] .kt-drill-pick{grid-template-columns:repeat(2,minmax(0,1fr));}
    .kt-drill-stage[data-language="true"] .kt-drill-pick-btn{padding:5px 5px 5px 28px;}
    .kt-drill-stage:is([data-course="talk"],[data-course="sentences"],[data-course="punct"],[data-course="writing"]) .kt-drill-pick-btn{font-size:17px;}
    .kt-drill-stage:is([data-course="talk"],[data-course="sentences"],[data-course="punct"],[data-course="writing"]) .kt-drill-prompt{font-size:23px;}
    .kt-drill-stage:is([data-course="typing"],[data-course="kana"]){padding-left:3px;padding-right:3px;}
  }
  .kt-drill-stage:is([data-course="punct"],[data-course="writing"]) .kt-drill-prompt{font-size:clamp(20px,2.3vw,32px);line-height:1.8;text-align:start;white-space:pre-line;max-width:min(100%,32em);}
  .kt-drill-stage:is([data-course="punct"],[data-course="writing"]) :is(.kt-drill-pick-btn,.kt-drill-pair-main,.kt-drill-pair-sub,.kt-drill-ask){line-height:1.8;overflow-wrap:anywhere;}
  .kt-drill-stage[data-course="sentences"] .kt-drill-prompt{font-size:clamp(21px,3vw,34px);line-height:1.35;}
</style>
""";
}
