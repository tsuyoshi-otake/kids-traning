namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string CoasterGameScript = """
  coasterGame(high,step){
    const level=step&3,heavy=!!(step&4),ran=!!(step&8),second=!!(step&16);
    if(!Number.isInteger(step)||step<0||step>31||!high&&(second||level===3))return null;
    // Ignore friction and wheel inertia. The junior course starts at rest
    // on the left, the senior course launches from the bottom at a set speed.
    const g=10,mass=heavy?8:2,speed=high?[2,3,4,6][level]:Math.sqrt(2*g*(level+1));
    const height=high?speed*speed/(2*g):level+1,energy=high?mass*speed*speed/2:mass*g*height;
    const target=high?(second?36:16):2,delta=(high?energy:height)-target,hit=ran&&delta===0;
    const config=step&~8,maximum=high?3:2;
    const actions=[
      {label:high?'減速':'低くする',step:level?config-1:step,disabled:!level},
      {label:high?'加速':'高くする',step:level<maximum?config+1:step,disabled:level===maximum},
      {label:(heavy?'2':'8')+'kgに変更',step:config^4},
      {label:ran?'戻す':'走らせる',step:step^8}
    ];
    if(high&&hit)actions.push({label:second?'最初の目標':'次の目標',step:second?0:16});
    const guide=high?
      !ran?'発射時の運動エネルギーを'+target+'Jに合わせよう。質量と速さを変えて試せるよ。':
      (hit?'目標達成！ ':Math.abs(delta)+'J'+(delta<0?'不足。':'超過。'))+
        '½ × '+mass+' × '+speed+'² ＝ '+energy+'J。'+(hit?
          (heavy?'質量を4分の1、速さを2倍':'質量を4倍、速さを半分')+'にしても同じになる。':'速さが2倍なら運動エネルギーは4倍だよ。'):
      !ran?'左の斜面で手を離し、右の旗の高さで折り返そう。摩擦や空気抵抗は無視するよ。':
      (hit?'旗にぴったり！ ':delta<0?'旗まであと1m。':'旗を1m越えたよ。')+
        '最下点で運動エネルギーが'+energy+'Jになり、右で再び位置エネルギーに変わる。'+(hit?'質量を変えて比べよう。':'出発の高さを変えてみよう。');

    const {put,box,line,label,draw,ink,teal,orange,blue}=this.diagramCanvas('coaster');
    const h=React.createElement,base=143,scale=47,radius=high?1:2;
    // In a cycloidal valley h=s²/(8R) for signed arc length s from
    // the bottom. Hence s''=−gs/(4R). Sample equal time intervals
    // and rotate the car with the tangent, including at each end.
    const point=a=>[180+scale*(a+Math.sin(a)),base-scale*(1-Math.cos(a))];
    const amplitude=Math.sqrt(height/(2*radius));
    const frame=t=>{
      const arc=amplitude*(high?Math.sin(t*Math.PI/2):-Math.cos(t*Math.PI));
      const angle=2*Math.asin(arc),[x,y]=point(angle);
      return 'translate('+x.toFixed(2)+'px,'+y.toFixed(2)+'px) rotate('+(-angle/2).toFixed(4)+'rad)';
    };
    const style={transform:frame(ran?1:0)};
    if(ran){
      style.animationDuration=(Math.PI*Math.sqrt(radius/g)*(high?1:2))+'s';
      for(let i=0;i<=16;i++)style['--ride-'+i]=frame(i/16);
    }
    box(0,0,360,161,'#d9effc','none',12);
    put('circle',{cx:230,cy:62,r:21,fill:'#fff4bc'});
    put('path',{d:'M0 95L79 49L117 78L144 67L206 98L279 53L360 88V159H0Z',fill:'#b0d4e6'});
    put('path',{d:'M0 108L45 90L102 119L178 91L227 110L299 85L360 116V159H0Z',fill:'#79bebb'});
    const rail=[];
    for(let i=-32;i<=32;i++){
      const [x,y]=point(i*Math.PI/32);
      rail.push(x.toFixed(1)+' '+y.toFixed(1));
      if(i%4===0&&i!==32&&i!==-32)line(x,y,x,158,'#508794',3);
    }
    if(!high){
      const [x,y]=point(Math.PI/2);
      put('path',{d:'M'+(360-x)+' '+y+'H'+x,stroke:orange,strokeWidth:1.8,strokeDasharray:'5 4'});
      line(x,y,x,y-48,ink,3);
      put('path',{d:'M'+x+' '+(y-48)+'h37l-8 10 8 10h-37Z',fill:hit?teal:'#dc4d30',stroke:ink,strokeWidth:1.5});
      label(x+16,y-32,hit?'✓':'2m','white',15);
    }
    for(const [stroke,strokeWidth] of [[ink,10],['#80e5e2',3]]){
      put('polyline',{points:rail.join(' '),fill:'none',stroke,strokeWidth,strokeLinecap:'round'});
    }
    box(1,1,358,30,hit?teal:ink,'none',9);
    label(100,22,high?'目標 '+target+'J':'折り返し目標 2m','#fff',17);
    label(280,22,'g = 10 m/s²','#bceefb',16);
    const wheel=cx=>h('circle',{cx,cy:-8,r:4.5,fill:ink,stroke:'white',strokeWidth:1.5});
    put('g',{key:'cart-'+step,style,className:ran?'kt-coaster-run':undefined},
      h('path',{d:'M-12 -16L-10 -24H3L12 -16Z',fill:'#f1fbff',stroke:ink,strokeWidth:2}),
      h('path',{d:'M-17 -19H12L18 -14L14 -9H-14Z',fill:heavy?'#8f77e9':'#ff8c43',stroke:ink,strokeWidth:2}),
      h('path',{d:'M-10 -15H2',stroke:'#fff5cc',strokeWidth:3}),wheel(-10),wheel(10));
    const card=(i,name,value)=>{
      const x=61+i*119,color=i===2?(hit?teal:orange):blue;
      box(x-57,163,114,56,i===2?(hit?'#d6faec':'#fff2d9'):'#fff',color,9);
      label(x,185,name,ink,16);label(x,209,value,color,18);
    };
    card(0,'台車の質量',mass+'kg');
    card(1,high?'発射の速さ':'出発の高さ',high?speed+'m/s':height+'m');
    card(2,high?'運動エネルギー':'底の速さ',!ran?'？':high?energy+'J':'約'+speed.toFixed(1)+'m/s');
    const detail=high?'発射の速さ'+speed+'m/s、目標'+target+'J。':'左の高さ'+height+'m、右の旗は2m。';
    const result=high?'運動エネルギー'+energy+'J。':'底の速さは約'+speed.toFixed(1)+'m/s。右の高さ'+height+'mで折り返す。';
    return {title:high?'コースターの発射実験':'ミニコースターの折り返し',guide,actions,
      visual:draw(222,'台車'+mass+'kg。'+detail+(ran?result:'走行前。')),speed,mass,height,energy,ran,hit};
  }
""";

    private const string CoasterGameStyles = """
<style id="kt-coaster">
  @media(prefers-reduced-motion:no-preference){
    .kt-coaster-run{animation-name:kt-coaster-run;animation-timing-function:linear;animation-fill-mode:both;}
    @keyframes kt-coaster-run{
      0%{transform:var(--ride-0)}6.25%{transform:var(--ride-1)}12.5%{transform:var(--ride-2)}
      18.75%{transform:var(--ride-3)}25%{transform:var(--ride-4)}31.25%{transform:var(--ride-5)}
      37.5%{transform:var(--ride-6)}43.75%{transform:var(--ride-7)}50%{transform:var(--ride-8)}
      56.25%{transform:var(--ride-9)}62.5%{transform:var(--ride-10)}68.75%{transform:var(--ride-11)}
      75%{transform:var(--ride-12)}81.25%{transform:var(--ride-13)}87.5%{transform:var(--ride-14)}
      93.75%{transform:var(--ride-15)}100%{transform:var(--ride-16)}
    }
  }
</style>
""";
}
