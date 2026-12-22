namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ClubGameScript = """
  clubGame(step){
    if(!Number.isInteger(step)||step<0||step>=128)return null;
    // Each sport has its own notebook. A bit records a completed interview
    // (a practice day, or "No"). A declined invitation keeps the notebook.
    const soccer=step>=64,base=soccer?64:0,phase=(step-base)>>3,notes=step&7;
    const names=['Mia','Ken','Yui'],sport=soccer?'soccer':'tennis',event=soccer?'サッカー':'テニス';
    const target=soccer?'Monday':'Friday',goal=(soccer?'月曜日':'金曜日')+'に'+event;
    const days=soccer?[null,'Monday','Tuesday']:['Monday',null,'Friday'];
    const recorded=i=>!!(notes&(1<<i));
    const choose=phase===0,follow=phase>=4&&phase<=6,invited=phase===7,joined=invited&&!notes;
    // Only a friend who has told us a day can be invited. A nonempty
    // notebook in the result phase therefore identifies the other day.
    const active=invited?days.findIndex(day=>day&&(day===target)===joined):(phase-1)%3;
    const day=days[active],name=names[active];
    if(follow&&(!day||recorded(active))||invited&&!joined&&!recorded(active))return null;
    const actions=[],askAnother={label:'ほかの子に聞く',step:base+notes};
    let speech,guide;
    if(choose){
      speech="Let's play "+sport+"!";
      guide=goal+'の練習をする子をさがそう。だれに聞く？';
      names.forEach((label,i)=>actions.push({label,step:base+8*(i+1)+notes}));
    }else if(joined){
      speech='Great! See you on '+target+'!';
      guide=name+'と'+goal+'をする約束ができたね！';
      actions.push(soccer?{label:'もう一度',step:0}:{label:'つぎはサッカー',step:64});
    }else if(invited){
      speech="Sorry, I'm busy then.";
      guide='その日は都合が悪いんだって。メモを見て、練習する曜日が合う子をさがそう。';
      actions.push(askAnother);
    }else if(follow){
      speech='Yes, I can.';
      guide='できるそうだよ。練習する曜日も聞いてみよう。';
      actions.push({label:'When do you practice?',step:step-24+(1<<active)});
    }else if(!recorded(active)){
      speech="Hi, I'm "+name+"!";
      guide=name+'に'+event+'ができるか聞いてみよう。';
      actions.push({label:'Can you play '+sport+'?',step:day?step+24:step+(1<<active)},askAnother);
    }else{
      speech=day?'I practice on '+day+'.':"No, I can't.";
      guide=day?'練習する曜日をメモしたよ。曜日が合いそうなら、さそってみよう。':
        '今は'+event+'ができないんだって。ほかの子にも聞いてみよう。';
      if(day)actions.push({label:"Let's play on "+target+'!',step:base+56+(day===target?0:notes)});
      actions.push(askAnother);
    }

    const {put,box,line,label,draw,ink,teal,blue,orange}=this.diagramCanvas('club');
    const dot=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    const path=(d,fill,stroke='none',width=2)=>put('path',{d,fill,stroke,strokeWidth:width,strokeLinecap:'round'});
    box(0,0,360,214,'#ceefff','none',12);
    box(3,2,354,30,'#fff3c4','#e3b858',10);
    label(180,23,'目標　'+goal,ink,18);
    for(const x of [6,294]){
      box(x,94,60,35,'#fff2d7','#98c3cd',2);
      box(x-2,90,64,6,'#7799b2','none',2);
      for(let i=0;i<3;i++)box(x+6+17*i,101,12,15,'#7cc8e4','none',1);
    }
    path('M0 121Q85 80 164 118Q252 78 360 121V150H0Z','#79c896');
    box(0,126,360,40,soccer?'#87d588':'#6ac6bd','none');
    path('M0 158H360M0 133H360M180 126V164','none','#fff');
    if(joined&&!soccer){
      box(151,122,58,29,'#e4f8fa',blue,2);
      for(let x=159;x<209;x+=8)line(x,123,x,150,blue,1);
      for(let y=129;y<151;y+=7)line(152,y,208,y,blue,1);
    }
    const player=(x,i,ready)=>{
      const shirt=['#ff9983','#ffcc54','#7aabff','#87ddbd'][i];
      const hair=['#703e37','#334054','#513833','#7c5034'][i],skin=['#ffd8b2','#c98d63','#ffe0bb','#ffca96'][i];
      put('ellipse',{cx:x,cy:154,rx:24,ry:4,fill:'#48978b'});
      path('M'+(x-6)+' 137l-4 14h-5M'+(x+6)+' 137l4 14h5','none',ink,5);
      path('M'+(x-9)+' 122l-12 10M'+(x+9)+' 122l12 '+(ready&&!soccer?'-5':'10'),'none',ink,5);
      box(x-13,114,26,25,shirt,ink,7);
      if(i===0||i===2)for(const side of [-1,1])dot(x+side*17,i===0?94:111,7,hair,ink);
      dot(x,102,18,skin,ink);
      path('M'+(x-18)+' 100q1-19 18-19q17 0 18 19q-15-2-22-10q-5 8-14 10Z',hair,ink);
      if(i===1)box(x-20,87,39,6,shirt,ink,3);
      for(const dx of [-7,7])dot(x+dx,104,2.3,ink);
      path('M'+(x-4)+' 110q4 5 8 0','none',ink);
      if(ready&&!soccer){
        line(x+21,117,x+31,103,ink,4);
        put('ellipse',{cx:x+36,cy:96,rx:9,ry:13,transform:'rotate(28 '+(x+36)+' 96)',fill:'#fff5ca',stroke:ink,strokeWidth:2});
        line(x+29,96,x+43,96,orange,1);
        line(x+36,86,x+36,106,orange,1);
      }
    };
    const ball=(x,y)=>{
      dot(x,y,soccer?10:6,soccer?'white':'#eff937',ink);
      if(soccer)path('M'+x+' '+(y-5)+'l5 4-2 6h-6l-2-6Z',ink);
    };
    const memo=names.map((who,i)=>{
      const info=recorded(i)?days[i]||'No':'？';
      if(!joined){
        const x=60+i*120,selected=i===active;
        player(x,i,selected&&!!day&&(follow||recorded(i)));
        if(soccer&&selected&&day&&(follow||recorded(i)))ball(x+32,144);
        box(x-56,161,112,51,selected?'#fff2bc':'#fff',selected?orange:'#7caeb1',9);
        label(x,181,who,selected?orange:ink,17);
        label(x,202,info,teal,16);
      }
      return who+' '+info;
    });
    if(joined){
      player(94,active,true);
      player(264,3,true);
      put('path',{d:'M134 122Q178 68 220 100',fill:'none',stroke:teal,strokeWidth:2,strokeDasharray:'4 5'});
      ball(220,100);
      box(4,164,352,46,'#effff7',teal,10);
      label(180,194,name+' と あなた　'+target,teal,19);
    }
    box(8,38,344,35,'white',teal,14);
    if(!choose)path('M'+((joined?94:60+active*120)-8)+' 72l8 8 8-8','white',teal);
    label(180,62,speech,ink,19);
    return {title:'放課後のクラブ '+(soccer?'2':'1')+' / 2',guide,speech,actions,
      visual:draw(214,goal+'。'+(choose?'':name+'「')+speech+(choose?'':'」')+
        (joined?' いっしょに練習！':' メモ　'+memo.join('、')))};
  }
""";
}
