namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string DiscoveryStudioScript = """

  discoveryStudioView(grade){
    const h=React.createElement,g=Number(grade);
    if(![1,2,3,4,5,6].includes(g))return null;
    const raw=this.state.studioData,d=raw?.discoveryGrade===g?raw:{};
    const set=patch=>{
      if(this.state.screen==='studio'&&this.state.studioMode==='discovery'&&this.state.studioData===raw)
        this.setStudioData({discoveryGrade:g,...patch});
    };
    const round=Number.isSafeInteger(d.round)&&d.round>=0?d.round:0;
    const rich=text=>g===4?text:this.gradeText(g,text);
    const mode=g===3&&d.mode==='insect'?'insect':g===4&&['place','name','people'].includes(d.mode)?d.mode:'main';
    const move=value=>set({...d,value,checked:false,reveal:false});
    const button=(text,onClick,props={})=>h('button',{type:'button',onClick,...props},text);
    const tabs=g===3?[['main','小数の 数直線'],['insect','チョウの 観察']]:
      g===4?[['main','地図を調べる'],['place','場所を探す'],['name','名前を当てる'],['people','人口を比べる']]:[];
    const ctx={h,g,d,round,mode,move,set,button};
    const model=g===4?this.discoveryMap(ctx):g===6?this.discoveryMoon(ctx):mode==='insect'?this.discoveryInsect(ctx):this.discoveryNumbers(ctx);
    const correct=model.value===model.answer,finished=d.reveal||d.checked&&correct;
    const quiz=model.answer!=null;
    const style=`
      .kt-discovery {width:100%;min-width:0;box-sizing:border-box;color:#163752;font-size:clamp(16px,2.5vw,20px);font-weight:650;line-height:1.55;overflow-wrap:anywhere;text-align:left}
      .kt-discovery * {box-sizing:border-box}
      .kt-discovery .ds-row {display:flex;flex-wrap:wrap;align-items:center;justify-content:center;gap:8px;margin:10px auto}
      .kt-discovery button,.kt-discovery select {display:inline-flex;justify-content:center;align-items:center;width:auto;max-width:100%;min-width:42px;min-height:44px;white-space:normal;line-height:1.3;font:inherit;font-weight:750;color:#164469;background:#fff;border:2px solid #99b9d7;border-radius:14px;padding:7px 13px;box-shadow:none;cursor:pointer}
      .kt-discovery button:hover:not(:disabled) {box-shadow:0 0 0 2px #398597}
      .kt-discovery button[aria-pressed=true],.kt-discovery .ds-go {color:white;background:#126475;border-color:#126475}
      .kt-discovery button:disabled {opacity:.54;cursor:default}
      .kt-discovery :focus-visible {outline:3px solid #bc500a;outline-offset:2px}
      .kt-discovery .ds-question {border-left:6px solid #e59035;border-radius:6px 14px 14px 6px;padding:10px 14px;background:#fff5da;font-size:1.07em;margin:12px 0}
      .kt-discovery .ds-figure {display:block;margin:auto;width:100%;height:auto;max-width:600px}
      .kt-discovery .ds-surface {padding:clamp(7px,1.6vw,15px);background:#f0f7fd;border:1px solid #c5ddec;border-radius:22px;text-align:center}
      .kt-discovery .ds-range {display:grid;grid-template-columns:auto 1fr auto;gap:10px;align-items:center;max-width:610px;margin:8px auto}
      .kt-discovery .ds-range input {display:block;min-width:0;width:100%;margin:0;accent-color:#146476;height:42px;cursor:pointer;touch-action:pan-y}
      .kt-discovery .ds-value {display:block;font-size:1.15em;color:#10556a;font-weight:850;font-variant-numeric:tabular-nums}
      .kt-discovery .ds-help {padding:12px 14px;border-radius:12px;background:#fff0df;color:#783909}
      .kt-discovery .ds-help.ds-done {background:#e4f5ea;color:#11573e}
      .kt-discovery small {display:block;font-size:.83em;line-height:1.55;color:#43576c}
      .kt-discovery .ds-map {display:grid;grid-template-columns:repeat(14,1fr);gap:3px;min-width:628px;position:relative;isolation:isolate;background:#e1f2ff;padding:6px;border-radius:16px}
      .kt-discovery .ds-map button {width:100%;min-width:0;min-height:39px;padding:0 1px;font-size:clamp(13px,1.8vw,17px);border:1px solid #628698;border-radius:7px}
      .kt-discovery .ds-map button[aria-pressed=true] {box-shadow:0 0 0 2px #172d56}
      .kt-discovery .ds-map button:disabled {opacity:1}
      .kt-discovery .ds-map-scroll {overflow:auto;max-width:100%;padding:3px}
      .kt-discovery .ds-overview {display:none}
      @media(max-width:730px){.kt-discovery .ds-overview {display:block;margin:5px auto;max-width:320px}}
      .kt-discovery .ds-map .ds-marker {background:#fff1ac;color:#6b3d00;border:2px solid #b56518}
      .kt-discovery .ds-map .ds-marker[aria-pressed=true] {background:#165975;color:white}
      .kt-discovery .ds-stats {margin:10px auto;text-align:left;max-width:640px}
      .kt-discovery .ds-bar {height:12px;border-radius:8px;background:#d3e1ee;overflow:hidden;margin-bottom:8px}
      .kt-discovery .ds-bar span {display:block;height:100%;background:#126475;border-radius:8px}
      @media(min-width:961px){
        .kt-discovery[data-discovery^="map-"] {
          display:grid;grid-template-columns:minmax(638px,2fr) minmax(0,1fr);gap:3px 14px;align-items:center;
          & > nav, & > small {grid-column:1/-1}
          & .ds-surface, & .ds-surface>div {display:contents}
          & .ds-map-scroll {grid-area:2/1/9/2;container-type:inline-size}
          & .ds-surface>div>small {grid-area:9/1;text-align:center}
          & .ds-stats, & .ds-row {margin-block:2px}
          & .ds-help {padding:6px 10px}
        }
        .kt-discovery .ds-map button {min-height:clamp(28px,4.2vh,39px);font-size:clamp(12px,1.9cqw,16px)!important;line-height:1.25}
        .kt-discovery .ds-row {margin:5px auto}
        .kt-discovery .ds-question {padding:6px 12px;margin:6px auto}
        .kt-discovery .ds-surface {padding:8px}
        .kt-discovery[data-discovery=insect] .ds-surface>div{
          display:grid;grid-template-columns:minmax(0,3fr) minmax(0,2fr);align-items:center;gap:6px 16px;
          & > .ds-row:first-child {grid-area:1/1/4/2}
          & > button {justify-self:center}
        }
        .kt-discovery[data-discovery=moon] .ds-row svg {max-height:clamp(180px,calc(100vh - 470px),340px)}
      }
      @media(max-width:520px){.kt-discovery button {padding:6px 8px}.kt-discovery .ds-range {gap:5px}.kt-discovery .ds-row {gap:5px}}
    `;
    return h('section',{className:'kt-discovery','data-discovery':model.id},
      h('style',null,style),
      tabs.length?h('nav',{className:'ds-row','aria-label':'しらべる こと'},
        ...tabs.map(([key,label])=>button(label,()=>set({mode:key}),{key,'aria-pressed':mode===key}))):null,
      h('strong',null,rich(model.title)),
      h('div',{className:'ds-question','data-discovery-question':true},rich(model.question)),
      h('div',{className:'ds-surface'},model.body),
      quiz?h('div',null,
        h('div',{'aria-live':'polite','aria-atomic':true},d.checked||d.reveal?h('div',{className:'ds-help'+(finished?' ds-done':''),
          'data-outcome':d.reveal?'example':correct?'correct':'retry'},
          h('strong',null,d.reveal?'おてほん　':correct?'せいかい！　':'もう いちど　'),rich(finished?model.why:model.hint)):null),
        h('div',{className:'ds-row'},
          finished?button('つぎの もんだい',()=>set({mode,round:round+1}),{className:'ds-go','data-act':'next'}):
            button('たしかめる',()=>set({...d,checked:true}),{disabled:model.value==null||!!d.checked,className:'ds-go','data-act':'check'}),
          d.checked&&!correct&&!d.reveal?button('おてほんを みる',()=>set({...d,value:model.answer,reveal:true,checked:false}),{'data-act':'reveal'}):null,
          button('やりなおす',()=>set({round,mode}),{'data-act':'reset'}))):null,
      model.source?h('small',null,model.source):null);
  }
  discoveryControl(ctx,value,max,stepLabel,description,spoken){
    const {h,move,button}=ctx;
    return h('div',{className:'ds-range'},
      button('− '+stepLabel,()=>move(value-1),{disabled:value<=0,'data-act':'back'}),
      h('input',{type:'range',min:0,max,step:1,value,'aria-label':description,'aria-valuetext':spoken,
        onChange:event=>{const n=Number(event.currentTarget.value);if(Number.isInteger(n)&&n>=0&&n<=max)move(n);}}),
      button('＋ '+stepLabel,()=>move(value+1),{disabled:value>=max,'data-act':'forward'}));
  }
  discoveryNumbers(ctx){
    const {h,g,d,round}=ctx;
    const parts=[],draw=(tag,props,text)=>parts.push(h(tag,{key:parts.length,...props},text));
    const text=(x,y,t,fill='#213e59',fontSize=21)=>draw('text',{x,y,textAnchor:'middle',fontSize,fontWeight:800,fill},t);
    const box=(x,y,width,height,fill,stroke='none',rx=5)=>draw('rect',{x,y,width,height,rx,fill,stroke,strokeWidth:1.6});
    const dot=(cx,cy,r,fill,stroke='none')=>draw('circle',{cx,cy,r,fill,stroke,strokeWidth:1.5});
    const ink='#18416a',blue='#2471a5',teal='#087468',warm='#b94718';
    let id,title,question,answer,start,max,step,guide,why,hint,label,height=170;
    const at=(initial,limit)=>Number.isInteger(d.value)&&d.value>=0&&d.value<=limit?d.value:initial;
    let value;
    if(g===1){
      id='ten';title='10の おさら';step='1こ';
      start=[6,8,3,5,9,4,7,2,1][round%9];answer=10-start;max=10;value=at(0,max);
      question='あかい りんごが '+start+'こ。あと なんこで 10こ？';
      guide='あおい りんごを ふやしたり へらしたり しよう。';
      label='あと '+value+'こ　あわせて '+(start+value)+'こ';
      height=201;
      for(let i=0;i<Math.max(10,start+value);i++){
        const x=i<10?38+i%5*78:38+(i-10)*40,y=i<10?38+Math.floor(i/5)*68:171,r=i<10?22:13;
        if(i<10)box(x-33,y-31,67,61,i<start?'#fff4ee':'#fff',i<start?'#df9254':'#8dabbf',12);
        if(i>=start+value)continue;
        const fill=i<start?'#d44331':'#2874b8';
        dot(x-r*.27,y+3,r*.78,fill);dot(x+r*.27,y+3,r*.78,fill);
        draw('path',{d:'M'+x+' '+(y-5)+' q-3 -16 13 -16 q1 12 -13 16',fill:'#28754e'});
        dot(x-r*.55,y-r*.23,r*.17,'#fff');
      }
      if(start+value<=10)text(195,174,'5こ と 5こ で 10こ',ink,20);
      hint=start+value<10?'しろい あきが あるね。あいて いる ぶんを たそう。':'はみだした りんごを へらそう。';
      why='しろい あきは '+answer+'こ。'+start+' ＋ '+answer+' ＝ 10。10は '+start+'と '+answer+'に わけられるよ。';
    }else if(g===2){
      id='rows';title='ならべて 九九';step='1れつ';
      const each=[4,5,3,6,2,7,8,9][round%8];
      answer=2+(round*3+1+Math.floor(round/8))%8;max=9;value=at(1,max);height=238;
      question='クッキーを 1れつに '+each+'こずつ ならべます。'+each*answer+'こに するには 何れつ？';
      guide='1れつずつ ふやして、ぜんぶの 数を たしかめよう。';
      label=each+'こずつ × '+value+'れつ ＝ '+each*value+'こ';
      for(let r=0;r<9;r++){
        const y=17+r*25;
        box(16,y-11,313,23,r<value?'#fff4db':'#fff',r<value?'#c18431':'#c2d4e4');
        if(r>=value)continue;
        for(let c=0;c<each;c++){
          const x=34+34*c;
          dot(x,y,9,'#ecaf52','#9d551e');dot(x-3,y-3,2,'#704226');dot(x+3,y+2,2,'#704226');
        }
        text(357,y+7,each*(r+1),teal,19);
      }
      hint='1れつ ふやすと '+each+'こ ふえるよ。右の 数が '+each*answer+'に なる ところを さがそう。';
      why=each+'こずつ '+answer+'れつで '+each+' × '+answer+' ＝ '+each*answer+'。1れつ 少ないと '+each*(answer-1)+'こだね。';
    }else if(g===3){
      id='decimal';title='0.1ずつ うごく 数直線';step='0.1';
      const pair=[[8,5],[13,-6],[6,4],[12,7],[20,-8],[7,-7],[9,11],[15,-5],[4,3],[16,-9]][round%10];
      start=pair[0];const delta=pair[1],n=Math.abs(delta),direction=delta>0?'右':'左';
      const fmt=k=>(k/10).toFixed(1);
      answer=start+delta;max=20;value=at(start,max);height=172;
      question=fmt(start)+'から '+fmt(n)+'を '+(delta>0?'たす':'ひく')+'と？　赤い 点を 答えの 位置に 動かそう。';
      guide='青い しるしが 出発点。ひと目もりは 0.1 です。';
      label='いま '+fmt(value)+'　'+(value===start?'出発点':(value>start?'右へ ':'左へ ')+Math.abs(value-start)+'目もり');
      const x=k=>25+17*k;
      box(25,73,340,4,ink);box(25,127,340,20,'#fff','#8ba4b8');
      for(let i=0;i<=20;i++){
        const major=i%5===0;
        box(x(i)-1,major?60:68,2,major?28:14,ink);
        if(major)text(x(i),111,fmt(i),i===10?teal:ink,18);
        if(i<20)box(x(i)+1,128,15,18,i<value?(i>=10?'#ffc66e':'#56c6bd'):'#fff','none',1);
      }
      box(x(10)-1,123,2,28,ink);
      draw('path',{d:'M'+x(start)+' 45 v30 H'+x(value),stroke:blue,strokeWidth:4,fill:'none',strokeDasharray:'4 3'});
      dot(x(start),75,8,'#fff',blue);dot(x(value),75,5.5,warm);
      text(x(value),29,fmt(value),warm,20);
      hint=direction+'へ '+n+'目もり 進もう。1.0は 0.1が 10こぶんだよ。';
      why=fmt(start)+'は 0.1が '+start+'こ。'+start+(delta>0?' ＋ ':' − ')+n+' ＝ '+answer+'。0.1が '+answer+'こで '+fmt(answer)+' です。';
    }else{
      id='rate';title='割合を 表す 帯図';step='1%';height=159;
      answer=[35,5,75,100,12,50,8,92,25,60,1,0][round%12];max=100;value=at(0,max);
      const base=[200,300,400][round%3],count=base*answer/100;
      const wari=k=>k===0?'0割':(k>=10?Math.floor(k/10)+'割':'')+(k%10?k%10+'分':'');
      const format=k=>k+'% ＝ '+k/100+' ＝ '+wari(k);
      question=base+'まいの カードのうち '+count+'まいが 赤です。赤の 割合は 何%？';
      guide='もとの '+base+'まいが 100%。大きな 1区切りが 1割、小さな 1目もりが 1分（ぶ）です。';
      label=format(value);
      text(195,25,'赤い カード　'+(base*value/100)+'まい',warm,20);
      box(25,45,340,47,'#fff',ink,2);
      box(25,45,340*value/100,47,'#f79768','none',0);
      for(let i=0;i<=100;i++){
        const x=25+3.4*i,major=i%10===0;
        box(x-(major?.8:.4),major?45:83,major?1.6:.8,major?48:10,ink,'none',0);
        if(i%20===0)text(x,116,i+'%',ink,16);
      }
      text(195,146,'1割 ＝ 10%　　1分 ＝ 1%',teal,19);
      hint='1% は '+base+' ÷ 100 ＝ '+base/100+'まい。赤い '+count+'まいには 1% が いくつあるかな？';
      why='比べる量 ÷ もとにする量 で、'+count+' ÷ '+base+' ＝ '+answer/100+'。100倍した 数に % をつけると '+answer+'%。'+format(answer)+' だね。';
    }
    return {id,title,question,value,answer,hint,why,body:h('div',null,
      h('svg',{className:'ds-figure',viewBox:'0 0 390 '+height,role:'img','aria-label':label},...parts),
      h('output',{className:'ds-value'},label),this.discoveryControl(ctx,value,max,step,title,label),h('small',null,this.gradeText(g,guide)))};
  }

""" + DiscoveryMapScript + DiscoveryNatureScript;
}
