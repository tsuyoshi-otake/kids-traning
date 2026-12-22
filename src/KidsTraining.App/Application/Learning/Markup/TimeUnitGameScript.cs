namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string TimeUnitGameScript = """
  timeUnitGame(q,step){
    if(q.grade<1||q.grade>3||!Number.isInteger(step)||step<0||step>100)return null;
    if(q.subtype==='weekday')return this.picnicCalendar(q.prompt,step);
    const morning=q.prompt==='ごぜん は 何時間？',day=morning||q.prompt==='1日 は 何時間？';
    const seconds=/^([1-3])分(?:([1-5]0)秒)? は 何秒？$/.exec(q.prompt);
    const hours=/^([12])時間(?:(10|15|20|30|40|45|50)分)? は 何分？$/.exec(q.prompt);
    const minutes=/^(\d{2,3})分 は 何時間何分？$/.exec(q.prompt);
    if(!day&&!seconds&&!hours&&!minutes)return null;
    const parts=seconds||hours;
    const target=day?(morning?12:24):parts?60*Number(parts[1])+Number(parts[2]||0):Number(minutes[1]);
    const tick=day?1:seconds?10:5,unit=day?'時間':seconds?'秒':'分',value=step*tick;
    if(target<=0||target%tick||target>230||value>target+tick)return null;
    const fit=value<target?'under':value===target?'exact':'over';
    const {put,box,label,line,draw,teal,ink,blue,orange}=this.diagramCanvas('time-timer');
    const color=fit==='exact'?teal:fit==='over'?orange:blue;
    const small=n=>day?n+'じかん':seconds?n+'びょう':this.minuteText(n);
    const big=n=>seconds?this.minuteText(n):n+'じかん';
    const whole=Math.floor(value/60),rest=value%60;
    const grouped=big(whole)+(rest?' '+small(rest):'');
    // Each revolution is one larger unit, or half a day from midnight to noon.
    const slots=day?12:60/tick,angle=i=>2*Math.PI*i/slots;
    const point=(i,r)=>[92+r*Math.sin(angle(i)),98-r*Math.cos(angle(i))];
    box(65,4,54,20,'#ffa65c',ink,8);
    put('circle',{cx:92,cy:98,r:81,fill:'#fff9df',stroke:ink,strokeWidth:4,
      'data-time-value':value,'data-time-unit':unit,'data-time-fit':fit});
    const marked=step===0?0:(step-1)%slots+1;
    for(let i=0;i<slots;i++){
      const on=i<marked;
      line(...point(i+1,59),...point(i+1,69),on?color:'#b6c8d0',5);
    }
    line(92,98,...point(step,59),color,5);
    put('circle',{cx:92,cy:98,r:43,fill:'#fff',stroke:color,strokeWidth:3});
    label(92,105,small(value),color,small(value).length>5?15:17);
    if(day){
      const hour=value%24,sun=hour>=6&&hour<18;
      box(191,10,161,116,sun?'#b5edff':'#283c67',ink,15);
      const phase=((hour+6)%12)/12,cx=215+112*phase,cy=90-51*Math.sin(Math.PI*phase);
      put('circle',{cx,cy,r:16,fill:sun?'#ffb923':'#fff7cd'});
      if(!sun)put('circle',{cx:cx+6,cy:cy-5,r:13,fill:'#283c67'});
      put('path',{d:'M192 97Q217 77 270 99T351 86V110Q351 125 336 125H207Q192 125 192 110Z',fill:sun?'#68bb77':'#476686'});
      label(272,154,hour===0?'よなか':hour===12?'おひる':(hour<12?'ごぜん ':'ごご ')+(hour%12)+'じ',ink,20);
    }else{
      box(193,22,156,121,'#ffd8ae',ink,16);
      box(205,58,132,72,fit==='exact'?'#ffefac':'#674c51',ink,10);
      for(const cx of [223,249])put('circle',{cx,cy:41,r:7,fill:'#fff',stroke:ink,strokeWidth:2});
      line(279,41,329,41,ink,4);
      const rise=28*Math.min(value/target,1);
      put('path',{d:'M222 116V105q2 -'+rise+' 49 -'+rise+'t49 '+rise+'V116Z',fill:fit==='exact'?'#ef9942':'#ffcf80',stroke:ink,strokeWidth:2});
      for(const x of [251,270,289])line(x,103-rise,x+5,111-rise,'#fcf5d4',4);
      label(271,171,grouped,color,18);
    }
    const guide=fit==='over'?'すぎたよ。ひとつ もどそう。':fit==='exact'?
      (day?(morning?'おひるに なったよ！':'つぎの ひに なったよ！'):'ぴったり！ パンが やけたよ。'):
      day?(morning?'よなかから おひるまで すすもう。':'よなかから つぎの よなかまで すすもう。'):
      'パンを やこう。タイマーを もんだいの じかんに あわせよう。';
    const actions=[1,3,-1].map(n=>({label:n<0?'ひとつ もどる':small(n*tick)+' すすむ',
      step:step+n,disabled:step+n<0||(step+n)*tick>target+tick}));
    return {title:day?'そらの いろと じかん':'パンやさんの タイマー',launcher:day?'そらの とけい':'タイマーゲーム',
      visual:draw(190,small(value)+'。'+(day?'':grouped+'。')+guide),guide,actions};
  }
  picnicCalendar(prompt,step){
    const m=/^([月火水木金土日])曜日 の (?:(つぎ|まえ)の ようびは|(10|[1-9])日(あと|まえ)は 何曜日)？$/.exec(prompt);
    if(!m)return null;
    const back=(m[2]||m[4])==='まえ',span=Number(m[3]||1);
    if(step>span+1)return null;
    const days='月火水木金土日',kana=['げつ','か','すい','もく','きん','ど','にち'];
    const base=days.indexOf(m[1])+(back?14:0),now=base+(back?-step:step),name=kana[now%7]+'ようび';
    const fit=step<span?'under':step===span?'exact':'over';
    const {put,box,label,line,draw,teal,ink,blue,orange}=this.diagramCanvas('picnic-calendar');
    const color=fit==='exact'?teal:fit==='over'?orange:blue;
    for(let i=0;i<7;i++){
      const x=33+49*i,c=i===6?orange:i===5?blue:ink;
      label(x,19,days[i],c,19);
      label(x,37,kana[i],c,14);
    }
    for(let i=0;i<21;i++){
      const x=33+i%7*49,y=63+40*Math.floor(i/7),trail=(i-base)*(i-now)<=0;
      box(x-22,y-18,44,36,i===now?'#fff3c1':trail?'#caf0e3':'#fff',i===now?color:'#bed9d9',7);
      if(i===now){
        put('path',{d:'M'+(x-10)+' '+y+'q10 -25 20 0',stroke:ink,strokeWidth:3,fill:'none'});
        put('path',{d:'M'+(x-14)+' '+(y-3)+'h28l-4 15h-20Z',fill:'#ffae51',stroke:ink,strokeWidth:2,
          'data-time-fit':fit,'data-time-value':step,'data-time-unit':'日','data-weekday':now%7});
        line(x-10,y+4,x+10,y+4,'#fff',3);
      }else if(i===base)label(x,y+5,'きょう',teal,13);
      else if(trail)put('circle',{cx:x,cy:y,r:5,fill:teal});
    }
    const count=n=>['','1にち','ふつか','みっか','よっか','いつか','むいか','なのか','ようか','ここのか','とおか','11にち'][n];
    const current=(step?count(step)+' '+(back?'まえ':'あと'):'きょう')+'　'+name;
    label(180,188,current,color,20);
    const guide=fit==='exact'?'ぴったり！ えんそくの ひだよ。':fit==='over'?'とおりすぎたよ。ひとつ もどろう。':
      'きょうから '+count(span)+' '+(back?'まえ':'あと')+'が えんそくの ひだよ。';
    const actions=[{label:back?'まえの ひへ':'つぎの ひへ',step:step+1,disabled:step>span},
      {label:'ひとつ もどる',step:step-1,disabled:step===0}];
    return {title:'えんそくは なんようび？',launcher:'カレンダーゲーム',
      visual:draw(198,current+'。'+guide),guide,actions};
  }
""";
}
