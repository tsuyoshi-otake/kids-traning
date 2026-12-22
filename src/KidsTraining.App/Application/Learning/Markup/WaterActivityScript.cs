namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Each move is a whole dL. Use the givens, never the answer or the order
    // of the choices. Subtraction becomes a missing-part measuring task.
    private const string WaterActivityScript = """
  waterPlan(q){
    const {full,inside,cups}=q.visual||{};
    if(q.subtype==='capacity-fill'){
      if(!Number.isInteger(full)||full<1||full>3||!Number.isInteger(inside)||inside<1||inside>=full*10)return null;
      return {base:inside,goal:full*10,container:q.prompt?.includes('はこ')?'はこ':null,
        task:inside+'dLに たして '+full+'Lに しよう。'};
    }
    if(q.subtype==='dl-cups')return Number.isInteger(cups)&&cups>=11&&cups<=29?
      {base:0,goal:cups,task:'1dLの コップ '+cups+'はいぶんを くもう。'}:null;
    const expr=this.measureExpression(q);
    if(!expr)return null;
    const dl=text=>{
      const m=/^(?:([1-9])L)?(?:([1-9]\d?)dL)?$/.exec(text);
      if(m&&text)return Number(m[1]||0)*10+Number(m[2]||0);
      return /^[1-9]\d?00mL$/.test(text)?parseInt(text,10)/100:NaN;
    };
    const {left,op,right,target}=expr,a=dl(left),b=op?dl(right):0;
    if(!Number.isInteger(a+b)||a>99||op==='+'&&a+b>99||op==='-'&&b>=a)return null;
    if(op==='+')return {base:a,goal:a+b,task:left+'に '+right+'を たそう。'};
    if(op==='-')return {base:b,goal:a,task:left+'の うち '+right+'は よういしたよ。のこりを くもう。'};
    return {base:0,goal:a,ml:target==='何mL'||left.endsWith('mL'),task:left+'ぶんの みずを くもう。'};
  }
  waterActivity(q,step){
    const plan=this.waterPlan(q);
    if(!plan||!Number.isInteger(step)||step<0||plan.base+step>100)return null;
    const level=plan.base+step,exact=level===plan.goal;
    const guide=exact?'ぴったり！ '+(plan.ml?'1dLは 100mLだよ。':'1dLが 10ぱいで 1Lだね。'):
      level>plan.goal?'おおすぎたよ。「−」で もどそう。':
      plan.task+(step?'':'「そそぐ」で スタート！');
    const actions=[{label:'＋ 1dL',step:step+1,disabled:level>plan.goal}];
    if(plan.goal>10)actions.push({label:'＋ 1L',step:step+10,disabled:level>90||level>=plan.goal});
    actions.push({label:'− 1dL',step:step-1,disabled:step===0});
    const title=plan.container?'はこに みずを いれよう':q.subtype==='dl-cups'?'ますで はかろう':'えんそくの みずくみ';
    return {title,launcher:'みずくみゲーム',guide,actions,water:plan,
      visual:this.waterDrawing(plan,step)};
  }
  waterDrawing(plan,step,motion){
    const h=React.createElement,ink='#204565',blue='#106399',teal='#087665',gold='#ffb441';
    const path=(d,fill,stroke='none',strokeWidth=2)=>h('path',{d,fill,stroke,strokeWidth,strokeLinejoin:'round',strokeLinecap:'round'});
    const rect=(x,y,width,height,rx,fill,stroke='none')=>h('rect',{x,y,width,height,rx,fill,stroke,strokeWidth:2});
    const dot=(cx,cy,r,fill)=>h('circle',{cx,cy,r,fill});
    const text=(x,y,s,size=18,fill=ink)=>h('text',{x,y,fontSize:size,fill,fontWeight:900,textAnchor:'middle'},s);
    const amount=plan.base+step,level=motion?.level??amount;
    // Keep the tenth mark visible until the next cup starts.
    const packed=motion?Math.floor((amount-1)/10):Math.max(0,Math.ceil(level/10)-1),depth=level-10*packed;
    const surface=238-depth*10,crest=motion?.wave||0,angle=motion?.angle||0;
    const exact=amount===plan.goal,over=amount>plan.goal;
    const status=exact?'ぴったり！':over?'おおいよ':'まだ はいるよ。';
    const poured=step+'dL'+(plan.ml?'（'+step*100+'mL）':'');
    const total=amount+'dL',desc='くんだ みずは '+poured+'。ぜんぶで '+total+'。'+(step?status:'');
    const bottles=Array.from({length:plan.container?0:packed},(_,i)=>
      h('g',{key:'bottle'+i,'data-packed-litre':i+1,transform:'translate('+(298+i%5*31)+' '+(126+Math.floor(i/5)*52)+')'},
        rect(-7,0,14,8,2,'#ff925b',ink),rect(-11,7,22,36,6,'#53c6ed',ink),
        rect(-8,11,4,22,2,'#b8efff'),path('M-10 23H10','none','#fff',5)));
    const tick=Array.from({length:10},(_,i)=>{
      const y=228-i*10;
      return h('g',{key:'tick'+i},path('M241 '+y+'h'+(i%5===4?-28:-13),'none',ink,2),
        i%5===4?text(262,y+5,i===9?'1L':'5',16):null);
    });
    const shade=exact?teal:over?'#b84726':blue;
    const target=plan.goal-packed*10,yGoal=238-target*10;
    return h('svg',{viewBox:'0 0 450 260',role:'img','aria-label':desc,
      'data-water-dl':amount,'data-poured-dl':step,'data-fill':exact?'exact':over?'over':'under'},
      path('M0 189Q58 143 142 193T300 201T450 170V260H0Z','#c1e8ce'),
      path('M0 224Q80 188 193 225T450 210V260H0Z','#96d8bb'),
      dot(46,41,23,'#ffcf58'),dot(39,39,2.3,ink),dot(53,39,2.3,ink),
      path('M41 47q5 6 10 0','none',ink),
      path('M66 70Q65 55 81 55Q92 32 110 54Q128 53 130 70Z','#fff'),
      rect(191,10,248,65,19,'#fff'),
      text(315,34,'くんだ みず',17,blue),text(315,62,poured,plan.ml?20:25,shade),
      text(359,107,plan.container||(packed?'1L × '+packed:'すいとう'),19),...bottles,
      plan.container?h('g',null,rect(305,124,108,96,4,'#fff',ink),
        rect(307,218-92*Math.min(1,level/plan.goal),104,92*Math.min(1,level/plan.goal),2,'#74d3f2'),
        text(359,180,plan.goal/10+'L',20,ink)):
      !packed?h('g',null,rect(340,124,36,13,4,'#ff9d6e',ink),
        rect(330,137,56,87,12,'#ffffff99',ink),rect(334,166,48,29,6,'#fff'),text(358,187,'1L',20,blue)):null,
      h('ellipse',{cx:188,cy:245,rx:64,ry:7,fill:'#67baa3'}),
      rect(135,129,106,111,4,'#f7fdff'),
      depth>0?path('M137 '+surface+'Q159 '+(surface+crest)+' 189 '+surface+'T239 '+surface+'V238H137Z','#51c5ee'):null,
      depth>0?path('M137 '+surface+'Q159 '+(surface+crest)+' 189 '+surface+'T239 '+surface,'none','#0875b8',2.4):null,
      path('M135 129V236Q135 240 139 240H237Q241 240 241 236V129 M130 128H246','none',ink,3),
      path('M144 141V225','none','#ffffffb3',5),...tick,
      target>0&&target<=10&&level!==plan.goal?h('g',null,
        h('line',{x1:137,y1:yGoal,x2:239,y2:yGoal,stroke:'#b74224',strokeWidth:2.6,strokeDasharray:'6 5'}),
        path('M123 '+(yGoal-5)+'l10 5 -10 5Z','#b74224')):null,
      text(206,114,'1めもり 1dL',16),
      motion?.stream?path(motion.stream,'none','#169dd8',7):null,
      motion?.stream?path(motion.stream,'none','#8be1ff',2.2):null,
      h('g',{transform:'translate(128 117) rotate('+angle+')'},
        path('M-77 13H-92C-117 13 -111 54 -77 54','none',ink,13),
        path('M-77 13H-92C-117 13 -111 54 -77 54','none','#ffcc67',7),
        rect(-80,0,80,68,4,'#ffffffe6'),
        path(motion?.pool||'M-80 0H0V68H-80Z','#62ccef'),
        path('M0 0V64Q0 68 -4 68H-76Q-80 68 -80 64V0','none',ink,3),
        path('M-82 0H0','none',ink,4),path('M-72 10V49','none','#fff9',4),
        path('M-61 33Q-56 50 -36 47Q-23 45 -24 33A11 11 0 1 0 -44 30Q-54 36 -61 33Z',gold,'#8c5115'),
        path('M-24 22L-15 26L-24 29Z','#f27b39','#8c5115'),dot(-31,22,2.3,ink)),
      exact&&level===amount?h('g',null,dot(187,188,25,teal),path('M174 188l9 9 17-20','none','#fff',6),
        path('M180 33l4 8 9 2-7 6 2 9-8-5-8 5 2-9-7-6 9-2Z',gold,ink)):null);
  }
""";
}
