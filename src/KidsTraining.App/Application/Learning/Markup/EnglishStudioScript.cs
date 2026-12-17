namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string EnglishStudioScript = EnglishSpeakingLessons + "\n" + EnglishStudioSound + "\n" + """
  englishStudioView(grade){
    const h=React.createElement,young=grade<=3,raw=this.state.studioData,d=raw||{};
    const rows=this.englishSpeakingLessons(grade),index=rows[d.index]?d.index:0;
    const [cue,meaning,answer,translation,point]=rows[index],model=answer.replaceAll(' / ',' ');
    const mode=d.mode||'echo',talk=mode==='talk',shadow=mode==='shadow';
    const muted=this.state.muted,r=muted?null:this._englishSession,job=r?.job?.kind;
    const ready=this.englishCanRecord(),recording=job==='record',playing=job==='model'||job==='play';
    const canListen=!muted&&this.englishSpeechAvailable();
    const seeAnswer=!talk||d.reveal||!!r?.clip;
    const current=()=>this.englishStudioOpen()&&this.state.studioGrade===grade&&this.state.studioData===raw;
    const move=(next,nextMode)=>{
      this.stopEnglishStudio();
      this.setStudioData({index:next,mode:nextMode});
    };
    const button=(key,label,fn,disabled=false,main=false,extra={})=>h('button',{
      key,type:'button','data-english':key,disabled:!!disabled,className:main?'kt-study-main':'',
      onClick:()=>{if(!disabled&&current())fn();},...extra},label);
    const line=(text,ja)=>h('div',{style:{background:'#eff7fa',borderRadius:13,padding:'10px 15px'}},
      h('div',{lang:'en',style:{fontSize:'clamp(23px,3.3vw,34px)',fontWeight:750,lineHeight:1.45,color:'#124467'}},text),
      h('div',{style:{marginTop:5}},this.gradeText(grade,ja)));
    const instructions=talk?(young?'あいての ことばに、じぶんで こたえてみよう。':'相手の言葉を聞いて返事をしよう。例と違う答えでも大丈夫。'):
      shadow?(young?'みほんの おとを おいかけて、すこし おくれて いおう。':
        'シャドーイングは、音声より少し遅れて声を重ねる練習です。区切りを確かめ、最後は一人で言ってみよう。'):
      young?'みほんを きいた あとで、まねして いってみよう。':'手本を最後まで聞いてから、音とリズムをまねしてみよう。';
    const tab=(id,label)=>button(id,label,()=>{if(mode!==id)move(index,id);},false,mode===id,{'aria-pressed':mode===id});
    const controls=(...items)=>h('div',{className:'kt-study-actions'},...items);
    return h('section',{className:'kt-study-panel','aria-label':young?'えいごを はなす':'英語を話す練習'},
      controls(tab('echo',young?'まねする':'まねて読む'),tab('shadow',young?'おいかける':'シャドーイング'),tab('talk',young?'かいわ':'会話')),
      h('div',{className:'kt-study-task'},
        h('strong',null,(young?'ばめん ':'場面 ')+(index+1)+' / '+rows.length),
        button('prev',young?'まえ':'前の場面',()=>move((index+rows.length-1)%rows.length,mode)),
        button('next',young?'つぎ':'次の場面',()=>move((index+1)%rows.length,mode))),
      h('p',null,canListen?this.gradeText(grade,instructions):young?'もじを みて、こえに だそう。':'音が使えないときは、英文を見ながら声に出そう。'),
      talk?line(cue,meaning):null,
      talk?controls(button('cue',young?'あいてを きく':'相手の声を聞く',()=>this.englishModel(cue),!canListen||job,true),
        !seeAnswer?button('reveal',young?'へんじの れい':'返事の例を見る',()=>this.setStudioData({...d,reveal:true})):null):null,
      seeAnswer?line(shadow?answer:model,translation):null,
      seeAnswer?controls(
        button('model',young?'みほんを きく':'手本を聞く',()=>this.englishModel(model),!canListen||job,true),
        button('slow',young?'ゆっくり':'ゆっくり聞く',()=>this.englishModel(model,true),!canListen||job)):null,
      seeAnswer?h('div',{style:{padding:'10px 15px',background:'#fff7dc',borderRadius:12,color:'#654615'}},
        h('strong',null,young?'ここに ちゅうもく　':'発音のポイント　'),this.gradeText(grade,point)):null,
      h('h2',null,young?'じぶんの こえと くらべる':'自分の声と聞き比べる'),
      h('p',{style:{fontSize:16}},!ready?(young?'この ききでは ろくおん できないよ。マイクなしで いってみよう。':'この端末では録音を利用できません。マイクなしで練習できます。'):
        young?'ろくおんは えらべるよ。15びょうまで。おくったり、のこしたり しないよ。ばめんを かえると きえるよ。':
        '録音は任意で最長15秒。端末のメモリだけで再生し、送信・保存しません。録り直し、場面や練習の切り替えで消えます。'),
      muted?button('unmute',young?'おとを オンに する':'音をオンにする',()=>this.toggleMute()):null,
      h('div',{role:'status','aria-live':'polite',style:{fontWeight:700,color:recording?'#a52a27':'#155954'}},r?.notice||''),
      controls(
        recording?button('stop',young?'■ とめる':'■ 録音を止める',()=>this.englishFinishRecording(),false,true):
          ready&&!muted?button('record',r?.clip?(young?'とりなおす':'録り直す'):(young?'● ろくおんする':'● 録音する'),()=>this.englishStartRecording(),job):null,
        playing?button('pause',young?'■ とめる':'■ 再生を止める',()=>this.englishStopPlayback()):null,
        r?.clip?button('compare',young?'みほん → じぶん':'手本 → 自分',()=>this.englishModel(model,false,true),!canListen||job,true):null,
        r?.clip?button('play',young?'じぶんの こえ':'自分の声',()=>this.englishPlayClip(),job):null,
        r?.clip||['request','record','finish'].includes(job)?
          button('erase',job==='request'?'キャンセル':young?'こえを けす':'録音を消す',()=>this.englishStopOrErase()):null),
      seeAnswer?controls(button('check',d.checked?(young?'✓ たしかめたよ':'✓ 確認しました'):
        young?'ポイントを たしかめた？':'発音のポイントを自分で確認する',
        ()=>this.setStudioData({...d,checked:!d.checked,reveal:!!seeAnswer}),job,false,{'aria-pressed':!!d.checked}),
        d.checked?h('span',null,young?'もう いちど いって、つぎへ すすもう。':'もう一度声に出してから、次の場面へ。'):null):null);
  }
""";
}
