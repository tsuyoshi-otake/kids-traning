import assert from 'node:assert/strict';

// Both exports exercise the real tutor and speech state machines with a
// memory-only WebView bridge. No child profile, microphone or key is needed.
export function auditTutorSession(runtime) {
  const oldWindow=Object.getOwnPropertyDescriptor(globalThis,'window'),random=Math.random;
  const prefix='kidsTraining.hint:',messages=[],listeners=new Set();
  const bridge={
    postMessage:message=>messages.push(message),
    addEventListener:(name,fn)=>listeners.add(fn),
    removeEventListener:(name,fn)=>listeners.delete(fn)
  };
  const emit=data=>{for(const fn of [...listeners])fn({data});};
  const respond=(id,status,notice,step)=>emit(prefix+JSON.stringify({id,status,notice,step}));
  const requests=()=>messages.filter(m=>m.startsWith(prefix+'{')).map(m=>JSON.parse(m.slice(prefix.length)));
  const host={aiHints:true,nativeJapaneseSpeech:true,aiSpeech:true,voiceQuestions:true};
  const app=new runtime.constructor();
  app.props={};
  app.sfx=()=>{};
  app.scheduleAutoAdvance=()=>{};
  const flatten=node=>node?.children?[node,...node.children.flatMap(flatten)]:[];
  const ui=()=>app.renderVals().aiHint;
  const nodes=()=>flatten(ui());
  const button=label=>{
    const all=nodes(),dialog=all.find(n=>n.type==='dialog');
    return (dialog?flatten(dialog):all).find(n=>n.type==='button'&&n.children[0]===label);
  };
  const click=label=>{
    const b=button(label);
    assert.ok(b&&!b.props.disabled,'Missing or disabled tutor action '+label);
    b.props.onClick({currentTarget:{closest:()=>null}});
  };
  const type=text=>nodes().find(n=>n.type==='input').props.onChange({target:{value:text}});
  const submit=text=>{type(text);click('つたえる');};
  const diagram=()=>nodes().find(n=>n.type==='svg');
  const start=()=>{click('せんせいと とく');return app._tutor;};
  try{
    let seed=142;
    Math.random=()=>(seed=Math.imul(seed,16807)>>>0)/2**32;
    globalThis.window={chrome:{webview:bridge},__kidsTrainingHost:host};
    const p=app.ensureLearningProfile({name:'private learner',grade:2,stars:0,xp:0,mastery:{}});
    app.setState({profiles:[p],profileIdx:0,screen:'start',muted:false,
      settings:{...app.defaultSettings(),schoolGrade:2,preferSchoolGrade:true}});
    const q={...app.genFor('math.g2.sub',p,2),mode:'num',prompt:'12 - 4 - 4',answer:'4',sessionRole:'mixed'};
    const session=app.buildSession(p,1);
    session.questions[0]=q;
    session.rolePlan[0]='mixed';
    app.setState({...app.freshQ(),screen:'quiz',session});
    app.setIntroLesson(app.cur(),false);
    assert.equal(ui(),null);
    app.checkNumeric('99');
    const before=JSON.stringify([app.state.session,app.state.numMiss,p]);
    const t=start();
    assert.ok(app.state.usedAiHint);
    assert.equal(t.phase,'guide');
    assert.ok(diagram());
    assert.equal(nodes().find(n=>n.props.className==='kt-tutor-focus').children[0],'12 − 4');
    assert.equal(requests().length,0);
    const reading=messages.at(-1).match(/^(kidsTraining\.readAi:\d+:)(.+)$/);
    assert.ok(reading&&reading[2]===t.line);
    emit(reading[1]+'ok');
    assert.equal(t.voice,null);
    click('🔊 もういちど');
    assert.ok(t.voice);
    click('🎤 かずを いう');
    assert.equal(t.voice,null);
    assert.deepEqual(requests(),[{Id:1,Listen:true,NumbersOnly:true}]);
    respond(1,'confirm','七個');
    assert.equal(t.draft,'七個');
    assert.equal(t.index,0);
    assert.equal(requests().length,1,'No automatic submission');
    type('八個です。');
    const stale=button('つたえる').props.onClick;
    stale();
    assert.equal(t.index,1);
    stale();
    assert.equal(nodes().find(n=>n.props.className==='kt-tutor-focus').children[0],'− 4');
    assert.equal(t.phase,'guide');
    assert.equal(requests().length,1,'A spoken answer is scored locally');
    assert.equal(diagram().children.filter(n=>n.props['data-tutor-candy']==='previous').length,4);
    submit('8こ');
    assert.match(t.line,/もどさない/);
    const previous=t.line;
    const question='また12こからひくの？';
    click('🎤 しつもん');
    assert.deepEqual(requests().at(-1),{Id:2,Listen:true});
    respond(2,'confirm',question);
    assert.equal(t.draft,question);
    click('つたえる');
    assert.deepEqual(requests().at(-1),{Id:3,Grade:2,Prompt:t.plan.prompt,Question:question,
      Tutor:{Index:2,Count:2,Task:t.plan.steps[1].say,Previous:previous}});
    assert.ok(!JSON.stringify(app.checkpointState()).includes(question));
    respond(2,'ok','おくれた','こたえ');
    assert.ok(t.request);
    respond(3,'ok','いちど たべた あめは もどらないね。','ばつの ない あめを みよう。');
    assert.match(t.line,/たべた あめ/);
    assert.equal(t.index,1);
    assert.ok(!JSON.stringify(app.checkpointState()).includes('たべた あめ'));
    submit('じゃあ いくつ？');
    respond(4,'ok','こたえは 4 だよ。','おしまい。');
    assert.doesNotMatch(t.line,/こたえは|おしまい/);
    assert.equal(t.phase,'guide');
    click('4');
    click('つたえる');
    assert.equal(t.phase,'check');
    assert.equal(t.plan.prompt,'15 − 3 − 3');
    assert.ok(!diagram(),'The independent check must not show a worked solution');
    assert.ok(!nodes().some(n=>n.props.className==='kt-tutor-focus'));
    assert.match(messages.at(-1),/15 ひく 3 ひく 3/);
    submit('９個です');
    assert.equal(t.phase,'done');
    assert.equal(JSON.stringify([app.state.session,app.state.numMiss,p]),before);
    click('もんだいに もどる');
    assert.equal(app._tutor,null);
    assert.equal(app.cur(),q);
    assert.equal(listeners.size,0);

    const coached=start();
    submit('はっこ');submit('よっつ');
    assert.equal(coached.phase,'check');
    submit('14');
    assert.equal(coached.phase,'guide');
    assert.ok(diagram());
    submit('十二個');submit('9');
    assert.equal(coached.phase,'check');
    assert.notEqual(coached.plan.prompt,'15 − 3 − 3');
    submit(coached.plan.answer);
    assert.equal(coached.phase,'done');
    click('もんだいに もどる');

    const recheck=start();
    submit('8');submit('4');
    for(let i=0;i<3;i++){
      assert.equal(recheck.phase,'check');
      click('いっしょに ときなおす');
      assert.equal(recheck.phase,'guide');
      for(const step of recheck.plan.steps)submit(step.expected);
    }
    assert.equal(recheck.phase,'review','Do not award independent success for assisted work');
    assert.equal(new Set(recheck.tried).size,3);
    click('もんだいに もどる');

    const paused=start();
    click('🎤 かずを いう');
    const id=requests().at(-1).Id;
    app.syncAnswerTiming(false);
    assert.equal(messages.at(-1),prefix+'cancel');
    respond(id,'confirm','八個');
    assert.equal(paused.draft,'');
    assert.equal(listeners.size,0);
    submit('どこから みるの？');
    const active=requests().at(-1).Id;
    click('×');
    respond(active,'ok','おくれた','こたえ');
    assert.equal(app._tutor,null);
    assert.equal(listeners.size,0);
    assert.equal(app.tutorAnswer('引き算です。',['たしざん','ひきざん']),'ひきざん');
    assert.equal(app.tutorAnswer('２ばんめ',['青','赤']),'赤');
    assert.equal(app.tutorAnswer('8こから？'),null);
    host.voiceQuestions=false;
    app.setState({muted:true});
    const count=messages.length;
    click('💡 AI ヒント');
    respond(requests().at(-1).Id,'ok','いちどに とらずに、','わけてみよう。');
    const manual=start();
    assert.equal(app._aiHint,null);
    assert.equal(button('🎤 かずを いう'),undefined);
    assert.equal(button('🎤 しつもん'),undefined);
    click('まだ わからない');
    assert.match(manual.line,/2こだけ/);
    assert.equal(diagram().children.filter(n=>n.props['data-tutor-candy']==='removed').length,2);
    submit('10');
    assert.match(manual.line,/あと 2こ/);
    assert.equal(manual.index,0);
    assert.equal(diagram().children.filter(n=>n.props['data-tutor-candy']==='previous').length,2);
    submit('8');
    assert.equal(manual.index,1);
    assert.equal(manual.split,null);
    assert.match(manual.line,/もう 4こ/);
    submit('4');
    assert.equal(manual.phase,'check');
    assert.equal(messages.length,count+1);
    click('×');
    const direct=start();
    submit('3');submit('3');
    assert.match(direct.line,/2こだけ/);
    submit('8');
    assert.equal(direct.index,1,'A child can finish the main step without completing the detour');
    click('×');
    app.checkNumeric('4');
    assert.equal(app.state.lastResult.helped,true);
    assert.equal(app.state.lastResult.perfect,false);
  }finally{
    app.stopTutor();
    app.retireAiHint();
    app.stopDrillSpeech();
    app.clearAutoAdvance();
    if(oldWindow)Object.defineProperty(globalThis,'window',oldWindow);
    else delete globalThis.window;
    Math.random=random;
  }
}
