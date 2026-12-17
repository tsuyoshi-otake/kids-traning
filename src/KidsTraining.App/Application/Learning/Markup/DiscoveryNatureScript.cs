namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string DiscoveryNatureScript = """

  discoveryInsect(ctx){
    // 郡上市「小学校理科 3年生② チョウを育てよう」
    // https://www.city.gujo.gifu.jp/admin/docs/3-04_rika.pdf
    // 国土交通省 東北地方整備局「北上川の生き物・植物」
    // https://www.thr.mlit.go.jp/iwate/iport/kitakami/sizen/ikimono/inoc/monsiro.html
    const {h,d,round,move,set,button}=ctx;
    const stages=[
      ['たまご','キャベツの 葉の 小さな 黄色いつぶ。中で ようちゅうが 育ちます。'],
      ['ようちゅう','葉を 食べて 大きくなる あおむし。長い 体には ふしが あります。'],
      ['さなぎ','葉などに 体を とめます。中では 成虫の 体が できます。'],
      ['成虫','白い はねを 広げて とびます。花の みつを すいます。']
    ];
    const tasks=[
      [0,1,'たまごから かえった あとの すがたは どれ？'],
      [1,2,'ようちゅうが 十分に 育った あと、成虫に なる 前の すがたは？'],
      [2,3,'さなぎから 出てきて、はねを 広げるのは？'],
      [3,0,'成虫が キャベツの 葉に うむ 小さな つぶは？'],
      [3,1,'キャベツの 葉を 食べて 大きくなるのは？'],
      [0,2,'中で 成虫の 体が できていくのは？']
    ];
    const [start,answer,question]=tasks[round%tasks.length];
    const value=Number.isInteger(d.value)&&stages[d.value]?d.value:start;
    const drawing=(index,zoom)=>{
      const parts=[],draw=(tag,props)=>parts.push(h(tag,{key:parts.length,...props}));
      const path=(d,fill,stroke='#39603a',strokeWidth=1.7)=>draw('path',{d,fill,stroke,strokeWidth,strokeLinejoin:'round'});
      const oval=(cx,cy,rx,ry,fill,stroke='none')=>draw('ellipse',{cx,cy,rx,ry,fill,stroke,strokeWidth:1.7});
      const dark='#263743';
      path('M10 127 Q35 10 206 26 Q181 153 10 127Z','#9bd390','#508c5b');
      path('M5 135 Q75 101 203 28 M55 108 L48 69 M55 108 L97 125 M98 84 L93 43 M98 84 L153 101 M153 54 L149 39','none','#548d55',3);
      if(index===0){
        oval(105,80,19,6,'#50894c');
        path('M90 77 Q88 25 105 25 Q122 25 120 77 Q105 86 90 77Z','#ffe867','#a47612',2);
        for(let i=-2;i<=2;i++)path('M105 26 Q'+(105+i*8)+' 38 '+(105+i*6)+' 77','none','#c6921e',1.3);
      }else if(index===1){
        for(let i=0;i<11;i++){
          const x=43+12*i,y=89-16*Math.sin(i*Math.PI/10);
          if([0,3,4,5,6,8,9,10].includes(i))oval(x,y+13,4,6,'#497635');
          oval(x,y,i<1?8:11,11+i%3,'#80b23e','#396424');
          oval(x,y+4,2.8,2,'#fff7ae');
        }
        oval(174,93,13,14,'#649831','#335127');oval(181,95,2,2,dark);
      }else if(index===2){
        path('M93 107 L83 94 L83 84 L90 69 L74 54 L100 52 L122 27 L147 38 L131 56 L133 77 L120 95 Z','#82b870','#365c3d',2);
        path('M87 90 L109 82 L128 86 M84 83 L108 73 L132 75 M91 69 L119 55 L125 33 M100 52 L108 73 L109 82 L93 107','none','#3d7650');
        path('M71 87 Q99 53 146 60','none','#fffce6',2);
      }else{
        for(const sign of [-1,1]){
          const wing=h('g',{key:parts.length,transform:'translate(110 77) scale('+sign+' 1)'},
            h('path',{d:'M0 4 C20 -26 58 -72 87 -59 Q99 -16 30 12 Q68 15 61 40 Q31 75 1 16 Z',fill:'#fffef2',stroke:dark,strokeWidth:2}),
            h('path',{d:'M49 -51 Q77 -68 87 -59 Q93 -41 71 -22 Q72 -51 49 -51',fill:dark}),
            h('path',{d:'M4 4 L66 -44 M5 4 L70 -23 M6 7 L40 6 M4 7 L50 36 M4 10 L28 49',stroke:'#c4caba',fill:'none'}),
            h('ellipse',{cx:37,cy:-12,rx:6,ry:5,fill:dark}),
            h('ellipse',{cx:51,cy:19,rx:5,ry:4,fill:dark}),
            h('path',{d:'M0 -14 Q6 -29 19 -36',fill:'none',stroke:dark,strokeWidth:2}),
            h('circle',{cx:19,cy:-36,r:2.3,fill:dark}));
          parts.push(wing);
        }
        oval(110,86,5.5,26,dark);oval(110,65,7,7,dark);
      }
      const close=['67 10 78 86','93 53 108 77','62 12 100 108','103 6 105 99'];
      return h('svg',{viewBox:zoom?close[index]:'0 0 220 150',role:'img','aria-label':stages[index][0]+(zoom?'を 大きく した 図':'の 図'),
        style:{display:'block',width:'100%',height:'auto',aspectRatio:'22/15'}},...parts);
    };
    const panel=(index,title,zoom)=>h('div',{style:{flex:'1 1 128px',minWidth:0,maxWidth:330}},
      h('small',null,title),drawing(index,zoom),h('strong',null,stages[index][0]));
    return {id:'insect',title:'モンシロチョウの 観察',value,answer,question,
      hint:'形と 体の もようを くらべよう。'+stages[answer][1],
      why:'答えは「'+stages[answer][0]+'」。'+stages[answer][1]+'　たまご → ようちゅう → さなぎ → 成虫 の じゅんです。',
      body:h('div',null,h('div',{className:'ds-row'},panel(start,'もとの 図',false),panel(value,'えらんだ 図',!!d.zoom)),
        h('div',{className:'ds-row'},...stages.map(([label],i)=>button(label,()=>move(i),{key:i,'aria-pressed':value===i,'data-act':'pick'}))),
        button(d.zoom?'もとの 大きさ':'虫めがねで 見る',()=>set({...d,zoom:!d.zoom}),{'aria-pressed':!!d.zoom,'data-act':'zoom'}),
        h('small',null,'形を くらべる ための 絵です。大きさの ちがいは 実物と ちがいます。')),
      source:'参考　郡上市「チョウを育てよう」・国土交通省「北上川の生き物・植物」'};
  }
  discoveryMoon(ctx){
    // The Earth-facing disk is an orthographic projection of the hemisphere
    // lit from the right. The terminator's projected radius is r*|cos(angle)|.
    // 国立天文台「月はいつどんなふうに見える？」 https://www.nao.ac.jp/faq/a0201.html
    const {h,d,round}=ctx;
    const phases=['新月','満ちていく細い月','上弦の月','満月に近づく月','満月','欠け始めた月','下弦の月','欠けていく細い月'];
    const prompts=[
      '月が 太陽と同じ方向にあり、地球から 明るい面が見えない位置は？',
      '新月のあと、右側が 細く光る位置は？',
      '右半分だけが光る「上弦の月」になる位置は？',
      '上弦のあと、右側から 半分より広く光る位置は？',
      '太陽と反対の方向に 月が来て、丸く光って見える位置は？',
      '満月のあと、右のはしが 少し欠けた位置は？',
      '左半分だけが光る「下弦の月」になる位置は？',
      '下弦のあと、左側が 細く光る位置は？'
    ];
    const answer=[2,4,6,0,1,3,5,7][round%8];
    const value=Number.isInteger(d.value)&&phases[d.value]?d.value:(answer+6)%8;
    const theta=value*Math.PI/4,c=Math.cos(theta),s=Math.sin(theta);
    const lit='#ffe38b',night='#111e39',shadow='#354970',paper='#eaf5ff';
    const svg=(w,hgt,label,...children)=>h('svg',{viewBox:'0 0 '+w+' '+hgt,role:'img','aria-label':label,
      style:{width:'100%',height:'auto',display:'block',background:night,borderRadius:18}},...children);
    const disk=(cx,cy,r,fill,stroke='none')=>h('circle',{cx,cy,r,fill,stroke,strokeWidth:1.5});
    const arc=(r,sweep)=>'A '+r+' '+r+' 0 0 '+sweep+' 0 '+r;
    const hemisphere=(x,y,r,fill)=>h('path',{d:'M0 '+(-r)+' '+arc(r,1)+'Z',fill,transform:'translate('+x+' '+y+')'});
    const label=(x,y,text,fill=paper,size=15)=>h('text',{x,y,textAnchor:'middle',fontSize:size,fontWeight:750,fill},text);
    const x=114+78*c,y=109-78*s;
    const orbit=svg(313,228,'北極の上空から見た地球と月。右から太陽の光。',
      ...[49,109,169].map(t=>h('path',{key:t,d:'M256 '+t+' H215 m7 -5 l-7 5 7 5',stroke:lit,strokeWidth:2.2,fill:'none'})),
      disk(279,109,25,lit),label(280,151,'太陽',lit),
      h('circle',{cx:114,cy:109,r:78,stroke:'#92aaca',fill:'none',strokeWidth:1.4,strokeDasharray:'4 4'}),
      ...phases.map((_,i)=>h('circle',{key:i,cx:114+78*Math.cos(i*Math.PI/4),cy:109-78*Math.sin(i*Math.PI/4),r:3,fill:'#a5c6f2'})),
      h('line',{x1:114,y1:109,x2:x,y2:y,stroke:'#86f2d2',strokeWidth:2,strokeDasharray:'4 3'}),
      disk(114,109,25,'#123f74','#9cc9e7'),hemisphere(114,109,25,'#439ad3'),
      disk(114+25*c,109-25*s,5,'#45f7bb',night),label(114,115,'地球'),
      disk(x,y,13,shadow,paper),hemisphere(x,y,13,lit),
      label(x,y<60?y+31:y-21,'月',lit),label(249,213,'緑の点が観察者','#86f2d2',13));
    const r=56,side=value<4?1:0,rx=Math.abs(c)*r;
    const edge=rx<1e-6?'L0 '+(-r):'A '+rx+' '+r+' 0 0 '+(c>0?1-side:side)+' 0 '+(-r);
    const fraction=Math.round(50*(1-c));
    const face=svg(185,199,'北を上にした月。明るい部分は約'+fraction+'%',
      disk(92,86,r,value===4?lit:shadow,'#afc6e6'),
      value===0||value===4?null:h('path',{d:'M0 '+(-r)+' '+arc(r,side)+' '+edge+' Z',fill:lit,transform:'translate(92 86)'}),
      label(92,18,'北 ↑',paper,13),label(92,168,phases[value],lit,15),label(92,188,'明るい部分　約'+fraction+'%',paper,13));
    const guide='太陽はいつも 月の半分を照らします。地球から見える面のうち、照らされた部分に注目しよう。';
    return {id:'moon',title:'太陽の光と 月の満ち欠け',question:prompts[answer],value,answer,hint:guide,
      why:phases[value]+'。'+(value===0?'月の明るい面は地球の反対向き。':value===4?'明るい面が地球のほうを向きます。':
        '明るい部分が '+(side?'右から広がる':'左に残っていく')+'時期です。')+
        '月が地球のまわりを回ると、照らされた部分の見え方が変わります。新月から次の新月までは約29.5日です。',
      body:h('div',null,h('div',{className:'ds-row'},
        h('div',{style:{flex:'1.65 1 240px',maxWidth:430}},h('small',null,'北極の上空から見た位置'),orbit),
        h('div',{style:{flex:'1 1 153px',maxWidth:290}},h('small',null,'地球から見た月'),face)),
        this.discoveryControl(ctx,value,7,'1こま','月の位置',phases[value]),
        h('small',null,'新月から反時計回りに動きます。大きさ・距離は模式図で、月食・日食は省いています。実際の空では月の傾きが変わります。')),
      source:'参考　国立天文台「月はいつどんなふうに見える？昼間も見えるの？」'};
  }

""";
}
