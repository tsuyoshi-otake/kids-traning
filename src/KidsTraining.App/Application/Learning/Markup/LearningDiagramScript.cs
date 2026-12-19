namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Both views draw from the numbers and geometry stored on the question.
    // Only the worked example adds the construction, result or counted interval.
    private const string LearningDiagramScript = HighMathIllustrationScript + "\n" + """
  workedDiagram(q){
    if(q.isClock)return this.clockDiagram(q,true);
    if(q.interval)return this.intervalDiagram(q.interval);
    if(q.figureKind)return this.shapeDiagram(q,true);
    if(q.diagram)return this.upperMathDiagram(q,true);
    if(q.figure&&q.grade>=4)return this.dataFigureView(q.figure);
    if(q.grade>=10)return this.highMathIllustration(q);
    return null;
  }

  clockHandDescription(q){
    const hour=Number(q.h),minute=Number(q.m);
    const mark=Math.floor(minute/5)||12,offset=minute%5;
    return '短い針は '+hour+(minute?' と '+(hour%12+1)+' の間':'')+'、長い針は '+mark+(offset?' から右回りに '+offset+' 目盛り進んだ位置':'')+' を指しています。';
  }
  clockDiagram(q,worked){
    const e=React.createElement,marks=[],ink='#233e5c',blue='#246195',red='#be471b';
    const hand=(part,angle,length,width,color)=>e('path',{'data-hand':part,transform:'rotate('+angle+')',
      d:'M0 5 V-'+length,stroke:color,strokeWidth:width,strokeLinecap:'round'});
    for(let i=0;i<60;i++){
      const major=i%5===0,angle=i*6,radians=angle*Math.PI/180;
      marks.push(e('path',{'data-tick':i,transform:'rotate('+angle+')',d:major?'M0 -105 V-96':'M0 -105 V-101',
        stroke:major?blue:'#7795ac',strokeWidth:major?3.5:1.7,strokeLinecap:'round'}));
      if(!major)continue;
      const x=80*Math.sin(radians),y=-80*Math.cos(radians);
      if(worked&&i===q.m)marks.push(e('circle',{cx:x,cy:y,r:15,fill:'#ffe0bb'}));
      marks.push(e('text',{x,y:y+7,fill:ink,textAnchor:'middle',fontSize:22,fontWeight:900},i/5||12));
    }
    const end=q.m*Math.PI/30;
    if(worked&&q.m){
      marks.push(e('path',{'data-minutes':q.m,d:'M0 -113 A113 113 0 '+(q.m>30?1:0)+' 1 '+113*Math.sin(end)+' '+(-113*Math.cos(end)),
        fill:'none',stroke:red,strokeWidth:7,strokeLinecap:'round'}));
    }
    return e('svg',{viewBox:'-120 -120 240 240','aria-hidden':true,focusable:'false'},
      e('circle',{r:113,fill:'#fffefa',stroke:blue,strokeWidth:8}),...marks,
      hand('minute',q.m*6,63,6,red),
      e('path',{d:'M-4 -92 L0 -102 L4 -92 Z',fill:red,transform:'rotate('+q.m*6+')'}),
      hand('hour',q.h%12*30+q.m/2,42,10,ink),
      e('circle',{r:7,fill:'#fff',stroke:ink,strokeWidth:4}));
  }

  intervalDiagram({hour,start,end}){
    const e=React.createElement,blue='#246195',red='#b44722',before=60-start;
    const middle=26+248*before/(before+end);
    const time=(h,m)=>h+':'+String(m).padStart(2,'0');
    const label=(x,y,value,fill)=>e('text',{x,y,fill,fontSize:21,fontWeight:900,textAnchor:'middle'},value);
    return e('svg',{viewBox:'0 0 300 142','aria-hidden':true,focusable:'false'},
      e('path',{d:'M26 79 H'+middle,stroke:blue,strokeWidth:9}),
      e('path',{d:'M'+middle+' 79 H274',stroke:red,strokeWidth:9}),
      ...[26,middle,274].map(cx=>e('circle',{cx,cy:79,r:8,fill:'#fff',stroke:'#214e70',strokeWidth:4})),
      label(32,27,time(hour,start),blue),label(268,27,time(hour+1,end),red),
      label((26+middle)/2,60,before+'分',blue),label((274+middle)/2,60,end+'分',red),
      label(middle,116,time(hour+1,0),'#214e70'));
  }

  shapeDiagram(q,worked){
    const kind=q.figureKind;
    if(!kind)return null; // Saved questions from older versions still carry their CSS shape.
    const e=React.createElement,parts=[],ink='#214e70',teal='#087a70',red='#bb4522',blue='#246195',gold='#f9c469';
    const put=(tag,props,...children)=>parts.push(e(tag,props,...children));
    const line=(d,stroke=ink,strokeWidth=4,attrs={})=>put('path',{d,stroke,strokeWidth,fill:'none',...attrs});
    const face=(points,fill='#c2ede6',stroke=ink)=>put('polygon',{points,fill,stroke,strokeWidth:4});
    const dot=(cx,cy,fill=red)=>put('circle',{cx,cy,r:6,fill,stroke:'#fff',strokeWidth:2});
    const label=(x,y,value,fill=ink)=>put('text',{x,y,fill,textAnchor:'middle',fontWeight:900,fontSize:18,
      stroke:'#fff',strokeWidth:4,paintOrder:'stroke'},value);
    const draw=(description,artwork=parts)=>e('svg',{viewBox:'0 0 280 172',strokeLinejoin:'round',strokeLinecap:'round',focusable:'false',
      role:'img','aria-label':description},...artwork);

    if(kind==='sphere'||kind==='cylinder'){
      if(kind==='sphere'){
        put('circle',{cx:140,cy:85,r:72,fill:gold,stroke:ink,strokeWidth:4});
        line('M70 100 A72 72 0 0 0 208 63 A81 81 0 0 1 70 100','#d48426',2,{fill:'#e49635'});
        put('ellipse',{cx:114,cy:44,rx:21,ry:10,transform:'rotate(-32 114 44)',fill:'#fff3cd'});
        line('M69 85 A71 23 0 0 0 211 85',ink,2);
        line('M69 85 A71 23 0 0 1 211 85',ink,2,{strokeDasharray:'5 6'});
        return draw('どの むきから 見ても まるい 立体');
      }
      line('M82 34 V136 A58 21 0 0 0 198 136 V34 Z',ink,4,{fill:'#92d9cb'});
      put('ellipse',{cx:140,cy:34,rx:58,ry:21,stroke:ink,strokeWidth:4,fill:'#d5f7eb'});
      line('M82 136 A58 21 0 0 1 198 136',teal,2,{strokeDasharray:'6 6'});
      line('M102 62 V124','#cbf6eb',9);
      return draw('上と 下が まるく、よこが まがった 立体');
    }

    if(['box','cube','vertices','edges'].includes(kind)){
      const wire=kind==='vertices'||kind==='edges',cube=kind==='cube';
      const lengths=q.edgeLengths||[5,cube?5:8,5],scale=Math.min(174/(lengths[1]+.62*lengths[0]),88/lengths[2],74/lengths[0]);
      const w=lengths[1]*scale,h=lengths[2]*scale,dx=lengths[0]*scale*.62,dy=-dx*.64;
      const x=140-(w+dx)/2,y=86-(h+dy)/2;
      const a=[x,y],b=[x+w,y],c=[x+w,y+h],d=[x,y+h];
      const front=[a,b,c,d],back=front.map(([x,y])=>[x+dx,y+dy]),[u,v,z,t]=back;
      face([a,b,v,u].join(' '),'#c4e8fc');
      face([b,c,z,v].join(' '),'#64a5d4');
      face(front.join(' '),wire?'#f1f8ff':'#8dccf5');
      if(wire){
        const edges=[[[a,u],[b,v],[c,z],[d,t]],[[a,b],[u,v],[d,c],[t,z]],[[a,d],[b,c],[v,z],[u,t]]];
        edges.forEach((group,i)=>{
          const active=worked&&kind==='edges'&&(!q.edgeLength||lengths[i]===q.edgeLength);
          for(const [from,to] of group){
            const hidden=from===t||to===t;
            line('M'+from+' L'+to,active?[red,blue,teal][i]:ink,active?6:3,
              {strokeDasharray:hidden?'6 7':undefined,'data-edge':i});
          }
        });
        if(kind==='vertices')for(const point of [...front,...back])dot(...point);
        if(q.edgeLengths){
          label(x+dx/2-18,y+dy/2-5,lengths[0]+'cm');
          label(x+w/2,y+h+22,lengths[1]+'cm');
          label(x+w+dx+27,y+h/2+dy,lengths[2]+'cm');
        }
      }
      return draw(cube?'すべての 面が 同じ 大きさの 立体':wire?'はこの ほねぐみ。見えない へんは てんせん。':'上、前、よこの めんが 見える 立体');
    }

    if(['circle','center','compass'].includes(kind)){
      put('circle',{cx:140,cy:86,r:72,fill:'#fff2ce',stroke:ink,strokeWidth:4});
      if(kind==='circle'&&!q.radius&&!q.diameter)return draw('かどが なく まるい 形');
      if(q.diameter||worked&&q.radius)line('M68 86 H140',blue,5);
      if(kind!=='center')line('M140 86 H212',red,5);
      if(q.radius||q.diameter){
        const r=q.radius||q.diameter/2;
        if(worked||q.radius)label(176,76,r+'cm',red);
        if(worked)label(104,76,r+'cm',blue);
        if(worked||q.diameter)label(140,115,r*2+'cm');
      }
      dot(140,86,ink);
      return draw(kind==='center'?'円の まんなかに 点':q.diameter?'まんなかを 通り、円の はしと はしを むすぶ 線':'まんなかの 点から 円までの 線');
    }
    if(kind==='angle'||kind==='rightAngle'){
      line(kind==='angle'?'M203 27 L72 139 H223':'M72 19 V139 H222');
      line(kind==='angle'?'M105 111 A43 43 0 0 1 115 139':'M72 113 H98 V139',red);
      dot(72,139);
      return draw('1つの 点から のびる 2本の 線');
    }

    const square=kind==='square'||kind==='join',cut=kind==='join'||q.subtype==='shape-cut'&&worked;
    const [height,width]=q.sides||(square?[1,1]:[3,5]),scale=Math.min(106/height,174/width);
    const l=140-width*scale/2,r=280-l,t=86-height*scale/2,b=172-t;
    const shapes={
      triangle:[[123,16],[43,148],[237,148]],rightTriangle:[[68,21],[68,148],[219,148]],
      isosceles:[[140,16],[90,148],[190,148]],equilateral:[[140,16],[64,16+76*Math.sqrt(3)],[216,16+76*Math.sqrt(3)]],
      quadrilateral:[[93,22],[238,53],[190,148],[42,148]]
    };
    const points=shapes[kind]||[[l,t],[r,t],[r,b],[l,b]];
    face(points.join(' '));
    if(cut){
      face([[l,t],[r,t],[r,b]].join(' '),'#ffe0a0');
      line('M'+l+' '+t+' L'+r+' '+b,red,4,{strokeDasharray:'7 6'});
    }
    const equalTriangle=kind==='equilateral'||kind==='isosceles';
    const rectangle=(kind==='rectangle'||square)&&!cut;
    const markCorners=worked&&q.grade>=2&&!q.sides;
    if(equalTriangle||rectangle&&markCorners){
      for(let i=0;i<points.length;i++){
        if(kind==='isosceles'&&i===1)continue;
        const [x,y]=points[i],[u,v]=points[(i+1)%points.length];
        // Local x follows the edge. The strokes along local y cross it at right angles.
        const angle=Math.atan2(v-y,u-x)*180/Math.PI;
        line(kind==='rectangle'&&i%2?'M-4 -8 V8 M4 -8 V8':'M0 -8 V8',red,3,
          {transform:'translate('+(x+u)/2+' '+(y+v)/2+') rotate('+angle+')','data-equal-side':i});
      }
    }
    if(markCorners){
      points.forEach(([x,y],i)=>{
        const right=rectangle||(cut&&(i===1||i===3))||(kind==='rightTriangle'&&i===1);
        const equal=equalTriangle&&(kind==='equilateral'||i!==0);
        if(!right&&!equal)return;
        const radius=right?16:24;
        const along=([u,v])=>{
          const factor=radius/Math.hypot(u-x,v-y);
          return [x+(u-x)*factor,y+(v-y)*factor];
        };
        const a=along(points[(i+points.length-1)%points.length]),b=along(points[(i+1)%points.length]);
        if(right){
          line('M'+a+' L'+[a[0]+b[0]-x,a[1]+b[1]-y]+' L'+b,red,3,{'data-right-angle':i});
        }else{
          // The short interior arc runs between the actual sides, including both base angles.
          const sweep=(a[0]-x)*(b[1]-y)>(a[1]-y)*(b[0]-x)?1:0;
          line('M'+a+' A'+radius+' '+radius+' 0 0 '+sweep+' '+b,teal,3,{'data-equal-angle':i});
        }
      });
    }
    if(q.sides){
      label(140,t-8,width+'cm');
      if(!square||worked)label(l-27,92,height+'cm');
      if(worked){label(140,b+21,width+'cm',red);label(r+27,92,height+'cm',red);}
    }
    if(!q.sides&&(worked||kind==='quadrilateral'))for(const point of points)dot(...point,blue);
    if(cut)return draw('むかいあう ちょう点を むすぶと、直角の ある 三角形が 2つ。');
    if(equalTriangle)return draw(kind==='equilateral'?'3つの へんに 同じ しるし':'左右の へんに 同じ しるし。下の へんは みじかい。');
    if(kind==='triangle'&&q.grade===1)return draw('うえの てんから ひだりした、みぎしたへ すすみ、うえの てんに もどる かたち。');
    if(kind==='quadrilateral')return draw('左上から 右上、右下、左下と むすび、はじめの 点に もどる 形。');
    const clues={
      'shape-define':'もんだいの 形。ふちを ひとまわり たどろう。',
      'shape-right-angles':'かどに 紙の すみを じゅんに あてると、'+(square||rectangle?'あう、あう、あう、あう。':kind==='rightTriangle'?'ずれる、あう、ずれる。':'ずれる、ずれる、ずれる。'),
      'shape-side-lengths':'へんに じゅんに ひもを あわせると、'+(square?'赤、赤、赤、赤の ひもが ぴったり。':'赤、青、赤、青の ひもが ぴったり。')+'赤は 青より 長いよ。'
    };
    const description=!worked&&clues[q.subtype]?clues[q.subtype]:kind==='rightTriangle'?'3つの かどの うち、1つが かみの すみに ぴったり かさなる 形。':
      kind==='triangle'?'3つの かどは どれも かみの すみに ぴったり かさならない 形。':
      square?'どの かども かみの すみに あい、どの せんも おなじ ながさ。':
      'どの かども かみの すみに あい、ながい へんと みじかい へんが こうごに ならぶ 形。';
    const turn=!q.sides&&q.subtype!=='shape-cut'&&q.subtype!=='rect-perimeter'&&
      ['square','rectangle','rightTriangle','triangle'].includes(kind)&&[-20,20,90].includes(q.turnDegrees)?q.turnDegrees:0;
    if(!turn)return draw(description);
    // Fit the rotated vertices with room for the dots and side ticks. One transform
    // keeps the outline and all its marks aligned in both the quiz and the solution.
    const radians=turn*Math.PI/180,cos=Math.cos(radians),sin=Math.sin(radians);
    const xs=points.map(([x,y])=>x*cos-y*sin),ys=points.map(([x,y])=>x*sin+y*cos);
    const mid=v=>(Math.min(...v)+Math.max(...v))/2,span=v=>Math.max(...v)-Math.min(...v);
    const zoom=Math.min(1,256/span(xs),148/span(ys));
    const transform='translate(140 86) scale('+zoom+') translate('+(-mid(xs))+' '+(-mid(ys))+') rotate('+turn+')';
    return draw(description,[e('g',{transform,'data-turn-degrees':turn},...parts)]);
  }
""";
}
