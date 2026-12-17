namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ShapeActivityScript = """
  shapeActivity(q,step){
    if(!q||q.topic!=='shape'||![1,2,3,4].includes(q.grade))return null;
    const upper=['parallel','trapezoid','rhombus'];
    const kind=q.grade===4?q.diagram?.kind:q.figureKind,first=q.grade===1;
    if(q.grade===4&&!upper.includes(kind))return null;
    const polygons=['triangle','square','rectangle','rightTriangle','quadrilateral','equilateral','isosceles',...upper];
    if(!polygons.includes(kind)&&!['join','circle','center','compass','angle','rightAngle'].includes(kind))return null;

    const h=React.createElement,ink='#285273',teal='#007c74',orange='#ce5512',mint='#c7f2e6',gold='#ffda89';
    const marks=[],line=(a,b,color=ink,width=5,dash)=>marks.push(h('line',{
      x1:a[0],y1:a[1],x2:b[0],y2:b[1],stroke:color,strokeWidth:width,strokeDasharray:dash,strokeLinecap:'round'
    }));
    const dot=([cx,cy],r,fill,stroke='none')=>marks.push(h('circle',{cx,cy,r,fill,stroke,strokeWidth:3}));
    const polygon=(points,fill=mint)=>marks.push(h('polygon',{
      points:points.map(p=>p.join(',')).join(' '),fill,stroke:ink,strokeWidth:5,strokeLinejoin:'round'
    }));
    const lengthLabel=([x,y],value)=>marks.push(h('text',{
      x,y,fill:ink,fontSize:23,fontWeight:800,textAnchor:'middle',dominantBaseline:'middle'
    },value+'cm'));
    const along=([x,y],[u,v],t)=>[x+(u-x)*t,y+(v-y)*t];
    const tick=(a,b,double=false,edge)=>{
      const [x,y]=along(a,b,.5),angle=Math.atan2(b[1]-a[1],b[0]-a[0])*180/Math.PI;
      marks.push(h('path',{d:double?'M-4 -9 V9 M4 -9 V9':'M0 -9 V9',stroke:ink,strokeWidth:4,
        strokeLinecap:'round',transform:'translate('+x+' '+y+') rotate('+angle+')','data-equal-side':edge}));
    };
    const corner=([x,y],dx,dy,index)=>{
      marks.push(h('path',{d:'M'+(x+dx)+' '+y+' v'+dy+' h'+(-dx),fill:'none',stroke:orange,
        strokeWidth:4,strokeLinejoin:'round','data-right-angle':index}));
    };
    const result=(title,guide,description,actions)=>({
      title,guide,actions,visual:h('svg',{viewBox:'0 0 440 240',role:'img','aria-label':description,
        style:{display:'block',width:'100%',height:'auto'}},...marks)
    });

    // step = orientation * 64 + activity phase. Turning the figure preserves the
    // selected side, vertex, comparison or fold. Only the geometry rotates.
    const rotatable=polygons.includes(kind);
    const turns=[-20,0,20,90],initial=turns.includes(q.turnDegrees)?q.turnDegrees:0;
    const orientation=rotatable?Math.floor(step/64)%turns.length:0;
    const phaseStep=rotatable?step%64:step;
    const degrees=rotatable?turns[(turns.indexOf(initial)+orientation)%turns.length]:0;
    const cos=Math.cos(degrees*Math.PI/180),sin=Math.sin(degrees*Math.PI/180);
    const controls=actions=>{
      if(!rotatable)return actions;
      const buttons=actions.map(action=>({...action,step:orientation*64+action.step}));
      buttons.push({label:'まわす',step:(orientation+1)%turns.length*64+phaseStep});
      if(orientation)buttons.push({label:'むきを もどす',step:phaseStep});
      return buttons;
    };
    const fit=(w,h,maxW,maxH)=>Math.min(
      maxW/(w*Math.abs(cos)+h*Math.abs(sin)),
      maxH/(w*Math.abs(sin)+h*Math.abs(cos))
    );
    const rotate=(from=0,shift=0)=>{
      const pieces=marks.splice(from);
      const move=shift?'translate('+shift+' 0) ':'';
      marks.push(h('g',{'data-turn-degrees':degrees,transform:move+'rotate('+degrees+' 220 120)'},...pieces));
    };

    // The same diagonal joins two pieces in grade 1 and cuts the paper in grade 2.
    if(kind==='join'||q.subtype==='shape-cut'){
      const joining=kind==='join',index=phaseStep%3,phase=joining?2-index:index;
      const ratio=kind==='rectangle'?5/3:1,hgt=fit(ratio,1,182,164),w=ratio*hgt;
      const left=220-w/2,right=220+w/2,top=120-hgt/2,bottom=120+hgt/2;
      const shift=phase===2?106:0;
      if(phase===0){
        const outline=[[left,top],[right,top],[right,bottom],[left,bottom]];
        polygon(outline);
        for(const p of outline)dot(p,8,orange,'white');
        rotate();
      }else{
        polygon([[left,top],[left,bottom],[right,bottom]]);
        if(!joining)corner([left,bottom],19,-19,3);
        rotate(0,-shift);
        const split=marks.length;
        polygon([[left,top],[right,top],[right,bottom]],gold);
        if(!joining)corner([right,top],-19,19,1);
        if(phase===1)line([left,top],[right,bottom],orange,6,'9 10');
        rotate(split,shift);
      }
      const guides=joining?
        ['ながい へんを ぴったり つけてみよう。','ななめの つなぎめを かくしてみよう。','そとの かどを ゆびで かぞえてみよう。']:
        ['むかいあう ちょう点を むすんでみよう。','てんせんに そって 切ってみよう。','それぞれの かたちに、どんな かどが のこったかな？'];
      const labels=joining?['はなす','くっつける','せんを かくす']:['もとの 紙','せんを ひく','切りはなす'];
      return result(joining?'かたちを つくろう':'紙を 切ってみよう',guides[index],
        ['そとの ふちと かどに しるしを つけた かたち','ななめの てんせんで つながった 2まい','ながい へんを むかいあわせた 2まい'][phase],
        controls(labels.map((label,i)=>({label,step:i,selected:index===i}))));
    }

    if(kind==='rightAngle'){
      step%=3;
      const l=step===0?72:220,r=368,t=34,b=step===2?120:206;
      polygon([[l,t],[r,t],[r,b],[l,b]],step===2?gold:mint);
      if(step===0)line([220,t],[220,b],teal,4,'7 9');
      else{
        line([220,t],[220,b],teal,7);
        line([220,120],[r,120],orange,step===1?4:7,step===1?'7 9':undefined);
        if(step===2)corner([220,120],21,-21,3);
      }
      const guide=['てんせんで、左を 右に おろう。','みどりの おり目を かさねるように、下を 上に おろう。','おり目が であう ところを、紙の すみと くらべよう。'][step];
      return result('紙を おってみよう',guide,['たてに てんせんの ある 紙','左に おり目、よこに てんせんの ある 紙','たてと よこの おり目が であう 紙の すみ'][step],
        ['ひらく','1かい おる','2かい おる'].map((label,i)=>({label,step:i,selected:i===step})));
    }
    if(kind==='angle'){
      step%=6;
      const origin=[206,193],radians=(step+1)*Math.PI/7;
      const point=r=>[origin[0]+r*Math.cos(radians),origin[1]-r*Math.sin(radians)];
      const arcEnd=point(60),a=[366,193],b=point(160);
      marks.push(h('path',{d:'M206 193 H266 A60 60 0 0 0 '+arcEnd.join(' ')+' Z',fill:gold}));
      line(origin,a);line(origin,b,teal,7);
      dot(origin,9,orange,'white');dot(b,9,teal,'white');
      return result('ひらきを かえよう','オレンジの 点は そのまま。2本の せんの あいだを 見てみよう。',
        '同じ 点から 出た 2本の せん。ひらきは 6だんかいの '+(step+1)+'ばん目。',[
          {label:'せまくする',step:Math.max(0,step-1),disabled:step===0},
          {label:'ひろげる',step:Math.min(5,step+1),disabled:step===5}
        ]);
    }

    if(kind==='circle'&&(q.radius||q.diameter)){
      const center=[220,120],a=[126,120],b=[314,120];
      dot(center,94,'#e7f6fc',ink);
      const both=step===0?!!q.diameter:step===2;
      line(a,b,'#98b4c8',3,'5 7');
      if(both)line(a,center,orange,8);
      line(center,b,teal,8);
      tick(center,b);
      if(both)tick(a,center);
      dot(center,8,ink,'white');
      if(q.radius)lengthLabel([264,92],q.radius);
      else if(both)lengthLabel([220,86],q.diameter);
      const guide=step===0?'まんなかの 点から ふちまでの 長さを 見てみよう。':
        both?'まんなかを はさんで、同じ 長さの せんが 何本 ならんだかな？':'この 長さは、はしから はしまでの どれだけかな？';
      return result('円の 中の 長さ',guide,both?'まんなかを とおり、はしから はしまで のびた せん。左右に 同じ しるし。':'まんなかから 右の ふちまでの せん。',[
        {label:'かたほう',step:1,selected:!both},{label:'りょうほう',step:2,selected:both}
      ]);
    }
    if(kind==='circle'||kind==='center'||kind==='compass'){
      const compass=kind!=='circle',wide=step>=9,turn=step%9,r=wide?100:76;
      const center=[220,125],theta=turn*Math.PI/4;
      const point=[220+r*Math.cos(theta),125+r*Math.sin(theta)];
      marks.push(h('circle',{cx:220,cy:125,r,fill:'none',stroke:'#a0bbcc',strokeWidth:4,strokeDasharray:'4 9'}));
      if(turn)marks.push(h('circle',{cx:220,cy:125,r,fill:'none',stroke:teal,strokeWidth:8,strokeLinecap:'round',
        strokeDasharray:(turn*Math.PI*r/4)+' '+(2*Math.PI*r)}));
      if(compass){
        // The two compass legs stay 80 units long at either opening.
        const lift=Math.sqrt(80*80-r*r/4);
        const pivot=[(220+point[0])/2+lift*Math.sin(theta),(125+point[1])/2-lift*Math.cos(theta)];
        line(center,point,orange,4,'5 8');
        line(center,pivot,ink,8);line(pivot,point,teal,8);
        dot(pivot,9,ink,'white');dot(center,8,orange,'white');
      }
      dot(point,10,teal,'white');
      const actions=[{label:compass?'まわす':'なぞる',step:(wide?9:0)+turn%8+1}];
      if(compass)actions.push({label:wide?'せまくする':'ひろげる',step:wide?0:9});
      return result(compass?'コンパスを うごかそう':'ふちを なぞろう',
        compass?'はりの さきは オレンジの 点。まわしても かわらない ところを さがそう。':'みどりの 点を すすめよう。とちゅうに かどは あるかな？',
        (compass?'はりを とめて コンパスを まわす。':'ふちを なぞる。')+'8つに 分けた うち '+turn+'つ分。',actions);
    }

    // Phases 1..n visit vertices, n+1..2n trace sides. Later phases compare
    // lengths, check right angles and move the paper around each corner.
    const measured=q.subtype==='rect-perimeter'&&Array.isArray(q.sides)&&q.sides.length===2&&q.sides.every(n=>Number.isFinite(n)&&n>0);
    const [height,width]=measured?q.sides:kind==='rectangle'?[3,5]:kind==='rightTriangle'?[127,151]:kind==='triangle'?[132,194]:[1,1];
    // At an acute vertex the paper extends past the outline by up to 36 units.
    const triangle=kind==='triangle'||kind==='rightTriangle';
    const scale=measured?fit(width,height,290,136):fit(width,height,312,triangle?156:178);
    const dx=width*scale/2,dy=height*scale/2;
    const outline={
      quadrilateral:[[-59,-81],[127,-41],[66,81],[-124,81]],
      equilateral:[[0,-50*Math.sqrt(3)],[100,50*Math.sqrt(3)],[-100,50*Math.sqrt(3)]],
      isosceles:[[0,-84.5],[64,84.5],[-64,84.5]],
      parallel:[[-56,-56],[117,-56],[56,56],[-117,56]],
      trapezoid:[[-56,-56],[61,-56],[56,56],[-117,56]],
      rhombus:[[0,-73],[115,0],[0,73],[-115,0]]
    }[kind];
    const outlineScale=outline?fit(2*Math.max(...outline.map(p=>Math.abs(p[0]))),2*Math.max(...outline.map(p=>Math.abs(p[1]))),302,150):1;
    const points=outline?outline.map(([x,y])=>[220+x*outlineScale,120+y*outlineScale]):
      kind==='triangle'?[[220-17*scale,120-dy],[220-dx,120+dy],[220+dx,120+dy]]:
      kind==='rightTriangle'?[[220-dx,120-dy],[220-dx,120+dy],[220+dx,120+dy]]:
      [[220-dx,120-dy],[220+dx,120-dy],[220+dx,120+dy],[220-dx,120+dy]];
    const n=points.length,rect=kind==='rectangle'||kind==='square';
    const sides=phaseStep>n&&phaseStep<=2*n,vertices=phaseStep>0&&phaseStep<=n;
    const visited=sides?phaseStep-n:vertices?phaseStep:0;
    const comparing=rect&&phaseStep===2*n+1,checking=rotatable&&phaseStep===2*n+2;
    const pick=this.polygonSelection(points,phaseStep,orientation,degrees,q.grade);
    const paper=phaseStep>=2*n+3&&phaseStep<=3*n+2?phaseStep-2*n-3:first?-1:pick.vertex;
    const hasRight=rect||kind==='rightTriangle';
    polygon(points);
    points.forEach((a,i)=>{
      const b=points[(i+1)%n],active=i===visited-1;
      if(sides&&i<visited)line(a,b,active?orange:teal,active?9:7);
      if(i===pick.edge||i===pick.other)line(a,b,i===pick.edge?orange:teal,10);
      if(comparing){
        const pair=kind==='rectangle'&&i%2===1;
        line(a,b,pair?orange:teal,7);
        tick(a,b,pair,i);
      }
      if(kind==='equilateral'||(kind==='isosceles'&&i!==1))tick(a,b,false,i);
      if(checking&&rect){
        const size=Math.min(20,dx*.7,dy*.7);
        corner(a,i===0||i===3?size:-size,i<2?size:-size,i);
      }
      if(checking&&kind==='rightTriangle'&&i===1)corner(a,20,-20,i);
    });
    if(paper>=0){
      // Align one edge of a paper corner with the next side. Taking the
      // perpendicular towards the previous side keeps the test valid after rotation.
      const point=points[paper],next=points[(paper+1)%n],prev=points[(paper+n-1)%n];
      const [x,y]=point,dx=next[0]-x,dy=next[1]-y,vx=prev[0]-x,vy=prev[1]-y;
      const sign=Math.sign(dx*vy-dy*vx);
      const size=Math.min(46,.38*Math.min(Math.hypot(dx,dy),Math.hypot(vx,vy)));
      const scale=size/Math.hypot(dx,dy),u=dx*scale,v=dy*scale;
      const a=[x+u,y+v],b=[x-sign*v,y+sign*u],end=[a[0]-sign*v,a[1]+sign*u];
      polygon([point,a,end,b],'#ffce6dc7');
      line(point,b,orange,5);
      line(point,along(point,prev,Math.min(1,size*1.4/Math.hypot(vx,vy))),ink,3,'5 4');
      dot(point,6,orange,'white');
    }
    if(!checking&&!comparing&&paper<0)points.forEach((p,i)=>{
      const active=(vertices&&i===visited-1)||pick.vertex===i;
      if(active)dot(p,16,gold);
      dot(p,active?10:sides?5:7,active?orange:vertices&&i<visited?teal:ink,'white');
    });
    if(rotatable)rotate();

    // Move each dimension with its side, but keep the text horizontal.
    if(measured)points.forEach((a,i)=>{
      if(i>1&&!(sides&&i<visited)&&!comparing)return;
      const [x,y]=along(a,points[(i+1)%n],.5);
      const [nx,ny]=[[sin,-cos],[cos,sin],[-sin,cos],[-cos,-sin]][i];
      const offset=22+16*Math.abs(nx);
      lengthLabel([220+(x-220)*cos-(y-120)*sin+nx*offset,120+(x-220)*sin+(y-120)*cos+ny*offset],i%2?height:width);
    });
    const vertexName=first?'かど':'ちょう点';
    let guide=first?'かどの てんや、へんの せんを おして みよう。':'まっすぐな せんが「へん」。へんが つながる 点が「ちょう点」。おして みよう。';
    if(pick.guide)guide=pick.guide;
    else if(paper>=0)guide='黄色い 紙の すみが、両方の へんに ぴったり 合うと 直角だよ。つぎの かども ためそう。';
    else if(comparing)guide='同じ しるしは 同じ 長さ。となりの へんと むかいの へんを くらべよう。';
    else if(checking)guide=!hasRight?'しるしが つかないね。どの かども 紙の すみと ずれることを たしかめよう。':'紙の すみと ぴったり あう かどに、小さな しかくの しるしが つくよ。';
    else if(vertices)guide='オレンジの 点が '+vertexName+'。ひとつずつ かぞえよう。';
    else if(sides)guide=measured?'ひとまわり するまで、とおった へんの 長さを たそう。':'点と 点を つなぐ オレンジの せんが へんだよ。';
    else if(measured)guide='へんを おして 長さを くらべよう。ひとまわりで どれだけかな？';
    else if(kind==='equilateral'||kind==='isosceles')guide='同じ しるしの へんを 2つ おして、長さを くらべよう。';
    else if(q.grade===4)guide='向かい合う辺を2つおして、長さと平行なところをしらべよう。';
    const actions=[
      {label:vertexName+'を たどる',step:vertices?visited%n+1:1,selected:vertices},
      {label:'へんを たどる',step:n+(sides?visited%n:0)+1,selected:sides}
    ];
    if(!first&&rect)actions.push({label:'長さくらべ',step:2*n+1,selected:comparing});
    if(!first&&!measured&&rotatable)actions.push({label:paper<0?'紙の すみを あてる':'つぎの かど',step:2*n+3+(paper+1)%n,selected:paper>=0});
    if(!first&&rotatable)actions.push({label:'直角を さがす',step:2*n+2,selected:checking});
    const description=paper>=0?(paper+1)+'番目のかどに紙のすみを重ねた。'+(rect||kind==='rightTriangle'&&paper===1?'両方のへんに合う。':'片方だけが合う。'):comparing?(kind==='square'?'すべての へんに 1本の しるし。':'1本と 2本の しるしが こうごに ついた へん。'):
      checking?(!hasRight?'どの かどにも しるしが ない。':rect?'すべての かどに 四角の しるし。':'1つの かどに 四角の しるし。'):
      visited?(sides?'へん':vertexName)+'を '+visited+'つ たどったよ。':'まっすぐな せんで かこまれた かたち。';
    return {...result(measured?'まわりを たどろう':'かたちを しらべよう',guide,description,controls(actions)),
      targets:pick.targets,comparison:pick.comparison};
  }
""";
}
