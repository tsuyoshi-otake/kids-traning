import assert from 'node:assert/strict';

// Verify the home shortcut, the learner's view and the speech bridge in both exports.
export function auditPrimaryPractice(runtime) {
  const keys = ['localStorage', 'KtAndroid', 'window', 'document', 'SpeechSynthesisUtterance'];
  const previous = keys.map(key => Object.getOwnPropertyDescriptor(globalThis, key));
  const store = new Map(), spoken = [], instances = [];
  const random = Math.random;
  let seed = 731, available = true;
  Math.random = () => (seed = Math.imul(seed, 16807) >>> 0) / 2**32;
  const create = grade => {
    const app = new runtime.constructor();
    instances.push(app);
    app.props = {};
    app.sfx = () => {};
    const p = app.ensureLearningProfile({ name:'キッズ', grade, stars:7, xp:25, mastery:{} });
    app.setState({ profiles:[p], profileIdx:0, screen:'start', muted:false,
      settings:{ ...app.defaultSettings(), schoolGrade:grade } });
    return app;
  };
  const start = app => app.renderVals().primaryPractice.props.onClick();
  const reader = app => app.renderVals().primaryReader;
  const log = (text, token, en) => {
    const finish = window.__ktDrillSpeechEnd;
    spoken.push({text, en, end:ok=>finish(token, ok)});
    return available;
  };
  try {
    globalThis.localStorage = {getItem:k=>store.get(k)??null, setItem:(k,v)=>store.set(k,v), removeItem:k=>store.delete(k)};
    globalThis.window = { addEventListener(){} };
    globalThis.document = { addEventListener(){}, removeEventListener(){} };
    globalThis.KtAndroid = {speak(){}, speakJapanese:(t,id)=>log(t,id,false), speakEnglish:(t,id)=>log(t,id,true), stopSpeaking(){}};
    for (const grade of [1,2,3,4,6,7,12]) {
      store.clear();
      const app=create(grade), home=app.renderVals().primaryPractice;
      if (grade>3) { assert.equal(home,null); continue; }
      const original=JSON.stringify(app.curP());
      const unit=app.studyRecommendations(grade)[0].unit;
      home.props.onClick();
      assert.equal(app.state.screen,'quiz');
      const session=app.state.session;
      assert.ok(session.questions.length>0 && session.questions.length<=3);
      assert.ok(session.questions.every(q=>q.grade===grade && q.unitId===unit.id));
      assert.equal(app.checkpointState(),null);
      home.props.onClick();
      assert.equal(app.state.session,session);
      app.quitQuiz();
      assert.equal(app.state.screen,'start');
      assert.equal(app.state.unitChoice,null);
      assert.equal(JSON.stringify(app.curP()),original);
      app.state.settings.topics[unit.topicId]=false;
      home.props.onClick();
      assert.equal(app.state.screen,'start');
      start(app);
      assert.notEqual(app.cur().topic,unit.topicId);
      app.quitQuiz();
      for(const k in app.state.settings.topics)app.state.settings.topics[k]=false;
      assert.equal(app.renderVals().primaryPractice,null);
    }

    // A missed exercise from a different year can head the full plan.
    // Do not send the child there from the one-tap card.
    store.clear();
    const a=create(1), original=JSON.stringify(a.curP());
    const other=a.curriculumUnit('math.g3.div');
    a.beginUnitSet(other,1,a.unitPracticeSet(other,1,1));
    a.revealAnswer();
    a.leaveUnitPractice();
    a.setState({screen:'start'});
    assert.equal(a.studyRecommendations(1)[0].id,other.id);
    start(a);
    const questions=a.state.session.questions;
    assert.equal(questions.length,3);
    assert.equal(questions[0].unitId,'math.g1.kazu');
    assert.equal(new Set(questions.map(q=>a.unitPracticeKey(q))).size,3);
    const listen=reader(a);
    assert.equal(listen.control.children[0].props.onClick,listen.onClick);
    listen.onClick();
    const first=spoken.at(-1);
    assert.equal(first.text,a.primaryPromptText(a.cur()));
    assert.equal(reader(a).title,'とめる');
    reader(a).onClick();
    assert.equal(reader(a).title,'もんだいを きく');
    reader(a).onClick();
    first.end(true);
    assert.equal(reader(a).title,'とめる');
    a.submit(a.cur().choices.find(c=>c!==a.cur().answer));
    a.syncPrimaryVoice();
    assert.equal(a._primaryVoice,null);
    assert.doesNotMatch(a.renderVals().attemptNotice,/てん/);
    reader(a).onClick();
    assert.match(spoken.at(-1).text,/ヒント/);
    a.submit(a.cur().answer);
    a.syncPrimaryVoice();
    assert.equal(a.state.screen,'feedback');
    assert.equal(a.state.lastResult.perfect,false);
    const feedback=reader(a);
    feedback.onClick();
    assert.equal(spoken.at(-1).text,a.primarySpokenText(a.cur(),a.cur().explanation));
    a.next();
    a.syncPrimaryVoice();
    const before=spoken.length;
    listen.onClick();
    feedback.onClick();
    assert.equal(spoken.length,before);
    reader(a).onClick();
    spoken.at(-1).end(true);
    a.submit(a.cur().answer);
    assert.equal(a.state.lastResult.perfect,true);
    a.next();
    a.revealAnswer();
    a.next();
    assert.ok(a.answerCopyPending());
    a.answerCopyChoose(a.cur().answer);
    a.next();
    const result=a.renderVals().unitPicker;
    assert.equal(result.score,'1 / 3もん');
    assert.equal(result.progress.plan,null);
    assert.equal(result.restartLabel,'');
    assert.equal(a.unitReviewStats(a.curP())['math.g1.kazu'].attempts,3);
    result.onRetry();
    assert.equal(a.state.session.questions.length,2);
    assert.ok(!a.state.session.questions.includes(questions[1]));
    for(const q of a.state.session.questions){ a.submit(q.answer); a.next(); }
    a.renderVals().unitPicker.back();
    assert.equal(a.state.screen,'start');
    assert.equal(JSON.stringify(a.curP()),original);
    assert.ok(!store.has('kt_learning_history_v1')&&!store.has('kt_drill_v1'));
    const restored=create(1);
    start(restored);
    assert.notEqual(restored.cur().unitId,'math.g1.kazu');
    assert.equal(restored.cur().grade,1);

    store.clear();
    const b=create(2),id='math.g2.add';
    assert.ok(b.changeStudyTarget(id,{stage:3,goal:90}));
    start(b);
    assert.equal(b.cur().unitId,id);
    assert.equal(b.cur().difficulty,3);
    b.setState({input:'1'});
    available=false;
    reader(b).onClick();
    assert.match(reader(b).control.children[1].children[0],/おとが でない/);
    available=true;
    reader(b).onClick();
    b.toggleMute();
    b.syncPrimaryVoice();
    assert.equal(reader(b),null);
    assert.equal(b.state.input,'1');
    assert.equal(b.state.session.idx,0);
    assert.equal(b.studyPlan().results[id],undefined);
    b.toggleMute();
    b.revealAnswer();
    b.quitQuiz();
    assert.ok(b.changeStudyTarget(id,null));
    const due=create(2);
    start(due);
    assert.equal(due.cur().unitId,id);
    assert.equal(due.cur().difficulty,3);
    assert.equal(due.state.session.questions.length,1);

    const c=create(3);
    const kanji={grade:3,topic:'kokugo',subtype:'reading',word:'仕事',prompt:'仕事 に いく',
      answer:'しごと',explanation:'「仕事」は 「しごと」と よむよ。'};
    const counter={grade:2,topic:'goi',readingTarget:'2杯',subtype:'counter',prompt:'「2杯」は どう よむ？'};
    assert.doesNotMatch(c.primaryPromptText(kanji),/仕事|しごと/);
    assert.doesNotMatch(c.primaryPromptText(counter),/2|杯|にはい/);
    assert.match(c.primaryReading(kanji,'feedback'),/しごと/);
    assert.equal(c.primaryPromptText({grade:1,topic:'add',prompt:'□ + 3 = 8'}),'しかく たす 3 は 8');
    assert.equal(c.primaryPromptText({grade:2,topic:'frac',prompt:'1/3'}),'3ぶんの1');
    assert.equal(c.primaryPromptText({grade:3,topic:'measure',prompt:'2m は 何cm？'}),'2メートル は なんセンチメートル？');
    assert.equal(c.primaryPromptText({grade:4,topic:'add',prompt:'1+1'}),'');
    const q=c.genFor('japanese.g3.dokkai',c.curP(),1);
    q.sessionRole='mixed';
    c.setState({screen:'quiz',...c.freshQ(),session:{questions:[q],idx:0,rolePlan:['mixed']}});
    reader(c).onClick();
    const [passage,task]=q.prompt.split('もんだい：');
    assert.ok(spoken.at(-1).text.includes(passage.trim().split('。')[0]));
    assert.ok(spoken.at(-1).text.includes(task.trim()));
    c.setIntroLesson(q,true);
    c.syncPrimaryVoice();
    assert.equal(reader(c),null);
    assert.equal(c._primaryVoice,null);
    const example=c.introLessonView().reader;
    example.onClick();
    assert.equal(c.state.lessonVoiceStatus,'playing');
    c.introLessonView().reader.onClick();
    assert.equal(c.state.lessonVoiceStatus,'');
    c.setIntroLesson(q,false);
    example.onClick();
    assert.equal(c._lessonVoice,null);
    const english={...q,topic:'eigo',prompt:'英語「white」の いみは？'};
    c.setState({session:{questions:[english],idx:0,rolePlan:['mixed']}});
    reader(c).onClick();
    spoken.at(-1).end(true);
    assert.equal(spoken.at(-1).text,'white');
    assert.ok(spoken.at(-1).en);
    spoken.at(-1).end(true);
    assert.equal(spoken.at(-1).en,false);
    spoken.at(-1).end(true);
    assert.equal(c._primaryVoice,null);
    c.setState({screen:'calib',session:null,calib:{items:c.buildCalib(),idx:0,results:{}}});
    reader(c).onClick();
    assert.equal(c.state.calib.idx,0);
    c.stopPrimaryVoice();

    store.clear();
    const desktop=create(1);
    desktop.componentDidMount();
    const add=desktop.curriculumUnit('math.g1.add');
    const missing={...desktop.genFor(add.id,desktop.curP(),2),mode:'num',prompt:'□ + 3 = 9',answer:'6'};
    desktop.beginUnitSet(add,2,[missing]);
    assert.equal(desktop.renderVals().isPlainEq,false);
    missing.prompt='3 + 3';
    assert.equal(desktop.renderVals().isPlainEq,true);
    missing.prompt='□ + 3 = 9';
    verifyDesktopSubmission(desktop);

    for(const course of ['g1','h2','k1','writing','typing','talk']){
      const app=create(1);
      app.startDrill(course,false,course==='typing'?'guide':'input',0);
      app.stopDrillSpeech();
      app.state.drillSound='';
      const read=app.renderVals().drillView.reader;
      const item=app.drillQuestion(),startIndex=app.state.drill.idx;
      read.onClick();
      if(item.kind==='num')assert.equal(spoken.at(-1).text,app.primarySpokenText(item,item.text));
      if(item.kind==='pick')assert.ok(!spoken.at(-1).text.includes(item.text));
      if(item.kind==='japanese')assert.ok(spoken.at(-1).text.includes(item.ask));
      if(item.speech)assert.equal(spoken.at(-1).text,item.speech);
      assert.equal(app.renderVals().drillView.reader.title,'とめる');
      read.onClick();
      assert.equal(app.state.drill.idx,startIndex);
      assert.equal(app.state.drillSound,'');
      app.exitDrill();
      const count=spoken.length;
      read.onClick();
      assert.equal(spoken.length,count);
    }
    verifyWindowsSpeech(desktop);
  } finally {
    for(const app of instances){ app.stopPrimaryVoice(); app.clearDrillEcho(); app.stopDrillSpeech(); }
    Math.random=random;
    keys.forEach((key,i)=>{
      if(previous[i])Object.defineProperty(globalThis,key,previous[i]);
      else delete globalThis[key];
    });
  }
}

function verifyDesktopSubmission(app) {
  // A real click focuses the prompt. Enter activates it until the first digit.
  const reader=app.renderVals().primaryReader;
  let focused=true;
  const target={getAttribute:k=>k==='role'?reader.role:null,click:reader.onClick,
    closest:selector=>selector.includes('[data-read-prompt]'),blur:()=>{focused=false;}};
  const keydown=key=>{
    const event={key,target:focused?target:null,preventDefault(){}};
    app._keyActivate(event);
    app._mathKeyHandler(event);
  };
  keydown('Enter');
  assert.ok(app._primaryVoice);
  assert.equal(app.state.screen,'quiz');
  keydown('6');
  assert.equal(focused,false);
  keydown('Enter');
  assert.equal(app.state.screen,'feedback');
  assert.ok(app.state.lastResult.perfect);
}

function verifyWindowsSpeech(app) {
  delete globalThis.KtAndroid;
  const listeners=new Set(), sent=[], web=[];
  const desktop={
    postMessage:data=>sent.push(data),
    addEventListener:(name,callback)=>listeners.add(callback),
    removeEventListener:(name,callback)=>listeners.delete(callback)
  };
  window.__kidsTrainingHost={nativeJapaneseSpeech:true};
  window.chrome={webview:desktop};
  window.speechSynthesis={speak:u=>web.push(u),cancel(){}};
  globalThis.SpeechSynthesisUtterance=class {constructor(text){this.text=text;}};
  const reader=()=>app.renderVals().primaryReader;
  const play=()=>{
    reader().onClick();
    assert.equal(reader().title,'とめる');
    assert.equal(listeners.size,1);
    const prefix=sent.at(-1).match(/^kidsTraining\.read:\d+:/)[0];
    assert.equal(sent.at(-1),prefix+app.primaryReading(app.cur(),'feedback'));
    const callback=[...listeners][0];
    return {prefix,reply:status=>callback({data:prefix+status})};
  };
  const first=play();
  reader().onClick();
  assert.equal(sent.at(-1),first.prefix);
  assert.equal(listeners.size,0);
  const second=play();
  first.reply('ok');
  assert.equal(reader().title,'とめる');
  second.reply('ok');
  assert.equal(app._primaryVoice,null);
  assert.equal(web.length,0);
  play().reply('error');
  assert.equal(listeners.size,0);
  assert.equal(web.length,1);
  assert.equal(web[0].lang,'ja-JP');
  web[0].onstart();
  web[0].onend();
  assert.equal(app._primaryVoice,null);
  play().reply('error');
  web[1].onend();
  assert.match(reader().control.children[1].children[0],/おとが でない/);
  window.__kidsTrainingHost.aiSpeech=true;
  reader().onClick();
  assert.match(sent.at(-1),/^kidsTraining\.readAi:\d+:/);
  reader().onClick();
  assert.match(sent.at(-1),/^kidsTraining\.readAi:\d+:$/);
  assert.equal(listeners.size,0);
  window.__kidsTrainingHost.aiSpeech=false;
  play();
  app.toggleMute();
  app.syncPrimaryVoice();
  assert.equal(listeners.size,0);
  assert.equal(app._primaryVoice,null);
}
