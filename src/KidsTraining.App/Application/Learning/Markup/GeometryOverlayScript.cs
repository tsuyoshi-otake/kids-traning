namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // The two drawings use the same ordered vertices. Translation, rotation and
    // uniform resizing move those vertices and their interactive targets together.
    private const string GeometryOverlayScript = """
  geometryOverlay(q,step){
    if(q.grade===4&&q.diagram?.kind==='turn')return this.angleOverlay(q,step);
    if(q.grade===7&&['vertical-angles','straight-angle'].includes(q.skill))return this.angleOverlay(q,step);
    const elementary=q.grade===5&&q.diagram?.kind==='congruent';
    const included=q.grade===8&&q.skill==='congruence-included-angle';
    const congruent=elementary||included||q.grade===8&&q.skill==='congruent-sides';
    const square=q.grade===6&&q.diagram?.kind==='scale';
    const similarity=q.grade===9&&q.skill==='similar-side-length';
    if(!congruent&&!square&&!similarity)return null;

    // Middle-school measurements come from the givens, never the correct answer.
    const prompt=String(q.prompt||''),values=Array.isArray(q.diagram?.values)?q.diagram.values:[];
    const angle=included?Number(prompt.match(/角D=(\d+)度/)?.[1]):Number(values[0]||0);
    const factor=square?values[1]/values[2]:similarity?Number(prompt.match(/相似比は1:(\d+)/)?.[1]):1;
    // The larger figure sets the drawing scale, so reductions such as 1/5
    // fit exactly the same way as enlargements. Reject malformed saved givens.
    if(square&&![values[1],values[2]].every(n=>Number.isInteger(n)&&n>0&&n<=2500))return null;
    if(similarity&&!(Number.isInteger(factor)&&factor>0&&factor<=2500))return null;
    if(included&&!angle||congruent&&angle!==0&&!(angle>=40&&angle<=90))return null;
    const half=74/Math.max(1,factor),tip=congruent&&angle?98/Math.tan(angle*Math.PI/180):35;
    const source=square?[[0,0],[2*half,0],[2*half,-2*half],[0,-2*half]]:
      [[0,0],[117/Math.max(1,factor),0],[tip/Math.max(1,factor),-98/Math.max(1,factor)]];
    const n=source.length,phase=Math.floor(step/10)%4,selection=step%10;
    const markSide=selection-1,markPoint=selection-1-n;
    const over=phase===3,joined=!congruent&&phase>=2||over;
    const h=React.createElement,parts=[],targets=[];
    const draw=(tag,props,...text)=>parts.push(h(tag,props,...text));
    const green='#08756c',red='#bd4b15',ink='#204665';
    const initials=congruent?['ABC','DEF']:['',''];
    const label=(i,copy,corner)=>congruent?
      (corner?'頂点'+initials[copy][i]:'辺'+initials[copy][i]+initials[copy][(i+1)%n]):
      (copy?'オレンジの図の':'緑の図の')+(i+1)+'番の'+(corner?'頂点':'辺');
    const poses=[0,1].map(copy=>{
      const x=joined?220:copy?328:112;
      const scale=copy||over?factor:1;
      const angle=congruent&&copy?[180,90,0,0][phase]:0;
      const cos=Math.cos(angle*Math.PI/180),sin=Math.sin(angle*Math.PI/180);
      const [w,h]=square?[half,half]:[58.5/Math.max(1,factor),49/Math.max(1,factor)];
      const offset=joined?Math.max(1,factor):scale;
      return source.map(([dx,dy])=>[
        x-w*offset+scale*(w+(dx-w)*cos-(dy+h)*sin),
        120+h*offset+scale*(-h+(dx-w)*sin+(dy+h)*cos)
      ]);
    });
    for(const [copy,points] of poses.entries()){
      const color=copy?red:green;
      draw('polygon',{points:points.join(' '),fill:copy?'#ffcb757f':'#b1e9e2',stroke:color,
        strokeWidth:4,strokeDasharray:copy&&over?'9 6':undefined,'data-overlay':copy});
      if(!over||!copy)targets.push(...this.polygonTargets(points,
        i=>({label:label(i,copy,false),step:phase*10+1+i,selected:markSide===i}),
        i=>({label:label(i,copy,true),step:phase*10+1+n+i,selected:markPoint===i})));
    }
    for(const [copy,points] of poses.entries()){
      const color=copy?red:green;
      const line=(i,width)=>{
        const [x1,y1]=points[i],[x2,y2]=points[(i+1)%n];
        draw('line',{x1,y1,x2,y2,stroke:color,strokeWidth:width,strokeLinecap:'round','data-linked-side':i});
      };
      if(markSide>=0&&markSide<n)line(markSide,over&&!copy?13:7);
      if(!congruent&&phase===1)line(0,7);
      if(included&&markPoint===0){line(0,over&&!copy?13:7);line(2,over&&!copy?13:7);}
      for(const [i,[cx,cy]] of points.entries()){
        draw('circle',{cx,cy,fill:color,stroke:'#fff',strokeWidth:1.8,r:markPoint===i?(over&&!copy?14:10):5,
          'data-linked-vertex':markPoint===i?i:undefined});
        if(congruent&&!(over&&copy)){
          const ox=cx-(over?220:copy?328:112),oy=cy-120;
          draw('text',{x:cx+(Math.abs(ox)>24?Math.sign(ox)*12:0),y:cy+Math.sign(oy)*16,
            fill:ink,fontSize:18,fontWeight:900,textAnchor:'middle',dominantBaseline:'middle'},
            over?'ABC'[i]+'・'+'DEF'[i]:initials[copy][i]);
        }
      }
    }
    const names=congruent?['はなす','90度回す','向きをそろえる','重ねる']:
      ['はなす','対応する辺','はしをそろえる','大きさをそろえる'];
    const selected=markSide>=0&&markSide<n?markSide:markPoint;
    const link=congruent&&selected>=0?label(selected,0,markPoint>=0)+'と'+label(selected,1,markPoint>=0)+'が対応する。':'';
    const ratio=square?(values[2]===1?values[1]:values[1]+'/'+values[2]):factor;
    const guide=congruent?(link||'図の辺や頂点をおして、もう一方の図とくらべよう。')+
      (included&&markPoint===0?'印をつけた2辺にはさまれた角を見よう。':
        over?'向きと位置をそろえると、3つの頂点が重なるね。':'オレンジの三角形を回してみよう。'):
      ['図の辺や頂点を1つおして、どこが対応するかしらべよう。','底辺の長さが何倍になったか、はしをそろえてくらべよう。',
        '対応する辺の長さは何倍？　ほかの辺も同じようにくらべよう。',
        '緑の図の辺の長さをすべて'+ratio+'倍にすると、ぴったり重なるね。'][phase];
    return {title:congruent?'対応するところを 重ねよう':'形を変えずに 大きさをそろえよう',
      guide,targets,actions:names.map((label,i)=>({label,step:i*10+selection,selected:phase===i})),
      visual:h('svg',{viewBox:'0 0 440 240',role:'img','aria-label':(square?'正方形':'三角形')+'を2つ、'+names[phase]+'。'+link,
        strokeLinejoin:'round'},...parts)};
  }

  angleOverlay(q,step){
    const turn=q.grade===4,vertical=q.skill==='vertical-angles';
    const given=turn?Number(q.diagram.values?.[0]):vertical?
      Number(String(q.prompt).match(/(\d+)度/)?.[1]||65):Number(String(q.prompt).match(/1つが(\d+)度/)?.[1]);
    if(turn?![90,180,360].includes(given):!(given>0&&given<180))return null;
    const count=turn?given/90:6,position=Math.min(count,step);
    const h=React.createElement,parts=[],ink='#204665',teal='#08756c',orange='#b94a16';
    const center=turn||vertical?120:192;
    const point=(a,r)=>[220+r*Math.cos(a*Math.PI/180),center-r*Math.sin(a*Math.PI/180)];
    const ray=(a,color=ink,width=4)=>{
      const [x2,y2]=point(a,turn||vertical?103:158);
      parts.push(h('line',{x1:220,y1:center,x2,y2,stroke:color,strokeWidth:width}));
    };
    const wedge=(angle,size,fill,r=82)=>{
      const start=point(angle,r),end=point(angle+size,r);
      parts.push(h('path',{d:'M220 '+center+' L'+start.join(' ')+' A'+r+' '+r+' 0 0 0 '+end.join(' ')+' Z',
        fill,stroke:ink,strokeWidth:2,'data-sector-start':angle,'data-sector-size':size}));
    };
    let guide,title,description;
    if(turn){
      for(let i=0;i<count;i++){
        const start=point(90*i,94),end=point(90*(i+1),94);
        parts.push(h('path',{d:'M'+start.join(' ')+' A94 94 0 0 0 '+end.join(' '),
          stroke:teal,strokeWidth:3,strokeDasharray:'5 5',fill:'none'}));
      }
      for(let i=0;i<position;i++)wedge(90*i,90,i%2?'#ffcd74':'#a8e4dd');
      ray(0);ray(given);ray(position*90,orange,6);
      title='直角を ならべよう';
      description='直角を'+position+'つならべた図。';
      guide=position===0?'直角1つは90度。直角をならべて、もとの図とくらべよう。':
        position===count?'直角がいくつならんだかな？　90度をその数だけたしてみよう。':'オレンジの線まで回ったよ。つづきをならべよう。';
    }else{
      const rotation=position*30;
      if(vertical){
        wedge(180,given,'#b6eee2');wedge(rotation,given,'#ffc364bf');
        for(const a of [0,180,given,180+given])ray(a);
        title='向かい合う角を重ねよう';
        description='一方の角を交点のまわりに'+rotation+'度回した図。';
        guide=position===count?'半回転でぴったり重なるね。隣の角と合わせて考えても、どちらも180度になるよ。':
          '交点を中心にオレンジの角を回して、向かい合う角の大きさをくらべよう。';
      }else{
        const swept=(180-given)*position/count;
        wedge(0,given,'#a8e4dd',116);
        if(position)wedge(given,swept,'#ffd078',116);
        ray(0);ray(180);ray(given,teal);ray(given+swept,orange);
        title='一直線まで角を広げよう';
        description='緑の角は'+given+'度。'+(position?('残りの角を'+(position===count?'ぬった':'途中までぬった')+'図。'):'残りの角は白いよ。');
        guide=position===count?'一直線の180度から、緑の角を引こう。':'オレンジの線を左まで動かすと、緑の角と合わせて何度になる？';
      }
    }
    parts.push(h('circle',{cx:220,cy:center,r:6,fill:ink}));
    return {title,guide,visual:h('svg',{viewBox:'0 0 440 240',role:'img','aria-label':description},...parts),
      actions:[{label:'もどす',step:Math.max(0,position-1),disabled:position===0},
        {label:turn?'直角を たす':vertical?'30度回す':'広げる',step:Math.min(count,position+1),disabled:position===count}],
      slider:{label:turn?'直角の数':vertical?'回転の進み方':'角の広がり',max:count}};
  }
""";
}
