namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string MirrorGameScript = """
  mirrorGame(step){
    // A new scene moves the prop while keeping the previous mirror setting.
    // Angles run counterclockwise from horizontal. Only SVG y points down.
    const targets=[40,20,60],settings=7;
    if(!Number.isInteger(step)||step<0||step>=targets.length*settings)return null;
    const stage=Math.floor(step/settings),slot=step%settings,tilt=slot*5-10;
    const source=150,normal=90+tilt,incidence=source-normal;
    const outgoing=normal-incidence,reflection=normal-outgoing;
    const cx=161,cy=148,rad=Math.PI/180;
    const point=(angle,r)=>[cx+r*Math.cos(angle*rad),cy-r*Math.sin(angle*rad)];
    const [tx,ty]=point(targets[stage],122),[sx,sy]=point(source,135);
    const dx=Math.cos(outgoing*rad),dy=-Math.sin(outgoing*rad);
    // Project the centre of the prop onto the outgoing ray. A miss continues
    // to the edge of the stage. The star's lit centre absorbs a direct hit.
    const along=(tx-cx)*dx+(ty-cy)*dy;
    const hit=along>0&&Math.abs((tx-cx)*dy-(ty-cy)*dx)<=10;
    const end=hit?along:Math.min((338-cx)/dx,(cy-9)/-dy);
    const last=stage===targets.length-1;
    const actions=[
      {label:'左を上げる',step:slot?step-1:step,disabled:slot===0},
      {label:'右を上げる',step:slot===settings-1?step:step+1,disabled:slot===settings-1}
    ];
    if(hit)actions.push(last?{label:'もう一度',step:0}:{label:'次の舞台へ',step:step+settings});
    const guide=hit?(last?'全公演成功！ 鏡を5°傾けると、反射光の向きは10°変わる。':
      '点灯！ 鏡に垂直な法線から測ると、入射角も反射角も'+incidence+'°。次の星も照らそう。'):
      !step?'学園祭の照明係。鏡を5°ずつ傾け、反射した光で舞台の星を照らそう。':
      '光は星の'+(outgoing<targets[stage]?'下':'上')+'を通っている。鏡を傾けて、白い法線と光の動きを見よう。';

    const {put,box,line,label,draw}=this.diagramCanvas('mirror');
    const gold='#ffd273',aqua='#66f4e5',white='#f5f9ff';
    const circle=(x,y,r,fill)=>put('circle',{cx:x,cy:y,r,fill});
    box(0,0,360,215,'#11213f','none',12);
    box(8,6,344,172,'#1d3556','none',8);
    for(const side of [0,1]){
      const transform=side?'translate(360 0) scale(-1 1)':'';
      put('path',{d:'M8 7H37Q35 33 15 55L21 178H8Z',fill:'#ae426b',transform});
      put('path',{d:'M8 7H25L11 55L16 178H8Z',fill:'#772d58',transform});
    }
    for(const [x,y] of [[68,26],[88,47],[242,20],[311,39],[72,134],[317,159]])circle(x,y,1.8,'#9eb2ce');
    const mirror='rotate('+(-tilt)+' '+cx+' '+cy+')';
    put('rect',{x:cx-59,y:cy,width:118,height:9,fill:'#6387a7',rx:3,transform:mirror});
    put('line',{x1:cx-59,y1:cy,x2:cx+59,y2:cy,stroke:white,strokeWidth:3,transform:mirror});
    const [nx,ny]=point(normal,112);
    put('line',{x1:cx,y1:cy,x2:nx,y2:ny,stroke:white,strokeDasharray:'5 4',strokeWidth:2});
    label(nx,ny-8,'法線',white,17);
    const ray=(kind,from,to,arrowAt,angle,color)=>{
      const [x1,y1]=from,[x2,y2]=to;
      line(x1,y1,x2,y2,color+'33',10);
      put('line',{x1,y1,x2,y2,stroke:color,strokeWidth:3,'data-ray':kind});
      put('path',{d:'M8 0L-7 6V-6Z',fill:color,transform:'translate('+arrowAt.join(' ')+') rotate('+angle+')'});
    };
    ray('incident',[sx,sy],[cx,cy],point(source,78),180-source,gold);
    ray('reflected',[cx,cy],point(outgoing,end),point(outgoing,76),-outgoing,aqua);
    const lamp='translate('+sx+' '+sy+') rotate('+(180-source)+')';
    put('rect',{x:-24,y:-10,width:22,height:20,rx:4,fill:'#7393b8',stroke:white,transform:lamp});
    put('path',{d:'M-10 -8L0 -14V14L-10 8Z',fill:gold,transform:lamp});
    for(const [a,b,color] of [[source,normal,gold],[normal,outgoing,aqua]]){
      put('path',{d:'M'+point(a,35).join(' ')+'A35 35 0 0 1 '+point(b,35).join(' '),
        stroke:color,strokeWidth:3,fill:'none'});
    }
    circle(cx,cy,4,white);
    if(hit){
      for(const r of [34,26,20])circle(tx,ty,r,'#ffdb7444');
      for(let i=0;i<8;i++){
        const a=i*45*rad,x=Math.cos(a),y=Math.sin(a);
        line(tx+x*23,ty+y*23,tx+x*29,ty+y*29,gold,2);
      }
    }
    put('path',{d:'M0 -17L5 -6L17 -5L8 4L11 16L0 10L-11 16L-8 4L-17 -5L-5 -6Z',
      transform:'translate('+tx+' '+ty+')',stroke:hit?white:gold,strokeWidth:2,fill:hit?gold:'#394866'});
    const setting=tilt?(tilt>0?'右上がり':'右下がり')+Math.abs(tilt)+'°':'水平';
    label(60,203,'入射角 '+incidence+'°',gold,17);
    label(180,203,setting,white,16);
    label(300,203,'反射角 '+reflection+'°',aqua,17);
    const description='鏡は'+setting+'。白い破線が法線。入射角は'+incidence+'°、反射角は'+reflection+
      '°。'+(hit?'星に命中。':'反射光は星の'+(outgoing<targets[stage]?'下':'上')+'。');
    return {title:'舞台照明　'+(stage+1)+' / '+targets.length,guide,actions,visual:draw(215,description),
      tilt,incidence,reflection,hit};
  }
""";
}
