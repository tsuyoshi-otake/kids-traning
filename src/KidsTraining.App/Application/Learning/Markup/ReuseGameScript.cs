namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ReuseGameScript = """
  reuseGame(step){
    if(!Number.isInteger(step)||step<0||step>=54)return null;
    // Each station has a material, a preparation step and a finished item.
    // Previewing opening day fills gaps from the shop without consuming the work.
    const opened=step>=27,plan=step%27;
    const levels=[1,3,9].map(place=>Math.floor(plan/place)%3);
    const needed=levels.filter(n=>n<2).length,done=opened&&!needed;
    const jobs=[
      {name:'道具のふくろ',labels:['マイバッグを持つ','道具をつめる','運べるよ'],buy:'レジぶくろ',
        states:['家のふくろ','持ってきた','リデュース'],tip:'マイバッグに道具を入れると、レジぶくろを使わずにすむね。'},
      {name:'ペン立て',labels:['びんを洗う','ペンをさす','ペン立て完成'],buy:'ペン立て',
        states:['空きびん','洗ったびん','リユース'],tip:'空きびんを洗ってペン立てにすると、形を変えずにもう一度使えるよ。'},
      {name:'かんばん',labels:['古新聞を集める','工場で紙にする','かんばん完成'],buy:'画用紙',
        states:['古新聞','集めた古新聞','リサイクル'],tip:'古新聞を集めて工場で紙に作り直すと、かんばんに使えるよ。'}
    ];
    const missing=levels.findIndex(n=>n<2);
    const guide=done?'開店！ 買い足しはゼロ。ごみを減らす３つのくふうができたね。':
      opened?jobs[missing].buy+'を買い足したよ。'+jobs[missing].tip:
      !needed?'準備がそろった！ 店を開いて、買い足した物の数を見よう。':
      !plan?'買い足す物をゼロにして、工作の店を開こう。とちゅうで開くと、何が足りないかな？':
      jobs[missing].tip;
    const actions=opened?[done?{label:'もう一度',step:0}:{label:'準備にもどる',step:plan}]:
      jobs.map((job,i)=>({label:job.labels[levels[i]],step:levels[i]===2?plan:plan+3**i,disabled:levels[i]===2}));
    if(!opened)actions.push({label:'店を開く',step:plan+27});

    const {put,box,label,line,draw,ink,teal,orange,blue}=this.diagramCanvas('reuse');
    const path=(d,fill,stroke=ink,width=2)=>put('path',{d,fill,stroke,strokeWidth:width,strokeLinecap:'round'});
    const dot=(cx,cy,r,fill)=>put('circle',{cx,cy,r,fill});
    box(1,1,358,208,'#ffefd0','none',12);
    for(let i=0;i<12;i++)box(i*30,0,30,19,i%2?'#ff9078':'#ffcb5f','none',7);
    label(70,44,opened?'開店！':'工作のお店',ink,19);
    box(139,23,214,29,needed?'#fffaf1':'#ccfae1',needed?orange:teal,14);
    const total=needed?needed+'つ':'ゼロ';
    label(246,44,(opened?'買い足した物':'買い足す物')+' '+total,needed?orange:teal,17);
    const pens=(x,y)=>{
      for(const [dx,angle,color] of [[-13,-11,'#ff776b'],[0,0,'#ffcd52'],[13,11,'#55aee8']]){
        put('rect',{x:x+dx-5,y,width:10,height:46,rx:3,fill:color,stroke:ink,strokeWidth:2,
          transform:'rotate('+angle+' '+(x+dx)+' '+(y+42)+')'});
      }
    };
    const notes=jobs.map((job,i)=>{
      const n=levels[i],ready=n===2,bought=opened&&!ready,used=ready||bought,x=61+119*i;
      const color=bought?orange:ready?teal:blue;
      const status=bought?job.buy:job.states[n];
      box(x-56,58,112,147,bought?'#ffead9':ready?'#def8ea':'#fffdf9',color,11);
      label(x,80,job.name,ink,17);
      if(i===0){
        if(used)pens(x,90);
        path('M'+(x-15)+' 114v-8a15 15 0 0 1 30 0v8','none',bought?ink:teal,4);
        path('M'+(x-34)+' 111h68l-5 43h-58Z',bought?'white':n?'#ffbd51':'#c9deeb');
        path('M'+(x-11)+' 132q11 16 22 0','none',ink,2);
        for(const dx of [-10,10])dot(x+dx,126,2.5,ink);
      }else if(i===1){
        if(used)pens(x,87);
        if(bought)box(x-26,110,52,45,'#fcad95',ink,7);
        else{
          box(x-24,114,48,42,n?'#9ee0ed':'#d2dfdc',ink,10);
          box(x-19,108,38,10,'#ceeff6',ink,3);
          line(x-15,126,x-15,143,'white',4);
          if(!n)box(x-9,126,33,17,'#f5ad85',ink,3);
          else for(const dx of [-31,31])path('M'+(x+dx)+' 96l3 7 6 3-6 3-3 7-3-7-6-3 6-3Z','#ffcc44',orange,1);
        }
      }else if(used){
        box(x-4,135,8,21,'#efbb79',ink,2);
        box(x-43,93,86,46,'#fff9d8',ink,4);
        label(x,123,'こうさく',orange,17);
      }else{
        const top=n?93:106;
        if(n)for(const y of [116,109,102])box(x-33,y,66,39,'#e2edf2',ink,3);
        box(x-33,top,66,49,'white',ink,3);
        box(x-26,top+8,20,16,'#8bccda',blue,2);
        for(let j=0;j<5;j++)line(x+(j<3?1:-26),top+9+j*8,x+26,top+9+j*8,blue);
        if(n)line(x,top,x,155,'#bd7544',4);
      }
      label(x,180,status,color,16);
      if(bought)label(x,199,'買い足し',orange,15);
      else for(let j=0;j<2;j++)box(x-35+37*j,190,33,7,j<n?teal:'#c8d8e3','none',3);
      return job.name+'、'+status+(bought?'を買い足し':'');
    });
    return {title:'学校まつりのエコ屋台',guide,actions,opened,needed,
      visual:draw(210,(opened?'開店。':'準備中。')+notes.join('。')+'。買い足しは'+total+'。')};
  }
""";
}
