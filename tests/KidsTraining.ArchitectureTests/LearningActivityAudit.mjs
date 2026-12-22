import assert from 'node:assert/strict';

const nodes = tree => Array.isArray(tree) ? tree.flatMap(nodes) :
  tree?.type ? [tree, ...nodes(tree.children)] : [];
const marks = (tree, attribute) => nodes(tree).filter(node => node.props[attribute] !== undefined);
const childrenOfType = (tree, tag) => nodes(tree).filter(node => node.type === tag);

export function auditLearningActivities(Component, observe, violated) {
  const check = (name, run) => {
    const app = new Component();
    app.props ||= {};
    app.state.settings = { ...app.defaultSettings(), preferSchoolGrade: true };
    const label = 'learning activities: ' + name;
    observe(label);
    try { run(app); } catch (error) { violated(label, error.message, error.stack); }
  };
  const profile = (app, grade) => {
    const p = app.ensureLearningProfile({ grade, name:'テスト', stars:0, xp:0, mastery:{} });
    app.setState({ profiles:[p], profileIdx:0, screen:'start' });
    return p;
  };
  const quiz = (app, q) => {
    app.setState({ screen:'quiz', ...app.freshQ(), session:{
      questions:[q], idx:0, rolePlan:['target','target','target','exit'], activeTargetTopic:q.unitId,
      targetAsked:2, targetIndependent:1, supportTopics:{},
    }});
    return app.renderVals();
  };
  const fromBank = (app, p, topic, match) => {
    const unit = app.curriculumCatalog().find(u=>u.grade===p.grade && u.topicId===topic);
    const item = unit.questions.find(match);
    assert.ok(item, unit.id);
    return app.genFor(unit.id, p, item.stage, item);
  };

  check('the actual lessons have finite, repeatable controls at all six grades', app => {
    const scienceGrades = new Set(), lessons = new Set();
    for (let grade = 1; grade <= 6; grade++) {
      const p = profile(app, grade), topics = new Set();
      const units = app.curriculumCatalog().filter(u => u.grade === grade);
      for (const unit of units) {
        const fixed = unit.questions.length > 0;
        const sample = fixed ? unit.questions : app.unitStages(unit).flatMap(stage=>Array(35).fill({stage}));
        for (const item of sample) {
          const q = app.genFor(unit.id,p,item.stage,fixed ? item : undefined);
          const initial = app.learningActivity(q,0);
          if (grade<=3 && q.topic==='shape') assert.ok(initial,q.prompt);
          if (grade<=3 && q.topic==='clock') assert.ok(initial?.launcher,q.prompt);
          if (!initial) continue;
          topics.add(q.topic);
          if (q.topic === 'rika') scienceGrades.add(grade);
          const key = [grade,initial.title,q.figureKind,q.diagram?.kind,q.subtype].join('|');
          if (!fixed && lessons.has(key)) continue;
          lessons.add(key);
          const before = structuredClone(q), pending = [0], visited = new Set(), drawings = new Set();
          while (pending.length) {
            const step = pending.pop();
            if (visited.has(step)) continue;
            assert.ok(Number.isInteger(step) && step>=0 && visited.size<128, q.prompt+' step '+step);
            visited.add(step);
            const model = app.learningActivity(q,step);
            assert.ok(model?.title && model.guide && model.visual, q.prompt);
            if (q.figureKind==='sphere') {
              const {cx,cy,r}=marks(model.visual,'data-ball')[0].props;
              assert.deepEqual([cx,cy,r],[220,120,90]);
            }
            assert.ok(model.actions.length && model.actions.every(a => a.label), q.prompt);
            if (model.visual.type === 'svg') assert.ok(model.visual.props['aria-label'], q.prompt);
            const svg = JSON.stringify(model.visual);
            assert.doesNotMatch(svg,/NaN|Infinity|undefined/,q.prompt);
            drawings.add(svg);
            for (const action of model.actions) if (!action.disabled) pending.push(action.step);
            if (model.slider && step===0) {
              assert.ok(model.slider.max>0 && model.slider.max<=100 && model.slider.label);
              for (let i=1; i<=model.slider.max; i++) pending.push(i);
            }
          }
          assert.ok(drawings.size > 1, 'unchanging activity: '+q.prompt);
          assert.deepEqual(app.learningActivity(q,0),initial);
          assert.deepEqual(q,before);
        }
      }
      assert.ok(topics.has('shape'), 'no geometry in grade '+grade);
      assert.ok(topics.has(grade<=3?'dokkai':'bun'), 'no reading in grade '+grade);
    }
    assert.deepEqual([...scienceGrades], [3,4,5,6]);
    assert.ok(lessons.size>=55, 'lesson variants: '+lessons.size);
  });

  check('count one piece at a time from the requested edge without submitting', app => {
    const p=profile(app,1),before=JSON.stringify(p);
    for(const direction of ['ひだり','みぎ'])for(let position=1;position<=8;position++){
      const q={grade:1,topic:'kazu',isOrder:true,oc:8,od:direction,op:position};
      for(let step=0;step<=position;step++){
        const model=app.learningActivity(q,step),cells=marks(model.visual,'data-counted');
        const ordered=direction==='みぎ'?cells.reverse():cells;
        assert.equal(ordered.length,8);
        assert.deepEqual(ordered.map(c=>c.props['data-counted']),ordered.map((_,i)=>i<step));
        assert.equal(ordered.findIndex(c=>c.props.fill==='#ffb64e'),position-1);
        assert.equal(model.actions[0].disabled,step===position);
        assert.equal(model.actions[1].disabled,step===0);
      }
    }
    const coins={grade:2,topic:'money',isMoney:true,moneyPieces:[100,100,10,10,10]};
    assert.match(app.learningActivity(coins,5).guide,/220えん と 10えん/);
    assert.doesNotMatch(app.learningActivity(coins,5).guide,/230/);
    const circles={grade:1,topic:'kazu',isCount:true,count:7};
    const dots=marks(app.learningActivity(circles,6).visual,'data-counted');
    assert.equal(dots.length,7);
    assert.equal(dots.filter(c=>c.props['data-counted']).length,6);
    assert.equal(dots[0].props.cx,dots[5].props.cx);
    assert.equal(app.state.screen,'start');
    assert.equal(JSON.stringify(p),before);
  });

  check('punctuation trials put the selected symbol in the sentence without submitting it', app => {
    const text = tree=>Array.isArray(tree)?tree.map(text).join(''):tree?.type?
      (tree.type==='rt'?'':text(tree.children)):String(tree??'');
    const kinds=new Set();
    for(const grade of [1,2,3]){
      const p=profile(app,grade);
      for(let i=0;i<200;i++){
        const q=app.genFor('japanese.g'+grade+'.bun',p,1+i%5);
        if(!q.punctuation&&q.subtype!=='particle-blank')continue;
        const {kind,mode}=q.punctuation||{kind:'particle',mode:'particle'};
        const [source,task]=q.prompt.split('\n');
        assert.ok(source&&task);
        assert.equal(q.choices.filter(c=>c===q.answer).length,1);
        if(mode==='name')assert.equal(q.answer,{stop:'まる（くてん）',comma:'てん（とうてん）',speech:'かぎかっこ'}[kind]);
        if(mode==='insert'){
          assert.equal(q.answer[0],kind==='stop'?'。':kind==='comma'?'、':source.startsWith('□')?'「':'」');
          assert.ok(q.explanation.endsWith(source.replace('□',q.answer[0])));
        }
        if(mode==='range')assert.equal(q.answer,'「'+source.split('　')[1]+'」と いった。');
        const key=mode==='insert'?q.answer[0]:mode;
        if(kinds.has(key))continue;
        kinds.add(key);
        const view=quiz(app,q);
        assert.equal(view.hasPracticePrompt,false);
        const initial=app.learningActivity(q,0);
        assert.ok(text(initial.visual).includes(source));
        assert.equal(text(app.promptRich(q)),source+task);
        for(const action of initial.actions){
          const tried=app.learningActivity(q,action.step),choice=q.choices[action.step-1];
          if(mode==='insert')assert.ok(text(tried.visual).includes(source.replace('□',choice[0])));
          if(mode==='particle')assert.ok(text(tried.visual).includes(source.replace('（　）',choice)));
          if(mode==='range'){
            assert.ok(text(tried.visual).includes(source));
            assert.equal(text(childrenOfType(tried.visual,'mark')),choice.match(/「(.+?)」/u)[1]);
          }
          if(mode==='name'&&action.step===1)assert.doesNotMatch(text(tried.visual),/[。、「」]/u);
        }
        assert.equal(app.state.choiceMiss,0);
        const wrong=q.choices.find(c=>c!==q.answer);
        app.submit(wrong);
        const first=app.renderVals().attemptNotice;
        app.submit(wrong);
        assert.notEqual(first.split('　')[0],app.renderVals().attemptNotice.split('　')[0]);
        app.submit(q.answer);
        assert.equal(app.state.lastResult.points,0.25);
      }
    }
    assert.deepEqual(kinds,new Set(['。','、','「','」','particle','name','range']));
  });

  check('quotation boundaries survive inner stops, commas and nested quotes', app => {
    const p=profile(app,5);
    const q=fromBank(app,p,'bun',item=>item.prompt.includes('校長先生は『'));
    const nested='母が「弟が『いま、いくよ。』といった。」と話した。朝のことだ。';
    const spans=app.readingPunctuation(nested);
    assert.equal(spans.quotes.length,1);
    assert.equal(spans.stops.length,2);
    assert.equal(spans.pauses.length,0);
    assert.equal(app.readingPunctuation('「まちがい。』'),null);
    for(const item of [q,{grade:2,topic:'dokkai',prompt:nested+'\nもんだい： だれが はなした？'}]){
      const first=app.learningActivity(item,0);
      const action=first.actions.find(a=>a.label.startsWith('かぎかっこ'));
      const quote=app.learningActivity(item,action.step);
      assert.equal(childrenOfType(quote.visual,'mark').length,1);
      assert.equal(first.actions.length,item.grade===2?4:3);
    }
  });

  check('parentheses explain the requested operation before evaluating the whole', app => {
    const p=profile(app,2);
    const kinds=new Set();
    for (let i=0;i<300;i++){
      const q=app.genFor('math.g2.order',p,[2,3,5][i%3]);
      if(q.subtype==='paren-story'){
        kinds.add('shopping');
        assert.match(q.explanation,/かっこ.*100/);
      }
      const m=q.prompt.match(/\((\d+) \+ (\d+)\)/);
      if(!m)continue;
      const inside=Number(m[1])+Number(m[2]);
      assert.ok(q.explanation.includes('（'+m[1]+' + '+m[2]+'） = '+inside+'。'));
      if(q.prompt.includes('さいしょに')){
        kinds.add('first');
        assert.equal(q.answer,m[1]+' + '+m[2]);
        assert.ok(q.explanation.includes('「'+q.answer+'」'));
      }else{
        kinds.add(q.prompt.startsWith('(')?'left':q.prompt.includes('−')?'subtract':'right');
        assert.ok(q.explanation.endsWith(' = '+q.answer+'。'));
      }
    }
    assert.deepEqual(kinds,new Set(['shopping','first','left','subtract','right']));
  });

  check('generated shape choices, marks and operations agree', app => {
    const answers = {
      'shape-right-angles':{triangle:'なし',rightTriangle:'1つ',square:'4つ',rectangle:'4つ'},
      'shape-side-lengths':{square:'4つとも 同じ',rectangle:'長い 2つと みじかい 2つ'},
      'shape-cut':{square:'直角三角形',rectangle:'直角三角形'},
      'triangle-lengths':{equilateral:'1しゅるい',isosceles:'2しゅるい'}
    };
    const covered = new Set();
    for (const grade of [2,3]) {
      const p = profile(app,grade);
      if (grade===2) {
        const early=Array.from({length:120},()=>app.genFor('math.g2.shape',p,2));
        const fold=early.find(q=>q.figureKind==='rightAngle');
        assert.equal(fold?.answer,'直角');
        for (const step of [0,1,2]) assert.equal(marks(app.shapeActivity(fold,step).visual,'data-right-angle').length,step===2?1:0);
      }
      for (let i=0; i<900; i++) {
        const q = app.genFor('math.g'+grade+'.shape',p,3);
        if (q.figureKind==='square' && q.answer==='正方形') assert.ok(!q.choices.includes('長方形'));
        if (!answers[q.subtype]) continue;
        const expected = answers[q.subtype][q.figureKind];
        assert.equal(q.answer,expected,q.prompt);
        assert.equal(q.choices.filter(choice=>choice===expected).length,1);
        const key = q.subtype + '/' + q.figureKind;
        if (covered.has(key)) continue;
        covered.add(key);
        if (q.subtype==='shape-right-angles') {
          const launcher=childrenOfType(quiz(app,q).learningActivity,'button')[0];
          launcher.props.onClick();
          const readings=childrenOfType(app.renderVals().learningActivity,'rt').map(rt=>rt.children[0]);
          assert.ok(['かみ','ちょうてん','ちょっかく'].every(reading=>readings.includes(reading)));
        }
        const initial = app.shapeDiagram(q,false), solved = app.shapeDiagram(q,true);
        assert.equal(marks(initial,'data-right-angle').length,0);
        if (q.subtype==='shape-cut') {
          assert.equal(q.turnDegrees,0);
          const parts = app.shapeActivity(q,2).visual;
          assert.equal(childrenOfType(parts,'polygon').length,2);
          for (const view of [parts,solved]) assert.equal(marks(view,'data-right-angle').length,2);
        }
        if (q.subtype==='shape-right-angles') assert.equal(marks(solved,'data-right-angle').length,parseInt(expected)||0);
        if (q.subtype==='triangle-lengths') assert.equal(marks(initial,'data-equal-side').length,q.figureKind==='equilateral'?3:2);
      }
    }
    for (const [name,kinds] of Object.entries(answers))
      for (const kind of Object.keys(kinds)) assert.ok(covered.has(name+'/'+kind),name+'/'+kind);
  });

  check('side and vertex questions point to the requested part and count it only in feedback', app => {
    const p=profile(app,2);
    const expected=new Map([
      ['この 三角形を かこむ まっすぐな 線の 1つを 何と いう？','へん'],
      ['この 四角形で、となりあう 2つの へんが つながる 点の 名前は？','ちょう点'],
      ['三角形の へんの 数は？','3'],['四角形の へんの 数は？','4本'],
      ['三角形の ちょう点の 数は？','3つ'],['四角形の ちょう点の 数は？','4']
    ]);
    for(let i=0;i<3200 && expected.size;i++){
      const q=app.genFor('math.g2.shape',p,3);
      if(!expected.has(q.prompt))continue;
      assert.equal(q.answer,expected.get(q.prompt));
      expected.delete(q.prompt);
      const counting=q.prompt.includes('数は'), side=counting?q.prompt.includes('へん'):q.answer==='へん';
      for(const turnDegrees of q.figureKind==='triangle'?[-20,0,20,90]:[0]){
        const question={...q,turnDegrees};
        const initial=app.problemDiagram(question,false), solved=app.problemDiagram(question,true);
        const points=childrenOfType(initial,'polygon')[0].props.points;
        assert.equal(childrenOfType(solved,'polygon')[0].props.points,points);
        const vertices=points.split(' ').map(pair=>pair.split(',').map(Number));
        const labels=childrenOfType(solved,'text');
        assert.equal(childrenOfType(initial,'text').length,0);
        assert.deepEqual(labels.map(n=>String(n.children[0])),counting?vertices.map((_,j)=>String(j+1)):[q.answer],q.prompt);
        assert.ok(solved.props['aria-label'].includes(side?'へん':'ちょう点'));
        for(const view of [initial,solved]){
          const segments=marks(view,'data-highlight-side');
          assert.equal(segments.length,!side?0:!counting?1:view===solved?vertices.length:0);
          for(const {props} of segments){
            const j=props['data-highlight-side'];
            assert.equal(props.d,'M'+vertices[j]+' L'+vertices[(j+1)%vertices.length]);
          }
          if(!counting&&!side){
            const target=marks(view,'data-highlight-vertex');
            assert.equal(target.length,1);
            const {cx,cy}=target[0].props;
            assert.deepEqual([cx,cy],vertices[target[0].props['data-highlight-vertex']]);
          }
        }
        labels.forEach(({props},j)=>{
          if(turnDegrees)assert.equal(props.transform,'rotate('+(-turnDegrees)+' '+props.x+' '+props.y+')');
          if(!counting)return;
          const [x,y]=vertices[j],[u,v]=vertices[(j+1)%vertices.length];
          assert.deepEqual([props.x,props.y],side?[(x+u)/2,(y+v)/2]:[x,y]);
        });
      }
    }
    assert.deepEqual([...expected.keys()],[]);
  });

  check('right angles and equal sides follow the vertices at all rotations', app => {
    for (const [kind,sides,right] of [['triangle',3,0],['rightTriangle',3,1],['rectangle',4,4],['square',4,4]]) {
      for (const turnDegrees of [-20,0,20,90]) {
        const q = {grade:2,topic:'shape',figureKind:kind,turnDegrees};
        const initial = app.shapeDiagram(q,false), worked = app.shapeDiagram(q,true);
        assert.equal(marks(initial,'data-right-angle').length,0);
        assert.equal(marks(worked,'data-right-angle').length,right);
        for (const view of [initial,worked]) {
          assert.equal(marks(view,'data-turn-degrees')[0]?.props['data-turn-degrees'] || 0,turnDegrees);
        }
        const points = childrenOfType(worked,'polygon')[0].props.points.split(' ').map(p=>p.split(',').map(Number));
        assert.equal(points.length,sides);
        const vectors = points.map(([x,y],i)=>[points[(i+1)%sides][0]-x,points[(i+1)%sides][1]-y]);
        const lengths = vectors.map(([x,y])=>Math.hypot(x,y));
        assert.equal(new Set(lengths).size,kind==='square'?1:kind==='rectangle'?2:3);
        for (const angle of marks(worked,'data-right-angle')) {
          const i = angle.props['data-right-angle'];
          const [x,y] = vectors[i], [u,v] = vectors[(i+sides-1)%sides];
          assert.equal(Math.abs(x*u+y*v),0);
        }
        if (sides===4) {
          const ticks = marks(worked,'data-equal-side').map(mark=>mark.props.d);
          assert.equal(ticks.length,4);
          assert.equal(ticks[0],ticks[2]);
          assert.equal(ticks[1],ticks[3]);
          assert.equal(new Set(ticks).size,kind==='square'?1:2);
        }
        const start = app.shapeActivity(q,0);
        assert.equal(marks(start.visual,'data-turn-degrees')[0].props['data-turn-degrees'],turnDegrees);
        assert.ok(start.actions.some(a=>a.label==='直角を さがす'));
        let paper=start;
        for (let i=0; i<sides; i++) {
          const action=paper.actions.find(a=>a.label===(i?'つぎの かど':'紙の すみを あてる'));
          paper=app.shapeActivity(q,action.step);
          const [x,y]=vectors[i], [u,v]=vectors[(i+sides-1)%sides];
          assert.equal(paper.visual.props['aria-label'].includes('両方'),x*u+y*v===0);
          const card=childrenOfType(paper.visual,'polygon')[1];
          const rad=turnDegrees*Math.PI/180;
          for (const pair of card.props.points.split(' ')) {
            const [px,py]=pair.split(',').map(Number);
            const dx=(px-220)*Math.cos(rad)-(py-120)*Math.sin(rad);
            const dy=(px-220)*Math.sin(rad)+(py-120)*Math.cos(rad);
            assert.ok(Math.abs(dx)<=217 && Math.abs(dy)<=117,kind+' clipped paper at '+turnDegrees+'° '+dy);
          }
        }
        const pending = [0], visited = new Set(), angles = new Set();
        let maxSides=0;
        while (pending.length) {
          const step=pending.pop();
          if (visited.has(step)) continue;
          visited.add(step);
          assert.ok(visited.size<80);
          const model = app.shapeActivity(q,step);
          for (const node of marks(model.visual,'data-right-angle')) angles.add(node.props['data-right-angle']);
          maxSides=Math.max(maxSides,marks(model.visual,'data-equal-side').length);
          for (const action of model.actions) if (!action.disabled) pending.push(action.step);
        }
        assert.ok(start.actions.length>=3);
        assert.equal(angles.size,right,kind);
        if (sides===4) assert.equal(maxSides,4,kind);
      }
    }
  });

  check('cookie decorations follow the rotated edges and corners exactly once', app => {
    profile(app,2);
    const view=()=>app.renderVals().learningActivity;
    const buttons=()=>nodes(view()).filter(el=>el.props.className==='kt-shape-target');
    const action=label=>childrenOfType(view(),'button').find(el=>el.children.includes(label)).props.onClick;
    for(const [figureKind,partTask,n] of [['triangle','count-sides',3],['rectangle','count-vertices',4]]){
      const q={grade:2,topic:'shape',figureKind,partTask,turnDegrees:20,unitId:'math.g2.shape',
        mode:'choices',prompt:'かざろう',answer:String(n),choices:['2','3','4','5']};
      quiz(app,q);
      action('クッキーゲーム')();
      const regions=app.shapeActivity(q,0).targets;
      const before=structuredClone(app.state.session);
      const first=partTask==='count-sides'?0:n;
      const tap=i=>buttons()[i].props.onClick();
      tap(n-first);
      assert.ok(buttons().every(el=>!el.props['aria-pressed']));
      for(const start of [first,n-first]){
        for(let i=start;i<start+n;i++){
          tap(i);
          tap(i);
          const target=regions[i],props=buttons()[i].props;
          assert.ok(props['aria-pressed']);
          if(target.b){
            const mark=marks(view(),'data-icing').find(el=>el.props['data-icing']===i).props;
            assert.deepEqual([mark.x1,mark.y1,mark.x2,mark.y2],[...target.a,...target.b]);
          }else{
            const mark=marks(view(),'data-chip').find(el=>el.props['data-chip']===i-n).props;
            assert.deepEqual([mark.cx,mark.cy],target.a);
          }
        }
      }
      assert.equal(marks(view(),'data-cookie')[0].props['data-cookie'],'done');
      assert.equal(marks(view(),'data-chip').length,n);
      assert.equal(marks(view(),'data-icing').length,n);
      action('はじめから')();
      assert.ok(buttons().every(el=>!el.props['aria-pressed']));
      action('もんだいに もどる')({currentTarget:{closest:()=>null}});
      assert.deepEqual(app.state.session,before);
      assert.equal(app.state.screen,'quiz');
      action('うごかしてみる')();
      assert.equal(buttons().length,2*n);
      assert.equal(marks(view(),'data-cookie').length,0);
    }
  });

  check('opening and closing does not submit, lose input, change progress or leak into placement', app => {
    const p = profile(app,1);
    const q = {topic:'add',grade:1,unitId:'math.g1.add',mode:'num',n1:8,n2:5,prompt:'8 + 5',answer:'13',difficulty:2};
    quiz(app,q);
    app.setState({input:'1'});
    const activity = () => app.renderVals().learningActivity;
    const trigger = () => childrenOfType(activity(),'button')[0];
    const dialog = () => childrenOfType(activity(),'dialog')[0];
    const checkpoint = () => ({...app.checkpointState(),savedAt:0});
    const progress = structuredClone(p.unitStats), before = structuredClone(checkpoint());
    trigger().props.onClick();
    assert.equal(app.state.learningTool.step,0);
    const advance = () => childrenOfType(dialog(),'button')[1].props.onClick;
    const stale=advance();
    stale();
    stale();
    assert.equal(app.state.learningTool.step,1);
    advance()();
    assert.equal(app.state.learningTool.step,2);
    assert.match(childrenOfType(dialog(),'button')[1].children[0],/まとめる/);
    advance()();
    assert.equal(app.state.learningTool.step,3);
    assert.deepEqual(checkpoint(),before);
    assert.deepEqual(p.unitStats,progress);
    const reset=childrenOfType(dialog(),'button').find(b=>b.children[0]==='はじめから');
    reset.props.onClick();
    assert.equal(app.state.learningTool.step,0);
    const old=advance();
    dialog().props.onCancel({currentTarget:{closest:()=>null}});
    old();
    assert.equal(app.state.learningTool,null);
    assert.equal(app.state.input,'1');
    assert.equal(app.state.screen,'quiz');
    assert.equal(app.state.numMiss,0);
    const launcher=trigger();
    app.setState({screen:'calib',setupGrade:1,calib:{items:app.buildCalib(),idx:0,results:{}}});
    launcher.props.onClick();
    assert.equal(activity(),null);
    assert.equal(app.state.learningTool,null);
  });

  check('incorrect choices guide the next attempt and the original scoring still applies', app => {
    const p = profile(app,4);
    const q=fromBank(app,p,'shape',item=>item.diagram?.kind==='area' && item.answer==='48cm²');
    for (const [answer,cue] of [['28cm²',/まわり/],['14cm²',/たてと横/]]) {
      quiz(app,q);
      app.submit(answer);
      const first=app.renderVals();
      assert.match(first.attemptNotice,cue);
      assert.ok(childrenOfType(first.attemptNoticeRich,'ruby').length>0);
      assert.ok(!first.attemptNotice.includes(q.answer));
      app.submit(answer);
      assert.match(app.renderVals().attemptNotice,/かけて/);
      app.submit(q.answer);
      assert.equal(app.state.lastResult.points,0.25);
      assert.equal(app.state.screen,'feedback');
      assert.equal(app.renderVals().learningActivity,null);
    }
    const trapezoid=fromBank(app,profile(app,5),'shape',item=>item.prompt.includes('上底'));
    quiz(app,trapezoid);
    assert.ok(trapezoid.choices.includes('60cm²'));
    app.submit('60cm²');
    assert.match(app.renderVals().attemptNotice,/2つ合わせ/);
    assert.match(app.numberRetryHint({topic:'sub',grade:2,a:22,b:14,answer:'8',prompt:'22 − 14'},'12',2),/一のくらい/);
    assert.match(app.numberRetryHint({topic:'add',grade:1,n1:8,n2:5,answer:'13',prompt:'8 + 5'},'3',1),/ふえる/);
    assert.match(app.choiceRetryHint({topic:'shape',grade:2,figureKind:'rightTriangle'},'円',1),/直角/);
    assert.match(app.choiceRetryHint({topic:'shape',grade:2,figureKind:'square'},'円',2),/長さ/);
    assert.equal(app.choiceRetryHint({topic:'shape',grade:7,figureKind:'square'},'円',1),'');
  });
}
