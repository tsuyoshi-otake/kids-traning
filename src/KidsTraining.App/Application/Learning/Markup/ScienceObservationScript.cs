namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // A panel is a condition in a fair test or a moment in an observation.
    // The question, the stepper and the solution share the same measurements.
    private const string ScienceObservationScript = """
  scienceObservationPlan(q){
    if(q?.topic!=='rika'||typeof q.prompt!=='string')return null;
    const p=q.prompt;
    const plan=(kind,stages,guide,summary,given=1)=>({kind,stages,guide,summary,given});
    switch(q.skill){
      case 'shadow-direction':
        if(!p.startsWith('はれた日に、かげの むき'))return null;
        return plan('sun',['あさ','ひる','ゆう'],'ぼうの ねもとから、かげを たどろう。おひさまは どちらかな？',
          'かげは おひさまの はんたいがわ',3);
      case 'shadow-records':
        if(p.startsWith('午前9時'))return null; // The record has no other observations.
        return plan('sun',['あさ','ひる','ゆう'],'じこくを かえると、かげは どちらに のびるかな？',
          'じこくと かげの むきを きろく',1);
      case 'fair-comparison':
        if(p.startsWith('朝と 昼'))return plan('sun',['あさ','ひる'],'なにを かえて、なにを そろえるかな？','おなじ ぼうで じこくを かえる');
        if(p.startsWith('形で'))return plan('paper',['まえ','あと'],'どこを かえたか みつけよう。','かみの かたちだけを かえる');
        if(p.startsWith('風の'))return plan('wind',['ア','イ'],'くるまと はしる ばしょに ちゅうもくしよう。','かぜの つよさだけを かえる');
        if(p.startsWith('ゴムを'))return plan('rubber',['ア','イ'],'くるまの うしろの ゴムを みくらべよう。','ゴムを のばす ながさだけを かえる');
        if(p.startsWith('日なたと'))return plan('soil',['ひなた','ひかげ'],'いつ、なにを はかると くらべられるかな？','おなじ ひ・じこくに つちを はかる');
        return null;
      case 'air-compression':
        if(!p.includes('あわ')&&!p.includes('板が')&&!p.includes('外に出ない'))return null;
        return plan(p.includes('あわ')?'bubble':'air',['おす前','おす','はなす'],
          'おす板と、中の空気の大きさに注目しよう。',p.includes('あわ')?'水の中のあわも小さくなる':'空気はちぢみ、もとにもどろうとする');
      case 'thermal-expansion':{
        const tube=p.match(/(\d+)度で(\d+)目もり、(\d+)度で(\d+)目もり/);
        if(tube){
          const [a,x,b,y]=tube.slice(1).map(Number);
          if(Math.max(x,y)>10)return null;
          return {...plan('tube',[a+'度',b+'度'],'同じ目もりで水の高さを読もう。',x+'目もりから'+y+'目もりへ　差は'+Math.abs(y-x)+'目もり',2),values:[x,y]};
        }
        if(p.includes('ぼう')){
          const measured=p.includes('20cm');
          return plan('rod',measured?['もと','温める','冷やす']:['ア','イ'],
            '左のはしをそろえたよ。右のはしを見よう。',measured?'冷やすとほぼ20cmにもどる':'同じぼうで温度だけをかえる',measured?2:1);
        }
        const kind=p.includes('ふくろ')?'bag':p.includes('板')?'plate':'ball';
        return plan(kind,['もと','温める','冷やす'],'大きさのちがいを大きくして表しているよ。',
          kind==='bag'?'とじたふくろの空気がふくらむ':'温めた金属の体積は少し大きくなる');
      }
      case 'evaporation-comparison':{
        const levels=p.match(/朝が(\d+)目もり、夕方が(\d+)目もり/);
        if(!levels||+levels[1]===0||+levels[2]>+levels[1])return null;
        return {...plan('water',['朝','夕方'],'同じ目もりで水面の高さを比べよう。',
          levels[1]+' − '+levels[2]+' ＝ '+(+levels[1]-levels[2])+'目もり',2),values:levels.slice(1).map(Number)};
      }
      case 'plant-growth-records':{
        const lengths=Array.from(p.matchAll(/(\d+)cm/g),m=>+m[1]);
        if(![2,4].includes(lengths.length)||!Math.max(...lengths))return null;
        const [a,b,c,d]=lengths;
        return {...plan('plant',lengths.length===2?['前','後']:['ア','イ'],'はじめの高さから、のびた分を見つけよう。',
          lengths.length===2?b+' − '+a+' ＝ '+(b-a)+'cm':'アは'+(b-a)+'cm、イは'+(d-c)+'cmのびた',2),values:lengths};
      }
      case 'combustion-oxygen':case 'combustion-gases':{
        if(p.includes('記録だけ'))return null;
        const numbers=p.match(/[\d.]+％/g)||[];
        return {...plan('candle',['燃える前','燃焼中','消えた後'],'火がつく前と、消えた後の空気を比べよう。',
          numbers.length===1?'火が消えた後も酸素は残っている':numbers.length===2?'酸素の割合が小さくなった':
          numbers.length===4?'ふえたイが二酸化炭素':'酸素が使われ、二酸化炭素ができる',3),values:numbers};
      }
      default:return null;
    }
  }
  scienceObservationDiagram(q,worked){
    const plan=this.scienceObservationPlan(q);
    return plan?this.scienceObservationBoard(q,plan,worked):null;
  }
  scienceObservationActivity(q,step){
    const plan=this.scienceObservationPlan(q);
    if(!plan||!Number.isInteger(step)||step<0||step>=plan.stages.length)return null;
    return {
      title:plan.kind==='sun'?'かげを たどろう':'くらべて みよう',guide:plan.guide,
      visual:this.scienceObservationBoard(q,plan,false,step),
      actions:plan.stages.map((label,i)=>({label,step:i,selected:i===step}))
    };
  }
  scienceObservationBoard(q,plan,worked,focus=-1){
    const {kind,stages,summary,given,values=[]}=plan;
    const {put,line,box,label,draw,ink,blue,teal,orange}=this.diagramCanvas(q.skill);
    const path=(d,fill,stroke=ink,strokeWidth=2)=>put('path',{d,fill,stroke,strokeWidth});
    const dot=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    const sun=(x,y)=>{
      for(let i=0;i<8;i++){
        const dx=Math.cos(i*Math.PI/4),dy=Math.sin(i*Math.PI/4);
        line(x+14*dx,y+14*dy,x+18*dx,y+18*dy,'#db7521',2.5);
      }
      dot(x,y,10,'#ffd455','#e9801d');
    };
    const width=360/stages.length,description=[],active=focus>=0;
    const expanded=worked||active;
    const exaggeration=['rod','plate','ball','bag'].includes(kind);
    const tall=kind==='candle'&&values.length===4;
    const base=tall?177:153;
    stages.forEach((title,i)=>{
      const x=width*(i+.5),visible=expanded?worked||i<=focus:i<given;
      const condition=i===1,selected=focus===i;
      const note=(text,y=143,color=ink)=>{
        label(x,y,text,color,16);
        description.push(text);
      };
      box(x-width/2+4,4,width-8,base-5,kind==='sun'?'#e7f7ff':'#f4f9fd',selected?teal:'#c0dae5',10);
      label(x,27,title,selected?teal:ink,18);
      if(selected)line(x-24,33,x+24,33,teal,3);
      description.push(title);
      if(!visible){label(x,98,'？',blue,34);description.push('まだ見ていないところ');return;}
      if(kind==='sun'){
        // Facing south in Japan. The midday shadow extends towards the viewer.
        const dir=i-1,dx=dir*34,dy=dir?8:15;
        box(x-width/2+7,104,width-14,22,'#d0efc7','#d0efc7',4);
        put('line',{x1:x,y1:108,x2:x-dx,y2:108+dy,stroke:'#515f7f',strokeWidth:7,strokeLinecap:'round','data-shadow':i});
        line(x,108,x,78,'#8d4a26',6);
        dot(x,78,3,'#8d4a26');
        if(expanded){
          sun(x+dx,dir?62:52);
          put('path',{d:'M'+(x+dx*.61)+' '+(dir?68:71)+' L'+x+' 78',fill:'none',stroke:'#e88a21',strokeWidth:2,strokeDasharray:'3 2'});
          note(['みぎへ','てまえへ','ひだりへ'][i]);
          description.push(['左におひさま','高いところにおひさま','右におひさま'][i]);
        }else{
          description.push(['右に長いかげ','手前に短いかげ','左に長いかげ'][i]);
        }
      }else if(kind==='paper'){
        if(!i){
          path('M'+(x-51)+' 43h82l21 68h-82Z','#fff',blue);
          for(let j=0;j<3;j++)line(x-31+5*j,61+15*j,x+18+5*j,61+15*j,'#7cbadd');
        }else{
          path('M'+(x-31)+' 73l8 -23 23 -6 25 14 4 33 -24 19 -29 -8Z','#fff',blue);
          path('M'+(x-22)+' 51l18 20 -20 31m21 -31 28 -13 -11 22 15 11m-25 18 10 -29 -18 -9','none','#7cbadd');
        }
        note(i?'まるめた かみ':'かみ 1まい');
      }else if(kind==='rubber'||kind==='wind'){
        const wind=kind==='wind';
        line(x-75,113,x+75,113,ink,3);
        if(wind){
          for(const y of i?[51,65,79]:[65]){
            const end=x-(i?5:28);
            line(x-72,y,end,y,blue,3);
            path('M'+end+' '+y+'l-9 -5v10Z',blue,blue);
          }
          line(x+6,46,x+6,92,ink,3);
          path('M'+(x+6)+' 46q44 16 32 38h-32Z','#ffd168',orange);
        }else{
          const start=x-(i?69:39);
          line(start,75,start,109,ink,5);
          line(start,92,x-9,92,orange,5);
        }
        box(x-9,85,62,20,'#75c8ed',blue,5);
        for(const dx of [3,41])dot(x+dx,104,8,ink);
        note(wind?(i?'つよい かぜ':'よわい かぜ'):(i?'ながく':'みじかく'));
      }else if(kind==='soil'){
        box(x-66,96,132,21,'#e2b583','#966335',4);
        if(!i)sun(x-35,61);
        else{
          line(x+51,106,x+51,48,ink,6);
          box(x-58,41,118,9,'#81adca',ink,2);
          line(x-56,99,x+46,99,'#665b67',6);
        }
        box(x+6,57,10,45,'white',ink,5);
        dot(x+11,104,7,orange);
        note('つち');
      }else if(kind==='air'||kind==='bubble'){
        // Keep the blue water area constant as the bubbles shrink.
        const bubble=kind==='bubble',radius=condition?6:12;
        const top=bubble?62+2*Math.PI*(12*12-radius*radius)/60:condition?88:62;
        box(x-32,56,64,66,'#fff',blue,6);
        box(x-30,top,60,120-top,bubble?'#a9e2ff':'#ffe6a0','none');
        if(bubble){
          for(const dx of [-14,14])dot(x+dx,top+15,radius,'#fff',blue);
        }else{
          for(let j=0;j<8;j++)dot(x-21+(j%4)*14,top+(j<4?.32:.74)*(120-top),3,orange);
        }
        line(x,top,x,top-19,ink,6);
        line(x-16,top-19,x+16,top-19,ink,5);
        line(x-31,top,x+31,top,ink,5);
        note(bubble?'水とあわ':'空気');
        description.push(condition?'板が下がり、空気の体積がへった':'もとの位置');
      }else if(kind==='rod'){
        const end=x+(condition?46:32);
        box(x-42,76,end-x+42,14,condition?'#ffb683':'#b3d7ee',ink,3);
        line(x-42,55,x-42,112,ink);
        put('line',{x1:x+32,x2:x+32,y1:55,y2:112,stroke:blue,strokeWidth:2,strokeDasharray:'4 4'});
        if(q.prompt.includes('20cm'))note(condition?'20cmより長い':i?'ほぼ20cm':'20cm');
        else if(expanded)note(i?'50度':'20度');
        description.push(condition?'右の点線をこえる':'右の点線まで');
      }else if(kind==='plate'||kind==='ball'||kind==='bag'){
        const size=condition?29:23,fill=condition?'#ffb683':'#c5dbea';
        if(kind==='plate'){
          box(x-size,80-size,size*2,size*2,fill,ink,4);
        }else if(kind==='bag'){
          path('M'+x+' 61l-9 -16h18Z','#8ec3e4');
          put('ellipse',{cx:x,cy:88,rx:size+6,ry:size,fill,stroke:blue,strokeWidth:2});
          line(x-7,59,x+7,59,ink,4);
        }else{
          dot(x,83,size,fill,ink);
          dot(x-9,74,6,'#fff');
          if(q.prompt.includes('輪')){
            put('circle',{cx:x,cy:83,r:26,fill:'none',stroke:teal,strokeWidth:3,strokeDasharray:'5 3'});
            note('点線は輪',143,teal);
          }
        }
        description.push(condition?'もとより少し大きい':'もとの大きさ');
      }else if(kind==='tube'||kind==='water'){
        const tube=kind==='tube',w=tube?14:38,scale=70/(tube?10:values[0]),level=values[i]*scale;
        box(x-w,43,w*2,76,'white',blue,3);
        box(x-w+2,117-level,2*w-4,level,'#76cafa','none');
        for(let n=0;n<=10;n++)line(x-w,117-7*n,x-w+(n%5?6:12),117-7*n,ink,1.5);
        line(x-w,117-level,x+w,117-level,teal,3);
        note(values[i]+'目もり');
      }else if(kind==='plant'){
        const pair=values.length===4,a=pair?values[i*2]:values[0],b=pair?values[i*2+1]:values[i];
        const scale=67/Math.max(...values),top=115-b*scale,ref=115-a*scale;
        line(x-61,115,x+61,115,'#976126',4);
        line(x,115,x,top,teal,4);
        for(const dx of [-12,12])put('ellipse',{cx:x+dx,cy:top+8,rx:15,ry:6,fill:teal,
          transform:'rotate('+(dx<0?30:-30)+' '+(x+dx)+' '+(top+8)+')'});
        line(x-56,ref,x+44,ref,blue,2);
        if(expanded&&b>a){
          line(x+44,ref,x+44,top,orange,4);
          for(const y of [ref,top])line(x+38,y,x+50,y,orange,3);
        }
        note(pair?a+' → '+b+'cm':b+'cm');
      }else if(kind==='candle'){
        line(x-38,111,x+38,111,ink,4);
        path('M'+(x-34)+' 109v-55q0 -13 13 -13h42q13 0 13 13v55','#d9effa',blue,2);
        box(x-9,83,18,25,'#fff5cb',ink,2);
        line(x,83,x,77,ink,2);
        if(condition){
          path('M'+x+' 77q-15 -5 0 -27q16 23 0 27Z','#ffb638','#df5a17');
          dot(x,70,4,'#fff5bc');
        }
        if(!condition&&values.length>=2){
          const n=i?1:0;
          note((tall?'ア':'酸素')+values[n]);
          if(tall)note('イ'+values[n+2],166);
        }else if(values.length===1&&i===2)note('酸素'+values[0]);
      }
    });
    let height=base+4;
    if(exaggeration){
      label(180,height+15,'大きさの変化を強調した図',blue,15);
      height+=23;
      description.push('変化を強調した図');
    }
    if(worked){
      label(180,height+16,summary,teal,17);
      height+=25;
      description.push(summary);
    }
    return draw(height,description.join('。'));
  }
""";
}
