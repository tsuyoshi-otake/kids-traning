namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // One picture per completed item, including corrected work. The next
    // scene depends on visits, never on score, random draws or saved history.
    private const string DrillJourneyScript = """
  nextDrillScene(){
    const scene=this._nextScene||0;
    this._nextScene=(scene+1)%3;
    return scene;
  }
  drillJourney(d,count){
    const n=d.practice.length,filled=this.clamp(count,0,n),scene=d.scene||0;
    const key=[scene,n,filled,d.done].join('/');
    if(this._drillJourney?.key===key)return this._drillJourney.view;
    const h=React.createElement;
    const night=scene===1,sea=scene===0;
    const title=sea?'さかなを あつめよう':night?'ほしを つなごう':'ききゅうを あげよう';
    const finish=sea?'うみの なかまが そろったよ！':night?'ほしが かがやいたよ！':'そらに うかんだよ！';
    const width=260,height=38,center=i=>width/2+(i-(n-1)/2)*48;
    const paper=night?'#293967':sea?'#d7f5fc':'#dff1ff';
    const colors=night?['#ffce44','#fca982','#fff39f','#7ef0ed','#ffdf66']:
      ['#ff9168','#57c6ba','#ffcd49','#a498f9','#fa91ba'];
    const circle=(cx,cy,r,fill)=>h('circle',{cx,cy,r,fill});
    const path=(d,fill,stroke='none',strokeWidth=1.3)=>h('path',{d,fill,stroke,strokeWidth,strokeLinejoin:'round'});
    const picture=(i,color)=>{
      if(sea)return h('g',{transform:i%2?'scale(-1,1)':''},
        path('M-7 0L-16 -7Q-19 0 -16 7Z',color,'#214562'),
        h('ellipse',{cx:2,cy:0,rx:12,ry:8,fill:color,stroke:'#214562',strokeWidth:1.4}),
        path('M-1 -7Q-5 0 -1 7 M3 -7Q-1 0 3 7','none','#fff',2),
        circle(8,-1,1.7,'#193452'),circle(15,-8,2.2,'#fff'),circle(18,-13,1.3,'#fff'));
      if(night)return h('g',null,
        path('M0 -14L4 -5L14 -4L7 3L9 13L0 8L-9 13L-7 3L-14 -4L-4 -5Z',color,'#fffadd'),
        circle(-3,0,1.2,'#493326'),circle(3,0,1.2,'#493326'));
      return h('g',null,
        path('M-5 6L-3 12H3L5 6','none','#6e4e39'),
        path('M-5 7C-20 -9 -5 -15 0 -15C5 -15 20 -9 5 7Z',color,'#6d4659'),
        path('M0 -14Q-7 -7 -2 6H2Q7 -7 0 -14','#fff9dc'),
        h('rect',{x:-4,y:10,width:8,height:5,rx:1.2,fill:'#935425'}));
    };
    const slots=Array.from({length:n},(_,i)=>{
      const x=center(i),y=night?(i%2?22:16):19,open=i<filled;
      return h('g',{key:i,transform:'translate('+x+' '+y+')'},
        open?h('g',{className:d.done||i===filled-1?'kt-trip-pop':'',style:{animationDelay:d.done?i*65+'ms':'0ms'}},picture(i,colors[i])):
        h('g',null,h('circle',{r:11,stroke:night?'#acbdec':'#5391b0',fill:paper,strokeWidth:1.4,strokeDasharray:'3 2'}),
          h('text',{x:0,y:5,textAnchor:'middle',fontSize:14,fontWeight:800,fill:night?'#fff':'#285c75'},String(i+1))));
    });
    const art=h('svg',{viewBox:'0 0 '+width+' '+height,width,height,className:'kt-trip',role:'img',
      'aria-label':title+'。'+n+'もんの うち '+filled+'もん できたよ。'},
      h('rect',{width,height,rx:19,fill:paper}),
      sea?path('M0 24Q36 13 71 27T148 25T218 21T260 26V38H0Z','#a7e5ef'):
        night?h('g',null,circle(13,13,1.5,'#fff'),circle(243,25,1.8,'#fff'),
          h('polyline',{points:slots.map((_,i)=>center(i)+','+(i%2?22:16)).join(' '),stroke:'#ffe3a4',strokeWidth:1.6,fill:'none'})):
        path('M2 32Q5 18 16 22Q22 12 32 25Q47 24 46 32ZM212 15Q217 7 224 10Q230 1 240 10Q250 8 253 15Z','#fff'),
      ...slots);
    const view={art,title:d.done?finish:title};
    this._drillJourney={key,view};
    return view;
  }
""";

    private const string DrillJourneyStyle = """
<style>
  .kt-trip-wrap{display:flex;align-items:center;justify-content:center;gap:12px;flex-wrap:wrap;font-size:17px;color:#564527;font-weight:800;}
  .kt-trip{display:block;max-width:100%;border-radius:20px;overflow:hidden;}
  .kt-drill-finish .kt-trip-wrap{flex-direction:column;font-size:clamp(18px,2.3vw,28px);}
  .kt-drill-finish .kt-trip{width:min(420px,88vw);height:auto;border-radius:100px;}
  @media(max-width:500px),(max-height:650px){
    .kt-drill-screen>.kt-trip-wrap{gap:4px;font-size:13px;}
    .kt-drill-screen>.kt-trip-wrap .kt-trip{width:155px;height:23px;}
  }
  @media(prefers-reduced-motion:no-preference){
    .kt-trip-pop{animation:kt-arrive .36s ease-out backwards;}
    .kt-reflect-status{animation:kt-answer-in .25s ease-out;}
    @keyframes kt-arrive{from{transform:translateY(8px) scale(.45);opacity:.1;}65%{transform:translateY(-1px) scale(1.08);}}
    @keyframes kt-answer-in{from{transform:translateY(4px);opacity:.45;}}
  }
</style>
""";
}
