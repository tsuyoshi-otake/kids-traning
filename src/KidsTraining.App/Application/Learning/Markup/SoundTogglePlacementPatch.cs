namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // One look for every in-page sound toggle, so the button stays the same pill in the same
    // top-right spot from the start screen through questions, feedback and drills.
    private const string SoundToggle =
        "<span role=\"button\" tabindex=\"0\" onclick=\"{{ toggleMute }}\" class=\"kt-sound-toggle\" title=\"おと の オン/オフ\" aria-label=\"音声のオン・オフ\">{{ muteIcon }}</span>";

    private const string CornerSoundToggle =
        "<span role=\"button\" tabindex=\"0\" onclick=\"{{ toggleMute }}\" class=\"kt-sound-toggle kt-sound-toggle-corner\" title=\"おと の オン/オフ\" aria-label=\"音声のオン・オフ\">{{ muteIcon }}</span>";

    // The global sound button is fixed to the bottom-right corner. There it sat on the start
    // button and on the corner of question and drill cards, so every child-facing screen carries
    // its own toggle at the top right and the corner copy is hidden while one is on screen.
    // Screens with a header row take it at the row's right end; the feedback, pass and retry
    // screens have no header, so their toggle is fixed to the same top-right spot. The profile
    // and parent screens keep the corner button (Issue #111, after #101 and #109 for the APK).
    private static string PatchSoundTogglePlacement(string markup)
    {
        markup = ReplaceRequired(markup,
            "<div role=\"button\" tabindex=\"0\" onclick=\"{{ toggleMute }}\" title=\"おと の オン/オフ\"",
            "<div role=\"button\" tabindex=\"0\" onclick=\"{{ toggleMute }}\" class=\"kt-mute-fab\" title=\"おと の オン/オフ\"",
            StringComparison.Ordinal);

        // Keep pronunciation available when the child wants to quiet only
        // the feedback melody. The global mute switch still wins over both.
        markup = ReplaceRequired(markup, "<span role=\"button\" tabindex=\"0\" onclick=\"{{ goEmergency }}\"",
            """
          <button type="button" class="kt-cue-toggle" aria-pressed="{{ cuesOn }}" aria-label="こうかおん" title="こえは そのままで、こうかおんだけ きりかえる" onclick="{{ toggleCues }}">♪ こうかおん {{ cueLabel }}</button>
          <span role="button" tabindex="0" onclick="{{ goEmergency }}"
""", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "muted:S.muted, muteIcon:",
            "cuesOn:String(!S.cuesOff),cueLabel:S.cuesOff?'オフ':'オン',toggleCues:()=>this.toggleLearningCues(),muted:S.muted, muteIcon:",
            StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "profiles:profiles,settings:settings,muted:muted",
            "profiles:profiles,settings:settings,muted:muted,cuesOff:this.readLearningCuesOff()", StringComparison.Ordinal);
        markup = ReplaceRequired(markup, "  toggleMute(){",
            """
  readLearningCuesOff(){
    try{return localStorage.getItem('kt_cues_off_v1')==='1';}catch(e){return false;}
  }
  toggleLearningCues(){
    const off=!this.state.cuesOff;
    if(off)this.stopLearningCues();
    try{localStorage.setItem('kt_cues_off_v1',off?'1':'0');}catch(e){}
    this.setState({cuesOff:off},()=>{if(!off&&!this.state.muted)this.sfx('select');});
  }
  toggleMute(){
""", StringComparison.Ordinal);

        // Start: the last chip of the top bar, so the toggle is in the same corner as on every
        // other child screen. The APK hides 🔑 解除 and keeps the toggle in that corner.
        markup = ReplaceRequired(markup,
            "🔑 解除</span>\n        </div>",
            "🔑 解除</span>\n          " + SoundToggle + "\n        </div>",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "{{ calibIdx }} / {{ calibTotal }}</div>\n      </div>",
            "{{ calibIdx }} / {{ calibTotal }}</div>\n        " + SoundToggle + "\n      </div>",
            StringComparison.Ordinal);

        markup = ReplaceRequired(markup,
            "🔥 {{ comboCount }}れんぞく</span>\n        </sc-if>\n      </div>\n      <!-- question metadata -->",
            "🔥 {{ comboCount }}れんぞく</span>\n        </sc-if>\n        " + SoundToggle + "\n      </div>\n      <!-- question metadata -->",
            StringComparison.Ordinal);

        // The stage, answer-mode and record screens share one header: the back button and the toggle.
        foreach (var backButton in new[]
        {
            "<button type=\"button\" class=\"kt-drill-mode-back\" aria-label=\"とっくんの いちらんに もどる\" onclick=\"{{ drillStageView.onBack }}\">← もどる</button>",
            "<button type=\"button\" class=\"kt-drill-mode-back\" aria-label=\"ステージの いちらんに もどる\" onclick=\"{{ drillModeView.onBack }}\">← もどる</button>",
            "<button type=\"button\" class=\"kt-drill-mode-back\" aria-label=\"はじめの がめんに もどる\" onclick=\"{{ drillLogView.onBack }}\">← もどる</button>",
        })
        {
            markup = ReplaceRequired(markup, backButton,
                "<div class=\"kt-drill-mode-head\">\n"
                + "        " + backButton + "\n"
                + "        " + SoundToggle + "\n"
                + "      </div>",
                StringComparison.Ordinal);
        }

        // The drill header sits outside the playing and finished blocks, so the finish screen keeps it.
        markup = ReplaceRequired(markup,
            "<div class=\"kt-drill-count\">{{ drillView.countText }}</div>",
            "<div class=\"kt-drill-count\">{{ drillView.countText }}</div>\n        " + SoundToggle,
            StringComparison.Ordinal);

        // Placed before the screen element so the toggle stays out of the feedback live region.
        foreach (var screenOpening in new[]
        {
            "<div class=\"kt-feedback-screen\" data-screen-label=\"フィードバック\"",
            "<div data-screen-label=\"合格・解除\"",
            "<div data-screen-label=\"もういちど\"",
        })
        {
            markup = ReplaceRequired(markup, screenOpening, CornerSoundToggle + "\n    " + screenOpening, StringComparison.Ordinal);
        }

        return ReplaceRequired(markup, "</head>", BuildSoundToggleStyle() + "\n</head>", StringComparison.Ordinal);
    }

    private static string BuildSoundToggleStyle()
    {
        return """
<style id="kt-sound-toggle">
  .kt-cue-toggle{background:#fff;color:#665436;min-height:44px;border:2px solid #ddccae;border-radius:22px;padding:6px 12px;font:inherit;font-weight:800;font-size:15px;cursor:pointer;white-space:nowrap;}
  .kt-cue-toggle[aria-pressed="true"]{background:#eef8ff;color:#165a85;border-color:#8cc3e2;}
  .kt-cue-toggle:focus-visible{outline:4px solid #2f7ccd;outline-offset:3px;}
  div:has(>.kt-cue-toggle){flex-wrap:wrap;justify-content:flex-end;}
  @media(max-width:700px){
    .kt-cue-toggle{font-size:13px;padding:4px 8px;}
    div:has(>div>.kt-cue-toggle)>div:first-child{min-width:82px;overflow-wrap:anywhere;}
    div:has(>.kt-cue-toggle){gap:6px!important;min-width:0;}
    div:has(>.kt-cue-toggle)>.kt-sound-toggle{padding-inline:6px;}
  }
  .kt-sound-toggle{flex:none;display:inline-flex;align-items:center;justify-content:center;min-width:46px;min-height:46px;box-sizing:border-box;background:#fff;border:3px solid #f0e2c8;border-radius:24px;padding:7px 14px;font-size:18px;line-height:1;cursor:pointer;user-select:none;}
  .kt-sound-toggle:hover{background:#fff8ee;border-color:#d9bd8c;}
  .kt-sound-toggle:active{transform:translateY(2px);}
  .kt-sound-toggle:focus-visible{outline:4px solid #2f7ccd;outline-offset:3px;}
  .kt-sound-toggle-corner{position:fixed;top:24px;right:44px;z-index:50;}
  @media(max-width:700px){.kt-sound-toggle-corner{right:10px;top:12px;padding-inline:6px;}}
  .kt-drill-mode-head{display:flex;align-items:center;justify-content:space-between;gap:12px;}
  .kt-drill-mode-head .kt-drill-mode-back{align-self:center;}
  body:has(.kt-sound-toggle) .kt-mute-fab{display:none!important;}
</style>
""".TrimEnd('\r', '\n');
    }
}
