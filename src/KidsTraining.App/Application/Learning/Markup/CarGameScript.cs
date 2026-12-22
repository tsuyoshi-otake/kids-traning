namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string CarGameScript = """
  carGame(power,step){
    // The distances are example runs for this toy, not conversion factors.
    // Hold the track and car fixed. A motor run lasts one second. Wind
    // and rubber cars coast to a stop after the initial push.
    const motor=power==='motor',wind=power==='wind';
    const names=motor?['→ 1こ','→ 2こ','← 1こ','← 2こ']:wind?['よわい','ふつう','つよい']:['3cm','6cm','9cm'];
    const distances=motor?[1,2,-1,-2]:wind?[2,3,5]:[10,40,90];
    const setting=step&3,ran=!!(step&4),log=step>>3;
    if(!Number.isInteger(step)||step<0||step>=8*(1<<names.length)||setting>=names.length)return null;
    const goal=motor?-2:distances[1],unit=motor||wind?'m':'cm';
    const distance=ran?distances[setting]:0,hit=distance===goal;
    const distanceText=d=>(motor?(d<0?'左に':'右に'):'')+Math.abs(d)+unit;
    const tip=motor?'電池の向きと数を変えて、1秒で':'';
    const mission=tip+distanceText(goal)+'の はたを めざそう！';
    const guide=!ran?mission+(motor?' 2こは直列だよ。':wind?' かぜの つよさを えらぼう。':' ゴムを どれだけ のばす？'):
      hit?'ぴったり！ '+(motor?'電池の向きで進む向きが、数で速さが変わるよ。':
        wind?'かぜを もっと つよくすると、どこまで はしるかな？':'ゴムを もっと のばすと、どこまで はしるかな？'):
      distanceText(distance)+' すすんだよ。'+(motor?distance>0?'電池の向きを反対にしてみよう。':'もう少し先だよ。直列で電池をふやしてみよう。':
        (distance<goal?'あと すこし。':'とおりすぎたよ。')+(wind?'かぜの つよさ':'ゴムを のばす ながさ')+'を かえてみよう。');
    const setup=n=>(log<<3)|n;
    const actions=motor?[{label:'電池を逆にする',step:setup(setting^2)},
      {label:setting%2?'1こにする':'2こを直列に',step:setup(setting^1)}]:
      names.map((name,i)=>({label:name,step:setup(i),selected:i===setting,disabled:!ran&&i===setting}));
    actions.push({label:ran?'もどす':'はしらせる！',step:ran?setup(setting):step|4|(8<<setting)});

    const {put,box,line,label,draw,ink,teal,orange}=this.diagramCanvas(power+'-car');
    const h=React.createElement,start=motor?180:58,scale=motor?65:wind?52:260/90;
    const flag=start+goal*scale;
    box(0,0,360,155,'#cff0ff','none',12);
    put('circle',{cx:322,cy:31,r:19,fill:'#ffdc72'});
    put('path',{d:'M0 91Q57 33 135 89Q245 28 360 91V139H0Z',fill:'#9dd4a5'});
    box(0,102,360,46,'#51677b','none',5);
    line(8,108,352,108,'white',2);
    for(let i=motor?-2:0;i<=(motor?2:wind?5:9);i++){
      const d=motor||wind?i:i*10,x=start+d*scale;
      line(x,110,x,118,'white',2);
      if(motor||wind||d===0||distances.includes(d))label(x,139,d===0?'0':Math.abs(d)+unit,'white',17);
    }
    line(flag,40,flag,105,ink,3);
    put('path',{d:'M'+flag+' 37h40l-8 12 8 12h-40Z',fill:hit?teal:'#d74142',stroke:ink,strokeWidth:1.5});
    label(flag+18,55,hit?'✓':'★','white',16);
    if(motor){
      // A battery graphic, separate from the car's direction of travel.
      const reverse=setting>=2;
      for(let i=0;i<1+setting%2;i++){
        const x=setting%2?106+i*76:145;
        box(x+(reverse?-5:65),16,10,14,'#798e93',ink,2);
        box(x,10,70,26,'#ffe3a1',ink,5);
        label(x+13,30,reverse?'＋':'−',ink,17);
        label(x+56,30,reverse?'−':'＋',ink,17);
      }
      label(322,37,'1秒',ink,16);
    }else if(wind){
      box(4,50,23,56,'#fff9e5',ink,5);
      for(let i=0;i<3;i++){
        const y=61+16*i;
        line(11,y,21,y);
        if(setting>=i)put('path',{d:'M30 '+y+'h'+(19+setting*12)+'q8 0 5 -7',stroke:teal,strokeWidth:3,fill:'none'});
      }
      label(59,28,'かぜ '+names[setting],ink,17);
    }else{
      label(73,28,'ゴム '+names[setting],ink,17);
      // The band pushes from behind the car towards the two fixed ends.
      const post=31+(setting+1)*18;
      put('path',{d:'M'+post+' 43L'+(ran?post:31)+' 85L'+post+' 108',fill:'none',stroke:'#bb5426',strokeWidth:4});
      for(const cy of [43,108])put('circle',{cx:post,cy,r:5,fill:'#ffbf72',stroke:ink,strokeWidth:2});
    }
    const wheel=cx=>h('circle',{cx,cy:98,r:8,fill:ink,stroke:'#fff',strokeWidth:2});
    put('g',{transform:'translate('+start+' 0)'},h('g',{key:'car-'+step,'data-distance':distance,
        className:ran?'kt-car-run':undefined,style:{transform:'translateX('+(distance*scale)+'px)',animationTimingFunction:motor?'linear':'ease-out'}},
      wind?h('path',{d:'M0 81V41Q34 57 18 76H0',fill:'#fff6de',stroke:ink,strokeWidth:2}):
        h('path',{d:'M-19 82L-12 65H11L20 82Z',fill:'#fff6de',stroke:ink,strokeWidth:2}),
      h('rect',{x:-27,y:79,width:54,height:17,rx:6,fill:'#ff7750',stroke:ink,strokeWidth:2}),
      h('path',{d:'M-6 85q6 9 12 0',stroke:ink,strokeWidth:2,fill:'none'}),wheel(-16),wheel(16)));
    const width=360/names.length;
    const notes=names.map((name,i)=>{
      const seen=log&(1<<i),x=width*(i+.5),chosen=i===setting;
      const result=seen?Math.abs(distances[i])+unit:'？';
      box(i*width+3,155,width-6,54,chosen?'#fff4cd':'white',chosen?orange:'#a1c4cc',9);
      label(x,177,name,chosen?orange:ink,16);
      label(x,200,result,teal,18);
      return name+' '+result;
    });
    return {title:motor?'モーターカーの 1秒':wind?'かぜで はしる くるま':'ゴムで はしる くるま',guide,actions,
      visual:draw(212,'この くるまの きろく。'+mission+' いまは '+names[setting]+'。'+(ran?distanceText(distance):'スタート')+'。'+notes.join('、'))};
  }
""";
}
