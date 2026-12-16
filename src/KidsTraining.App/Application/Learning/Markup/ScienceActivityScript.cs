namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ScienceActivityScript = """
  scienceActivity(q,step){
    if(!q||q.topic!=='rika')return null;
    // A scene models the conditions in a specific question, including its numbers.
    // A new question about the same topic must opt in to the corresponding model.
    let scene;
    switch(q.grade+'|'+q.prompt){
      case '3|じしゃくの Nきょくと Sきょくを 近づけると？':
      case '3|Nきょくに ある きょくを 近づけると、引き合いました。近づけたのは？':scene='opposite';break;
      case '3|じしゃくの Nきょくどうしを 近づけると？':scene='alike';break;
      case '4|閉じ込めた空気を押すとどうなる？':
      case '4|とじこめた空気をおしたら、目もりが60から40に変わりました。体積は？':
      case '4|同じ強さでおすと、空気はよくちぢみ、水はほとんどちぢみませんでした。どちらがちぢみやすい？':scene='pressure';break;
      case '5|振り子の1往復する時間を変える主な条件は？':
      case '5|おもりとふれはばが同じ振り子の記録です。長さ25cmでは10往復で10秒、長さ1mでは10往復で20秒。1往復の時間が長いのは？':scene='pendulums';break;
      case '6|てこがつり合う関係は？':scene='lever';break;
      case '6|てこの左は支点から3目もりにおもり2個。右は2目もりに何個でつり合う？ どのおもりも同じ重さです。':scene='weight';break;
      case '6|てこの左は支点から2目もりにおもり4個、右は3目もりにおもり2個。おもりが全部同じ重さならどうなる？':scene='tilt';break;
      default:return null;
    }

    const e=React.createElement,parts=[],ink='#173950',blue='#235d9b',teal='#08756d',orange='#b44122';
    const draw=(tag,props,...content)=>parts.push(e(tag,props,...content));
    const box=(x,y,width,height,fill,rx=0,stroke='none')=>draw('rect',{x,y,width,height,fill,rx,stroke,strokeWidth:2});
    const path=(d,stroke=ink,strokeWidth=3,attrs={})=>draw('path',{d,stroke,strokeWidth,fill:'none',...attrs});
    const dot=(cx,cy,r,fill,stroke='none')=>draw('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    const text=(x,y,value,fill=ink,fontSize=22)=>draw('text',{x,y,fill,fontSize,fontWeight:800,textAnchor:'middle'},value);
    const panel=(title,guide,description,actions)=>({
      title,guide,actions,
      visual:e('svg',{viewBox:'0 0 440 240',role:'img','aria-label':description,
        strokeLinecap:'round',strokeLinejoin:'round',focusable:'false'},...parts)
    });
    box(0,0,440,240,'#f2f8fc',20);

    if(scene==='alike'||scene==='opposite'){
      // First choose the facing poles while holding both magnets, then let go.
      const same=(scene==='alike')!==!!(step&1),free=!!(step&2);
      const gap=free?(same?116:0):56;
      const magnet=(x,northLeft)=>{
        box(x,86,162,70,'#c7d9e7',11);
        box(x,80,162,68,ink,11);
        for(let side=0;side<2;side++){
          const north=(side===0)===northLeft,left=x+4+side*78;
          box(left,84,76,60,north?'#c8463b':blue,7);
          path('M'+(left+10)+' 91 h56','#ffffff',3,{opacity:.35});
          text(left+38,127,north?'N':'S','#ffffff',34);
        }
      };
      text(220,38,free?'はなした あと':'はなす まえ');
      path('M18 171 H422','#a8c0d0',2);
      for(let i=0;i<21;i++)path('M'+(20+i*20)+' 171 v'+(i%5===0?12:6),'#7e9cb2',2);
      magnet(220-gap/2-162,false);
      magnet(220+gap/2,same);
      if(free){
        for(const side of [-1,1]){
          const start=220+side*104,dx=side*(same?1:-1);
          path('M'+(start-dx*30)+' 207 h'+(dx*60)+' m'+(-dx*10)+' -10 l'+(dx*10)+' 10 l'+(-dx*10)+' 10',teal,6);
        }
      }else{
        text(220,216,'ここから スタート',teal);
      }
      const facing=same?'N と N':'N と S';
      return panel('じしゃくを くらべよう','手を はなすと、すきまは どうなるかな？ 右を ひっくりかえして くらべよう。',
        facing+' を むかいあわせたよ。'+(free?(same?'すきまが ひろがったよ。':'すきまが なくなったよ。'):'まだ 手で おさえているよ。'),[
          {label:'右を ひっくりかえす',step:(step&1)^1},
          {label:free?'もとに もどす':'手を はなす',step:(step&3)^2}
        ]);
    }

    if(scene==='pressure'){
      const air=[60,50,40][step]??60;
      const chamber=(x,amount,water)=>{
        const top=186-amount*2,center=x+63;
        box(x,60,126,126,'#ffffff',6);
        box(x+3,top,120,183-top,water?'#8ed5f5':'#ffdfa2');
        if(water){
          for(const y of [92,126,160]){
            path('M'+(x+10)+' '+y+' q13 -8 26 0 t26 0 t26 0 t26 0','#c9f0ff',4);
          }
        }else{
          // The same dots remain inside the chamber as the available space changes.
          for(let row=0;row<3;row++)for(let col=0;col<4;col++){
            dot(x+20+col*28+(row%2)*5,top+(row+.5)*(183-top)/3,5,'#bd6516');
          }
        }
        path('M'+x+' 48 V186 h126 V48',ink,4);
        for(const mark of [0,20,40,60]){
          const y=186-mark*2;
          path('M'+(x+126)+' '+y+' h10',ink,2);
          text(x+155,y+7,mark,ink,20);
        }
        if(top!==66)path('M'+(x+3)+' 66 h120',orange,2,{strokeDasharray:'5 5'});
        box(center-7,top-47,14,39,'#839fb3',3,ink);
        box(x+3,top-12,120,12,ink,3);
        box(center-37,top-51,74,10,teal,5);
        if(step)path('M'+(center+49)+' '+(top-55)+' v'+(step===1?16:30)+' m-6 -6 l6 6 l6 -6',orange,4);
        text(center,222,water?'水':'空気',water?blue:'#8b4919',24);
      };
      chamber(25,air,false);
      chamber(241,60,true);
      return panel('同じ強さで おしてみよう','黒い板の 下の はしは、どの 目もりまで 動くかな？',
        '空気の 目もりは '+air+'、水の 目もりは ほぼ60。',[
          {label:'おさない',step:0,selected:step===0},
          {label:'少し おす',step:1,selected:step===1},
          {label:'強く おす',step:2,selected:step===2}
        ]);
    }

    if(scene==='pendulums'){
      // Use the periods from the observation card and the same release angle.
      const index=Math.min(step,4),time=index/2;
      box(153,8,134,38,'#dae9f9',19);
      text(220,35,time+' 秒後',blue,23);
      const pendulum=(cx,length,period,label,color)=>{
        const spread=Math.PI/6,angle=-spread*Math.cos(2*Math.PI*time/period);
        const startX=length*Math.sin(spread),startY=62+length*Math.cos(spread);
        const x=cx+length*Math.sin(angle),y=62+length*Math.cos(angle);
        box(cx-43,49,86,12,ink,6);
        path('M'+cx+' 62 V'+(62+length),'#a5bfd3',2,{strokeDasharray:'5 5'});
        path('M'+(cx-startX)+' '+startY+' A'+length+' '+length+' 0 0 0 '+(cx+startX)+' '+startY,color,3,{strokeDasharray:'3 6'});
        draw('circle',{cx:cx-startX,cy:startY,r:12,fill:'none',stroke:color,strokeWidth:2,strokeDasharray:'4 4'});
        path('M'+cx+' 62 L'+x+' '+y,ink,3);
        dot(cx,62,5,'#fff',ink);
        dot(x,y,13,color,ink);
        dot(x-4,y-4,4,'#ffffff');
        text(cx,228,label,color,24);
        return Math.abs(angle)<.001?'真ん中':angle<0?'左':'右';
      };
      const short=pendulum(106,32,1,'25cm',teal),long=pendulum(334,128,2,'1m',orange);
      return panel('ふりこの 動きを くらべよう','同時に 左から スタート。右まで 行って 左の 点線の 丸に もどるのは いつ？',
        time+'秒後。25cmの おもりは'+short+'、1mの おもりは'+long+'。',[
          {label:'0.5秒 もどる',step:Math.max(0,index-1),disabled:index===0},
          {label:'0.5秒 進める',step:Math.min(4,index+1),disabled:index===4}
        ]);
    }

    // Zero is the starting arrangement. Other steps encode both controls so
    // changing one never changes the other. Each block has the same weight.
    if(step>16)step=0;
    const fixed=scene==='weight',example=scene==='tilt';
    const left=example?4:2,leftDistance=example?2:3;
    const right=step?(step-1)%4+1:example?2:1;
    const rightDistance=fixed?2:step?Math.floor((step-1)/4)+1:example?3:2;
    const move=(count,distance)=>1+4*(distance-1)+count-1;
    const tilt=Math.sign(right*rightDistance-left*leftDistance)*10;
    const radians=tilt*Math.PI/180,cx=220,cy=103,unit=40;
    text(43,32,'左',blue);
    text(397,32,'右',orange);
    path('M16 103 H424','#7696ad',3,{strokeDasharray:'6 6'});
    path('M220 103 L194 195 H246 Z',ink,3,{fill:'#8dd9cb'});
    box(169,192,102,9,teal,4);
    text(cx,227,'支点',teal);
    draw('rect',{x:cx-185,y:cy-7,width:370,height:14,fill:'#ffd485',rx:6,
      stroke:ink,strokeWidth:2,transform:'rotate('+tilt+' '+cx+' '+cy+')'});
    for(let i=-4;i<=4;i++){
      if(i===0)continue;
      const x=cx+unit*i*Math.cos(radians),y=cy+unit*i*Math.sin(radians);
      const weight=i===-leftDistance?left:i===rightDistance?right:0;
      const color=i<0?blue:orange;
      text(x,y-19,Math.abs(i),weight?color:ink,21);
      dot(x,y,4,weight?color:'#fff',ink);
      if(weight){
        path('M'+x+' '+(y+5)+' v13',ink,3);
        for(let j=0;j<weight;j++){
          box(x-15,y+16+j*16,30,14,color,4);
          path('M'+(x-8)+' '+(y+20+j*16)+' h9','#ffffff',2,{opacity:.65});
        }
      }
    }
    dot(cx,cy,10,ink);
    dot(cx,cy,4,'#ffffff');
    const actions=[
      {label:'右を1個へらす',step:move(Math.max(1,right-1),rightDistance),disabled:right===1},
      {label:'右を1個ふやす',step:move(Math.min(4,right+1),rightDistance),disabled:right===4}
    ];
    if(!fixed)actions.push(
      {label:'右を支点に近づける',step:move(right,Math.max(1,rightDistance-1)),disabled:rightDistance===1},
      {label:'右を支点から遠ざける',step:move(right,Math.min(4,rightDistance+1)),disabled:rightDistance===4});
    const position=tilt===0?'横の点線に重なった':tilt>0?'右のはしが点線より下':'左のはしが点線より下';
    return panel('てこの つり合い',fixed?'右のおもりの数を変えて、ぼうが横の点線に重なるところをさがそう。':
      'おもり1個の重さは同じ。右のおもりの数や位置を変え、ぼうのかたむきを見よう。',
      '左は'+leftDistance+'目もりに'+left+'個、右は'+rightDistance+'目もりに'+right+'個。'+position+'。',actions);
  }
""";
}
