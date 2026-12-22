namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillReflectionScript() => """
  // Reconstruct the first hint on resume from digits or the original
  // distractor index. Never persist typed words or display a saved string.
  drillRetryCode(q,tried){
    if(!q||!tried)return '';
    if(q.kind==='num')return /^\d{1,8}$/.test(tried)?tried:'';
    if(q.kind!=='japanese'&&q.kind!=='english')return '';
    const index=q.choices.indexOf(tried);
    return index<0?'':String(index);
  }
  drillRetryValue(q,code){
    if(!code)return '';
    if(q.kind==='num')return code;
    return q.kind==='japanese'||q.kind==='english'?q.choices[Number(code)]||'':'';
  }
  drillRetryHint(d,q,raw){
    if(this.drillLetterQuestion(q))return this.drillLetterRetry(d,q,raw);
    if(q.kind==='english'&&raw)return this.drillEnglishRetry(d,q,raw);
    if(q.kind==='japanese')return this.drillJapaneseRetry(d,q,raw);
    return q.kind==='num'?this.drillNumberRetry(d,q,raw):q.hint;
  }
  // Pace is a temporary preference for each kind of run. It never changes
  // the saved cursor or the scoring mode of a resumed question.
  drillReviewPace(practice){
    return this.state.drillPace?.[practice?'short':'stage']??practice;
  }
  drillPaceView(practice){
    const read=this.drillReviewPace(practice);
    const choose=value=>this.setState({drillPace:{...this.state.drillPace,[practice?'short':'stage']:value}});
    return {readPressed:String(read),autoPressed:String(!read),onRead:()=>choose(true),onAuto:()=>choose(false)};
  }
  drillFinishAdvice(d,total){
    const e=d.evidence;
    if(!d.practice||e?.audio||e?.text)return this.drillEvidenceLabel(e,total);
    const n=d.review.length;
    if(d.answerMode==='guide')return 'つぎは '+(n||total)+'もん、おてほんを かくして うってみよう。';
    if(n)return 'たしかめた '+n+'もんを、こんどは ヒントなしで といてみよう。';
    if(d.answerMode==='choice')return 'こたえを かくして、すうじを いれてみよう。';
    if(d.answerMode==='two')return 'つぎは 3つの こたえを くらべてみよう。';
    return 'ぜんぶ できたね。ときかたを ことばに してみよう。';
  }
  drillChallengeView(d){
    // Remove one scaffold at a time. Missed items stay in the same set,
    // but get a fresh order. A challenge never starts a scored stage.
    const modes={
      guide:['solo','おてほん なしで ためす'],
      choice:['input','えらばずに いれてみる'],
      two:['three','3つから えらんでみる']
    };
    const step=modes[d.answerMode];
    if(!step)return null;
    const rows=d.review?.length?d.review:d.practice;
    return {label:step[1]+'（'+(rows?.length||5)+'もん）',onTry:()=>{
      if(this.state.drill!==d||!d.done||this.state.screen!=='drill')return;
      this.startDrillPractice(d.id,d.stage,step[0],rows);
    }};
  }
  drillReflectionView(d,q){
    const echo=d.echo,english=q.kind==='english'||q.kind==='spell',kanji=q.kind==='pick';
    const japanese=q.kind==='japanese',number=q.kind==='num',typing=q.kind==='typing';
    const text=value=>this.withFurigana(value,false);
    const reason=english?this.drillEnglishReason(d,q):q.explanation;
    // The bank distinguishes readings such as 七（しち）and 七（なな）.
    // Annotate the example with the exact pair that was just practised.
    const at=kanji?reason.indexOf(q.text):-1;
    const example=at<0?null:{before:reason.slice(0,at),word:q.text,reading:q.ans,after:reason.slice(at+q.text.length)};
    const prompt=japanese||(number&&q.text.includes('□'))||(english&&q.text!==echo.main&&q.text!==echo.sub)?q.text:'';
    const sample=q.sample||'',split=sample?reason.indexOf(sample):-1;
    const note=split<0?reason:reason.slice(0,split);
    const translation=split<0?'':reason.slice(split+sample.length);
    const status=d.revealed?'こたえを みて たしかめたね':d.miss?'なおせたね！':
      d.helped?'ヒントで できたね！':d.answerMode==='guide'?'おてほんで できたね！':
      q.audioOnly&&d.sawText?'もじで わかったね！':'せいかい！';
    const end=this.drillEnd(d),next=this.drillActiveFrom(d.skip,d.idx+1,end);
    const again=d.again.length+(d.revealed&&d.idx<end&&!d.again.includes(d.idx)?1:0);
    const nextLabel=next>=end+again?'けっかを みる':next===end?'なおしへ':'つぎへ';
    const sound=this.state.drillSound;
    const say=(value,en,slow)=>this.drillPlayClip(q,value,en,slow,echo);
    const promptSound=english&&q.speech&&q.speech!==q.spokenAnswer?q.speech:'';
    return {
      status,question:prompt?text(prompt):'',ask:japanese?text(q.ask):'',
      answer:japanese?text(echo.main):echo.main,sub:japanese||prompt&&echo.sub&&prompt.endsWith(echo.sub)?'':echo.sub,
      label:number?'ときかた':kanji?'ことばを よんでみよう':typing?'うちかた':english?'おぼえかた':'ここが だいじ',
      reason:kanji?note:text(note),plain:!example,example,sample,translation,nextLabel,
      soundNotice:this.state.muted?'おとは オフだよ。':sound==='unavailable'?'おとが でないよ。もじで たしかめよう。':'',
      canSpeak:!this.state.muted,playing:String(sound==='playing'),promptSound,
      onPrompt:()=>say(promptSound,true,false),
      onAnswer:()=>say(this.drillSpeechText(d,q),!!q.spokenAnswer,true),
      onSample:()=>say(sample,true,false),
      onNext:()=>{if(this.state.drill?.echo===echo)this.drillFlushEcho();}
    };
  }
""";

    private static string BuildDrillDotsTemplate() => """
              <sc-if value="{{ drillView.plateDiagram }}" hint-placeholder-val="{{ false }}">
                <div class="kt-drill-multiplication">{{ drillView.plateDiagram }}</div>
              </sc-if>
              <sc-if value="{{ drillView.showDots }}" hint-placeholder-val="{{ false }}">
                <div class="kt-drill-dots" data-kind="{{ drillView.dots.type }}" role="img" aria-label="{{ drillView.dots.label }}">
                  <sc-for list="{{ drillView.dots.groups }}" as="group" hint-placeholder-count="2">
                    <div class="kt-drill-group" aria-hidden="true">
                      <sc-for list="{{ group.dots }}" as="dot" hint-placeholder-count="3"><span data-dot="{{ dot.kind }}"></span></sc-for>
                    </div>
                  </sc-for>
                </div>
              </sc-if>
""";

    private static string BuildDrillReflectionTemplate() => """
      <sc-if value="{{ drillView.reflection }}" hint-placeholder-val="{{ false }}">
        <section class="kt-reflect" aria-label="こたえと かいせつ">
          <div role="status" class="kt-reflect-status">✓ {{ drillView.reflection.status }}</div>
          <sc-if value="{{ drillView.reflection.question }}" hint-placeholder-val="{{ false }}">
            <div class="kt-reflect-question">{{ drillView.reflection.question }}</div>
            <sc-if value="{{ drillView.reflection.ask }}" hint-placeholder-val="{{ false }}">
              <div class="kt-reflect-ask">{{ drillView.reflection.ask }}</div>
            </sc-if>
          </sc-if>
          <div class="kt-reflect-answer">{{ drillView.reflection.answer }}</div>
          <sc-if value="{{ drillView.reflection.sub }}" hint-placeholder-val="{{ false }}">
            <div class="kt-reflect-meaning">{{ drillView.reflection.sub }}</div>
          </sc-if>
          <div class="kt-reflect-how">
            <div class="kt-reflect-label">{{ drillView.reflection.label }}</div>
""" + "\n" + BuildDrillDotsTemplate() + "\n" + """
            <sc-if value="{{ drillView.reflection.example }}" hint-placeholder-val="{{ false }}">
              <div>{{ drillView.reflection.example.before }}<ruby>{{ drillView.reflection.example.word }}<rt>{{ drillView.reflection.example.reading }}</rt></ruby>{{ drillView.reflection.example.after }}</div>
            </sc-if>
            <sc-if value="{{ drillView.reflection.plain }}" hint-placeholder-val="{{ true }}">
              <div>{{ drillView.reflection.reason }}</div>
            </sc-if>
            <sc-if value="{{ drillView.reflection.sample }}" hint-placeholder-val="{{ false }}">
              <div class="kt-reflect-sample"><span lang="en">{{ drillView.reflection.sample }}</span><div>{{ drillView.reflection.translation }}</div></div>
            </sc-if>
          </div>
          <sc-if value="{{ drillView.reflection.soundNotice }}" hint-placeholder-val="{{ false }}">
            <div class="kt-reflect-notice" role="status">{{ drillView.reflection.soundNotice }}</div>
          </sc-if>
          <sc-if value="{{ drillView.reflection.canSpeak }}" hint-placeholder-val="{{ false }}">
            <div class="kt-reflect-controls" aria-busy="{{ drillView.reflection.playing }}">
              <sc-if value="{{ drillView.reflection.promptSound }}" hint-placeholder-val="{{ false }}">
                <button type="button" onclick="{{ drillView.reflection.onPrompt }}">もんだいを きく</button>
              </sc-if>
              <button type="button" onclick="{{ drillView.reflection.onAnswer }}">こたえを ゆっくり きく</button>
              <sc-if value="{{ drillView.reflection.sample }}" hint-placeholder-val="{{ false }}">
                <button type="button" onclick="{{ drillView.reflection.onSample }}">れいぶんを きく</button>
              </sc-if>
            </div>
          </sc-if>
          <button type="button" class="kt-reflect-next" onclick="{{ drillView.reflection.onNext }}">{{ drillView.reflection.nextLabel }} ▶</button>
        </section>
      </sc-if>
""";

    private static string BuildDrillReflectionStyle() => """
<style>
  .kt-drill-kind.kt-drill-pace{background:#e2eef5;}
  .kt-drill-pace button{font-size:clamp(14px,2.5vw,17px);padding:5px clamp(6px,1.5vw,14px);line-height:1.4;}
  .kt-drill-pace [aria-pressed="true"]{border-color:#3482b3;color:#135a89;box-shadow:0 2px 0 #b7d0e0;}
  .kt-reflect{width:min(100%,720px);margin:auto;display:flex;flex-direction:column;align-items:center;gap:clamp(8px,1.6vh,16px);padding:clamp(12px,2.4vw,28px);border:2px solid #e8d9bf;border-radius:26px;background:#fff;box-shadow:0 5px 0 #eadbc3;color:#493923;text-align:center;font-size:clamp(17px,2vw,23px);font-weight:800;line-height:1.65;overflow-wrap:anywhere;}
  .kt-reflect>*{max-width:100%;}
  .kt-reflect-status{color:#21664b;background:#e3f6e8;border-radius:30px;padding:4px 18px;}
  .kt-reflect-question,.kt-reflect-meaning{font-size:1.12em;}
  .kt-reflect-ask,.kt-reflect-notice{color:#67553c;font-size:.9em;}
  .kt-reflect-answer{font-size:clamp(24px,3.2vw,38px);color:#176143;line-height:1.68;}
  .kt-reflect-how{display:flex;flex-direction:column;align-items:center;width:100%;gap:6px;text-align:left;padding:12px clamp(12px,2vw,24px);border-radius:18px;background:#eff7ff;color:#203c54;}
  .kt-reflect-label{align-self:flex-start;color:#145c90;font-size:.86em;}
  .kt-reflect-how rt{font-size:.6em;}
  .kt-reflect-sample{width:100%;text-align:center;border-top:1px solid #c7dceb;padding-top:6px;color:#174f75;}
  .kt-reflect-controls{display:flex;flex-wrap:wrap;gap:8px;justify-content:center;}
  .kt-reflect button{font:inherit;color:#185985;font-size:clamp(15px,1.6vw,18px);border:2px solid #93c4e6;background:#fff;min-height:46px;border-radius:16px;padding:5px 12px;cursor:pointer;}
  .kt-reflect button:focus-visible{outline:4px solid #3681c7;outline-offset:3px;}
  .kt-reflect button.kt-reflect-next{font-size:clamp(19px,2vw,24px);padding:7px 28px;color:white;background:#12694f;border-color:#12694f;box-shadow:0 4px 0 #054331;}
  .kt-reflect button:active{transform:translateY(2px);}
  @media(min-width:961px){
    .kt-drill-screen .kt-reflect{
      width:min(100%,1180px);display:grid;grid-template-columns:minmax(0,2fr) minmax(0,3fr);
      justify-items:center;gap:6px 18px;font-size:clamp(17px,2.4vh,21px);padding:14px 18px;
      & > *{grid-column:1}
      & .kt-reflect-how{grid-area:1/2/9/3}
      & .kt-reflect-answer{font-size:clamp(24px,3.6vh,34px)}
    }
  }
  @media(max-height:800px) and (min-width:801px){
    .kt-reflect{padding:16px 24px;gap:8px;font-size:20px;}
    .kt-reflect-answer{font-size:30px;}
  }
  @media(max-width:380px){
    .kt-drill-mode-panel{gap:5px;}
    .kt-drill-mode-options{gap:8px;margin-top:0;}
    .kt-drill-mode-screen{gap:6px;}
  }
</style>
""";
}
