import assert from 'node:assert/strict';

// Use the same generated quiz as the Windows WebView. The bridge is in memory:
// neither this fixture nor the runtime export needs credentials or network access.
export function auditAiHints(runtime) {
  const prefix='kidsTraining.hint:',sent=[],listeners=new Set(),apps=[];
  const original=Object.getOwnPropertyDescriptor(globalThis,'window'),random=Math.random;
  const bridge={
    // A completed item can also publish a local history snapshot to the host.
    postMessage:message=>{if(message.startsWith(prefix))sent.push(message);},
    addEventListener:(name,callback)=>listeners.add(callback),
    removeEventListener:(name,callback)=>listeners.delete(callback)
  };
  const emit=data=>{for(const fn of listeners)fn({data:prefix+JSON.stringify(data)});};
  const notice='うしろの − 4 を かくそう。あめが 12こ。4こ たべたら いくつ のこるかな？';
  const step='のこった あめから もう 4こ ひくよ。○を 12こ かいて、4こずつ 2かい けして みよう。';
  const reply={id:1,status:'ok',notice,step};
  const elements=node=>node?.children?[node,...node.children.flatMap(elements)]:[];
  const ui=app=>app.renderVals().aiHint;
  const button=(app,label)=>elements(ui(app)).find(n=>n.type==='button'&&n.children[0]===label);
  const open=app=>button(app,'💡 AI ヒント');
  const close=app=>button(app,'もんだいに もどる').props.onClick({currentTarget:{closest:()=>null}});
  function lesson(unit=false) {
    const app=new runtime.constructor();
    apps.push(app);
    app.props={};
    app.sfx=()=>{};
    app.scheduleAutoAdvance=()=>{};
    const p=app.ensureLearningProfile({name:'private learner',grade:2,stars:0,xp:0,mastery:{}});
    app.setState({profiles:[p],profileIdx:0,screen:'start',muted:false,
      settings:{...app.defaultSettings(),schoolGrade:2,preferSchoolGrade:true}});
    const item=app.curriculumUnit('math.g2.sub');
    const q={...app.genFor(item.id,p,2),mode:'num',prompt:'12 - 4 - 4',answer:'4',sessionRole:'mixed'};
    if(unit)app.beginUnitSet(item,2,[q]);
    else{
      const session=app.buildSession(p,1);
      session.questions[0]=q;
      session.rolePlan[0]='mixed';
      app.setState({...app.freshQ(),screen:'quiz',session});
    }
    app.setIntroLesson(app.cur(),false);
    return app;
  }
  try{
    let seed=134;
    Math.random=()=>(seed=Math.imul(seed,16807)>>>0)/2**32;
    globalThis.window={chrome:{webview:bridge},__kidsTrainingHost:{aiHints:false}};
    const a=lesson();
    assert.equal(ui(a),null,'No tutor without the parent setting');
    a.checkNumeric('99');
    assert.equal(ui(a),null,'no key');
    window.__kidsTrainingHost.aiHints=true;
    const launch=open(a);
    assert.equal(launch.type,'button','first error must offer help');
    assert.equal(sent.length,0,'the button alone must never spend tokens');
    launch.props.onClick();
    launch.props.onClick();
    assert.equal(sent.length,1,'one request for a double-click');
    assert.deepEqual(JSON.parse(sent[0].slice(prefix.length)),{Id:1,Grade:2,Prompt:'12 - 4 - 4'});
    emit({...reply,id:4});
    assert.equal(a._aiHint.status,'waiting');
    emit(reply);
    assert.equal(listeners.size,0);
    assert.equal(a.state.usedAiHint,true);
    assert.ok(JSON.stringify(ui(a)).includes(notice)&&!JSON.stringify(ui(a)).includes(step));
    let spoken;
    a.drillSpeak=text=>{spoken=text;return true;};
    button(a,'🔊 きく').props.onClick();
    assert.ok(spoken.includes('あめ'));
    button(a,'もうひとつ みる').props.onClick();
    assert.ok(JSON.stringify(ui(a)).includes(step));
    close(a);
    open(a).props.onClick();
    assert.equal(sent.length,1,'reopening and second step are local');
    close(a);
    const saved=a.checkpointState();
    assert.equal(saved.usedAiHint,true);
    assert.ok(!JSON.stringify(saved).includes(notice),'AI output must not be persisted');
    assert.ok(!a.usableAiHint(a.cur(),{notice:'こたえは ４ だよ',step}));
    assert.ok(!a.usableAiHint(a.cur(),{notice:'４',step}));
    assert.ok(!a.usableAiHint({answer:'15',prompt:'8 + 7'},{notice:'１５こだよ',step}));
    assert.equal(a.freshQ().usedAiHint,false);

    for(const unit of [false,true]){
      const b=lesson(unit);
      window.__kidsTrainingHost.voiceQuestions=false;
      b.syncAnswerTiming(true,false,0);
      assert.ok(button(b,'せんせいと とく'),'Tutor available on the unanswered question');
      assert.equal(open(b).type,'button','The first unanswered question offers a hint');
      assert.equal(button(b,'🎤 しつもん'),undefined);
      assert.ok(!b._aiAlarm,'The hint needs no timer without voice questions');
      assert.equal(b.state.usedAiHint,false);
      assert.equal(sent.length,unit?2:1,'Rendering must not request a hint');
      open(b).props.onClick();
      assert.equal(sent.length,unit?3:2);
      assert.equal(b.state.usedAiHint,false,'No hint has been shown yet');
      emit(reply);
      assert.equal(b.state.usedAiHint,true);
      close(b);
      b.checkNumeric('4');
      assert.equal(b.state.lastResult.helped,true);
      assert.equal(b.state.lastResult.perfect,false);
      assert.equal(b.state.lastResult.points,1);
      b.syncAnswerTiming();
      assert.equal(b._aiHint,null);
      assert.equal(ui(b),null,'Feedback has no hint button');

      window.__kidsTrainingHost.voiceQuestions=true;
      const mic=lesson(unit);
      // This checks the microphone alone. The timed hint has its own clock,
      // which LearningEdgeAudit covers.
      mic.syncStall=()=>{};
      mic.syncAnswerTiming(true,false,0);
      const alarm=mic._aiAlarm;
      assert.ok(alarm);
      assert.ok(open(mic));
      assert.equal(button(mic,'🎤 しつもん'),undefined);
      mic.syncAnswerTiming(true,true,35000);
      assert.equal(mic._aiAlarm,alarm,'typing must not postpone the microphone');
      mic.syncAnswerTiming(false,false,40000);
      assert.equal(mic._aiAlarm,null);
      mic.syncAnswerTiming(true,false,140000);
      mic.syncAnswerTiming(false,false,159999);
      assert.equal(button(mic,'🎤 しつもん'),undefined,'background time must not count');
      mic.syncAnswerTiming(true,false,200000);
      mic.syncAnswerTiming(false,false,200001);
      mic.syncAnswerTiming(true,false,200002);
      assert.ok(button(mic,'🎤 しつもん'));
      assert.equal(mic.state.usedAiHint,false);
    }
    window.__kidsTrainingHost.voiceQuestions=false;
    const c=lesson();
    c.checkNumeric('22');
    open(c).props.onClick();
    close(c);
    emit(reply);
    assert.equal(c.state.usedAiHint,false,'unseen hints are not evidence');
    open(c).props.onClick();
    assert.equal(c.state.usedAiHint,true);
    close(c);
    const d=lesson();
    d.checkNumeric('22');
    open(d).props.onClick();
    d.setState({screen:'start',session:null});
    d.syncAnswerTiming();
    emit(reply);
    assert.equal(sent.at(-1),prefix+'cancel');
    assert.equal(d._aiHint,null);
    assert.equal(listeners.size,0);

    const f=lesson();
    f.checkNumeric('10');
    for(const status of ['offline','limited','settings','unavailable']){
      open(f).props.onClick();
      emit({id:f._aiHint.id,status});
      assert.equal(f._aiHint.status,status);
      assert.equal(f.state.usedAiHint,false);
      close(f);
    }
    window.__kidsTrainingHost.voiceQuestions=true;
    const v=lesson();
    v.checkNumeric('7');
    const say=()=>button(v,'🎤 しつもん').props.onClick();
    say();
    assert.deepEqual(JSON.parse(sent.at(-1).slice(prefix.length)),{Id:1,Listen:true});
    const count=sent.length;
    const question='さいしょの4をひいたら、またじゅうにからひくのに使';
    const editor=()=>elements(ui(v)).find(n=>n.type==='textarea');
    const send=()=>button(v,'AIに きく');
    const edit=value=>editor().props.onChange({target:{value}});
    emit({id:1,status:'confirm',notice:question});
    assert.equal(sent.length,count,'recognition alone must not trigger a paid request');
    assert.equal(editor().props.value,question);
    edit(' ');
    assert.ok(send().props.disabled);
    send().props.onClick();
    assert.equal(sent.length,count);
    const correction='さいしょの4をひいたら、また12からひくの？ それとも、のこりから？';
    edit(correction);
    assert.equal(sent.length,count);
    send().props.onClick();
    assert.deepEqual(JSON.parse(sent.at(-1).slice(prefix.length)),{Id:2,Grade:2,Prompt:'12 - 4 - 4',Question:correction});
    assert.ok(!JSON.stringify(v.checkpointState()).includes(correction));
    emit({...reply,id:2});
    assert.equal(v.state.usedAiHint,true);
    close(v);
    say();
    close(v);
    assert.equal(sent.at(-1),prefix+'cancel','closing must stop the microphone');
    assert.equal(listeners.size,0);
    say();
    const stale=v._aiHint.id;
    v.syncAnswerTiming(false);
    assert.equal(sent.at(-1),prefix+'cancel','backgrounding must stop the microphone');
    emit({id:stale,status:'confirm',notice:question});
    assert.ok(button(v,'🎤 いいなおす'));
    assert.equal(editor().props.value,'');
    assert.ok(send().props.disabled);
    edit('ぼくの なまえは テストです');
    send().props.onClick();
    emit({id:v._aiHint.id,status:'private'});
    assert.equal(editor().props.value,'ぼくの なまえは テストです');
    assert.ok(send().props.disabled);
    const another='4こを 2かい とるのと まとめて とるのは おなじ？';
    edit(another);
    send().props.onClick();
    assert.equal(JSON.parse(sent.at(-1).slice(prefix.length)).Question,another);
    emit({...reply,id:v._aiHint.id,notice:'とった あめを ひとつの おさらに あつめてみよう。'});
    assert.ok(JSON.stringify(ui(v)).includes('ひとつの おさらに'));
    assert.ok(!JSON.stringify(v.checkpointState()).includes(another));
    close(v);
    assert.equal(listeners.size,0);
    const units=['earth-space','matter','electricity','motion-energy','physics-foundations','earth-history','earth-climate-space'];
    for(const [i,name] of units.entries()){
      const grade=6+i,app=lesson(),id='science.g'+grade+'.'+name;
      const profile=app.ensureLearningProfile({name:'test',grade,mastery:{}});
      app.setState({profiles:[profile],settings:{...app.defaultSettings(),schoolGrade:grade,preferSchoolGrade:true}});
      const q=app.genFor(id,profile,2);
      app.setState({...app.freshQ(),session:{idx:0,questions:[q],rolePlan:['mixed']}});
      app.setIntroLesson(q,false);
      assert.ok(open(app),'Immediate hint for '+id);
      assert.equal(button(app,'🎤 しつもん'),undefined);
      app.submit(q.choices.find(choice=>choice!==q.answer));
      assert.ok(button(app,'🎤 しつもん'),id);
      open(app).props.onClick();
      assert.deepEqual(JSON.parse(sent.at(-1).slice(prefix.length)),{Id:1,Grade:grade,Prompt:q.prompt});
      const source='https://www.data.jma.go.jp/cpd/elnino/mikata/mikata3.html';
      emit({id:1,status:'ok',notice:'条件を整理しよう。',step:'数値の違いを比べよう。',source});
      const link=()=>elements(ui(app)).find(n=>n.type==='a');
      assert.equal(link()?.props.href,source);
      assert.equal(link()?.props.rel,'noopener noreferrer');
      button(app,'もうひとつ みる').props.onClick();
      assert.equal(link()?.props.href,source);
      close(app);
      assert.ok(!JSON.stringify(app.checkpointState()).includes(source));
      assert.equal(app.hintSource('javascript:alert(1)'),null);
    }
    delete window.chrome;
    assert.equal(ui(f),null);
  }finally{
    for(const app of apps){app.retireAiHint();app.clearAutoAdvance();}
    if(original)Object.defineProperty(globalThis,'window',original);
    else delete globalThis.window;
    Math.random=random;
  }
}
