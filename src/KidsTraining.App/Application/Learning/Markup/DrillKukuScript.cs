namespace KidsTraining.App.Application.Learning.Markup;

// The table and the scored drill share the spoken facts, never a progress cursor.
internal static class DrillKukuScript
{
    internal const string Methods = """
  drillKukuReading(a,b){
    if(!Number.isInteger(a)||!Number.isInteger(b)||a<1||a>9||b<1||b>9)return null;
    const digits=['','いち','に','さん','し','ご','ろく','しち','はち','く'];
    // Factor pairs whose chant differs from simply reading each factor.
    const special={
      22:'ににん',
      33:'さざん',36:'さぶろく',38:'さんぱ',
      48:'しは',
      58:'ごは',59:'ごっく',
      68:'ろくは',69:'ろっく',
      78:'しちは',
      88:'はっぱ',89:'はっく',
      98:'くは'
    };
    const product=a*b;
    const tens=Math.floor(product/10),ones=product%10;
    const factors=special[a*10+b]||((a===1?'いん':digits[a])+digits[b]);
    const answer=(tens?(tens===1?'':digits[tens])+'じゅう':'')+digits[ones];
    const cue=factors+(tens?'':'が');
    return {cue,answer,spoken:cue+answer};
  }
  cancelKukuAudio(){
    clearTimeout(this._kukuTimer);
    this._kukuTimer=null;
    if(this.state.kuku?.playing)this.stopDrillSpeech();
  }
  selectKukuRow(row,hidden=false){
    if(this.state.screen!=='drill-stage'||this.state.drillCourseChoice!=='g2')return;
    this.cancelKukuAudio();
    this.setState({kuku:row?{row,hidden,at:0,playing:false}:null});
  }
  // A single tap shows the whole fact. In a hidden-answer run give the
  // learner a turn after the cue, then model the complete chant.
  playKuku(at,sequence,cueOnly){
    const k=this.state.kuku;
    if(!k||this.state.screen!=='drill-stage')return;
    const reading=this.drillKukuReading(k.row,at);
    if(!reading)return;
    this.cancelKukuAudio();
    const step={row:k.row,hidden:k.hidden,at,cueOnly,playing:!this.state.muted};
    this.setState({kuku:step},()=>{
      const current=()=>this.state.kuku===step&&this.state.screen==='drill-stage'&&!this.state.muted;
      if(!step.playing||!current())return;
      const finish=ok=>{
        if(ok===null||!current())return;
        clearTimeout(this._kukuTimer);
        if(ok&&sequence&&(cueOnly||at<9)){
          this._kukuTimer=setTimeout(()=>{
            if(current())this.playKuku(cueOnly?at:at+1,true,!cueOnly&&k.hidden);
          },cueOnly?2000:1000);
          return;
        }
        this.setState({kuku:{...step,playing:false,error:!ok}});
      };
      this._kukuTimer=setTimeout(()=>{
        if(!current())return;
        this.stopDrillSpeech();
        finish(false);
      },this.drillSpeechMaxMs());
      if(!this.drillSpeak(cueOnly?reading.cue:reading.spoken,finish,false,false,true))finish(false);
    });
  }
  drillKukuView(k){
    const muted=this.state.muted;
    const digits=Array.from({length:9},(_,i)=>i+1);
    return {
      row:k.row, hidden:String(k.hidden), play:k.playing?'■ とめる':'▶ じゅんに きく',
      toggle:k.hidden?'こたえを みる':'こたえを かくす', canPlay:!muted,
      help:muted?'おとは オフだよ。しきを おして みよう。':k.error?'おとが でないよ。もじで となえよう。':
        k.hidden?'こたえを いってから、しきを おしてね。':'しきを おすと、ひとつずつ きけるよ。',
      onPlay:()=>{
        if(this.state.kuku!==k||this.state.muted)return;
        if(k.playing)this.selectKukuRow(k.row,k.hidden);
        else this.playKuku(1,true,k.hidden);
      },
      onToggle:()=>this.selectKukuRow(k.row,!k.hidden),
      rows:digits.map(row=>({row,label:row+'の だん',pressed:String(k.row===row),
        choose:()=>this.selectKukuRow(row,k.hidden)})),
      facts:digits.map(b=>{
        const active=k.at===b,show=!k.hidden||(active&&!k.cueOnly);
        const reading=this.drillKukuReading(k.row,b);
        return {expression:k.row+' × '+b,product:show?k.row*b:'？',cue:reading.cue,
          answer:show?reading.answer:'？',active:String(active),
          onClick:()=>{if(this.state.kuku===k)this.playKuku(b,false,false);}};
      })
    };
  }
""";

    internal const string Template = """
        <sc-if value="{{ drillStageView.hasKuku }}" hint-placeholder-val="{{ false }}">
          <div class="kt-drill-kind kt-kuku-tabs" role="group" aria-label="九九の れんしゅう">
            <button type="button" aria-pressed="{{ drillStageView.stagePressed }}" onclick="{{ drillStageView.onStages }}">ステージ</button>
            <button type="button" aria-pressed="{{ drillStageView.kukuPressed }}" onclick="{{ drillStageView.onKuku }}">♫ 九九を となえる</button>
          </div>
        </sc-if>
        <sc-if value="{{ drillStageView.kuku }}" hint-placeholder-val="{{ false }}">
          <div class="kt-kuku">
            <div class="kt-kuku-rows" role="group" aria-label="だんを えらんでね">
              <sc-for list="{{ drillStageView.kuku.rows }}" as="r" hint-placeholder-count="9">
                <button type="button" aria-pressed="{{ r.pressed }}" aria-label="{{ r.label }}" onclick="{{ r.choose }}">{{ r.row }}</button>
              </sc-for>
            </div>
            <div class="kt-kuku-tools">
              <strong>{{ drillStageView.kuku.row }}の だん</strong>
              <sc-if value="{{ drillStageView.kuku.canPlay }}" hint-placeholder-val="{{ true }}">
                <button type="button" class="kt-kuku-play" onclick="{{ drillStageView.kuku.onPlay }}">{{ drillStageView.kuku.play }}</button>
              </sc-if>
              <button type="button" aria-pressed="{{ drillStageView.kuku.hidden }}" onclick="{{ drillStageView.kuku.onToggle }}">{{ drillStageView.kuku.toggle }}</button>
            </div>
            <div role="status">{{ drillStageView.kuku.help }}</div>
            <div class="kt-kuku-facts">
              <sc-for list="{{ drillStageView.kuku.facts }}" as="f" hint-placeholder-count="9">
                <button type="button" data-active="{{ f.active }}" onclick="{{ f.onClick }}">
                  <span>{{ f.expression }} ＝ <b>{{ f.product }}</b></span>
                  <span>{{ f.cue }} <b>{{ f.answer }}</b></span>
                </button>
              </sc-for>
            </div>
          </div>
        </sc-if>
""";

    internal const string Style = """
<style>
  .kt-kuku{width:100%;display:grid;gap:12px;font-weight:800;color:#604f36;}
  .kt-kuku button{font:inherit;color:#493e2a;background:white;border:2px solid #e5d4b6;border-radius:15px;cursor:pointer;min-height:46px;padding:4px;}
  .kt-kuku button:hover{border-color:#ce771d;}
  .kt-kuku button:focus-visible{outline:3px solid #2879bd;outline-offset:2px;}
  .kt-kuku-rows{display:grid;grid-template-columns:repeat(9,1fr);gap:6px;font-size:22px;}
  .kt-kuku button[aria-pressed="true"],.kt-kuku .kt-kuku-play{color:white;background:#17694f;border-color:#17694f;}
  .kt-kuku-tools{display:flex;justify-content:center;align-items:center;gap:12px;font-size:18px;}
  .kt-kuku-tools strong{font-size:24px;}
  .kt-kuku-tools button{padding:6px 14px;}
  .kt-kuku-facts{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:10px;}
  .kt-kuku-facts button{display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4px;min-height:96px;line-height:1.4;font-size:clamp(15px,2vw,19px);}
  .kt-kuku-facts button>span:first-child{font-size:1.5em;font-weight:900;}
  .kt-kuku-facts b{color:#17694f;}
  @media(min-width:961px) and (max-height:719px){
    .kt-kuku{gap:6px}
    .kt-kuku-facts button{min-height:74px;font-size:16px}
  }
  .kt-kuku-facts [data-active="true"]{background:#fff2c5;border-color:#c76c14;box-shadow:inset 0 0 0 1px #c76c14;}
  @media(max-width:760px){
    .kt-kuku{font-size:14px;gap:6px;}
    .kt-kuku-rows{gap:3px;font-size:18px;}
    .kt-kuku-rows button{border-radius:10px;padding:0;}
    .kt-kuku-tools{gap:5px;font-size:clamp(13px,3.7vw,17px);}
    .kt-kuku-tools strong{font-size:1.12em;}
    .kt-kuku-tools button{padding:4px 6px;}
    .kt-kuku-facts{grid-template-columns:1fr;gap:4px;}
    .kt-kuku-facts button{display:grid;grid-template-columns:36% 64%;gap:0;font-size:clamp(14px,4.1vw,18px);min-height:44px;border-radius:12px;}
    .kt-kuku-facts button>span:first-child{font-size:1.14em;}
    .kt-drill-mode-panel:has(.kt-kuku-tabs) .kt-drill-stage-options[data-many="true"] .kt-drill-stage-option{padding:10px 4px;justify-content:center;}
    .kt-drill-mode-panel:has(.kt-kuku-tabs) .kt-drill-mode-number{display:none;}
  }
  @media(max-width:760px) and (max-height:780px){
    .kt-drill-mode-panel:has(.kt-kuku-tabs)>:is(.kt-drill-badge,.kt-drill-mode-title,.kt-drill-mode-question){display:none;}
    .kt-drill-mode-screen:has(.kt-kuku-tabs){gap:4px;padding:6px 10px;}
    .kt-drill-mode-panel:has(.kt-kuku-tabs),.kt-kuku{gap:4px;}
  }
  @media(max-width:760px) and (max-height:680px){
    .kt-kuku button,.kt-kuku-tabs button{min-height:40px;}
    .kt-kuku-facts{gap:3px;}
  }
</style>
""";
}
