namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Both views draw from the numbers and geometry stored on the question.
    // Only the worked example adds the construction, result or counted interval.
    private const string LearningDiagramScript = HighMathIllustrationScript + "\n" + EarlyMathDiagramScript + "\n" +
        MultiplicationDiagramScript + "\n" + UnitDiagramScript + "\n" + ScienceDiagramScript + "\n" +
        AppliedDiagramScript + "\n" + GeometryDiagramScript + "\n" + LanguageDiagramScript + "\n" + SocialDiagramScript + "\n" +
        HistorySceneScript + "\n" + HistoryCatalogScript + "\n" + HistoryLandscapeScript + "\n" +
        HistoryDressScript + "\n" + HistoryObjectsScript + "\n" +
        LongReadingSceneScript + "\n" + PrimaryActionSceneScript + "\n" + PassageActionScript + "\n" +
        PassageDiagramScript + "\n" + ReadingSceneCatalogScript + "\n" + ReadingSceneScript + "\n" + ReadingSettingScript + "\n" +
        ReadingCharacterScript + "\n" + ReadingAnimalScript + "\n" + ReadingNatureScript + "\n" +
        ReadingBuildingScript + "\n" + ReadingPropScript + "\n" +
        WorkedPartsScript + "\n" + StoryDiagramScript + "\n" + RegroupScript + "\n" +
        ScienceObservationScript + "\n" + SocialSourceScript + "\n" + IndustryFlowScript + "\n" +
        DialogueSceneScript + "\n" + EnglishSceneScript + "\n" + """
  problemDiagram(q,worked){
    if(q.longReading)return this.longReadingScene(q,worked);
    if(q.reading?.scene)return this.passageDiagram(q,worked);
    if(worked&&(q.diagram||q.topic==='shape'||q.topic==='frac'||q.topic==='kazu')){
      const parts=this.workedPartsDiagram(q);
      if(parts)return parts;
    }
    if(q.topic==='story'){
      const story=this.storyDiagram(q,worked);
      if(story)return story;
    }
    if(q.topic==='add'||q.topic==='sub'||q.topic==='money'||q.isMoney){
      const regroup=this.regroupDiagram(q,worked);
      if(regroup)return regroup;
    }
    if(q.topic==='mul'){
      const facts=q.subtype==='kuku-same-product'?(worked?q.answer:''):q.prompt;
      const pair=/^([1-9]) × ([1-9])(?: |$)/.exec(facts);
      return this.multiplicationDiagram(q.a||Number(pair?.[1]),q.b||Number(pair?.[2]),worked,
        q.prompt?.includes('りんご')?'りんご':'いちご');
    }
    if(q.skill==='multiply-expression'){
      const pair=/(\d+)こずつ、(\d+)さら分/.exec(q.prompt);
      if(pair)return this.multiplicationDiagram(+pair[1],+pair[2],worked,'');
    }
    if(worked&&q.isGroups&&q.prompt.startsWith('1さらに'))return this.multiplicationDiagram(q.groupSize,q.groupCount,true);
    if(q.interval)return this.intervalDiagram(q,worked);
    if(q.topic==='clock'&&!q.isClock)return this.timeUnitDiagram(q,worked);
    if(q.visual)return this.earlyMathDiagram(q,worked);
    if(q.diagram)return this.upperMathDiagram(q,worked);
    if(q.figureKind)return worked||q.isShape?this.shapeDiagram(q,worked):null;
    if(q.topic==='measure'&&!q.isMeasure)return this.unitDiagram(q,worked);
    if(['goi','bun','dokkai'].includes(q.topic)&&!q.figure&&q.prompt)
      return this.dialogueSceneDiagram(q,worked)||this.languageDiagram(q,worked);
    if(q.topic==='eigo'&&!q.figure)return this.englishSceneDiagram(q,worked)||this.appliedDiagram(q,worked);
    if(!q.skill||q.figure)return null;
    if(q.topic==='rika')return this.scienceObservationDiagram(q,worked)||this.scienceDiagram(q,worked);
    if(q.topic==='shakai')return this.socialSourceDiagram(q,worked)||this.industryFlowDiagram(q,worked)||
      this.socialDiagram(q,worked)||this.appliedDiagram(q,worked);
    if(q.topic==='shape'||['quadratic-rectangle','square-area-expression','quadratic-maximum-model'].includes(q.skill))return this.geometryDiagram(q,worked);
    if(['chart','gijutsu','sougou'].includes(q.topic))return this.appliedDiagram(q,worked);
    return null;
  }
  workedDiagram(q){
    if(q.isClock)return this.clockDiagram(q,true);
    if(q.figure&&q.grade>=4)return this.dataFigureView(q.figure);
    if(q.grade>=10){
      const illustration=this.highMathIllustration(q);
      if(illustration)return illustration;
    }
    return this.problemDiagram(q,true);
  }

  sceneShapes(){
    const h=React.createElement;
    const path=(d,fill='none',stroke='none',strokeWidth=2.8)=>h('path',{d,fill,stroke,strokeWidth});
    const dot=(cx,cy,r,fill,stroke='none',strokeWidth=2.5)=>h('circle',{cx,cy,r,fill,stroke,strokeWidth});
    const oval=(cx,cy,rx,ry,fill,stroke='none',strokeWidth=2.5)=>h('ellipse',{cx,cy,rx,ry,fill,stroke,strokeWidth});
    const rect=(x,y,width,height,fill,stroke='none',strokeWidth=2,rx=2)=>h('rect',{x,y,width,height,fill,stroke,strokeWidth,rx});
    const text=(x,y,value,fill,fontSize)=>h('text',{x,y,fill,fontSize,fontWeight:800,textAnchor:'middle'},value);
    return {h,path,dot,oval,rect,text};
  }

  diagramCanvas(kind){
    const parts=[],ink='#203e5b',blue='#246195',teal='#086d66',orange='#ac421c';
    const put=(tag,props,...children)=>parts.push(React.createElement(tag,props,...children));
    const line=(x1,y1,x2,y2,stroke=ink,strokeWidth=2)=>put('line',{x1,y1,x2,y2,stroke,strokeWidth});
    const box=(x,y,width,height,fill,stroke=ink,rx=0)=>put('rect',{x,y,width,height,fill,stroke,rx,strokeWidth:2});
    const label=(x,y,value,fill=ink,fontSize=21)=>put('text',{x,y,fill,fontSize,fontWeight:900,textAnchor:'middle'},value);
    const draw=(height,description)=>React.createElement('svg',{viewBox:'0 0 360 '+height,'data-diagram':kind,
      role:'img','aria-label':description,focusable:'false',strokeLinejoin:'round'},...parts);
    const flow=(steps,description)=>{
      const width=354/steps.length;
      for(const [i,step] of steps.entries()){
        const x=3+width*(i+.5),last=i===steps.length-1;
        box(x-width/2+11,8,width-22,78,last?'#d8f7eb':'#e2f0ff',last?teal:blue,10);
        const rows=step.split('|');
        for(const [j,row] of rows.entries()){
          const size=Math.min(rows.length===1?21:19,Math.floor((width-30)/Math.max(1,[...row].length)));
          label(x,rows.length===1?54:38+30*j,row,last?teal:ink,size);
        }
        if(!last){
          const a=x+width/2;
          put('path',{d:'M'+(a-7)+' 47h13m-6 -7l7 7 -7 7',fill:'none',stroke:orange,strokeWidth:3});
        }
      }
      return draw(94,description||steps.join(' → ').replaceAll('|',' '));
    };
    const bars=(rows,unit,description)=>{
      const max=Math.max(...rows.map(r=>r[1]));
      if(!rows.length||rows.length>5||!max||!rows.every(([name,n])=>name&&Number.isFinite(n)&&n>=0))return null;
      for(const [i,[name,n]] of rows.entries()){
        const y=9+42*i;
        label(45,y+20,name,ink,name.length>4?15:17);
        box(92,y,168*n/max,27,i%2?'#9de4d3':'#a7d9fc',i%2?teal:blue);
        label(308,y+20,n+unit,ink,17);
      }
      line(92,4,92,rows.length*42,ink);
      return draw(rows.length*42+6,description||rows.map(([name,n])=>name+' '+n+unit).join('、'));
    };
    return {put,line,box,label,draw,flow,bars,ink,blue,teal,orange};
  }

  clockHandDescription(q){
    const hour=Number(q.h),minute=Number(q.m);
    const mark=Math.floor(minute/5)||12,offset=minute%5;
    return '短い針は '+hour+(minute?' と '+(hour%12+1)+' の間':'')+'、長い針は '+mark+(offset?' から右回りに '+offset+' 目盛り進んだ位置':'')+' を指しています。';
  }
  clockDiagram(q,worked,transform){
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
    return e(transform?'g':'svg',transform?{transform}:{viewBox:'-120 -120 240 240','aria-hidden':true,focusable:'false'},
      e('circle',{r:113,fill:'#fffefa',stroke:blue,strokeWidth:8}),...marks,
      hand('minute',q.m*6,63,6,red),
      e('path',{d:'M-4 -92 L0 -102 L4 -92 Z',fill:red,transform:'rotate('+q.m*6+')'}),
      hand('hour',q.h%12*30+q.m/2,42,10,ink),
      e('circle',{r:7,fill:'#fff',stroke:ink,strokeWidth:4}));
  }

  timeUnitDiagram(q,worked){
    const {h,m,delta,total,unit}=q.visual||{};
    const {put,box,line,label,draw,ink,blue,teal,orange}=this.diagramCanvas(q.subtype||(delta?'minutes-after':'time-units'));
    const description=q.prompt+(worked?' '+q.answer:'');
    if(delta){
      const forward=delta>0,duration=Math.abs(delta)===60?'1時間':Math.abs(delta)+'分';
      const start=forward?70:290,end=360-start,tip=forward?211:149;
      put('g',{},this.clockDiagram({h,m},false,'translate('+start+' 75) scale(.55)'));
      if(worked){
        const t=h*60+m+delta;
        put('g',{},this.clockDiagram({h:Math.floor(t/60),m:t%60},false,'translate('+end+' 75) scale(.55)'));
      }else{
        put('circle',{cx:end,cy:75,r:61,stroke:teal,strokeWidth:3,strokeDasharray:'6 4',fill:'#e0f7ef'});
        label(end,87,'？',teal,36);
      }
      label(180,49,duration,orange,18);
      label(180,112,forward?'あと':'まえ',orange,18);
      line(149,75,211,75,orange,4);
      for(const y of [65,85])line(tip,75,tip+(forward?-12:12),y,orange,4);
      label(start,162,h+'時'+m+'分',blue,19);
      label(end,162,worked?q.answer:'何時何分',teal,19);
      return draw(172,description);
    }
    // The full bars have equal lengths, including the unfilled tail.
    const day=q.prompt==='1日 は 何時間？'||q.prompt==='ごぜん は 何時間？';
    const full=/^([12])(時間|分) は 何(分|秒)？$/.exec(q.prompt);
    if(!day&&!full&&!total)return null;
    const n=day?(q.prompt.startsWith('1日')?24:12):total||Number(full[1])*60;
    const per=day?12:60,step=day?1:10,small=day?'時間':unit||full[3],cols=per/step;
    const rows=Math.ceil(n/per),height=rows*27+67;
    for(let row=0;row<rows;row++){
      const y=7+row*27;
      box(62,y,282,21,'#fff7e5');
      const amount=Math.min(per,n-row*per);
      box(62,y,282*amount/per,21,row%2?'#ffdc9d':'#a7e7dd',ink);
      for(let i=1;i<cols;i++)line(62+i*282/cols,y,62+i*282/cols,y+21,ink,1.5);
      if(day||amount===per)label(31,y+16,day?(row?'ごご':'ごぜん'):small==='分'?'1時間':'1分',blue,16);
    }
    label(180,height-35,'1ます '+step+small,blue,17);
    label(180,height-9,worked?q.prompt.split(' は')[0]+' ＝ '+q.answer:q.prompt,teal,19);
    return draw(height,description+' 1ます '+step+small+'。');
  }

  intervalDiagram(q,worked){
    const {hour,start,end}=q.interval,hours=q.subtype==='elapsed-hours',same=q.subtype==='elapsed-minutes';
    const e=React.createElement,blue='#246195',red='#b44722',before=(hours?12:60)-start;
    const middle=46+268*before/(before+end),unit=hours?'時間':'分';
    const time=(h,m)=>h+':'+String(m).padStart(2,'0');
    const label=(x,y,value,fill)=>e('text',{x,y,fill,fontSize:20,fontWeight:900,textAnchor:'middle'},value);
    const parts=[label(54,24,hours?'午前'+start+'時':time(hour,start),blue),
      label(306,24,hours?'午後'+end+'時':time(same?hour:hour+1,end),same?blue:red),
      e('path',{d:'M46 76 H314',stroke:blue,strokeWidth:8})];
    if(same){
      for(let m=start+5;m<end;m+=5){
        const x=46+268*(m-start)/(end-start);
        parts.push(e('path',{d:'M'+x+' 64 V88',stroke:blue,strokeWidth:3}));
      }
      parts.push(label(180,55,worked?q.answer:'？分',blue));
    }else{
      parts.push(e('path',{d:'M'+middle+' 76 H314',stroke:red,strokeWidth:8}),
        label((46+middle)/2,56,(worked?before:'？')+unit,blue),
        label((314+middle)/2,56,(worked?end:'？')+unit,red),
        label(middle,113,hours?'正午':time(hour+1,0),'#214e70'));
    }
    for(const cx of same?[46,314]:[46,middle,314])
      parts.push(e('circle',{cx,cy:76,r:8,fill:'#fff',stroke:'#214e70',strokeWidth:4}));
    return e('svg',{viewBox:'0 0 360 '+(same?100:124),'data-diagram':q.subtype,role:'img',
      'aria-label':q.prompt+(worked?' '+q.answer:''),focusable:'false'},...parts);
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
    const turn=!q.sides&&q.subtype!=='shape-cut'&&q.subtype!=='rect-perimeter'&&
      ['square','rectangle','rightTriangle','triangle'].includes(kind)&&[-20,20,90].includes(q.turnDegrees)?q.turnDegrees:0;
    const drawPolygon=description=>{
      if(!turn)return draw(description);
      // Use the same fit for the quiz and feedback, including room for any numbered vertices.
      const radians=turn*Math.PI/180,cos=Math.cos(radians),sin=Math.sin(radians);
      const xs=points.map(([x,y])=>x*cos-y*sin),ys=points.map(([x,y])=>x*sin+y*cos);
      const mid=v=>(Math.min(...v)+Math.max(...v))/2,span=v=>Math.max(...v)-Math.min(...v);
      const pad=q.partTask==='count-vertices'?16:12;
      const zoom=Math.min(1,(280-2*pad)/span(xs),(172-2*pad)/span(ys));
      const transform='translate(140 86) scale('+zoom+') translate('+(-mid(xs))+' '+(-mid(ys))+') rotate('+turn+')';
      return draw(description,[e('g',{transform,'data-turn-degrees':turn},...parts)]);
    };
    if(['name-side','name-vertex','count-sides','count-vertices'].includes(q.partTask)){
      const caption=(x,y,value,fill)=>put('text',{x,y,fill,fontWeight:900,fontSize:20,textAnchor:'middle',
        dominantBaseline:'central',transform:turn?'rotate('+(-turn)+' '+x+' '+y+')':undefined},value);
      const edge=i=>line('M'+points[i]+' L'+points[(i+1)%points.length],red,7,{'data-highlight-side':i});
      if(q.partTask==='name-side'){
        edge(1);
        dot(...points[1],blue);
        dot(...points[2],blue);
        if(worked){
          const cx=(points[1][0]+points[2][0])/2,cy=points[1][1];
          line('M'+cx+' '+cy+' V'+(cy-17),red,3);
          caption(cx,cy-46,'へん','#9c351c');
        }
        return drawPolygon(worked?'青い 点と 点を むすぶ 赤い 線が へん。':'三角形の まっすぐな 線の 1つを 赤く ふとく したよ。');
      }
      if(q.partTask==='name-vertex'){
        const [cx,cy]=points[0];
        if(worked){
          points.slice(1).forEach(p=>dot(...p,blue));
          line('M'+points[0]+' L122 68',blue,3);
          caption(138,86,'ちょう点',blue);
        }
        put('circle',{cx,cy,r:10,fill:blue,stroke:'#fff',strokeWidth:2,'data-highlight-vertex':0});
        return drawPolygon(worked?'へんと へんが つながる 青い 点が ちょう点。':'四角形で 2本の 線が つながる ところに 青い 点を つけたよ。');
      }
      if(!worked)return drawPolygon('ふちを たどると、'+'まっすぐ すすんで まがる、'.repeat(points.length-1)+'まっすぐ すすんで はじめの 点に もどる 形。');
      const sides=q.partTask==='count-sides',color=sides?red:blue;
      if(sides)points.forEach((_,i)=>edge(i));
      points.forEach(([x,y],i)=>{
        const [u,v]=points[(i+1)%points.length];
        const cx=sides?(x+u)/2:x,cy=sides?(y+v)/2:y;
        put('circle',{cx,cy,r:14,fill:color,stroke:'#fff',strokeWidth:2});
        caption(cx,cy,i+1,'#fff');
      });
      return drawPolygon((sides?'へん':'ちょう点')+'を じゅんに かぞえると、'+points.length+(sides?'本。':'つ。'));
    }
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
    return drawPolygon(description);
  }
""";
}
