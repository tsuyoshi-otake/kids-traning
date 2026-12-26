import assert from 'node:assert/strict';

export function auditTutorGuidance(runtime) {
  const app=new runtime.constructor(),random=Math.random;
  const globals=['window','localStorage'].map(key=>[key,Object.getOwnPropertyDescriptor(globalThis,key)]);
  const saved=new Map(),sent=[],listeners=new Set(),prefix='kidsTraining.hint:';
  const store={getItem:k=>saved.get(k)??null,setItem:(k,v)=>saved.set(k,v),removeItem:k=>saved.delete(k)};
  const bridge={
    addEventListener:(name,fn)=>listeners.add(fn),
    removeEventListener:(name,fn)=>listeners.delete(fn),
    postMessage:s=>{if(s.startsWith(prefix+'{'))sent.push(JSON.parse(s.slice(prefix.length)));}
  };
  try{
    let seed=188;
    Math.random=()=>(seed=Math.imul(seed,16807)>>>0)/2**32;
    Object.defineProperty(globalThis,'localStorage',{value:store,configurable:true});
    globalThis.window={__kidsTrainingHost:{aiHints:true,voiceQuestions:true},chrome:{webview:bridge}};
    app.props={};
    app.sfx=()=>{};
    app.scheduleAutoAdvance=()=>{};
    const p=app.ensureLearningProfile({name:'private learner',grade:2,stars:0,xp:0,mastery:{}});
    app.setState({screen:'start',muted:true,profiles:[p],profileIdx:0,
      settings:{...app.defaultSettings(),schoolGrade:2,preferSchoolGrade:true}});
    const q={...app.genFor('math.g2.sub',p,4),mode:'num',prompt:'12 − 4 − 4',answer:'4',sessionRole:'mixed'};
    const session=app.buildSession(p,1);
    session.questions[0]=q;
    session.rolePlan[0]='mixed';
    app.setState({...app.freshQ(),session,screen:'quiz',numMiss:1});
    app.setIntroLesson(app.cur(),false);
    const assess=()=>app.tutorGuidance(q,app.tutorArithmetic(q));
    const remember=(prompt,outcome,userAnswer,mistakes=0,extra={})=>{
      const answer=String(prompt.split(' - ').map(Number).reduce((a,b)=>a-b));
      app.recordLearningHistory({...q,prompt,answer,...extra},outcome,outcome==='independent'?1:0,{userAnswer,mistakes});
    };
    const begin=()=>{app.startTutor(q);return app._tutor;};
    const reply=(t,answer)=>app.tutorReply(t,answer,t.turn);
    assert.deepEqual(assess(),[null,null]);
    remember('15 - 3 - 3','incorrect','12',3);
    remember('15 - 3 - 3','incorrect','12',3);
    assert.deepEqual(assess(),[null,null],'repetition of one problem is insufficient');
    remember('14 - 5 - 2','incorrect','9',3,{unitId:'math.g3.sub',grade:3});
    assert.deepEqual(assess(),[null,null]);
    remember('16 - 6 - 3','incorrect','10',3);
    const history=store.getItem(app.learningHistoryKey());
    assert.deepEqual(assess(),['brief','remainder']);
    const guided=begin();
    assert.equal(guided.split,undefined);
    assert.match(guided.line,/まず 12から/);
    reply(guided,'8');
    assert.match(guided.line,/うすい ばつ/);
    reply(guided,'また はじめから？');
    assert.equal(sent.length,1);
    const request=sent[0];
    assert.equal(request.Tutor.Approach,'remainder');
    assert.deepEqual(Object.keys(request.Tutor).sort(),['Approach','Count','Index','Previous','Task']);
    assert.doesNotMatch(JSON.stringify(request),/private learner|15 - 3|16 - 6|incorrect|mistakes|history|timestamp|independent/);
    for(const fn of [...listeners])fn({data:prefix+JSON.stringify({id:request.Id,status:'offline'})});
    reply(guided,'4');
    assert.equal(guided.phase,'check');
    assert.equal(guided.guidance,null);
    assert.equal(store.getItem(app.learningHistoryKey()),history,'Personalization must be read-only');
    assert.ok(!JSON.stringify(app.checkpointState()).includes('remainder'));
    app.stopTutor();

    for(const a of [17,18,19])remember(a+' - 4 - 3','independent',String(a-7));
    assert.deepEqual(assess(),['brief','brief'],'New independent work should supersede old struggles');
    const strong=begin();
    reply(strong,'8');
    assert.match(strong.line,/そこから、4を ひくと/);
    reply(strong,'わからない');
    assert.equal(strong.guidance[1],'concrete','Respond to today’s difficulty');
    app.stopTutor();
    store.removeItem(app.learningHistoryKey());
    for(const n of [13,14,15])remember(n+' - 4 - 3','independent',String(n-7),0,{difficulty:1});
    assert.deepEqual(assess(),[null,null],'success on easier exercises does not shorten harder ones');
    store.removeItem(app.learningHistoryKey());
    remember('14 - 8','revealed','わからない',3);
    remember('13 - 7','assisted','6',2);
    assert.deepEqual(assess(),['concrete',null]);
    const smaller=begin();
    assert.match(smaller.line,/2こだけ/);
    reply(smaller,'10');
    reply(smaller,'8');
    assert.equal(smaller.index,1);
    assert.equal(smaller.split,null);
    app.stopTutor();
    const prior=app.readLearningHistory();
    p.progressResetAt=Date.now()+1;
    assert.deepEqual(assess(),[null,null]);
    delete p.progressResetAt;
    app.setState({profiles:[p,{...p,name:'other learner'}]});
    assert.deepEqual(assess(),[null,null],'old unscoped answers cannot be attributed across profiles');
    app.setState({profiles:[p]});
    store.setItem(app.learningHistoryKey(),JSON.stringify(prior.map(x=>({...x,timestamp:'2001-01-01T00:00:00Z'}))));
    assert.deepEqual(assess(),[null,null]);
    store.setItem(app.learningHistoryKey(),'{bad-json');
    assert.deepEqual(assess(),[null,null]);
    store.removeItem(app.learningHistoryKey());
    remember('18 - 3 - 2','assisted','13',0);
    remember('19 - 3 - 2','assisted','14',0);
    assert.deepEqual(assess(),[null,null],'asking for a hint alone is not a wrong answer');

    const reading={grade:1,unitId:'japanese.g1.dokkai',topic:'dokkai',difficulty:1,
      prompt:'えきに いった。もんだい： どこに いった？',mode:'choices',answer:'えき',choices:['えき','やま','かわ']};
    const lesson=app.tutorPracticePlan(reading);
    assert.ok(lesson);
    for(const s of ['やま','うみ'])app.recordLearningHistory({...reading,prompt:reading.prompt.replace('えき',s)},
      'revealed',0,{userAnswer:'わからない',mistakes:3});
    assert.deepEqual(app.tutorGuidance(reading,lesson),['clue','clue']);
    store.removeItem(app.learningHistoryKey());
    const unit={id:reading.unitId,stage:1,prior:new Map()};
    app.recordUnitAttempt(unit,reading,true);
    assert.deepEqual(app.tutorGuidance(reading,lesson),[null,null]);
    const page=app.unitReviewPage(p);
    const check=page.profile.units.find(row=>row.id===reading.unitId).checks[0];
    check.step=2;
    store.setItem(app.unitReviewKey(),JSON.stringify({profiles:[page.profile]}));
    assert.deepEqual(app.tutorGuidance(reading,lesson),['brief','brief']);
    assert.ok(app.applyLearningReset('history'));
    assert.deepEqual(app.tutorGuidance(reading,lesson),[null,null]);
  }finally{
    app.stopTutor();
    app.retireAiHint();
    app.clearAutoAdvance();
    Math.random=random;
    for(const [key,descriptor] of globals){
      if(descriptor)Object.defineProperty(globalThis,key,descriptor);
      else delete globalThis[key];
    }
  }
}
